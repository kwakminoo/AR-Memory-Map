using UnityEngine;
using UnityEngine.InputSystem;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// 카메라 정면 Raycast 로 IInteractable 을 찾고 E 키(또는 모바일 버튼)로 실행한다.
    /// Input System 폴링만 사용한다 (레거시 Input API 금지).
    /// </summary>
    public sealed class Interactor : MonoBehaviour
    {
        [SerializeField] Transform rayOrigin;
        [SerializeField] float interactRange = 3.5f;
        [SerializeField] DialogueRunner dialogueRunner;

        public IInteractable CurrentTarget { get; private set; }
        public string CurrentPrompt { get; private set; }
        public float InteractRange => interactRange;
        public DialogueRunner Dialogue => dialogueRunner;

        void Awake()
        {
            if (rayOrigin == null)
            {
                var cam = GetComponentInChildren<Camera>();
                if (cam != null) rayOrigin = cam.transform;
            }

            if (dialogueRunner == null)
                dialogueRunner = FindFirstObjectByType<DialogueRunner>();
        }

        void Update()
        {
            Scan();

            var kb = Keyboard.current;
            if (kb == null) return;

            // 선택지 대기 중에는 숫자키로 고른다. 커서가 잠겨 있어 마우스를 쓸 수 없기 때문이다.
            if (dialogueRunner != null && dialogueRunner.IsAwaitingChoice)
            {
                int count = Mathf.Min(dialogueRunner.ChoiceCount, 9);
                for (int i = 0; i < count; i++)
                {
                    if (kb[Key.Digit1 + i].wasPressedThisFrame)
                    {
                        dialogueRunner.SelectChoice(i);
                        return;
                    }
                }
                return;
            }

            if (kb.eKey.wasPressedThisFrame)
                TriggerInteract();
        }

        void Scan()
        {
            CurrentTarget = null;
            CurrentPrompt = null;

            if (rayOrigin == null) return;
            if (dialogueRunner != null && dialogueRunner.IsRunning) return;

            // POI 트리거는 통과시킨다 — 상호작용 대상은 실제 Collider 를 가진 오브젝트다.
            if (!Physics.Raycast(
                    rayOrigin.position,
                    rayOrigin.forward,
                    out RaycastHit hit,
                    interactRange,
                    Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore))
                return;

            var interactable = hit.collider.GetComponentInParent<IInteractable>();
            if (interactable == null || !interactable.CanInteract) return;

            CurrentTarget = interactable;
            CurrentPrompt = interactable.InteractPrompt;
        }

        /// <summary>E 키와 모바일 버튼이 함께 호출한다.</summary>
        public void TriggerInteract()
        {
            if (dialogueRunner != null && dialogueRunner.IsRunning)
            {
                dialogueRunner.Advance();
                return;
            }

            CurrentTarget?.Interact(this);
        }

        public void Bind(Transform origin, DialogueRunner runner)
        {
            rayOrigin = origin;
            dialogueRunner = runner;
        }
    }
}

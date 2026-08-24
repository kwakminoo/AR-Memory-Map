using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// Phase 2 임시 상호작용/대화 HUD. 정식 UI가 아니며 OnGUI만 사용한다(기획서 16장 — 최종 UI 제외).
    /// </summary>
    public sealed class InteractionHud : MonoBehaviour
    {
        [SerializeField] Interactor interactor;
        [SerializeField] DialogueRunner dialogueRunner;
        [SerializeField] bool showMobileButton = true;

        GUIStyle _boxStyle;
        GUIStyle _speakerStyle;
        GUIStyle _textStyle;
        GUIStyle _promptStyle;
        GUIStyle _hintStyle;
        GUIStyle _choiceStyle;
        Texture2D _crosshair;

        public void Bind(Interactor target, DialogueRunner runner)
        {
            interactor = target;
            dialogueRunner = runner;
        }

        void OnGUI()
        {
            EnsureStyles();

            if (dialogueRunner != null && dialogueRunner.IsRunning)
                DrawDialogue();
            else
                DrawReticleAndPrompt();

            if (showMobileButton)
                DrawMobileButton();
        }

        void DrawDialogue()
        {
            bool choosing = dialogueRunner.IsAwaitingChoice;
            int choiceCount = choosing ? dialogueRunner.ChoiceCount : 0;

            const float margin = 24f;
            const float padding = 18f;   // _boxStyle 좌우 padding
            float w = Mathf.Min(760f, Screen.width - margin * 2f);
            float innerW = w - padding * 2f;

            // 줄바꿈된 실제 높이로 상자 크기를 잡는다. 고정 높이를 쓰면 화면이 좁아
            // 대사가 여러 줄로 접힐 때 아래가 잘린다.
            var speakerContent = new GUIContent(dialogueRunner.CurrentSpeaker);
            var textContent = new GUIContent(dialogueRunner.CurrentText);

            var choiceContents = new GUIContent[choiceCount];
            for (int i = 0; i < choiceCount; i++)
                choiceContents[i] = new GUIContent($"  {i + 1}.  {dialogueRunner.GetChoiceText(i)}");

            float h = 14f + 12f + 4f;   // 위아래 padding + 화자 아래 여백
            h += _speakerStyle.CalcHeight(speakerContent, innerW);
            h += _textStyle.CalcHeight(textContent, innerW);
            if (choosing)
            {
                h += 8f;
                foreach (var c in choiceContents)
                    h += _choiceStyle.CalcHeight(c, innerW);
            }
            h += 10f;   // 힌트 줄 위 여백
            float hintHeight = _hintStyle.CalcHeight(new GUIContent("A"), innerW);
            h += hintHeight;
            h = Mathf.Min(h, Screen.height - margin * 2f);

            float x = (Screen.width - w) * 0.5f;
            float y = Screen.height - h - margin;

            GUILayout.BeginArea(new Rect(x, y, w, h), _boxStyle);
            GUILayout.Label(speakerContent, _speakerStyle);
            GUILayout.Space(4f);
            GUILayout.Label(textContent, _textStyle);

            if (choosing)
            {
                GUILayout.Space(8f);
                for (int i = 0; i < choiceCount; i++)
                    GUILayout.Label(choiceContents[i], _choiceStyle);
            }

            GUILayout.FlexibleSpace();

            string hint;
            if (choosing)
                hint = choiceCount > 1 ? $"1~{choiceCount} 키로 선택" : "1 키로 선택";
            else
                hint = dialogueRunner.IsLastLine && dialogueRunner.ChoiceCount == 0
                    ? "E: 대화 끝내기"
                    : "E: 다음";

            GUILayout.Label(
                $"{hint}    ({dialogueRunner.CurrentIndex + 1} / {dialogueRunner.LineCount})",
                _hintStyle);
            GUILayout.EndArea();
        }

        void DrawReticleAndPrompt()
        {
            bool hasTarget = interactor != null && !string.IsNullOrEmpty(interactor.CurrentPrompt);

            // 조준점 — 대상이 있으면 밝게
            const float size = 5f;
            var rect = new Rect(
                (Screen.width - size) * 0.5f,
                (Screen.height - size) * 0.5f,
                size,
                size);
            Color prev = GUI.color;
            GUI.color = hasTarget ? new Color(1f, 0.85f, 0.35f, 0.95f) : new Color(1f, 1f, 1f, 0.35f);
            GUI.DrawTexture(rect, CrosshairTexture());
            GUI.color = prev;

            if (!hasTarget) return;

            var content = new GUIContent($"[E]  {interactor.CurrentPrompt}");
            Vector2 sz = _promptStyle.CalcSize(content);
            float w = sz.x + 28f;
            float h = sz.y + 16f;
            GUI.Label(
                new Rect((Screen.width - w) * 0.5f, Screen.height * 0.5f + 36f, w, h),
                content,
                _promptStyle);
        }

        /// <summary>
        /// 모바일 터치용 버튼. 터치 입력에는 커서 개념이 없어 실기기에서는 그대로 동작한다.
        /// 데스크톱 에디터에서는 눌리지 않는다 — VirtualPlayerController 가 커서 잠금 해제 상태의
        /// 좌클릭을 "다시 잠그기"로 소비해서, 클릭 순간 커서가 화면 중앙으로 이동해
        /// 버튼이 mouse-up 을 받지 못한다. 에디터에서는 E 키로 확인한다.
        /// </summary>
        void DrawMobileButton()
        {
            if (interactor == null) return;

            bool dialogueRunning = dialogueRunner != null && dialogueRunner.IsRunning;
            bool hasTarget = !string.IsNullOrEmpty(interactor.CurrentPrompt);
            if (!dialogueRunning && !hasTarget) return;

            string label = dialogueRunning
                ? (dialogueRunner.IsLastLine ? "닫기" : "다음")
                : "상호작용";

            const float w = 132f;
            const float h = 52f;
            var rect = new Rect(Screen.width - w - 24f, Screen.height - h - 24f, w, h);

            if (GUI.Button(rect, label))
                interactor.TriggerInteract();
        }

        Texture2D CrosshairTexture()
        {
            if (_crosshair != null) return _crosshair;
            _crosshair = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            _crosshair.SetPixel(0, 0, Color.white);
            _crosshair.Apply();
            return _crosshair;
        }

        void OnDestroy()
        {
            if (_crosshair != null)
                Destroy(_crosshair);
        }

        void EnsureStyles()
        {
            if (_boxStyle != null) return;

            _boxStyle = new GUIStyle(GUI.skin.box) { padding = new RectOffset(18, 18, 14, 12) };
            _speakerStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(1f, 0.85f, 0.45f) }
            };
            _textStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true };
            _promptStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize = 14,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(14, 14, 8, 8)
            };
            _hintStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                alignment = TextAnchor.MiddleRight,
                normal = { textColor = new Color(0.75f, 0.75f, 0.78f) }
            };
            _choiceStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 15,
                wordWrap = true,
                normal = { textColor = new Color(0.72f, 0.90f, 1f) }
            };
        }
    }
}

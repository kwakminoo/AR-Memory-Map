using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>NpcData 를 들고 대화를 시작하는 상호작용 대상.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class NpcInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] NpcData npcData;

        public NpcData Data => npcData;

        public string InteractPrompt =>
            npcData != null ? $"{npcData.DisplayName} — {npcData.InteractPrompt}" : "대화하기";

        public bool CanInteract => npcData != null && npcData.FirstDialogue != null;

        public void Interact(Interactor interactor)
        {
            if (interactor == null || npcData == null) return;

            DialogueRunner runner = interactor.Dialogue;
            if (runner == null)
            {
                Debug.LogWarning("[NPC] DialogueRunner 가 없습니다.", this);
                return;
            }

            // "누구를 찾아가기" 형태의 퀘스트 목표는 대화를 시작한 시점에 완료된다.
            if (runner.QuestLog != null)
                runner.QuestLog.NotifyTalkedTo(npcData.NpcId);

            runner.Begin(npcData.FirstDialogue);
        }

        public void Configure(NpcData data) => npcData = data;

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.85f, 0.3f);
            Gizmos.DrawWireSphere(transform.position, 0.6f);
            Gizmos.DrawLine(transform.position, transform.position + transform.forward * 1.5f);
        }
    }
}

using System;
using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>퀘스트 목표 한 줄.</summary>
    [Serializable]
    public struct QuestObjective
    {
        [SerializeField] string objectiveId;
        [SerializeField] string description;
        [Tooltip("이 NpcId 와 대화하면 완료된다. 비워 두면 다른 단계에서 완료 조건을 붙인다.")]
        [SerializeField] string completeOnTalkToNpcId;

        public string ObjectiveId => objectiveId;
        public string Description => description;
        public string CompleteOnTalkToNpcId => completeOnTalkToNpcId;

        /// <summary>완료 수단이 아직 구현되지 않은 목표인지. 목표 UI에서 회색으로 보여준다.</summary>
        public bool HasCompletionRule => !string.IsNullOrEmpty(completeOnTalkToNpcId);

        public QuestObjective(string id, string description, string talkToNpcId)
        {
            objectiveId = id;
            this.description = description;
            completeOnTalkToNpcId = talkToNpcId;
        }
    }

    /// <summary>
    /// 퀘스트 원본 데이터(기획서 8장). 진행 상태는 QuestLog 가 따로 들고 있다(기획서 10.3).
    /// </summary>
    [CreateAssetMenu(fileName = "QST_New", menuName = "Euljiro/Quest", order = 13)]
    public sealed class QuestData : ScriptableObject
    {
        [SerializeField] string questId;
        [SerializeField] string title;
        [TextArea(2, 4)]
        [SerializeField] string summary;
        [SerializeField] QuestObjective[] objectives = Array.Empty<QuestObjective>();

        public string QuestId => questId;
        public string Title => string.IsNullOrEmpty(title) ? questId : title;
        public string Summary => summary;
        public int ObjectiveCount => objectives != null ? objectives.Length : 0;

        public bool TryGetObjective(int index, out QuestObjective objective)
        {
            objective = default;
            if (objectives == null || index < 0 || index >= objectives.Length)
                return false;
            objective = objectives[index];
            return true;
        }

        /// <summary>에디터 도구가 기본값을 채울 때 쓴다.</summary>
        public void Configure(string id, string questTitle, string questSummary, QuestObjective[] newObjectives)
        {
            questId = id;
            title = questTitle;
            summary = questSummary;
            objectives = newObjectives ?? Array.Empty<QuestObjective>();
        }
    }
}

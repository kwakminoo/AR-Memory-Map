using System.Collections.Generic;
using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// 퀘스트 진행 상태만 들고 있는 런타임 객체. QuestData 는 수정하지 않는다(기획서 10.3).
    /// 저장은 Phase 6 에서 이 상태를 DTO 로 바꿔 JSON 으로 내보낸다.
    /// </summary>
    public sealed class QuestLog : MonoBehaviour
    {
        public sealed class QuestProgress
        {
            public QuestData Quest { get; }
            readonly bool[] _completed;

            public QuestProgress(QuestData quest)
            {
                Quest = quest;
                _completed = new bool[Mathf.Max(0, quest.ObjectiveCount)];
            }

            public bool IsCompleted(int index) =>
                index >= 0 && index < _completed.Length && _completed[index];

            public void Complete(int index)
            {
                if (index >= 0 && index < _completed.Length)
                    _completed[index] = true;
            }

            /// <summary>아직 끝나지 않은 첫 목표. 전부 끝났으면 -1.</summary>
            public int CurrentIndex
            {
                get
                {
                    for (int i = 0; i < _completed.Length; i++)
                    {
                        if (!_completed[i]) return i;
                    }
                    return -1;
                }
            }

            public bool IsComplete => CurrentIndex < 0;
        }

        readonly List<QuestProgress> _active = new List<QuestProgress>();

        public IReadOnlyList<QuestProgress> Active => _active;

        /// <summary>지금 화면에 보여줄 퀘스트. 여러 개면 첫 번째.</summary>
        public QuestProgress ActiveQuest => _active.Count > 0 ? _active[0] : null;

        public bool IsStarted(string questId)
        {
            foreach (var p in _active)
            {
                if (p.Quest != null && p.Quest.QuestId == questId) return true;
            }
            return false;
        }

        /// <summary>이미 시작한 퀘스트면 false.</summary>
        public bool StartQuest(QuestData quest)
        {
            if (quest == null) return false;
            if (IsStarted(quest.QuestId)) return false;

            _active.Add(new QuestProgress(quest));
            Debug.Log($"[Quest] 시작: {quest.Title}");
            return true;
        }

        /// <summary>
        /// NPC 와 대화했음을 알린다. 순서를 지키기 위해 지금 진행 중인 목표만 검사한다.
        /// </summary>
        public void NotifyTalkedTo(string npcId)
        {
            if (string.IsNullOrEmpty(npcId)) return;

            foreach (var progress in _active)
            {
                int index = progress.CurrentIndex;
                if (index < 0) continue;
                if (!progress.Quest.TryGetObjective(index, out QuestObjective objective)) continue;
                if (objective.CompleteOnTalkToNpcId != npcId) continue;

                progress.Complete(index);
                Debug.Log($"[Quest] 목표 완료: {objective.Description}");

                if (progress.IsComplete)
                    Debug.Log($"[Quest] 퀘스트 완료: {progress.Quest.Title}");
            }
        }
    }
}

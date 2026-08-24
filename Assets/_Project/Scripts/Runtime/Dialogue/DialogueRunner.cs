using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// 대화 진행 상태만 들고 있는 런타임 객체. 원본 데이터(DialogueData)는 수정하지 않는다(기획서 10.3).
    /// </summary>
    public sealed class DialogueRunner : MonoBehaviour
    {
        [SerializeField] QuestLog questLog;

        DialogueData _current;
        int _index;
        bool _awaitingChoice;

        public QuestLog QuestLog => questLog;
        public bool IsRunning => _current != null;

        /// <summary>마지막 대사까지 보고 선택지를 기다리는 중.</summary>
        public bool IsAwaitingChoice => _awaitingChoice && _current != null;
        public int ChoiceCount => _current != null ? _current.ChoiceCount : 0;

        public string GetChoiceText(int index) =>
            _current != null && _current.TryGetChoice(index, out DialogueChoice c) ? c.Text : null;

        public void Bind(QuestLog log) => questLog = log;

        void Awake()
        {
            if (questLog == null)
                questLog = FindFirstObjectByType<QuestLog>();
        }
        public string CurrentSpeaker { get; private set; }
        public string CurrentText { get; private set; }
        public string CurrentDialogueId => _current != null ? _current.DialogueId : null;
        public int CurrentIndex => _index;
        public int LineCount => _current != null ? _current.LineCount : 0;
        public bool IsLastLine => _current != null && _index >= _current.LineCount - 1;

        public void Begin(DialogueData data)
        {
            if (data == null || data.LineCount == 0)
            {
                Debug.LogWarning("[Dialogue] 비어 있는 대화 데이터입니다.", this);
                return;
            }

            _current = data;
            _index = 0;
            _awaitingChoice = false;
            Refresh();
        }

        /// <summary>
        /// 다음 줄로. 마지막 줄에서 호출하면 선택지가 있으면 선택 대기로, 없으면 대화가 끝난다.
        /// </summary>
        public void Advance()
        {
            if (_current == null) return;
            if (_awaitingChoice) return;   // 선택지 대기 중에는 E 로 넘기지 않는다

            if (IsLastLine)
            {
                // 인덱스는 마지막 줄에 그대로 둔다. 선택지를 고르는 동안에도 마지막 대사가 보인다.
                if (_current.ChoiceCount > 0)
                {
                    _awaitingChoice = true;
                    return;
                }

                Stop();
                return;
            }

            _index++;
            Refresh();
        }

        /// <summary>선택지를 고른다. 퀘스트를 시작하고 다음 대화로 이어지거나 대화를 끝낸다.</summary>
        public void SelectChoice(int index)
        {
            if (!IsAwaitingChoice) return;
            if (!_current.TryGetChoice(index, out DialogueChoice choice)) return;

            _awaitingChoice = false;

            if (choice.StartsQuest != null)
            {
                if (questLog != null) questLog.StartQuest(choice.StartsQuest);
                else Debug.LogWarning("[Dialogue] QuestLog 가 없어 퀘스트를 시작하지 못했습니다.", this);
            }

            if (choice.NextDialogue != null) Begin(choice.NextDialogue);
            else Stop();
        }

        public void Stop()
        {
            _current = null;
            _index = 0;
            _awaitingChoice = false;
            CurrentSpeaker = null;
            CurrentText = null;
        }

        void Refresh()
        {
            if (_current.TryGetLine(_index, out string speaker, out string text))
            {
                CurrentSpeaker = speaker;
                CurrentText = text;
            }
            else
            {
                Stop();
            }
        }
    }
}

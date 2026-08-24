using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// 대화 진행 상태만 들고 있는 런타임 객체. 원본 데이터(DialogueData)는 수정하지 않는다(기획서 10.3).
    /// </summary>
    public sealed class DialogueRunner : MonoBehaviour
    {
        DialogueData _current;
        int _index;

        public bool IsRunning => _current != null;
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
            Refresh();
        }

        /// <summary>다음 줄로. 마지막 줄에서 호출하면 대화가 끝난다.</summary>
        public void Advance()
        {
            if (_current == null) return;

            _index++;
            if (_index >= _current.LineCount)
            {
                Stop();
                return;
            }

            Refresh();
        }

        public void Stop()
        {
            _current = null;
            _index = 0;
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

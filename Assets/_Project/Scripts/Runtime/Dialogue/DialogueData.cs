using System;
using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>대사 한 줄. speaker 가 비어 있으면 DialogueData 의 기본 화자를 쓴다.</summary>
    [Serializable]
    public struct DialogueLine
    {
        [SerializeField] string speaker;
        [TextArea(2, 4)]
        [SerializeField] string text;

        public string Speaker => speaker;
        public string Text => text;

        public DialogueLine(string speaker, string text)
        {
            this.speaker = speaker;
            this.text = text;
        }
    }

    /// <summary>
    /// NPC 대화 원본 데이터. 런타임 진행 상태는 DialogueRunner 가 따로 들고 있다(기획서 10.3).
    /// Phase 2 는 선형 대사만 쓴다. 선택지 분기는 Phase 3 에서 붙인다.
    /// </summary>
    [CreateAssetMenu(fileName = "DLG_New", menuName = "Euljiro/Dialogue", order = 10)]
    public sealed class DialogueData : ScriptableObject
    {
        [SerializeField] string dialogueId;
        [SerializeField] string defaultSpeaker;
        [SerializeField] DialogueLine[] lines = Array.Empty<DialogueLine>();

        public string DialogueId => dialogueId;
        public string DefaultSpeaker => defaultSpeaker;
        public int LineCount => lines != null ? lines.Length : 0;

        public bool TryGetLine(int index, out string speaker, out string text)
        {
            speaker = defaultSpeaker;
            text = null;
            if (lines == null || index < 0 || index >= lines.Length)
                return false;

            DialogueLine line = lines[index];
            if (!string.IsNullOrEmpty(line.Speaker))
                speaker = line.Speaker;
            text = line.Text;
            return true;
        }

        /// <summary>에디터 도구가 기본 대사를 채울 때 쓴다.</summary>
        public void Configure(string id, string speaker, DialogueLine[] newLines)
        {
            dialogueId = id;
            defaultSpeaker = speaker;
            lines = newLines ?? Array.Empty<DialogueLine>();
        }
    }
}

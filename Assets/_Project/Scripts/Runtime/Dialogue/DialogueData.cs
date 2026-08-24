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
    /// 마지막 대사 뒤에 뜨는 선택지 하나(기획서 Phase 3).
    /// 고르면 퀘스트를 시작하거나 다른 대화로 이어지거나, 둘 다 비어 있으면 대화가 끝난다.
    /// </summary>
    [Serializable]
    public struct DialogueChoice
    {
        [SerializeField] string text;
        [SerializeField] DialogueData nextDialogue;
        [SerializeField] QuestData startsQuest;

        public string Text => text;
        public DialogueData NextDialogue => nextDialogue;
        public QuestData StartsQuest => startsQuest;

        public DialogueChoice(string text, DialogueData nextDialogue, QuestData startsQuest)
        {
            this.text = text;
            this.nextDialogue = nextDialogue;
            this.startsQuest = startsQuest;
        }
    }

    /// <summary>
    /// NPC 대화 원본 데이터. 런타임 진행 상태는 DialogueRunner 가 따로 들고 있다(기획서 10.3).
    /// </summary>
    [CreateAssetMenu(fileName = "DLG_New", menuName = "Euljiro/Dialogue", order = 10)]
    public sealed class DialogueData : ScriptableObject
    {
        [SerializeField] string dialogueId;
        [SerializeField] string defaultSpeaker;
        [SerializeField] DialogueLine[] lines = Array.Empty<DialogueLine>();
        [Tooltip("마지막 대사 뒤에 뜨는 선택지. 비워 두면 대화가 그냥 끝난다.")]
        [SerializeField] DialogueChoice[] choices = Array.Empty<DialogueChoice>();

        public string DialogueId => dialogueId;
        public string DefaultSpeaker => defaultSpeaker;
        public int LineCount => lines != null ? lines.Length : 0;
        public int ChoiceCount => choices != null ? choices.Length : 0;

        public bool TryGetChoice(int index, out DialogueChoice choice)
        {
            choice = default;
            if (choices == null || index < 0 || index >= choices.Length)
                return false;
            choice = choices[index];
            return true;
        }

        /// <summary>
        /// 선택지가 아직 없을 때만 채운다. 손으로 쓴 대사와 선택지를 덮어쓰지 않기 위한 것이다.
        /// </summary>
        public bool SetChoicesIfEmpty(DialogueChoice[] newChoices)
        {
            if (ChoiceCount > 0) return false;
            choices = newChoices ?? Array.Empty<DialogueChoice>();
            return true;
        }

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

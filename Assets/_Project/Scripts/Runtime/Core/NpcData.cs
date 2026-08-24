using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// NPC 원본 데이터(기획서 7장). Phase 2 는 실제 모델 없이 색과 크기만으로 placeholder 를 만든다.
    /// 실제 모델이 생기면 placeholderPrefab 을 채우면 된다.
    /// </summary>
    [CreateAssetMenu(fileName = "NPC_New", menuName = "Euljiro/NPC", order = 11)]
    public sealed class NpcData : ScriptableObject
    {
        [SerializeField] string npcId;
        [SerializeField] string displayName;
        [TextArea(2, 4)]
        [SerializeField] string role;

        [Header("Placeholder")]
        [SerializeField] Color placeholderColor = Color.white;
        [SerializeField] float placeholderHeight = 1.6f;
        [SerializeField] float placeholderRadius = 0.3f;
        [Tooltip("정령처럼 떠 있는 NPC 는 0보다 큰 값을 쓴다. 바닥에서 캡슐 중심까지의 높이.")]
        [SerializeField] float placeholderCenterHeight = 0.8f;
        [Tooltip("비워 두면 Capsule primitive 로 만든다.")]
        [SerializeField] GameObject placeholderPrefab;

        [Header("Interaction")]
        [SerializeField] string interactPrompt = "대화하기";
        [SerializeField] DialogueData firstDialogue;

        public string NpcId => npcId;
        public string DisplayName => string.IsNullOrEmpty(displayName) ? npcId : displayName;
        public string Role => role;
        public Color PlaceholderColor => placeholderColor;
        public float PlaceholderHeight => placeholderHeight;
        public float PlaceholderRadius => placeholderRadius;
        public float PlaceholderCenterHeight => placeholderCenterHeight;
        public GameObject PlaceholderPrefab => placeholderPrefab;
        public string InteractPrompt => interactPrompt;
        public DialogueData FirstDialogue => firstDialogue;

        /// <summary>에디터 도구가 기본값을 채울 때 쓴다.</summary>
        public void Configure(
            string id,
            string name,
            string npcRole,
            Color color,
            float height,
            float radius,
            float centerHeight,
            string prompt,
            DialogueData dialogue)
        {
            npcId = id;
            displayName = name;
            role = npcRole;
            placeholderColor = color;
            placeholderHeight = height;
            placeholderRadius = radius;
            placeholderCenterHeight = centerHeight;
            interactPrompt = prompt;
            firstDialogue = dialogue;
        }
    }
}

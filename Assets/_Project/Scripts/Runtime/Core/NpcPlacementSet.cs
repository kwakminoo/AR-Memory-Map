using System;
using UnityEngine;

namespace Euljiro.MemoryLine
{
    [Serializable]
    public struct NpcPlacement
    {
        [SerializeField] NpcData npc;
        [Tooltip("이 PoiId 를 가진 TestPOIMarker 를 기준점으로 삼는다. 비우면 position 이 절대 좌표다.\n" +
                 "POI 를 실제 을지로 위치로 옮기면 NPC 도 함께 따라간다.")]
        [SerializeField] string anchorPoiId;
        [Tooltip("앵커가 있으면 앵커 기준 XZ 오프셋, 없으면 절대 좌표.\n" +
                 "Y 는 지면 높이이며 캡슐 중심은 NpcData 의 placeholderCenterHeight 만큼 더 올라간다.")]
        [SerializeField] Vector3 position;
        [SerializeField] float yaw;

        public NpcData Npc => npc;
        public string AnchorPoiId => anchorPoiId;
        public Vector3 Position => position;
        public float Yaw => yaw;

        public NpcPlacement(NpcData npc, string anchorPoiId, Vector3 position, float yaw)
        {
            this.npc = npc;
            this.anchorPoiId = anchorPoiId;
            this.position = position;
            this.yaw = yaw;
        }
    }

    /// <summary>
    /// 씬에 어떤 NPC 를 어디에 놓을지에 대한 데이터. 씬을 다시 만들어도 이 데이터에서 다시 배치된다
    /// (기획서 10.3 — 원본 데이터와 런타임 상태 분리).
    /// </summary>
    [CreateAssetMenu(fileName = "NpcPlacements_New", menuName = "Euljiro/NPC Placement Set", order = 12)]
    public sealed class NpcPlacementSet : ScriptableObject
    {
        [SerializeField] string targetSceneName;
        [SerializeField] NpcPlacement[] placements = Array.Empty<NpcPlacement>();

        public string TargetSceneName => targetSceneName;
        public int Count => placements != null ? placements.Length : 0;

        public bool TryGet(int index, out NpcPlacement placement)
        {
            placement = default;
            if (placements == null || index < 0 || index >= placements.Length)
                return false;
            placement = placements[index];
            return true;
        }

        /// <summary>에디터 도구가 기본 배치를 채울 때 쓴다.</summary>
        public void Configure(string sceneName, NpcPlacement[] newPlacements)
        {
            targetSceneName = sceneName;
            placements = newPlacements ?? Array.Empty<NpcPlacement>();
        }

        public bool Contains(NpcData npc)
        {
            if (npc == null || placements == null) return false;
            foreach (var p in placements)
            {
                if (p.Npc == npc) return true;
            }
            return false;
        }

        /// <summary>
        /// 아직 없는 NPC 만 덧붙인다. 손으로 옮긴 위치를 건드리지 않기 위해
        /// 이미 있는 NPC 는 그대로 둔다.
        /// </summary>
        public bool AddIfMissing(NpcPlacement placement)
        {
            if (placement.Npc == null || Contains(placement.Npc)) return false;

            int count = Count;
            var grown = new NpcPlacement[count + 1];
            for (int i = 0; i < count; i++) grown[i] = placements[i];
            grown[count] = placement;
            placements = grown;
            return true;
        }
    }
}

using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// 기획서 12장 "Phase 1 테스트 골목 설계" 수치. 조정이 필요하면 여기만 고친다.
    /// </summary>
    public static class Phase1Constants
    {
        public const string ScenePath = "Assets/_Project/Scenes/10_EuljiroVirtual.unity";
        public const string SceneName = "10_EuljiroVirtual";
        public const string MaterialFolder = "Assets/_Project/Art/Materials";

        // 골목 규격 (기획서 12.2)
        public const float CorridorWidth = 5f;
        public const float WallThickness = 0.5f;
        public const float FloorThickness = 0.4f;
        public const float GroundDrop = 0.05f;   // 공용 바닥은 구역 바닥보다 살짝 낮게 두어 Z-fighting 회피
        public const float GroundPadding = 8f;

        public static readonly Vector3 PlayerSpawn = new Vector3(0f, 1f, 0f);

        // 완료 조건 검증용 (기획서 12.2: 최종 인쇄소는 시작점에서 약 60~70m)
        public const float FinalShopDistanceMin = 55f;
        public const float FinalShopDistanceMax = 75f;
        public const float TotalLengthTarget = 75f;
        public const float TotalWidthTarget = 35f;
        public const float SizeTolerance = 10f;

        // 임시 색상 (기획서 12.4)
        public static readonly Color ColorStation = new Color(0.55f, 0.55f, 0.57f);   // 중성 회색
        public static readonly Color ColorPrinting = new Color(0.88f, 0.85f, 0.78f);  // 종이색
        public static readonly Color ColorTool = new Color(0.45f, 0.47f, 0.50f);      // 금속 회색
        public static readonly Color ColorMemory = new Color(0.55f, 0.44f, 0.33f);    // 빛바랜 갈색
        public static readonly Color ColorNeon = new Color(0.22f, 0.18f, 0.35f);      // 어두운 남색·보라
        public static readonly Color ColorFinalShop = new Color(0.85f, 0.50f, 0.20f); // 따뜻한 주황색
        public static readonly Color ColorGround = new Color(0.18f, 0.18f, 0.20f);

        public const float WallColorMultiplier = 0.75f;
    }
}

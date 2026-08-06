namespace Euljiro.MemoryLine
{
    /// <summary>
    /// OSM2World 테스트 도구용 임계값. 필요 시 여기만 조정한다.
    /// </summary>
    public static class OSM2WorldConstants
    {
        public const string DefaultObjAssetPath =
            "Assets/_Project/Art/Environment/OSM2World/Source/Euljiro_OSM.obj";

        public const string ScenePath = "Assets/_Project/Scenes/11_EuljiroOSMTest.unity";
        public const string FallbackMaterialPath =
            "Assets/_Project/Art/Environment/OSM2World/Materials/M_OSM_Fallback.mat";

        public const string Attribution = "© OpenStreetMap contributors";

        // 성능 경고 임계값 (조정 가능)
        public const int WarnTriangleTotal = 500_000;
        public const int WarnSingleMeshTriangles = 100_000;
        public const int WarnRendererCount = 2_000;
        public const int WarnMaterialCount = 200;
        public const int WarnTextureMaxSide = 4096;
        public const float WarnMapExtentMeters = 3000f;
        public const float WarnHugeCoordinate = 50_000f;

        public const float DefaultBuildingMinHeight = 2.5f;
        public const float BoundaryPadding = 4f;
        public const float BoundaryHeight = 5f;
        public const float GroundPadding = 10f;
    }
}

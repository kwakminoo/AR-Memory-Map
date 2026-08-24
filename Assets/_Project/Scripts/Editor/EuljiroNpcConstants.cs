namespace Euljiro.MemoryLine
{
    /// <summary>
    /// NPC·대화·퀘스트 도구가 대상으로 삼는 씬과 경로.
    /// NPC 는 친구가 만든 실측 OSM 맵 씬 위에 올라간다.
    /// </summary>
    public static class EuljiroNpcConstants
    {
        public const string ScenePath = OSM2WorldConstants.ScenePath;
        public const string SceneName = "11_EuljiroOSMTest";
        public const string MaterialFolder = "Assets/_Project/Art/Materials";

        /// <summary>TestGround 윗면. 친구 도구가 y=0 에 맞춰 깔아 둔다.</summary>
        public const float GroundY = 0f;
    }
}

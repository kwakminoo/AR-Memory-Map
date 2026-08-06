namespace Euljiro.MemoryLine
{
    /// <summary>
    /// 플레이어 월드 포즈 조회용. AR/가상 컨트롤러가 동일 인터페이스를 공유한다.
    /// </summary>
    public interface IPlayerPoseProvider
    {
        UnityEngine.Vector3 Position { get; }
        UnityEngine.Quaternion Rotation { get; }
    }
}

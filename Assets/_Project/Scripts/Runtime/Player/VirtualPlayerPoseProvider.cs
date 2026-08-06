using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// CharacterController 기반 가상 플레이어의 현재 포즈를 노출한다.
    /// </summary>
    public sealed class VirtualPlayerPoseProvider : MonoBehaviour, IPlayerPoseProvider
    {
        public Vector3 Position => transform.position;
        public Quaternion Rotation => transform.rotation;
    }
}

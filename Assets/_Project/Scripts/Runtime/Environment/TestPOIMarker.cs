using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// Phase 1 테스트용 POI. 위치는 임시이며 실제 을지로 좌표가 아니다.
    /// </summary>
    public sealed class TestPOIMarker : MonoBehaviour
    {
        [SerializeField] string poiId;
        [SerializeField] string displayName;
        [TextArea]
        [SerializeField] string note = "임시 테스트 위치입니다. 실제 을지로 장소 좌표가 아닙니다.";

        public string PoiId => poiId;
        public string DisplayName => displayName;

        public void Configure(string id, string name)
        {
            poiId = id;
            displayName = name;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, 1.2f);
            Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 2f);
        }
    }
}

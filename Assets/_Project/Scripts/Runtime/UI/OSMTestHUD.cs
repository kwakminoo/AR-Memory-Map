using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// Phase 1 OSM 테스트용 HUD. 정식 UI가 아니며 OnGUI만 사용한다.
    /// </summary>
    public sealed class OSMTestHUD : MonoBehaviour
    {
        [SerializeField] VirtualPlayerController player;
        [SerializeField] OSMMapMetadata mapMetadata;
        [SerializeField] string attribution = "© OpenStreetMap contributors";

        GUIStyle _boxStyle;
        GUIStyle _labelStyle;
        GUIStyle _attrStyle;

        public void Bind(VirtualPlayerController playerController, OSMMapMetadata metadata)
        {
            player = playerController;
            mapMetadata = metadata;
            if (metadata != null && !string.IsNullOrEmpty(metadata.AttributionText))
                attribution = metadata.AttributionText;
        }

        void OnGUI()
        {
            EnsureStyles();

            float w = 320f;
            float h = 220f;
            GUILayout.BeginArea(new Rect(12f, 12f, w, h), _boxStyle);
            GUILayout.Label("Euljiro Memory Line", _labelStyle);
            GUILayout.Label("OSM2World Map Test", _labelStyle);
            GUILayout.Space(6f);
            GUILayout.Label("WASD: 이동", _labelStyle);
            GUILayout.Label("Mouse: 시점", _labelStyle);
            GUILayout.Label("Shift: 달리기", _labelStyle);
            GUILayout.Label("Space: 점프", _labelStyle);
            GUILayout.Label("Esc: 커서 해제", _labelStyle);
            GUILayout.Space(6f);

            Vector3 pos = player != null ? player.transform.position : Vector3.zero;
            GUILayout.Label($"현재 좌표: {pos.x:F1} / {pos.y:F1} / {pos.z:F1}", _labelStyle);

            Vector3 size = mapMetadata != null ? mapMetadata.BoundsSize : Vector3.zero;
            GUILayout.Label($"맵 크기: {size.x:F1} / {size.y:F1} / {size.z:F1}", _labelStyle);
            GUILayout.Label($"Renderer 수: {(mapMetadata != null ? mapMetadata.RendererCount : 0)}", _labelStyle);
            GUILayout.Label($"Triangle 수: {(mapMetadata != null ? mapMetadata.TriangleCount : 0)}", _labelStyle);

            string poi = player != null ? player.NearbyPoiDisplayName : "-";
            GUILayout.Label($"현재 접근 중인 POI: {poi}", _labelStyle);
            GUILayout.EndArea();

            float aw = 280f;
            float ah = 24f;
            GUI.Label(new Rect(12f, Screen.height - ah - 12f, aw, ah), attribution, _attrStyle);
        }

        void EnsureStyles()
        {
            if (_boxStyle != null) return;
            _boxStyle = new GUIStyle(GUI.skin.box);
            _labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 13 };
            _attrStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                normal = { textColor = new Color(0.85f, 0.85f, 0.85f, 1f) }
            };
        }
    }
}

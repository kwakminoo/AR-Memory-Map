using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// Phase 1 가상 골목 씬용 임시 HUD. 정식 UI가 아니며 OnGUI만 사용한다(기획서 14장 Phase 1).
    /// </summary>
    public sealed class VirtualSceneHUD : MonoBehaviour
    {
        [SerializeField] VirtualPlayerController player;
        [SerializeField] Transform goal;
        [SerializeField] string goalLabel = "마지막 인쇄소";

        GUIStyle _boxStyle;
        GUIStyle _labelStyle;

        public void Bind(VirtualPlayerController playerController, Transform goalTransform)
        {
            player = playerController;
            goal = goalTransform;
        }

        void OnGUI()
        {
            EnsureStyles();

            GUILayout.BeginArea(new Rect(12f, 12f, 300f, 210f), _boxStyle);
            GUILayout.Label("Euljiro Memory Line", _labelStyle);
            GUILayout.Label("Phase 1 — 가상 테스트 골목", _labelStyle);
            GUILayout.Space(6f);
            GUILayout.Label("WASD: 이동", _labelStyle);
            GUILayout.Label("Mouse: 시점", _labelStyle);
            GUILayout.Label("Shift: 달리기", _labelStyle);
            GUILayout.Label("Space: 점프", _labelStyle);
            GUILayout.Label("Esc: 커서 해제", _labelStyle);
            GUILayout.Space(6f);

            Vector3 pos = player != null ? player.transform.position : Vector3.zero;
            GUILayout.Label($"현재 좌표: {pos.x:F1} / {pos.y:F1} / {pos.z:F1}", _labelStyle);

            if (goal != null)
            {
                float distance = Vector3.Distance(pos, goal.position);
                GUILayout.Label($"{goalLabel}까지: {distance:F1} m", _labelStyle);
            }

            string poi = player != null ? player.NearbyPoiDisplayName : "-";
            GUILayout.Label($"현재 구역: {poi}", _labelStyle);
            GUILayout.EndArea();
        }

        void EnsureStyles()
        {
            if (_boxStyle != null) return;
            _boxStyle = new GUIStyle(GUI.skin.box);
            _labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 13 };
        }
    }
}

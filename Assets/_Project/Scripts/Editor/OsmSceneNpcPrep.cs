using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// 11_EuljiroOSMTest 를 NPC 배치가 가능한 상태로 만든다.
    ///
    /// 문제: OSM2World OBJ 는 건물이 몇 개의 거대한 메시로 병합되어 들어온다.
    /// 친구 도구의 LooksLikeBuilding() 이 이 병합 메시를 건물로 오인해
    /// COL_Building_001~003 을 만드는데, 실제로는 각각 2039x677m, 525x517m,
    /// 804x698m(높이 90m)짜리 덩어리 박스다. 맵 대부분이 이 박스에 덮여 있어
    /// SpawnPoint 계산(위에서 아래로 Raycast)이 박스 지붕을 바닥으로 잡고,
    /// 플레이어가 지도 91m 상공에서 시작한다.
    ///
    /// 근본 해결은 친구 쪽 프록시 생성 로직이 맡아야 한다. 여기서는 NPC 작업을
    /// 진행할 수 있도록 덩어리 프록시를 꺼두고 스폰을 지면으로 되돌리기만 한다.
    /// 평평한 TestGround(y=0) 위를 걷게 되므로 건물 충돌은 없다.
    /// </summary>
    public static class OsmSceneNpcPrep
    {
        /// <summary>이보다 넓은 XZ 면적을 가진 프록시는 건물이 아니라 병합 덩어리로 본다.</summary>
        const float OversizedProxyArea = 10000f;   // 100m x 100m

        public static int Apply(bool logToConsole)
        {
            int disabled = DisableOversizedProxies(logToConsole);
            GroundSpawnPoint(logToConsole);
            return disabled;
        }

        static int DisableOversizedProxies(bool logToConsole)
        {
            var oversized = new List<GameObject>();

            foreach (var box in Object.FindObjectsByType<BoxCollider>(FindObjectsSortMode.None))
            {
                if (!box.gameObject.name.StartsWith("COL_Building_", System.StringComparison.Ordinal))
                    continue;

                Vector3 size = box.size;
                if (size.x * size.z < OversizedProxyArea) continue;

                oversized.Add(box.gameObject);
            }

            foreach (var go in oversized)
            {
                if (!go.activeSelf) continue;
                go.SetActive(false);
                if (logToConsole)
                {
                    var box = go.GetComponent<BoxCollider>();
                    Debug.Log(
                        $"[OSM Prep] 덩어리 콜라이더 비활성화: {go.name} " +
                        $"({box.size.x:F0} x {box.size.z:F0} m)");
                }
            }

            if (logToConsole && oversized.Count > 0)
            {
                Debug.LogWarning(
                    $"[OSM Prep] 건물 충돌 프록시 {oversized.Count}개를 껐습니다. " +
                    "이제 건물을 통과해 걸을 수 있습니다 — 친구 쪽 프록시 생성 로직이 " +
                    "병합 메시를 건물로 오인하는 문제를 고쳐야 근본 해결됩니다.");
            }

            return oversized.Count;
        }

        /// <summary>
        /// 덩어리 프록시 위에 찍혀 있던 스폰을 지면으로 내리고, 을지 옆에서 시작하도록
        /// 역 POI 근처로 옮긴다.
        /// </summary>
        static void GroundSpawnPoint(bool logToConsole)
        {
            Transform spawn = FindSpawnPoint();
            if (spawn == null)
            {
                Debug.LogWarning("[OSM Prep] SpawnPoint 를 찾지 못했습니다.");
                return;
            }

            Vector3 target = new Vector3(0f, EuljiroNpcConstants.GroundY + 0.1f, 0f);
            if (TryFindPoi("station", out Vector3 stationPos))
                target = new Vector3(stationPos.x - 3f, EuljiroNpcConstants.GroundY + 0.1f, stationPos.z - 3f);

            Vector3 before = spawn.position;
            spawn.position = target;

            // 씬에 저장된 플레이어 위치도 같이 내린다. 런타임에는 컨트롤러가 스폰으로 옮기지만
            // Scene View 에서 보기에도 맞아야 한다.
            GameObject player = FindRoot("Player");
            if (player != null) player.transform.position = target;

            if (logToConsole)
            {
                Debug.Log(
                    $"[OSM Prep] SpawnPoint 를 지면으로 이동: " +
                    $"({before.x:F1}, {before.y:F1}, {before.z:F1}) -> " +
                    $"({target.x:F1}, {target.y:F1}, {target.z:F1})");
            }
        }

        public static bool TryFindPoi(string poiId, out Vector3 position)
        {
            position = Vector3.zero;
            foreach (var poi in Object.FindObjectsByType<TestPOIMarker>(FindObjectsSortMode.None))
            {
                if (poi.PoiId != poiId) continue;
                position = poi.transform.position;
                return true;
            }
            return false;
        }

        static Transform FindSpawnPoint()
        {
            foreach (var go in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                Transform found = FindByName(go.transform, "SpawnPoint");
                if (found != null) return found;
            }
            return null;
        }

        static Transform FindByName(Transform root, string name)
        {
            if (root.name == name) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform found = FindByName(root.GetChild(i), name);
                if (found != null) return found;
            }
            return null;
        }

        static GameObject FindRoot(string name)
        {
            foreach (var go in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (go.name == name) return go;
            }
            return null;
        }
    }
}

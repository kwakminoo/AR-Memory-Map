using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Euljiro.MemoryLine
{
    public static class OSM2WorldMapValidator
    {
        [MenuItem("Tools/Euljiro/OSM2World/Validate Test Scene")]
        public static void ValidateFromMenu()
        {
            string scenePath = OSM2WorldConstants.ScenePath;
            if (!File.Exists(OSM2WorldMapUtility.ToAbsolute(scenePath)))
            {
                Debug.LogError("[OSM Validation] FAIL: 테스트 씬이 없습니다: " + scenePath);
                return;
            }

            if (SceneManager.GetActiveScene().path != scenePath)
                EditorSceneManager.OpenScene(scenePath);

            ValidateActiveScene(true);
        }

        public static void ValidateActiveScene(bool logToConsole)
        {
            int pass = 0, warn = 0, fail = 0;

            void Pass(string msg)
            {
                pass++;
                if (logToConsole) Debug.Log("[OSM Validation] PASS: " + msg);
            }

            void Warn(string msg)
            {
                warn++;
                if (logToConsole) Debug.LogWarning("[OSM Validation] WARNING: " + msg);
            }

            void Fail(string msg)
            {
                fail++;
                if (logToConsole) Debug.LogError("[OSM Validation] FAIL: " + msg);
            }

            string objPath = OSM2WorldMapUtility.FindDefaultObjPath();
            if (File.Exists(OSM2WorldMapUtility.ToAbsolute(objPath)))
                Pass("OBJ 에셋 존재: " + objPath);
            else
                Fail("OBJ 에셋 없음: " + objPath);

            string mtl = OSM2WorldMapUtility.GuessMtlPath(objPath);
            if (!string.IsNullOrEmpty(mtl))
                Pass("MTL 파일 존재: " + mtl);
            else
                Warn("MTL 파일 없음");

            if (File.Exists(OSM2WorldMapUtility.ToAbsolute(OSM2WorldConstants.ScenePath)))
                Pass("씬 존재: " + OSM2WorldConstants.ScenePath);
            else
                Fail("씬 없음");

            var mapRoot = GameObject.Find("OSMMapRoot");
            if (mapRoot != null) Pass("OSMMapRoot 존재");
            else Fail("OSMMapRoot 없음");

            bool modelFound = false;
            if (mapRoot != null)
            {
                foreach (Transform child in mapRoot.transform)
                {
                    if (child.GetComponentsInChildren<Renderer>(true).Length > 0)
                    {
                        modelFound = true;
                        break;
                    }
                }
            }

            if (modelFound) Pass("모델 인스턴스 존재");
            else Fail("모델 인스턴스 없음");

            Renderer[] renderers = mapRoot != null
                ? mapRoot.GetComponentsInChildren<Renderer>(true)
                : System.Array.Empty<Renderer>();
            if (renderers.Length > 0) Pass($"Renderer 존재 ({renderers.Length})");
            else Fail("Renderer 없음");

            if (mapRoot != null)
            {
                Bounds b = OSM2WorldMapUtility.CalculateRendererBounds(mapRoot);
                if (b.size.sqrMagnitude > 0.01f) Pass($"Bounds 유효: {b.size}");
                else Fail("Bounds 무효");
            }

            if (GameObject.Find("TestGround") != null) Pass("TestGround 존재");
            else Warn("TestGround 없음");

            if (GameObject.Find("BoundaryWalls") != null) Pass("BoundaryWalls 존재");
            else Warn("BoundaryWalls 없음");

            var player = GameObject.Find("Player");
            if (player != null) Pass("Player 존재");
            else Fail("Player 없음");

            if (player != null && player.GetComponent<CharacterController>() != null)
                Pass("CharacterController 존재");
            else
                Fail("CharacterController 없음");

            Camera[] cams = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
            if (cams.Length == 1) Pass("Main Camera가 정확히 1개");
            else Fail($"Camera 개수 이상: {cams.Length}");

            AudioListener[] listeners = Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None);
            if (listeners.Length == 1) Pass("AudioListener가 정확히 1개");
            else Fail($"AudioListener 개수 이상: {listeners.Length}");

            if (GameObject.Find("SpawnPoint") != null) Pass("SpawnPoint 존재");
            else Fail("SpawnPoint 없음");

            int poiCount = Object.FindObjectsByType<TestPOIMarker>(FindObjectsSortMode.None).Length;
            if (poiCount == 5) Pass("POI 5개 존재");
            else Fail($"POI 개수: {poiCount} (기대 5)");

            if (Object.FindFirstObjectByType<OSMTestHUD>() != null) Pass("OSMTestHUD 존재");
            else Fail("OSMTestHUD 없음");

            var meta = Object.FindFirstObjectByType<OSMMapMetadata>();
            if (meta != null && !string.IsNullOrEmpty(meta.AttributionText))
                Pass("Attribution 문구 존재");
            else
                Fail("Attribution 문구 없음");

            int missingScripts = CountMissingScripts();
            if (missingScripts == 0) Pass("Missing Script 없음");
            else Fail($"Missing Script {missingScripts}개");

            if (OSM2WorldMapUtility.SceneInBuildSettings(OSM2WorldConstants.ScenePath))
                Pass("Build Settings에 씬 포함");
            else
                Warn("Build Settings에 씬 미포함");

            if (player != null)
            {
                bool inside = false;
                var hits = Physics.OverlapSphere(player.transform.position, 0.35f);
                foreach (var h in hits)
                {
                    if (h != null && h.gameObject.name.StartsWith("COL_Building_", System.StringComparison.Ordinal) && !h.isTrigger)
                    {
                        inside = true;
                        break;
                    }
                }

                if (!inside) Pass("플레이어가 건물 Collider 내부에 생성되지 않음");
                else Warn("플레이어가 건물 Collider 내부에 있을 수 있음");
            }

            if (logToConsole)
                Debug.Log($"[OSM Validation] Summary PASS={pass}, WARNING={warn}, FAIL={fail}");
        }

        static int CountMissingScripts()
        {
            int count = 0;
            foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            {
                foreach (var c in go.GetComponents<Component>())
                {
                    if (c == null) count++;
                }
            }
            return count;
        }
    }
}

using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// 기획서 14장 Phase 1 "완료 조건"과 12장 골목 규격을 씬/레이아웃 기준으로 점검한다.
    /// </summary>
    public static class Phase1SceneValidator
    {
        [MenuItem("Tools/Euljiro/Validate Phase 1 Scene", false, 22)]
        public static void ValidateFromMenu()
        {
            string scenePath = Phase1Constants.ScenePath;
            if (!File.Exists(OSM2WorldMapUtility.ToAbsolute(scenePath)))
            {
                Debug.LogError("[Phase1 Validation] FAIL: 씬이 없습니다: " + scenePath +
                               "\nTools/Euljiro/Build Phase 1 Prototype 를 먼저 실행하세요.");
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
                if (logToConsole) Debug.Log("[Phase1 Validation] PASS: " + msg);
            }

            void Warn(string msg)
            {
                warn++;
                if (logToConsole) Debug.LogWarning("[Phase1 Validation] WARNING: " + msg);
            }

            void Fail(string msg)
            {
                fail++;
                if (logToConsole) Debug.LogError("[Phase1 Validation] FAIL: " + msg);
            }

            Phase1Zone[] zones = Phase1Layout.BuildZones();

            // 1. 씬 루트 계층 (기획서 11.2)
            string[] requiredRoots =
            {
                "Environment", "Landmarks", "Player", "NPCs",
                "Navigation", "Interactions", "UI", "Lighting", "Managers"
            };

            var roots = new Dictionary<string, GameObject>();
            foreach (var go in SceneManager.GetActiveScene().GetRootGameObjects())
                roots[go.name] = go;

            foreach (string name in requiredRoots)
            {
                if (roots.ContainsKey(name)) Pass($"루트 오브젝트 존재: {name}");
                else Fail($"루트 오브젝트 없음: {name}");
            }

            // 2. Environment 구성
            if (roots.TryGetValue("Environment", out GameObject environment))
            {
                if (environment.transform.Find("Ground") != null) Pass("Environment/Ground 존재");
                else Fail("Environment/Ground 없음");

                foreach (var zone in zones)
                {
                    Transform zoneRoot = environment.transform.Find(zone.Name);
                    if (zoneRoot == null)
                    {
                        Fail($"구역 없음: {zone.Name}");
                        continue;
                    }

                    bool hasFloor = zoneRoot.Find($"{zone.Name}_Floor") != null;
                    Transform walls = zoneRoot.Find("Walls");
                    int wallCount = walls != null ? walls.childCount : 0;

                    if (hasFloor && wallCount > 0)
                        Pass($"구역 구성 정상: {zone.Name} (벽 {wallCount}개)");
                    else if (!hasFloor)
                        Fail($"바닥 없음: {zone.Name}");
                    else
                        Fail($"벽 없음: {zone.Name}");
                }
            }

            // 3. Landmarks POI (기획서 11.2)
            if (roots.TryGetValue("Landmarks", out GameObject landmarks))
            {
                foreach (var zone in zones)
                {
                    Transform poi = landmarks.transform.Find(zone.PoiName);
                    if (poi == null)
                    {
                        Fail($"POI 없음: {zone.PoiName}");
                        continue;
                    }

                    var marker = poi.GetComponent<TestPOIMarker>();
                    var col = poi.GetComponent<Collider>();
                    if (marker == null) Fail($"TestPOIMarker 미부착: {zone.PoiName}");
                    else if (col == null || !col.isTrigger) Fail($"POI 트리거 Collider 없음: {zone.PoiName}");
                    else Pass($"POI 정상: {zone.PoiName}");
                }
            }

            // 4. 플레이어 (기획서 14장 완료 조건)
            if (roots.TryGetValue("Player", out GameObject player))
            {
                if (player.GetComponent<CharacterController>() != null) Pass("CharacterController 존재");
                else Fail("CharacterController 없음");

                if (player.GetComponent<VirtualPlayerController>() != null) Pass("VirtualPlayerController 존재");
                else Fail("VirtualPlayerController 없음");

                if (player.GetComponent<VirtualPlayerPoseProvider>() != null) Pass("VirtualPlayerPoseProvider 존재");
                else Fail("VirtualPlayerPoseProvider 없음");

                Transform pivot = player.transform.Find("CameraPivot");
                if (pivot == null) Fail("CameraPivot 없음");
                else if (pivot.GetComponentInChildren<Camera>() == null) Fail("CameraPivot 하위 Camera 없음");
                else Pass("CameraPivot + Camera 존재");

                Vector3 expected = Phase1Constants.PlayerSpawn;
                if (Vector3.Distance(player.transform.position, expected) < 0.5f)
                    Pass($"플레이어 시작 위치 {expected}");
                else
                    Warn($"플레이어 시작 위치가 기획서 값과 다릅니다: {player.transform.position} (기대 {expected})");
            }

            if (Object.FindFirstObjectByType<VirtualSceneHUD>() != null) Pass("임시 HUD 존재");
            else Fail("임시 HUD(VirtualSceneHUD) 없음");

            bool hasDirectional = false;
            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (light.type == LightType.Directional) hasDirectional = true;
            }
            if (hasDirectional) Pass("Directional Light 존재");
            else Fail("Directional Light 없음");

            // 5. 골목 규격 (기획서 12.2)
            Rect total = Phase1Layout.TotalArea(zones);
            float tol = Phase1Constants.SizeTolerance;

            if (Mathf.Abs(total.height - Phase1Constants.TotalLengthTarget) <= tol)
                Pass($"전체 길이 {total.height:F1}m (목표 {Phase1Constants.TotalLengthTarget}m)");
            else
                Warn($"전체 길이 {total.height:F1}m — 기획서 목표 {Phase1Constants.TotalLengthTarget}m 와 차이가 큽니다");

            if (Mathf.Abs(total.width - Phase1Constants.TotalWidthTarget) <= tol)
                Pass($"전체 폭 {total.width:F1}m (목표 {Phase1Constants.TotalWidthTarget}m)");
            else
                Warn($"전체 폭 {total.width:F1}m — 기획서 목표 {Phase1Constants.TotalWidthTarget}m 와 차이가 큽니다");

            foreach (var zone in zones)
            {
                if (zone.WallHeight < 4f || zone.WallHeight > 8f)
                    Warn($"{zone.Name} 벽 높이 {zone.WallHeight}m — 기획서 권장 4~8m 밖입니다");
            }

            foreach (var zone in zones)
            {
                if (!zone.Name.EndsWith("Alley")) continue;
                float narrow = Mathf.Min(zone.Area.width, zone.Area.height);
                if (narrow < 4f || narrow > 6f)
                    Warn($"{zone.Name} 통로 폭 {narrow:F1}m — 기획서 권장 4~6m 밖입니다");
                else
                    Pass($"{zone.Name} 통로 폭 {narrow:F1}m");
            }

            // 6. 동선 연결성 (기획서 12.3) — 앞 구역의 북쪽 변과 다음 구역의 남쪽 변이 열려 있어야 한다
            for (int i = 0; i < zones.Length - 1; i++)
            {
                Phase1Zone a = zones[i];
                Phase1Zone b = zones[i + 1];

                if (Mathf.Abs(a.Area.yMax - b.Area.yMin) > 0.01f)
                {
                    Fail($"{a.Name} → {b.Name} 구역이 맞닿아 있지 않습니다 ({a.Area.yMax} / {b.Area.yMin})");
                    continue;
                }

                if (!TryOpening(a, ZoneSide.North, out Vector2 openA))
                {
                    Fail($"{a.Name} 북쪽 통로가 없습니다");
                    continue;
                }

                if (!TryOpening(b, ZoneSide.South, out Vector2 openB))
                {
                    Fail($"{b.Name} 남쪽 통로가 없습니다");
                    continue;
                }

                float from = Mathf.Max(openA.x, openB.x);
                float to = Mathf.Min(openA.y, openB.y);
                float width = to - from;

                if (width < 4f)
                    Fail($"{a.Name} → {b.Name} 통로 폭 {width:F1}m — 지나갈 수 없거나 4m 미만입니다");
                else
                    Pass($"{a.Name} → {b.Name} 통로 폭 {width:F1}m");
            }

            // 7. 시작점 → 마지막 인쇄소 거리 (기획서 12.2)
            Phase1Zone finalZone = zones[zones.Length - 1];
            Vector3 finalCenter = new Vector3(finalZone.Center.x, Phase1Constants.PlayerSpawn.y, finalZone.Center.y);
            float distance = Vector3.Distance(Phase1Constants.PlayerSpawn, finalCenter);

            if (distance >= Phase1Constants.FinalShopDistanceMin && distance <= Phase1Constants.FinalShopDistanceMax)
                Pass($"시작점 → 마지막 인쇄소 직선거리 {distance:F1}m");
            else
                Warn($"시작점 → 마지막 인쇄소 직선거리 {distance:F1}m — 기획서 권장 60~70m 밖입니다");

            // 8. 빌드 세팅
            if (OSM2WorldMapUtility.SceneInBuildSettings(Phase1Constants.ScenePath))
                Pass("Build Settings에 등록됨");
            else
                Warn("Build Settings에 등록되어 있지 않습니다");

            string summary = $"[Phase1 Validation] 완료 — PASS {pass} / WARNING {warn} / FAIL {fail}";
            if (logToConsole)
            {
                if (fail > 0) Debug.LogError(summary);
                else Debug.Log(summary);
            }
        }

        static bool TryOpening(Phase1Zone zone, ZoneSide side, out Vector2 span)
        {
            span = Vector2.zero;
            if (zone.Openings == null) return false;
            foreach (var o in zone.Openings)
            {
                if (o.Side != side) continue;
                span = new Vector2(Mathf.Min(o.From, o.To), Mathf.Max(o.From, o.To));
                return true;
            }
            return false;
        }
    }
}

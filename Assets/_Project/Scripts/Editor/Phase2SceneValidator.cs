using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// Phase 2(범용 상호작용 + 을지 NPC) 구성이 실제로 동작할 상태인지 점검한다.
    /// </summary>
    public static class Phase2SceneValidator
    {
        [MenuItem("Tools/Euljiro/Validate Phase 2 NPC", false, 25)]
        public static void ValidateFromMenu()
        {
            string scenePath = Phase1Constants.ScenePath;
            if (!File.Exists(OSM2WorldMapUtility.ToAbsolute(scenePath)))
            {
                Debug.LogError("[Phase2 Validation] FAIL: 씬이 없습니다: " + scenePath);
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
                if (logToConsole) Debug.Log("[Phase2 Validation] PASS: " + msg);
            }

            void Warn(string msg)
            {
                warn++;
                if (logToConsole) Debug.LogWarning("[Phase2 Validation] WARNING: " + msg);
            }

            void Fail(string msg)
            {
                fail++;
                if (logToConsole) Debug.LogError("[Phase2 Validation] FAIL: " + msg);
            }

            // 1. 상호작용 구성
            var interactor = Object.FindFirstObjectByType<Interactor>();
            if (interactor == null) Fail("Interactor 가 없습니다");
            else if (interactor.Dialogue == null) Fail("Interactor 에 DialogueRunner 가 연결되지 않았습니다");
            else Pass($"Interactor 존재 (사거리 {interactor.InteractRange:F1}m)");

            if (Object.FindFirstObjectByType<DialogueRunner>() != null) Pass("DialogueRunner 존재");
            else Fail("DialogueRunner 가 없습니다");

            if (Object.FindFirstObjectByType<InteractionHud>() != null) Pass("InteractionHud 존재");
            else Fail("InteractionHud 가 없습니다");

            // 2. NPC
            var npcs = Object.FindObjectsByType<NpcInteractable>(FindObjectsSortMode.None);
            if (npcs.Length == 0)
            {
                Fail("배치된 NPC 가 없습니다");
            }
            else
            {
                Pass($"NPC {npcs.Length}명 배치됨");
                Physics.SyncTransforms();

                Phase1Zone[] zones = Phase1Layout.BuildZones();

                foreach (var npc in npcs)
                {
                    string label = npc.gameObject.name;
                    NpcData data = npc.Data;

                    if (data == null)
                    {
                        Fail($"{label}: NpcData 가 비어 있습니다");
                        continue;
                    }

                    if (data.FirstDialogue == null)
                        Fail($"{label}: 첫 대화가 연결되지 않았습니다");
                    else if (data.FirstDialogue.LineCount == 0)
                        Fail($"{label}: 대화에 대사가 없습니다");
                    else
                        Pass($"{label}: 대화 {data.FirstDialogue.LineCount}줄");

                    if (npc.GetComponent<Collider>() == null)
                    {
                        Fail($"{label}: Collider 가 없어 Raycast 로 조준할 수 없습니다");
                        continue;
                    }

                    Vector3 pos = npc.transform.position;

                    // 골목 안에 있는지
                    bool insideZone = false;
                    foreach (var zone in zones)
                    {
                        if (zone.Area.Contains(new Vector2(pos.x, pos.z)))
                        {
                            insideZone = true;
                            Pass($"{label}: {zone.DisplayName} 안에 있음");
                            break;
                        }
                    }
                    if (!insideZone)
                        Warn($"{label}: 어느 골목 구역에도 속하지 않습니다 ({pos.x:F1}, {pos.z:F1})");

                    // 벽에 파묻혔는지
                    float probe = Mathf.Max(data.PlaceholderRadius, 0.2f);
                    foreach (var col in Physics.OverlapSphere(pos, probe))
                    {
                        if (col == null) continue;
                        if (col.transform.IsChildOf(npc.transform)) continue;
                        if (col.isTrigger) continue;

                        Warn($"{label}: '{col.gameObject.name}' 와 겹쳐 있습니다. 벽이나 바닥에 파묻혔는지 확인하세요");
                        break;
                    }

                    // 눈높이에서 조준 가능한 높이인지 (플레이어 눈높이 1.6m)
                    float top = pos.y + data.PlaceholderHeight * 0.5f;
                    float bottom = pos.y - data.PlaceholderHeight * 0.5f;
                    if (top < 1.0f)
                        Warn($"{label}: 너무 낮아 정면 조준이 어렵습니다 (윗면 {top:F2}m)");
                    else if (bottom > 2.2f)
                        Warn($"{label}: 너무 높아 정면 조준이 어렵습니다 (아랫면 {bottom:F2}m)");
                    else
                        Pass($"{label}: 조준 가능한 높이 ({bottom:F2}~{top:F2}m)");
                }
            }

            string summary = $"[Phase2 Validation] 완료 — PASS {pass} / WARNING {warn} / FAIL {fail}";
            if (logToConsole)
            {
                if (fail > 0) Debug.LogError(summary);
                else Debug.Log(summary);
            }
        }
    }
}

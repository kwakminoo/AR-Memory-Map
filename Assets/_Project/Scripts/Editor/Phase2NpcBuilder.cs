using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// 현재 씬에 Phase 2 요소를 붙인다 — NPC placeholder, Interactor, DialogueRunner, 상호작용 HUD.
    /// 몇 번을 실행해도 결과가 같도록 NPCs 하위를 비우고 데이터에서 다시 배치한다(기획서 10.3).
    /// </summary>
    public static class Phase2NpcBuilder
    {
        [MenuItem("Tools/Euljiro/Build Phase 2 NPC", false, 24)]
        public static void BuildFromMenu()
        {
            if (SceneManager.GetActiveScene().path != EuljiroNpcConstants.ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                    return;
                EditorSceneManager.OpenScene(EuljiroNpcConstants.ScenePath);
            }

            int count = Apply(logToConsole: true);
            if (count < 0) return;

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
            Phase2SceneValidator.ValidateActiveScene(logToConsole: true);
        }

        /// <summary>배치한 NPC 수. 실패하면 -1.</summary>
        public static int Apply(bool logToConsole)
        {
            GameObject player = FindRoot("Player");
            if (player == null)
            {
                Debug.LogError(
                    "[Phase2] 씬에 Player 가 없습니다.\n" +
                    "Tools/Euljiro/OSM2World/Map Setup 으로 맵 씬을 먼저 만드세요.");
                return -1;
            }

            // 친구 씬에는 NPC 용 계층이 없다. 없으면 만든다.
            GameObject npcRoot = FindOrCreateRoot("NPCs");
            GameObject uiRoot = FindOrCreateRoot("UI");
            GameObject managers = FindOrCreateRoot("Managers");

            // 덩어리 건물 콜라이더를 끄고 스폰을 지면으로 내린다.
            OsmSceneNpcPrep.Apply(logToConsole);
            PruneMissingBuildScenes(logToConsole);

            NpcPlacementSet set = Phase2NpcAssets.EnsureAssets(out int createdAssets);
            if (createdAssets > 0 && logToConsole)
                Debug.Log($"[Phase2] NPC 데이터 에셋 {createdAssets}개를 새로 만들었습니다.");

            DialogueRunner runner = EnsureDialogueRunner(managers);
            Interactor interactor = EnsureInteractor(player, runner);
            EnsureHud(uiRoot, interactor, runner);

            for (int i = npcRoot.transform.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(npcRoot.transform.GetChild(i).gameObject);

            int placed = 0;
            for (int i = 0; i < set.Count; i++)
            {
                if (!set.TryGet(i, out NpcPlacement placement)) continue;
                if (placement.Npc == null)
                {
                    Debug.LogWarning($"[Phase2] 배치 {i}번에 NpcData 가 비어 있습니다.");
                    continue;
                }

                SpawnNpc(npcRoot.transform, placement);
                placed++;
            }

            if (logToConsole)
                Debug.Log($"[Phase2] NPC {placed}명 배치 완료");

            return placed;
        }

        static void SpawnNpc(Transform parent, NpcPlacement placement)
        {
            NpcData data = placement.Npc;

            GameObject go;
            if (data.PlaceholderPrefab != null)
            {
                go = (GameObject)PrefabUtility.InstantiatePrefab(data.PlaceholderPrefab, parent);
                if (go.GetComponent<Collider>() == null)
                    go.AddComponent<CapsuleCollider>();
            }
            else
            {
                go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                go.transform.SetParent(parent, false);

                // Capsule primitive 는 높이 2, 반지름 0.5 기준이라 절반 값으로 스케일한다.
                go.transform.localScale = new Vector3(
                    data.PlaceholderRadius * 2f,
                    data.PlaceholderHeight * 0.5f,
                    data.PlaceholderRadius * 2f);

                EuljiroMaterialLibrary.Apply(go, $"M_Npc_{data.NpcId}", data.PlaceholderColor);
            }

            go.name = $"NPC_{data.NpcId}";
            go.transform.position = ResolveGroundPosition(placement) + Vector3.up * data.PlaceholderCenterHeight;
            go.transform.rotation = Quaternion.Euler(0f, placement.Yaw, 0f);

            var interactable = go.GetComponent<NpcInteractable>();
            if (interactable == null) interactable = go.AddComponent<NpcInteractable>();
            interactable.Configure(data);
        }

        /// <summary>
        /// 배치의 지면 위치를 구한다. 앵커 PoiId 가 있으면 그 POI 의 XZ 를 기준으로 오프셋을 더하고,
        /// 없으면 position 을 절대 좌표로 쓴다. Y 는 항상 지면 높이다.
        /// </summary>
        public static Vector3 ResolveGroundPosition(NpcPlacement placement)
        {
            Vector3 offset = placement.Position;

            if (!string.IsNullOrEmpty(placement.AnchorPoiId))
            {
                if (OsmSceneNpcPrep.TryFindPoi(placement.AnchorPoiId, out Vector3 anchor))
                {
                    return new Vector3(
                        anchor.x + offset.x,
                        EuljiroNpcConstants.GroundY + offset.y,
                        anchor.z + offset.z);
                }

                Debug.LogWarning(
                    $"[Phase2] 앵커 POI '{placement.AnchorPoiId}' 를 씬에서 찾지 못해 " +
                    "오프셋을 절대 좌표로 씁니다.");
            }

            return new Vector3(offset.x, EuljiroNpcConstants.GroundY + offset.y, offset.z);
        }

        static DialogueRunner EnsureDialogueRunner(GameObject managers)
        {
            var runner = Object.FindFirstObjectByType<DialogueRunner>();
            if (runner != null) return runner;

            var go = new GameObject("DialogueRunner");
            go.transform.SetParent(managers.transform, false);
            return go.AddComponent<DialogueRunner>();
        }

        static Interactor EnsureInteractor(GameObject player, DialogueRunner runner)
        {
            var interactor = player.GetComponent<Interactor>();
            if (interactor == null) interactor = player.AddComponent<Interactor>();

            Camera cam = player.GetComponentInChildren<Camera>();
            interactor.Bind(cam != null ? cam.transform : null, runner);
            return interactor;
        }

        static void EnsureHud(GameObject uiRoot, Interactor interactor, DialogueRunner runner)
        {
            var hud = Object.FindFirstObjectByType<InteractionHud>();
            if (hud == null)
            {
                var go = new GameObject("InteractionHud");
                go.transform.SetParent(uiRoot.transform, false);
                hud = go.AddComponent<InteractionHud>();
            }

            hud.Bind(interactor, runner);
        }

        /// <summary>
        /// 파일이 사라진 씬이 Build Settings 에 남아 있으면 빌드가 실패한다.
        /// 씬을 지우고 나면 Unity 가 자동으로 걷어내지 않으므로 여기서 정리한다.
        /// </summary>
        static void PruneMissingBuildScenes(bool logToConsole)
        {
            var kept = new System.Collections.Generic.List<EditorBuildSettingsScene>();
            int removed = 0;

            foreach (var entry in EditorBuildSettings.scenes)
            {
                if (System.IO.File.Exists(OSM2WorldMapUtility.ToAbsolute(entry.path)))
                {
                    kept.Add(entry);
                    continue;
                }

                removed++;
                if (logToConsole)
                    Debug.Log($"[Phase2] Build Settings 에서 없어진 씬 제거: {entry.path}");
            }

            if (removed > 0)
                EditorBuildSettings.scenes = kept.ToArray();
        }

        static GameObject FindRoot(string name)
        {
            foreach (var go in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (go.name == name) return go;
            }
            return null;
        }

        static GameObject FindOrCreateRoot(string name)
        {
            GameObject existing = FindRoot(name);
            if (existing != null) return existing;

            Debug.Log($"[Phase2] 씬에 '{name}' 루트가 없어 새로 만들었습니다.");
            return new GameObject(name);
        }
    }
}

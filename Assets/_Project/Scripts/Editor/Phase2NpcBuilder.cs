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
            if (SceneManager.GetActiveScene().path != Phase1Constants.ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                    return;
                EditorSceneManager.OpenScene(Phase1Constants.ScenePath);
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
            GameObject npcRoot = FindRoot("NPCs");
            GameObject uiRoot = FindRoot("UI");
            GameObject managers = FindRoot("Managers");
            GameObject player = FindRoot("Player");

            if (npcRoot == null || uiRoot == null || managers == null || player == null)
            {
                Debug.LogError(
                    "[Phase2] 씬 계층이 없습니다 (NPCs / UI / Managers / Player).\n" +
                    "Tools/Euljiro/Build Phase 1 Prototype 를 먼저 실행하세요.");
                return -1;
            }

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
            go.transform.position = new Vector3(
                placement.Position.x,
                placement.Position.y + data.PlaceholderCenterHeight,
                placement.Position.z);
            go.transform.rotation = Quaternion.Euler(0f, placement.Yaw, 0f);

            var interactable = go.GetComponent<NpcInteractable>();
            if (interactable == null) interactable = go.AddComponent<NpcInteractable>();
            interactable.Configure(data);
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

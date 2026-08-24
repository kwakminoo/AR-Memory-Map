using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// 현재 씬에 Phase 3 요소를 붙인다 — QuestLog, 목표 UI, 그리고 Phase 2 재적용(장문석 배치).
    /// </summary>
    public static class Phase3Builder
    {
        [MenuItem("Tools/Euljiro/Build Phase 3 Quest", false, 27)]
        public static void BuildFromMenu()
        {
            if (SceneManager.GetActiveScene().path != EuljiroNpcConstants.ScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                    return;
                EditorSceneManager.OpenScene(EuljiroNpcConstants.ScenePath);
            }

            if (!Apply(logToConsole: true)) return;

            var scene = SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            Phase2SceneValidator.ValidateActiveScene(logToConsole: true);
            Phase3SceneValidator.ValidateActiveScene(logToConsole: true);
        }

        public static bool Apply(bool logToConsole)
        {
            GameObject managers = FindRoot("Managers");
            GameObject uiRoot = FindRoot("UI");

            if (managers == null || uiRoot == null)
            {
                Debug.LogError(
                    "[Phase3] 씬 계층이 없습니다 (Managers / UI).\n" +
                    "Tools/Euljiro/Build Phase 1 Prototype 를 먼저 실행하세요.");
                return false;
            }

            Phase3QuestAssets.EnsureAssets(out int created, out bool linkedChoices);
            if (logToConsole && created > 0)
                Debug.Log($"[Phase3] 퀘스트 에셋 {created}개를 새로 만들었습니다.");
            if (logToConsole && linkedChoices)
                Debug.Log("[Phase3] 을지 첫 대화에 선택지를 연결했습니다.");

            QuestLog questLog = EnsureQuestLog(managers);
            EnsureQuestHud(uiRoot, questLog);

            // 장문석이 배치 데이터에 추가되었으므로 NPC 를 다시 깔고 DialogueRunner 를 연결한다.
            int placed = Phase2NpcBuilder.Apply(logToConsole);
            if (placed < 0) return false;

            var runner = Object.FindFirstObjectByType<DialogueRunner>();
            if (runner != null) runner.Bind(questLog);

            if (logToConsole)
                Debug.Log($"[Phase3] 퀘스트 구성 완료 — NPC {placed}명");

            return true;
        }

        static QuestLog EnsureQuestLog(GameObject managers)
        {
            var log = Object.FindFirstObjectByType<QuestLog>();
            if (log != null) return log;

            var go = new GameObject("QuestLog");
            go.transform.SetParent(managers.transform, false);
            return go.AddComponent<QuestLog>();
        }

        static void EnsureQuestHud(GameObject uiRoot, QuestLog questLog)
        {
            var hud = Object.FindFirstObjectByType<QuestHud>();
            if (hud == null)
            {
                var go = new GameObject("QuestHud");
                go.transform.SetParent(uiRoot.transform, false);
                hud = go.AddComponent<QuestHud>();
            }

            hud.Bind(questLog);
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

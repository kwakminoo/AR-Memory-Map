using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Euljiro.MemoryLine
{
    /// <summary>기획서 15장 "Phase 1 작업 후 확인"의 진입점.</summary>
    public static class Phase1PrototypeMenu
    {
        [MenuItem("Tools/Euljiro/Build Phase 1 Prototype", false, 20)]
        public static void BuildPhase1()
        {
            EuljiroProjectFolders.CreateFolders();

            var action = Phase1SceneBuilder.ExistingSceneAction.Overwrite;

            if (File.Exists(OSM2WorldMapUtility.ToAbsolute(Phase1Constants.ScenePath)))
            {
                int choice = EditorUtility.DisplayDialogComplex(
                    "Build Phase 1 Prototype",
                    $"{Phase1Constants.SceneName} 씬이 이미 있습니다.\n" +
                    "다시 만들면 씬에 직접 추가한 오브젝트는 사라집니다.",
                    "백업 후 다시 만들기",
                    "취소",
                    "그냥 덮어쓰기");

                if (choice == 1)
                    return;

                action = choice == 0
                    ? Phase1SceneBuilder.ExistingSceneAction.BackupAndRecreate
                    : Phase1SceneBuilder.ExistingSceneAction.Overwrite;
            }

            if (!Phase1SceneBuilder.Build(action, addToBuildSettings: true))
                return;

            // 씬을 새로 만들면 NPC·매니저 계층이 비므로 데이터에서 다시 채운다.
            // Phase 3 이 안에서 Phase 2 적용까지 호출한다.
            if (Phase3Builder.Apply(logToConsole: true))
            {
                var scene = SceneManager.GetActiveScene();
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Phase2SceneValidator.ValidateActiveScene(logToConsole: true);
                Phase3SceneValidator.ValidateActiveScene(logToConsole: true);
            }

            Debug.Log(
                "[Phase1] Play를 눌러 확인하세요.\n" +
                "WASD 이동 / 마우스 시점 / Shift 달리기 / Space 점프 / E 상호작용 / Esc 커서 해제\n" +
                "역 출구 → 인쇄 골목 → 공구 골목 → 기억 골목 → 네온 골목 → 마지막 인쇄소");
        }
    }
}

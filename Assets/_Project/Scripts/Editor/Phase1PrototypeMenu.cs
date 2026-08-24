using System.IO;
using UnityEditor;
using UnityEngine;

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

            if (Phase1SceneBuilder.Build(action, addToBuildSettings: true))
            {
                Debug.Log(
                    "[Phase1] Play를 눌러 확인하세요.\n" +
                    "WASD 이동 / 마우스 시점 / Shift 달리기 / Space 점프 / Esc 커서 해제\n" +
                    "역 출구 → 인쇄 골목 → 공구 골목 → 기억 골목 → 네온 골목 → 마지막 인쇄소");
            }
        }
    }
}

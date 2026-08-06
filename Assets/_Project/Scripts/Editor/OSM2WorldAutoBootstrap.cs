using System.IO;
using UnityEditor;
using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// OBJ가 Source에 있고 테스트 씬이 없으면 한 번 자동 생성한다.
    /// ponytail: 수동 메뉴가 기본 경로. 자동 빌드는 최초 1회만 (EditorPrefs).
    /// </summary>
    [InitializeOnLoad]
    public static class OSM2WorldAutoBootstrap
    {
        const string PrefKey = "Euljiro.MemoryLine.OSM2World.AutoBuilt.v1";

        static OSM2WorldAutoBootstrap()
        {
            EditorApplication.delayCall += TryAutoBuildOnce;
        }

        static void TryAutoBuildOnce()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorPrefs.GetBool(PrefKey, false)) return;

            string objPath = OSM2WorldConstants.DefaultObjAssetPath;
            if (!File.Exists(OSM2WorldMapUtility.ToAbsolute(objPath))) return;

            if (File.Exists(OSM2WorldMapUtility.ToAbsolute(OSM2WorldConstants.ScenePath)))
            {
                EditorPrefs.SetBool(PrefKey, true);
                return;
            }

            // 임포트 대기: Model이 아직 없으면 다음 도메인 리로드/딜레이에서 재시도
            AssetDatabase.Refresh();
            if (AssetDatabase.LoadAssetAtPath<GameObject>(objPath) == null)
            {
                Debug.Log("[OSM2World] OBJ 임포트 대기 중… 잠시 후 자동 재시도합니다.");
                EditorApplication.delayCall += TryAutoBuildOnce;
                return;
            }

            Debug.Log("[OSM2World] OBJ 감지 — 테스트 씬 자동 생성을 시작합니다.");
            EditorPrefs.SetBool(PrefKey, true);
            OSM2WorldMapSetupWindow.BuildBatch();
        }
    }
}

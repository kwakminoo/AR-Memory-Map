using UnityEditor;
using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>기획서 13장 "권장 폴더 구조"를 생성한다. 기존 폴더는 건드리지 않는다.</summary>
    public static class EuljiroProjectFolders
    {
        const string Root = "Assets/_Project";

        static readonly string[] Folders =
        {
            "Art",
            "Art/Characters",
            "Art/Environment",
            "Art/Materials",
            "Art/Props",
            "Art/UI",
            "Audio",
            "Data",
            "Data/Dialogues",
            "Data/Locations",
            "Data/NPCs",
            "Data/Posters",
            "Data/Quests",
            "Prefabs",
            "Prefabs/Characters",
            "Prefabs/Environment",
            "Prefabs/Interactions",
            "Prefabs/Navigation",
            "Prefabs/UI",
            "Scenes",
            "Scripts",
            "Scripts/Editor",
            "Scripts/Tests",
            "Scripts/Runtime",
            "Scripts/Runtime/AR",
            "Scripts/Runtime/Core",
            "Scripts/Runtime/Dialogue",
            "Scripts/Runtime/Interaction",
            "Scripts/Runtime/Minigames",
            "Scripts/Runtime/Navigation",
            "Scripts/Runtime/Player",
            "Scripts/Runtime/Poster",
            "Scripts/Runtime/Quest",
            "Scripts/Runtime/Save",
            "Scripts/Runtime/UI",
            "Settings",
            "UI"
        };

        [MenuItem("Tools/Euljiro/Create Project Folders", false, 21)]
        public static void CreateFolders()
        {
            int created = 0;
            foreach (string relative in Folders)
            {
                string path = $"{Root}/{relative}";
                if (AssetDatabase.IsValidFolder(path)) continue;
                OSM2WorldMapUtility.EnsureFolder(path);
                created++;
            }

            AssetDatabase.Refresh();
            Debug.Log($"[Euljiro] 폴더 구조 확인 완료 — 새로 만든 폴더 {created}개 / 전체 {Folders.Length}개");

            if (created > 0)
            {
                Debug.Log("[Euljiro] 비어 있는 폴더는 Git에 커밋되지 않습니다. " +
                          "PR에 폴더 구조를 포함하려면 파일이 실제로 들어간 폴더만 커밋하세요.");
            }
        }
    }
}

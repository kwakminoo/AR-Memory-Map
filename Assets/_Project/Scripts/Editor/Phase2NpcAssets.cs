using UnityEditor;
using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// Phase 2 기본 NPC/대화 에셋을 만든다.
    /// **이미 있는 에셋은 손대지 않는다** — 대사와 배치는 손으로 고치는 내용이라
    /// 씬을 다시 만들어도 날아가면 안 된다.
    /// </summary>
    public static class Phase2NpcAssets
    {
        public const string DialogueFolder = "Assets/_Project/Data/Dialogues";
        public const string NpcFolder = "Assets/_Project/Data/NPCs";

        public const string EuljiDialoguePath = DialogueFolder + "/DLG_Eulji_First.asset";
        public const string EuljiNpcPath = NpcFolder + "/NPC_Eulji.asset";
        public const string PlacementSetPath = NpcFolder + "/NpcPlacements_EuljiroOSM.asset";

        [MenuItem("Tools/Euljiro/Create Phase 2 NPC Data", false, 23)]
        public static void CreateFromMenu()
        {
            NpcPlacementSet set = EnsureAssets(out int created);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[Phase2] NPC 데이터 준비 완료 — 새로 만든 에셋 {created}개, 배치 {set.Count}개");
            Selection.activeObject = set;
            EditorGUIUtility.PingObject(set);
        }

        /// <summary>없는 에셋만 만들고 배치 세트를 돌려준다.</summary>
        public static NpcPlacementSet EnsureAssets(out int created)
        {
            created = 0;
            OSM2WorldMapUtility.EnsureFolder(DialogueFolder);
            OSM2WorldMapUtility.EnsureFolder(NpcFolder);

            DialogueData dialogue = AssetDatabase.LoadAssetAtPath<DialogueData>(EuljiDialoguePath);
            if (dialogue == null)
            {
                dialogue = ScriptableObject.CreateInstance<DialogueData>();
                dialogue.Configure("eulji_first", "을지", BuildEuljiFirstLines());
                AssetDatabase.CreateAsset(dialogue, EuljiDialoguePath);
                created++;
            }

            NpcData eulji = AssetDatabase.LoadAssetAtPath<NpcData>(EuljiNpcPath);
            if (eulji == null)
            {
                eulji = ScriptableObject.CreateInstance<NpcData>();
                eulji.Configure(
                    id: "eulji",
                    name: "을지",
                    npcRole: "활자 정령. 안내자이자 튜토리얼 담당. 첫 퀘스트를 주고 길을 안내한다. (기획서 7.1)",
                    color: new Color(0.93f, 0.87f, 0.66f),
                    height: 0.9f,
                    radius: 0.28f,
                    centerHeight: 1.2f,   // 정령이라 떠 있다
                    prompt: "말 걸기",
                    dialogue: dialogue);
                AssetDatabase.CreateAsset(eulji, EuljiNpcPath);
                created++;
            }

            NpcPlacementSet set = AssetDatabase.LoadAssetAtPath<NpcPlacementSet>(PlacementSetPath);
            if (set == null)
            {
                set = ScriptableObject.CreateInstance<NpcPlacementSet>();
                set.Configure(EuljiroNpcConstants.SceneName, new[]
                {
                    // 역 POI 옆. POI 는 아직 임시 위치라, 친구가 실제 을지로 좌표로 옮기면
                    // 앵커를 따라 NPC 도 같이 이동한다.
                    new NpcPlacement(eulji, "station", new Vector3(0f, 0f, 2f), 200f)
                });
                AssetDatabase.CreateAsset(set, PlacementSetPath);
                created++;
            }

            return set;
        }

        /// <summary>
        /// 기획서 6장 세계관과 7.1 성격(호기심 많고 말이 빠르지만 중요한 순간엔 진지)에 맞춘 첫 대사.
        /// 퀘스트 수락은 Phase 3 에서 붙인다.
        /// </summary>
        static DialogueLine[] BuildEuljiFirstLines()
        {
            return new[]
            {
                new DialogueLine(null, "…어? 어어? 깨어났다, 진짜로 깨어났어!"),
                new DialogueLine(null, "나는 을지. 활자 정령이야. 이 골목들이 한창 인쇄되던 시절부터 여기 있었어."),
                new DialogueLine(null, "봐, 저 골목들. 전부 이름이 있었는데 지금은 흐릿하지?"),
                new DialogueLine(null, "마지막 도시 포스터를 짜던 활자들이 골목마다 흩어져 버렸거든."),
                new DialogueLine(null, "포스터에서 이름이 지워진 자리는… 사람들 기억에서도 조금씩 사라져."),
                new DialogueLine(null, "북쪽으로 쭉 가면 인쇄 골목이야. 거기서부터 찾아보자."),
            };
        }
    }
}

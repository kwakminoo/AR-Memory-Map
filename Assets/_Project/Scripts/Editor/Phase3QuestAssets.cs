using UnityEditor;
using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// Phase 3 기본 퀘스트/장문석 에셋을 만든다.
    /// Phase 2 와 같은 원칙 — **이미 있는 에셋은 손대지 않는다.**
    /// 을지 대화에 선택지를 붙일 때도 선택지가 비어 있을 때만 채운다.
    /// </summary>
    public static class Phase3QuestAssets
    {
        public const string QuestFolder = "Assets/_Project/Data/Quests";

        public const string MainQuestPath = QuestFolder + "/QST_Main_LostName.asset";
        public const string EuljiAcceptPath = Phase2NpcAssets.DialogueFolder + "/DLG_Eulji_Accept.asset";
        public const string JangDialoguePath = Phase2NpcAssets.DialogueFolder + "/DLG_Jangmunseok_First.asset";
        public const string JangNpcPath = Phase2NpcAssets.NpcFolder + "/NPC_Jangmunseok.asset";

        [MenuItem("Tools/Euljiro/Create Phase 3 Quest Data", false, 26)]
        public static void CreateFromMenu()
        {
            EnsureAssets(out int created, out bool linkedChoices);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log(
                $"[Phase3] 퀘스트 데이터 준비 완료 — 새 에셋 {created}개" +
                (linkedChoices ? ", 을지 대화에 선택지 연결" : ", 을지 선택지는 이미 있어 두었음"));
        }

        public static QuestData EnsureAssets(out int created, out bool linkedChoices)
        {
            created = 0;
            linkedChoices = false;

            OSM2WorldMapUtility.EnsureFolder(QuestFolder);
            NpcPlacementSet placementSet = Phase2NpcAssets.EnsureAssets(out int phase2Created);
            created += phase2Created;

            // 1. 메인 퀘스트 (기획서 8.1)
            QuestData quest = AssetDatabase.LoadAssetAtPath<QuestData>(MainQuestPath);
            if (quest == null)
            {
                quest = ScriptableObject.CreateInstance<QuestData>();
                quest.Configure(
                    "main_lost_name",
                    "사라진 도시의 이름을 인쇄하라",
                    "골목마다 흩어진 활자를 모아 마지막 도시 포스터를 복원한다.",
                    new[]
                    {
                        new QuestObjective("find_jangmunseok", "인쇄 골목에서 마지막 인쇄공 장문석을 찾는다", "jangmunseok"),
                        new QuestObjective("repair_press", "철구의 인쇄기를 고친다", null),
                        new QuestObjective("compare_alleys", "과거와 현재의 골목 차이를 찾는다", null),
                        new QuestObjective("choose_value", "네온과 대화하고 도시의 가치를 고른다", "neon"),
                        new QuestObjective("reach_final_shop", "마지막 인쇄소에 도착한다", null),
                        new QuestObjective("finish_poster", "포스터를 완성한다", null),
                    });
                AssetDatabase.CreateAsset(quest, MainQuestPath);
                created++;
            }

            // 2. 을지 — 퀘스트 수락 후 대화
            DialogueData accept = AssetDatabase.LoadAssetAtPath<DialogueData>(EuljiAcceptPath);
            if (accept == null)
            {
                accept = ScriptableObject.CreateInstance<DialogueData>();
                accept.Configure("eulji_accept", "을지", new[]
                {
                    new DialogueLine(null, "좋아! 그럼 먼저 장문석 씨부터 찾아가자."),
                    new DialogueLine(null, "인쇄 골목 끝, 잉크 냄새가 제일 진한 데 있어. 마지막 인쇄공이야."),
                    new DialogueLine(null, "무뚝뚝해도 겁먹지 마. 골목 얘기라면 그 사람만 한 이가 없거든."),
                });
                AssetDatabase.CreateAsset(accept, EuljiAcceptPath);
                created++;
            }

            // 3. 장문석 대화 (기획서 7.2)
            DialogueData jangDialogue = AssetDatabase.LoadAssetAtPath<DialogueData>(JangDialoguePath);
            if (jangDialogue == null)
            {
                jangDialogue = ScriptableObject.CreateInstance<DialogueData>();
                jangDialogue.Configure("jangmunseok_first", "장문석", new[]
                {
                    new DialogueLine(null, "…뭐요. 구경이면 딴 데 가쇼."),
                    new DialogueLine(null, "…그 활자. 아직 안 꺼졌구먼. 을지 저놈이 자네를 깨웠나."),
                    new DialogueLine(null, "포스터 말이지. 내가 마지막으로 찍던 거."),
                    new DialogueLine(null, "이 골목 이름들을 한 판에 다 앉혀놨었어. 사십 년 치를."),
                    new DialogueLine(null, "근데 어느 날 판이 통째로 흩어졌지. 활자가 제 발로 도망간 것처럼."),
                    new DialogueLine(null, "…주워올 생각이면 공구 골목부터 가보쇼. 철구란 놈이 인쇄기를 붙들고 있을 거요."),
                });
                AssetDatabase.CreateAsset(jangDialogue, JangDialoguePath);
                created++;
            }

            // 4. 장문석 NPC
            NpcData jang = AssetDatabase.LoadAssetAtPath<NpcData>(JangNpcPath);
            if (jang == null)
            {
                jang = ScriptableObject.CreateInstance<NpcData>();
                jang.Configure(
                    id: "jangmunseok",
                    name: "장문석",
                    npcRole: "마지막 인쇄공. 메인 퀘스트 제공자. 사건을 설명하고 기억 조각 수집을 요청한다. (기획서 7.2)",
                    color: new Color(0.30f, 0.32f, 0.38f),
                    height: 1.75f,
                    radius: 0.32f,
                    centerHeight: 0.875f,   // 사람이라 바닥에 선다
                    prompt: "말 걸기",
                    dialogue: jangDialogue);
                AssetDatabase.CreateAsset(jang, JangNpcPath);
                created++;
            }

            // 5. 을지 첫 대화에 선택지 붙이기 — 이미 있으면 그대로 둔다
            DialogueData euljiFirst =
                AssetDatabase.LoadAssetAtPath<DialogueData>(Phase2NpcAssets.EuljiDialoguePath);
            if (euljiFirst != null)
            {
                linkedChoices = euljiFirst.SetChoicesIfEmpty(new[]
                {
                    new DialogueChoice("도울게. 뭘 하면 돼?", accept, quest),
                    new DialogueChoice("잠깐, 아직 잘 모르겠어.", null, null),
                });

                if (linkedChoices)
                    EditorUtility.SetDirty(euljiFirst);
            }

            // 6. 장문석 배치 — 인쇄 골목 안쪽, 올라오는 플레이어를 마주 본다
            if (placementSet.AddIfMissing(new NpcPlacement(jang, new Vector3(-1f, 0f, 23f), 180f)))
            {
                EditorUtility.SetDirty(placementSet);
                Debug.Log("[Phase3] 장문석을 배치 데이터에 추가했습니다.");
            }

            return quest;
        }
    }
}

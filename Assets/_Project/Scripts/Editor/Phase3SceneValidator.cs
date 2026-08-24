using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// Phase 3(선택지 분기, 퀘스트 시작, 목표 UI, 장문석) 구성이 실제로 진행 가능한지 점검한다.
    /// 대화 선택지가 시작하는 퀘스트의 목표를 실제로 완료할 수 있는지까지 본다.
    /// </summary>
    public static class Phase3SceneValidator
    {
        [MenuItem("Tools/Euljiro/Validate Phase 3 Quest", false, 28)]
        public static void ValidateFromMenu()
        {
            string scenePath = EuljiroNpcConstants.ScenePath;
            if (!File.Exists(OSM2WorldMapUtility.ToAbsolute(scenePath)))
            {
                Debug.LogError("[Phase3 Validation] FAIL: 씬이 없습니다: " + scenePath);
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
                if (logToConsole) Debug.Log("[Phase3 Validation] PASS: " + msg);
            }

            void Warn(string msg)
            {
                warn++;
                if (logToConsole) Debug.LogWarning("[Phase3 Validation] WARNING: " + msg);
            }

            void Fail(string msg)
            {
                fail++;
                if (logToConsole) Debug.LogError("[Phase3 Validation] FAIL: " + msg);
            }

            // 1. 씬 구성
            var questLog = Object.FindFirstObjectByType<QuestLog>();
            if (questLog != null) Pass("QuestLog 존재");
            else Fail("QuestLog 가 없습니다");

            if (Object.FindFirstObjectByType<QuestHud>() != null) Pass("QuestHud(목표 UI) 존재");
            else Fail("QuestHud 가 없습니다");

            var runner = Object.FindFirstObjectByType<DialogueRunner>();
            if (runner == null) Fail("DialogueRunner 가 없습니다");
            else if (runner.QuestLog == null) Fail("DialogueRunner 에 QuestLog 가 연결되지 않아 퀘스트를 시작할 수 없습니다");
            else Pass("DialogueRunner ↔ QuestLog 연결됨");

            // 2. 씬에 있는 NPC 목록
            var npcIds = new HashSet<string>();
            foreach (var npc in Object.FindObjectsByType<NpcInteractable>(FindObjectsSortMode.None))
            {
                if (npc.Data != null && !string.IsNullOrEmpty(npc.Data.NpcId))
                    npcIds.Add(npc.Data.NpcId);
            }

            if (npcIds.Contains("jangmunseok")) Pass("장문석이 씬에 배치됨");
            else Fail("장문석이 씬에 없습니다");

            // 3. 선택지 -> 퀘스트 연결
            var quest = AssetDatabase.LoadAssetAtPath<QuestData>(Phase3QuestAssets.MainQuestPath);
            if (quest == null)
            {
                Fail("메인 퀘스트 에셋이 없습니다: " + Phase3QuestAssets.MainQuestPath);
            }
            else
            {
                Pass($"메인 퀘스트 '{quest.Title}' — 목표 {quest.ObjectiveCount}개");

                var euljiFirst =
                    AssetDatabase.LoadAssetAtPath<DialogueData>(Phase2NpcAssets.EuljiDialoguePath);

                if (euljiFirst == null)
                {
                    Fail("을지 첫 대화 에셋이 없습니다");
                }
                else if (euljiFirst.ChoiceCount == 0)
                {
                    Fail("을지 첫 대화에 선택지가 없어 퀘스트를 시작할 수 없습니다");
                }
                else
                {
                    bool startsQuest = false;
                    for (int i = 0; i < euljiFirst.ChoiceCount; i++)
                    {
                        if (euljiFirst.TryGetChoice(i, out DialogueChoice choice) &&
                            choice.StartsQuest == quest)
                        {
                            startsQuest = true;
                            break;
                        }
                    }

                    if (startsQuest) Pass($"을지 선택지 {euljiFirst.ChoiceCount}개 중 하나가 메인 퀘스트를 시작함");
                    else Fail("을지 선택지 어디에서도 메인 퀘스트를 시작하지 않습니다");
                }

                // 4. 목표별 완료 가능 여부 — 지금 단계에서 실제로 깰 수 있는지
                int reachable = 0;
                for (int i = 0; i < quest.ObjectiveCount; i++)
                {
                    if (!quest.TryGetObjective(i, out QuestObjective objective)) continue;

                    if (!objective.HasCompletionRule)
                    {
                        Warn($"목표 {i + 1} '{objective.Description}' — 완료 수단이 아직 없습니다 (뒤 Phase)");
                        continue;
                    }

                    string targetNpc = objective.CompleteOnTalkToNpcId;
                    if (npcIds.Contains(targetNpc))
                    {
                        reachable++;
                        Pass($"목표 {i + 1} '{objective.Description}' — '{targetNpc}' 와 대화해 완료 가능");
                    }
                    else
                    {
                        Warn($"목표 {i + 1} '{objective.Description}' — 대상 NPC '{targetNpc}' 가 아직 씬에 없습니다");
                    }
                }

                if (reachable == 0)
                    Fail("지금 완료할 수 있는 목표가 하나도 없습니다");
                else
                    Pass($"현재 완료 가능한 목표 {reachable}개");
            }

            string summary = $"[Phase3 Validation] 완료 — PASS {pass} / WARNING {warn} / FAIL {fail}";
            if (logToConsole)
            {
                if (fail > 0) Debug.LogError(summary);
                else Debug.Log(summary);
            }
        }
    }
}

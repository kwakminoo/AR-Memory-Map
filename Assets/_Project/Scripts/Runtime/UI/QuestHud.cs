using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// Phase 3 임시 목표 UI. 정식 UI가 아니며 OnGUI만 사용한다(기획서 16장 — 최종 UI 제외).
    /// </summary>
    public sealed class QuestHud : MonoBehaviour
    {
        [SerializeField] QuestLog questLog;

        GUIStyle _boxStyle;
        GUIStyle _titleStyle;
        GUIStyle _currentStyle;
        GUIStyle _doneStyle;
        GUIStyle _laterStyle;

        public void Bind(QuestLog log) => questLog = log;

        void Awake()
        {
            if (questLog == null)
                questLog = FindFirstObjectByType<QuestLog>();
        }

        void OnGUI()
        {
            if (questLog == null) return;

            QuestLog.QuestProgress progress = questLog.ActiveQuest;
            if (progress == null || progress.Quest == null) return;

            EnsureStyles();

            QuestData quest = progress.Quest;
            int current = progress.CurrentIndex;

            const float w = 330f;
            float h = 56f + quest.ObjectiveCount * 24f;
            GUILayout.BeginArea(new Rect(Screen.width - w - 12f, 12f, w, h), _boxStyle);

            GUILayout.Label(
                progress.IsComplete ? $"{quest.Title}  (완료)" : quest.Title,
                _titleStyle);
            GUILayout.Space(4f);

            for (int i = 0; i < quest.ObjectiveCount; i++)
            {
                if (!quest.TryGetObjective(i, out QuestObjective objective)) continue;

                bool done = progress.IsCompleted(i);
                GUIStyle style;
                string mark;

                if (done)
                {
                    style = _doneStyle;
                    mark = "v";
                }
                else if (i == current)
                {
                    style = _currentStyle;
                    mark = ">";
                }
                else
                {
                    // 아직 차례가 아닌 단계. 완료 수단이 없는 목표는 뒤 Phase 에서 붙는다.
                    style = _laterStyle;
                    mark = objective.HasCompletionRule ? "-" : "·";
                }

                GUILayout.Label($" {mark}  {objective.Description}", style);
            }

            GUILayout.EndArea();
        }

        void EnsureStyles()
        {
            if (_boxStyle != null) return;

            _boxStyle = new GUIStyle(GUI.skin.box) { padding = new RectOffset(14, 14, 10, 10) };
            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 15,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(1f, 0.85f, 0.45f) }
            };
            _currentStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                wordWrap = true,
                normal = { textColor = Color.white }
            };
            _doneStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                wordWrap = true,
                normal = { textColor = new Color(0.55f, 0.85f, 0.55f) }
            };
            _laterStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                wordWrap = true,
                normal = { textColor = new Color(0.55f, 0.55f, 0.58f) }
            };
        }
    }
}

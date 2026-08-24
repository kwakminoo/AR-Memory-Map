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

            const float margin = 12f;
            const float padding = 14f;   // _boxStyle 좌우 padding
            float w = Mathf.Min(330f, Screen.width - margin * 2f);
            float innerW = w - padding * 2f;

            // 줄바꿈된 실제 높이로 상자 크기를 잡는다. 고정값을 쓰면 목표가 두 줄로 접힐 때 잘린다.
            var titleContent = new GUIContent(
                progress.IsComplete ? $"{quest.Title}  (완료)" : quest.Title);

            float h = 10f + 10f + 4f;   // 위아래 padding + 제목 아래 여백
            h += _titleStyle.CalcHeight(titleContent, innerW);

            int count = quest.ObjectiveCount;
            var contents = new GUIContent[count];
            var styles = new GUIStyle[count];

            for (int i = 0; i < count; i++)
            {
                if (!quest.TryGetObjective(i, out QuestObjective objective))
                {
                    contents[i] = GUIContent.none;
                    styles[i] = _laterStyle;
                    continue;
                }

                bool done = progress.IsCompleted(i);
                string mark;

                if (done)
                {
                    styles[i] = _doneStyle;
                    mark = "v";
                }
                else if (i == current)
                {
                    styles[i] = _currentStyle;
                    mark = ">";
                }
                else
                {
                    // 아직 차례가 아닌 단계. 완료 수단이 없는 목표는 뒤 Phase 에서 붙는다.
                    styles[i] = _laterStyle;
                    mark = objective.HasCompletionRule ? "-" : "·";
                }

                contents[i] = new GUIContent($" {mark}  {objective.Description}");
                h += styles[i].CalcHeight(contents[i], innerW);
            }

            h = Mathf.Min(h, Screen.height - margin * 2f);

            GUILayout.BeginArea(new Rect(Screen.width - w - margin, margin, w, h), _boxStyle);
            GUILayout.Label(titleContent, _titleStyle);
            GUILayout.Space(4f);
            for (int i = 0; i < count; i++)
                GUILayout.Label(contents[i], styles[i]);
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

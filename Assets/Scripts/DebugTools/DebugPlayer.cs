using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Survive
{
    /// <summary>
    /// 그림 없이 버튼만으로 스테이지를 플레이해보는 테스트 화면.
    /// 실제 화면(UI)을 만들기 전에 퍼즐이 재미있는지, 데이터가 맞는지 확인하는 용도.
    /// 빈 게임오브젝트에 붙이고 stages에 스테이지 데이터를 넣은 뒤 ▶ 재생.
    /// </summary>
    public class DebugPlayer : MonoBehaviour
    {
        public List<StageData> stages = new List<StageData>();
        public int startStageIndex = 0;

        StageSession session;
        int stageIndex;
        readonly List<ItemData> selected = new List<ItemData>();
        readonly List<string> log = new List<string>();
        bool showHint;
        Vector2 scroll;

        GUIStyle title, body, button, small;
        const float VirtualWidth = 420f;

        void Start()
        {
            StartStage(startStageIndex);
        }

        void StartStage(int index)
        {
            if (stages.Count == 0) return;
            stageIndex = Mathf.Clamp(index, 0, stages.Count - 1);
            session = new StageSession(stages[stageIndex]);
            session.Message += AddLog;
            session.Cleared += () => AddLog("★ 상황 해결!");
            session.Stuck += () => AddLog("✖ 더 이상 목표를 만들 수 없어요.");
            selected.Clear();
            log.Clear();
            showHint = false;
            AddLog($"[{session.Stage.stageId}] {session.Stage.situationTitle}");
        }

        void AddLog(string line)
        {
            log.Add(line);
            if (log.Count > 30) log.RemoveAt(0);
            Debug.Log(line);
        }

        void SetupStyles()
        {
            if (title != null) return;
            title = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold, wordWrap = true };
            body = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true };
            small = new GUIStyle(GUI.skin.label) { fontSize = 12, wordWrap = true };
            button = new GUIStyle(GUI.skin.button) { fontSize = 14, wordWrap = true };
        }

        void OnGUI()
        {
            if (session == null)
            {
                GUILayout.Label("DebugPlayer의 stages에 스테이지 데이터를 넣어주세요.");
                return;
            }

            SetupStyles();
            float scale = Screen.width / VirtualWidth;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float virtualHeight = Screen.height / scale;

            GUILayout.BeginArea(new Rect(10, 10, VirtualWidth - 20, virtualHeight - 20));
            scroll = GUILayout.BeginScrollView(scroll);

            var st = session.Stage;
            GUILayout.Label($"{st.stageId} · {st.situationTitle}", title);
            GUILayout.Label(st.situationText, body);
            GUILayout.Label($"목표: {(st.goal ? st.goal.displayName : "?")}   |   골드 {Progress.Gold}", small);

            if (GUILayout.Button(showHint ? "수첩 닫기" : "생존수첩 힌트 보기", button)) showHint = !showHint;
            if (showHint) GUILayout.Label("수첩: " + st.notebookHint, body);

            GUILayout.Space(8);
            DrawPickups();
            GUILayout.Space(8);
            DrawInventory();
            GUILayout.Space(8);
            DrawCraftArea();
            GUILayout.Space(8);
            DrawResultButtons();
            GUILayout.Space(8);

            GUILayout.Label("기록", body);
            for (int i = log.Count - 1; i >= 0; i--) GUILayout.Label(log[i], small);

            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        void DrawPickups()
        {
            GUILayout.Label("탐색: 조사하기 (도구 오브젝트는 가방에서 도구를 골라 1개 선택 후 누르기)", body);
            foreach (var sp in session.Stage.spots)
            {
                bool empty = session.IsSpotEmpty(sp);
                string state = empty ? "다 찾음" : sp.action == SpotAction.Dig ? $"파기 {session.TapCount(sp)}/{sp.tapsPerFind}"
                             : sp.action == SpotAction.UseTool ? $"도구 필요" : "뒤지기";
                if (GUILayout.Button($"{sp.label} ({state})", button, GUILayout.Height(34)))
                {
                    var tool = selected.Count == 1 ? selected[0] : null;
                    session.Interact(sp, tool);
                    if (tool != null) selected.Clear();
                }
            }
        }

        void DrawInventory()
        {
            var inv = session.Inventory;
            GUILayout.Label($"가방 {inv.UsedSlots}/{inv.Capacity}칸 (설치물 제외) · 재료 두 개를 골라주세요", body);

            var items = inv.All.ToList();
            int perRow = 3;
            for (int i = 0; i < items.Count; i += perRow)
            {
                GUILayout.BeginHorizontal();
                for (int j = i; j < Mathf.Min(i + perRow, items.Count); j++)
                {
                    var item = items[j].Key;
                    int count = items[j].Value;
                    int picked = selected.Count(x => x == item);
                    string label = $"{item.displayName}\n{(item.isStructure ? "설치" : "x" + count)}" + (picked > 0 ? $" ✔{picked}" : "");
                    if (GUILayout.Button(label, button, GUILayout.Height(50)))
                        ToggleSelect(item, count);
                }
                GUILayout.EndHorizontal();
            }
        }

        void ToggleSelect(ItemData item, int count)
        {
            int picked = selected.Count(x => x == item);
            int maxPick = item.isStructure ? 2 : Mathf.Min(2, count);

            if (picked < maxPick && selected.Count < 2)
            {
                selected.Add(item);
            }
            else
            {
                selected.RemoveAll(x => x == item);
            }
        }

        void DrawCraftArea()
        {
            string a = selected.Count > 0 ? selected[0].displayName : "?";
            string b = selected.Count > 1 ? selected[1].displayName : "?";
            GUILayout.Label($"조합대:  {a}  +  {b}  =  ?", title);

            GUI.enabled = selected.Count == 2 && !session.IsCleared && !session.IsStuck;
            if (GUILayout.Button("조합하기", button, GUILayout.Height(44)))
            {
                session.Craft(selected[0], selected[1]);
                selected.Clear();
            }
            GUI.enabled = true;

            if (GUILayout.Button("다시하기 (체크포인트로)", button, GUILayout.Height(34)))
            {
                session.ReturnToCheckpoint();
                selected.Clear();
            }
        }

        void DrawResultButtons()
        {
            if (session.IsStuck)
            {
                GUILayout.Label("재료가 모자라요", title);
                GUI.enabled = session.AdContinuesLeft > 0;
                if (GUILayout.Button($"광고 보고 이어하기 (남은 {session.AdContinuesLeft}/{StageSession.MaxAdContinues})", button, GUILayout.Height(44)))
                    session.ContinueWithAd();
                GUI.enabled = true;
                if (GUILayout.Button("체크포인트로 돌아가기 (무료)", button, GUILayout.Height(44)))
                    session.ReturnToCheckpoint();
            }

            if (session.IsCleared)
            {
                GUILayout.Label("상황 해결!", title);
                GUILayout.Label($"골드 +{session.Stage.goldReward}", body);
                GUILayout.Label("일지: " + session.Stage.journalEntry, body);
                bool hasNext = stageIndex + 1 < stages.Count;
                if (GUILayout.Button(hasNext ? "다음 상황" : "챕터 끝 (처음부터)", button, GUILayout.Height(44)))
                    StartStage(hasNext ? stageIndex + 1 : 0);
            }
        }
    }
}

using System;
using System.Collections.Generic;

namespace Survive
{
    public enum SpotResult
    {
        Found,     // 물건을 찾음
        Progress,  // 파는 중 (아직 안 나옴)
        Empty,     // 다 찾음
        NeedTool,  // 도구가 필요함
        WrongTool, // 그 도구로는 안 됨
        BagFull,   // 가방이 꽉 참
        Blocked,   // 해결/실패 상태라 조사 불가
        Changed    // 가져간 물건이 다른 물건으로 바뀜 (빈 병 → 바닷물 병)
    }

    /// <summary>
    /// 스테이지 한 판의 진행 상태.
    /// 탐색(오브젝트 조사) → 조합 → 해결 / 실패 → 이어하기(광고) 또는 체크포인트 복귀.
    /// 화면(UI)과 분리되어 있어서, 테스트 화면이든 실제 화면이든 이 클래스를 그대로 쓴다.
    /// </summary>
    public class StageSession
    {
        public const int MaxAdContinues = 2;
        public const int MaxLives = 3;

        /// <summary>남은 목숨. 막히면 하나 깎고 그 조합 직전으로 되돌린다. 0이면 실패 창.</summary>
        public int LivesLeft { get; private set; } = MaxLives;
        public int LivesLost { get; private set; }

        public StageData Stage { get; private set; }
        public Inventory Inventory { get; private set; }
        public int AdContinuesLeft { get; private set; }
        public bool IsCleared { get; private set; }
        public bool IsStuck { get; private set; }

        // 평가용 기록
        public int FailureCount { get; private set; }     // 실패작을 만든 횟수
        public int ContinuesUsed { get; private set; }    // 광고 이어하기 쓴 횟수
        public int CheckpointReturns { get; private set; } // 막혀서 체크포인트로 돌아간 횟수
        public int PaidHintsUsed { get; set; }             // 2·3단계 힌트를 본 횟수 (화면에서 올림)

        /// <summary>
        /// 끼룩이 평가 (1~3).
        /// 1: 해결  2: 이어하기·체크포인트 없이 해결  3: 거기에 유료 힌트 없이, 실패작 1개 이하
        /// </summary>
        public int Rating
        {
            get
            {
                if (!IsCleared) return 0;
                if (ContinuesUsed > 0 || CheckpointReturns > 0) return 1;
                if (PaidHintsUsed > 0 || FailureCount > 1 || LivesLost > 0) return 2;
                return 3;
            }
        }

        public event Action<string> Message;          // 화면에 띄울 문구
        public event Action<ItemData, bool> Crafted;  // (결과물, 처음 발견했는지)
        public event Action<ExploreSpot, ItemData> SpotFound; // (오브젝트, 찾은 물건)
        public event Action Cleared;
        public event Action Stuck;
        public event Action<ItemData> LifeLost;
        public event Action<ExploreSpot, ItemTransform> ItemChanged; // 가져간 물건이 바뀜   // (막히게 만든 결과물) 목숨 하나 잃고 되돌림

        class SpotState { public int found; public int taps; }
        Dictionary<string, SpotState> spotStates = new Dictionary<string, SpotState>();

        // 체크포인트 = 이 스테이지를 시작한 순간 (이전 상황을 해결한 직후)
        readonly Dictionary<ItemData, int> checkpointInventory;

        // 이어하기용: 마지막 조합 직전 상태
        Dictionary<ItemData, int> beforeCraftInventory;
        ItemData lastCraftResult;

        public StageSession(StageData stage)
        {
            Stage = stage;
            Inventory = new Inventory(stage.bagCapacity + Progress.BagBonus);
            AdContinuesLeft = MaxAdContinues;

            foreach (var s in stage.startItems)
            {
                if (s.item != null) Inventory.ForceAdd(s.item, s.count);
            }
            ResetSpots();
            checkpointInventory = Inventory.Snapshot();
        }

        void ResetSpots()
        {
            spotStates = new Dictionary<string, SpotState>();
            foreach (var sp in Stage.spots) spotStates[sp.id] = new SpotState();
        }

        // ───────── 탐색 ─────────

        public int FoundCount(ExploreSpot spot) => spotStates.TryGetValue(spot.id, out var st) ? st.found : 0;
        public int TapCount(ExploreSpot spot) => spotStates.TryGetValue(spot.id, out var st) ? st.taps : 0;
        public bool IsSpotEmpty(ExploreSpot spot) => FoundCount(spot) >= spot.finds.Count;

        /// <summary>오브젝트 조사. 도구 쓰기 오브젝트는 tool에 가방의 도구를 넘긴다.</summary>
        public SpotResult Interact(ExploreSpot spot, ItemData tool = null)
        {
            if (IsCleared || IsStuck) return SpotResult.Blocked;
            var st = spotStates[spot.id];

            // 물건 가져가기: 빈 병으로 물 뜨기, 야자잎 적시기 등 (몇 번이든 가능)
            if (tool != null && spot.transforms != null)
            {
                foreach (var t in spot.transforms)
                {
                    if (t == null || t.input != tool || t.output == null) continue;
                    if (Inventory.Count(tool) <= 0) break;
                    Inventory.Remove(tool);
                    Inventory.ForceAdd(t.output);
                    Progress.Discover(t.output);
                    if (!string.IsNullOrEmpty(t.line)) Message?.Invoke(t.line);
                    ItemChanged?.Invoke(spot, t);
                    CheckClearOnly();
                    return SpotResult.Changed;
                }
            }

            if (st.found >= spot.finds.Count)
            {
                Message?.Invoke(spot.emptyMessage);
                return SpotResult.Empty;
            }

            if (spot.action == SpotAction.UseTool)
            {
                if (tool == null)
                {
                    Message?.Invoke(string.IsNullOrEmpty(spot.lockedMessage) ? "맨손으로는 안 될 것 같다." : spot.lockedMessage);
                    return SpotResult.NeedTool;
                }
                if (tool != spot.requiredTool)
                {
                    Message?.Invoke($"{tool.displayName}(으)로는 안 될 것 같다.");
                    return SpotResult.WrongTool;
                }
            }
            else if (tool != null)
            {
                // 도구가 필요 없는 오브젝트에 도구를 끌어다 놓으면 그냥 조사한 것으로 친다
            }

            if (spot.action == SpotAction.Dig)
            {
                st.taps++;
                if (st.taps < Math.Max(1, spot.tapsPerFind))
                    return SpotResult.Progress; // 화면에서 흔들림·흩날림으로 보여준다
            }

            var item = spot.finds[st.found];
            if (!Inventory.Add(item))
            {
                if (spot.action == SpotAction.Dig) st.taps = Math.Max(0, spot.tapsPerFind - 1);
                Message?.Invoke("가방이 꽉 찼어요. 필요 없는 걸 먼저 써보세요.");
                return SpotResult.BagFull;
            }

            st.found++;
            st.taps = 0;
            Progress.Discover(item); // 찾은 물건도 생존도감에 등록
            SpotFound?.Invoke(spot, item); // 화면에서 물건이 튀어나와 가방으로 날아간다
            CheckClearOnly();
            return SpotResult.Found;
        }

        // ───────── 조합 ─────────

        public CraftResult Craft(ItemData a, ItemData b)
        {
            if (IsCleared || IsStuck) return new CraftResult { outcome = CraftOutcome.NoReaction };

            var snapshot = Inventory.Snapshot();
            var result = Crafting.Craft(Inventory, Stage.recipeBook, a, b);

            switch (result.outcome)
            {
                case CraftOutcome.MissingItem:
                    Message?.Invoke("재료가 부족해요.");
                    return result;

                case CraftOutcome.NoReaction:
                    Message?.Invoke(a == b ? "뭐해? 똑같은 거 붙인다고 달라지진 않아." : "뭐해? 그렇게 붙여봤자 아무 일도 안 일어나.");
                    return result;
            }

            beforeCraftInventory = snapshot;
            lastCraftResult = result.result;
            bool firstTime = Progress.Discover(result.result);
            Crafted?.Invoke(result.result, firstTime);

            if (result.outcome == CraftOutcome.FailureItem) FailureCount++;
            // 성공·실패 문구는 화면(운수 말풍선)에서 Crafted 이벤트로 보여준다

            CheckState();
            return result;
        }

        /// <summary>목표 부품(SOS의 S·O·S)이 다 모였으면 목표 완성</summary>
        bool PartsComplete()
        {
            if (Stage.goalParts == null || Stage.goalParts.Count == 0) return false;
            foreach (var p in Stage.goalParts) if (p.item == null || Inventory.Count(p.item) < p.count) return false;
            return true;
        }

        /// <summary>지금 상태에서 아직 목표까지 갈 수 있는가 (테스트·판정 공용)</summary>
        public bool CanReachGoal()
            => GoalSolver.CanReach(AvailableItems(), Stage.goal, Stage.recipeBook, Changes(), 9, Stage.goalParts);

        /// <summary>찾기·가져가기로 목표 물건이 생긴 경우 (실패 판정은 하지 않음)</summary>
        void CheckClearOnly()
        {
            if (IsCleared) return;
            if (Inventory.Count(Stage.goal) == 0 && PartsComplete()) Inventory.ForceAdd(Stage.goal);
            if (Inventory.Count(Stage.goal) > 0)
            {
                IsCleared = true;
                Progress.AddGold(Stage.goldReward);
                Cleared?.Invoke();
            }
        }

        void CheckState()
        {
            if (Inventory.Count(Stage.goal) == 0 && PartsComplete()) Inventory.ForceAdd(Stage.goal);
            if (Inventory.Count(Stage.goal) > 0)
            {
                IsCleared = true;
                Progress.AddGold(Stage.goldReward);
                Cleared?.Invoke();
                return;
            }

            if (!CanReachGoal())
            {
                if (LivesLeft > 0 && beforeCraftInventory != null)
                {
                    // 목숨 하나로 막기: 막히게 만든 조합 직전으로 재료를 돌려준다
                    LivesLeft--;
                    LivesLost++;
                    var culprit = lastCraftResult;
                    Inventory.Restore(beforeCraftInventory);
                    beforeCraftInventory = null;
                    LifeLost?.Invoke(culprit);
                    return;
                }
                IsStuck = true;
                Stuck?.Invoke();
            }
        }

        /// <summary>
        /// 가진 물건 + 아직 찾을 수 있는 물건.
        /// 도구가 필요한 오브젝트의 물건은 그 도구를 가지고 있거나 찾을 수 있을 때만 센다.
        /// </summary>
        public Dictionary<ItemData, int> AvailableItems()
        {
            var all = Inventory.Snapshot();
            void add(ItemData item)
            {
                if (item == null) return;
                all.TryGetValue(item, out var c);
                all[item] = c + 1;
            }

            foreach (var sp in Stage.spots)
            {
                if (sp.action == SpotAction.UseTool)
                {
                    // 도구 오브젝트는 '표식'으로 넣고, 도구를 만든 뒤에 열 수 있는 것으로 계산한다 (Changes 참고)
                    if (FoundCount(sp) < sp.finds.Count) add(ToolToken(sp));
                    continue;
                }
                for (int i = FoundCount(sp); i < sp.finds.Count; i++) add(sp.finds[i]);
            }
            return all;
        }

        // ───────── 힌트 ─────────

        /// <summary>
        /// 힌트용 다음 조합: 정답 경로 중 지금 가방 재료로 바로 할 수 있는 첫 조합,
        /// 없으면 경로의 첫 조합. 해결했거나 길이 없으면 null.
        /// </summary>
        public PlanStep NextHintStep()
        {
            if (IsCleared) return null;
            var plan = GoalSolver.FindPlan(AvailableItems(), Stage.goal, Stage.recipeBook, Changes(), 9, Stage.goalParts);
            if (plan == null || plan.Count == 0) return null;
            foreach (var step in plan)
            {
                if (step.IsCraft ? Crafting.HasIngredients(Inventory, step.recipe.a, step.recipe.b)
                                 : Inventory.Count(step.change.input) > 0) return step;
            }
            return plan[0];
        }

        /// <summary>이 스테이지의 '가져가면 바뀌는' 목록 (경로 계산용)</summary>
        public List<(ItemTransform change, ExploreSpot spot)> Changes()
        {
            var list = new List<(ItemTransform, ExploreSpot)>();
            foreach (var sp in Stage.spots)
            {
                if (sp.transforms != null)
                    foreach (var t in sp.transforms) if (t != null) list.Add((t, sp));
                // 도구 오브젝트: 도구(만든 것 포함)를 가져가면 안의 물건이 나온다
                if (sp.action == SpotAction.UseTool && sp.requiredTool != null && FoundCount(sp) < sp.finds.Count)
                {
                    var rest = new List<ItemData>();
                    for (int i = FoundCount(sp); i < sp.finds.Count; i++) rest.Add(sp.finds[i]);
                    list.Add((new ItemTransform { input = sp.requiredTool, output = rest[0], outputs = rest, token = ToolToken(sp) }, sp));
                }
            }
            return list;
        }

        readonly Dictionary<ExploreSpot, ItemData> toolTokens = new Dictionary<ExploreSpot, ItemData>();

        /// <summary>경로 계산용 가짜 물건: '아직 안 연 도구 오브젝트' 표시</summary>
        ItemData ToolToken(ExploreSpot sp)
        {
            if (!toolTokens.TryGetValue(sp, out var t) || t == null)
            {
                t = UnityEngine.ScriptableObject.CreateInstance<ItemData>();
                t.name = "__spot_" + sp.id;
                t.hideFlags = UnityEngine.HideFlags.HideAndDontSave;
                toolTokens[sp] = t;
            }
            return t;
        }

        /// <summary>가방 확장 (게임 도중에도 바로 반영)</summary>
        public void RefreshCapacity() => Inventory.SetCapacity(Stage.bagCapacity + Progress.BagBonus);

        /// <summary>이 물건을 아직 찾을 수 있는 탐색 장소 (없으면 null)</summary>
        public ExploreSpot SpotWith(ItemData item)
        {
            foreach (var sp in Stage.spots)
                for (int i = FoundCount(sp); i < sp.finds.Count; i++)
                    if (sp.finds[i] == item) return sp;
            return null;
        }

        // ───────── 실패 후 선택지 ─────────

        /// <summary>광고 보고 이어하기: 마지막 조합 직전으로 되돌린다. 스테이지당 2번.</summary>
        public bool ContinueWithAd()
        {
            if (!IsStuck || AdContinuesLeft <= 0 || beforeCraftInventory == null) return false;

            bool rewarded = false;
            Ads.ShowRewarded("continue", () => rewarded = true);
            if (!rewarded) return false;

            AdContinuesLeft--;
            ContinuesUsed++;
            Inventory.Restore(beforeCraftInventory);
            beforeCraftInventory = null;
            IsStuck = false;
            Message?.Invoke($"재료를 돌려받았어요. (남은 이어하기 {AdContinuesLeft}/{MaxAdContinues})");
            return true;
        }

        /// <summary>체크포인트로 돌아가기 / 다시하기. 무료, 무제한.
        /// 이어하기 남은 횟수는 스테이지당이라 초기화하지 않는다.</summary>
        public void ReturnToCheckpoint()
        {
            if (IsStuck) CheckpointReturns++;
            LivesLeft = MaxLives;
            Inventory.Restore(checkpointInventory);
            ResetSpots();
            beforeCraftInventory = null;
            IsStuck = false;
            IsCleared = false;
            Message?.Invoke("체크포인트로 돌아왔어요.");
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Survive.EditorTools
{
    /// <summary>
    /// 챕터 1 로직 자동 테스트.
    /// - 메뉴: Survive → 자동 테스트 실행
    /// - 또는 프로젝트 폴더 맨 위에 "Survive_RunTests.trigger" 파일이 있으면,
    ///   유니티가 코드를 다시 읽을 때 자동으로 한 번 실행하고 그 파일을 지운다.
    /// 결과는 프로젝트 폴더 맨 위 "SurviveTestReport.txt"에 저장된다.
    /// 테스트는 저장 데이터(골드, 생존수첩)를 건드리지 않는다.
    /// </summary>
    [InitializeOnLoad]
    public static class SurviveAutoTest
    {
        static string ProjectRoot => Directory.GetParent(Application.dataPath).FullName;
        static string TriggerPath => Path.Combine(ProjectRoot, "Survive_RunTests.trigger");
        static string ReportPath => Path.Combine(ProjectRoot, "SurviveTestReport.txt");

        static SurviveAutoTest()
        {
            EditorApplication.delayCall += CheckTrigger;
        }

        static void CheckTrigger()
        {
            if (!File.Exists(TriggerPath)) return;
            try { File.Delete(TriggerPath); } catch { }
            RunAll();
        }

        // ───────── 실행 ─────────

        static readonly StringBuilder report = new StringBuilder();
        static int passed, failed;
        static Dictionary<string, ItemData> items;
        static Dictionary<string, StageData> stages;

        [MenuItem("Survive/자동 테스트 실행")]
        public static void RunAll()
        {
            report.Clear();
            passed = failed = 0;
            Line($"Survive 자동 테스트  {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            Line($"Unity {Application.unityVersion}");
            Line("");

            bool prevMemory = Progress.InMemory;
            Progress.InMemory = true;
            Progress.ResetMemory();

            try
            {
                LoadData();
                Run("데이터 확인", TestData);
                Run("처음 상태에서 모든 스테이지 해결 가능", TestAllStagesSolvableAtStart);
                Run("탐색: 도구 없으면 잠김, 엉뚱한 도구 거절, 도구는 안 사라짐", TestToolSpot);
                Run("탐색: 소라게는 3번 쫓아야 돌을 내놓음", TestDigSpot);
                Run("탐색: 꽝 오브젝트는 아무것도 안 나오고 목숨도 그대로", TestDecoySpot);
                Run("탐색: 다 찾은 곳은 비어 있음", TestEmptySpot);
                Run("1-1 정상 클리어 (돌+돌, 불씨, 장작, 모닥불)", Test_1_1_Clear);
                Run("1-1 함정: 코코넛+돌 → 목숨 하나 잃고 재료 되돌림", Test_1_1_CoconutTrap);
                Run("목숨 3개를 다 쓰면 실패, 체크포인트로 돌아가면 다시 3개", TestLives);
                Run("1-2 정상 클리어 + 모닥불·건조대는 안 사라짐", Test_1_2_Clear);
                Run("1-2 함정: 젖은 돛+모닥불 → 탄 돛 → 목숨 -1", Test_1_2_BurntSail);
                Run("1-3 정상 클리어", Test_1_3_Clear);
                Run("1-3 깨진 병 → 목숨 3개 소진 → 이어하기 2회 → 3번째 불가 → 체크포인트", Test_1_3_FailContinueCheckpoint);
                Run("1-3 조합표에 없는 조합 → 정체불명의 덩어리", Test_1_3_UnknownCombo);
                Run("1-3 바닷물 병+모닥불 → 소금(현실 고증) → 목숨 -1", Test_1_3_Salt);
                Run("1-3 물 뜨기·쏟기: 빈 병 ↔ 바닷물 병, 웅덩이 → 흙탕물", Test_1_3_Bottle);
                Run("1-3 흙탕물을 바로 끓이면 끓인 흙탕물 → 목숨 -1", Test_1_3_BoiledMud);
                Run("힌트만 따라가도 1-3(가져가기 단계 포함)을 깰 수 있음", TestHintFollow_1_3);
                Run("1-4 가방 5칸 제한", Test_1_4_BagLimit);
                Run("1-4 정상 클리어", Test_1_4_Clear);
                Run("1-11 정상 클리어 (큰 불 + 바다에 적신 야자잎)", Test_1_5_Clear);
                Run("1-11 함정: 작은 모닥불에 젖은 잎 → 가냘픈 연기 → 목숨 -1", Test_1_5_WeakSmoke);
                Run("1-5 낚시: 낚싯대·조개 바늘·미끼 → 물고기 → 구운 생선", Test_Fishing);
                Run("1-5 함정: 미끼를 구우면 구운 지렁이 → 목숨 -1", Test_FishingTrap);
                Run("1-6 새총: 끼룩이를 놀래켜 생선을 되찾고 씻어서 꼬치", Test_Slingshot);
                Run("1-6 긴 막대기 없이 맨손으로는 끼룩이에게 안 닿음", Test_SlingshotLocked);
                Run("1-7 작살로 게 잡아 굽기", Test_Spear);
                Run("1-5~1-7 만든 도구 스테이지: 힌트만 따라가도 클리어, 목숨 안 잃음", TestHintToolStages);
                Run("1-8 부싯돌로 진액 긁어 횃불 만들기", Test_Torch);
                Run("1-9 S·O·S를 각각 만들면 모래사장에 놓이고 자동으로 SOS 완성", Test_SOS);
                Run("1-9 함정: 자갈을 구우면 달군 자갈 → 목숨 -1", Test_SOSTrap);
                Run("1-10 덩굴 밧줄과 통나무 묶음으로 뗏목", Test_Raft);
                Run("무의미한 조합(모닥불+모닥불, 같은 물건 둘)은 아무 일도 없음", TestMeaningless);
                Run("생존수첩: 처음 만든 물건만 새로 등록", TestDiscovery);
                Run("골드: 해결 시 보상 지급", TestGold);
                Run("힌트: 다음 조합 안내가 정답 경로를 따라감", TestHintPlan);
                Run("평가: 끼룩이 3 / 2 / 1 기준", TestRating);
                Run("스테이지 잠금: 클리어하면 다음 스테이지가 열림", TestUnlock);
                Run("모든 스테이지에 운수 첫마디가 있음", TestIntroLines);
                Run("챕터 2: 모든 스테이지 시작 상태에서 해결 가능", Test_C2_Solvable);
                Run("챕터 2: 2-1~2-11 물건을 다 모은 뒤 힌트만 따라가도 클리어, 목숨 안 잃음", Test_C2_HintClear);
                Run("챕터 2: 함정 조합은 모두 목숨 -1 (실패작 표시)", Test_C2_Traps);
                Run("챕터 2: 2-5 실외기에 젖은 셔츠 → 마른 셔츠로 바로 해결", Test_C2_ShirtDryClears);
                Run("챕터 2: 2-6 끼룩이는 새우깡 접시가 있어야만 열쇠를 떨어뜨림", Test_C2_SeagullTool);
                Run("챕터 2: 챕터 1을 다 깨야 열리고, 진행은 챕터마다 따로 저장", Test_C2_ChapterUnlock);
            }
            catch (Exception e)
            {
                failed++;
                Line($"[중단] 테스트 준비 중 오류: {e.Message}");
                Line(e.StackTrace);
            }
            finally
            {
                Progress.InMemory = prevMemory;
            }

            Line("");
            Line($"결과: 통과 {passed} / 실패 {failed}");

            File.WriteAllText(ReportPath, report.ToString(), new UTF8Encoding(false));
            if (failed == 0) Debug.Log($"[Survive 테스트] 전부 통과 ({passed}개). 결과: {ReportPath}");
            else Debug.LogError($"[Survive 테스트] 실패 {failed}개. 결과: {ReportPath}");
        }

        static void Run(string name, Action test)
        {
            Progress.ResetMemory();
            try
            {
                test();
                passed++;
                Line($"[통과] {name}");
            }
            catch (TestFailure f)
            {
                failed++;
                Line($"[실패] {name}");
                Line($"       → {f.Message}");
            }
            catch (Exception e)
            {
                failed++;
                Line($"[오류] {name}");
                Line($"       → {e.GetType().Name}: {e.Message}");
                Line(e.StackTrace);
            }
        }

        static void Line(string s) => report.AppendLine(s);

        class TestFailure : Exception { public TestFailure(string m) : base(m) { } }

        static void Check(bool condition, string message)
        {
            if (!condition) throw new TestFailure(message);
        }

        // ───────── 데이터 ─────────

        static void LoadData()
        {
            // 데이터는 코드로 만드는 것이므로 매번 최신 설계로 다시 만든다
            Chapter1DataBuilder.BuildSilently();

            items = new Dictionary<string, ItemData>();
            foreach (var guid in AssetDatabase.FindAssets("t:ItemData", new[] { "Assets/Data" }))
            {
                var it = AssetDatabase.LoadAssetAtPath<ItemData>(AssetDatabase.GUIDToAssetPath(guid));
                if (it != null && !string.IsNullOrEmpty(it.id)) items[it.id] = it;
            }

            stages = new Dictionary<string, StageData>();
            foreach (var guid in AssetDatabase.FindAssets("t:StageData", new[] { "Assets/Data" }))
            {
                var st = AssetDatabase.LoadAssetAtPath<StageData>(AssetDatabase.GUIDToAssetPath(guid));
                if (st != null) stages[st.stageId] = st;
            }
        }

        static ItemData I(string id)
        {
            if (!items.TryGetValue(id, out var it)) throw new TestFailure($"아이템 '{id}'를 찾을 수 없음");
            return it;
        }

        static StageSession NewSession(string stageId)
        {
            if (!stages.TryGetValue(stageId, out var st)) throw new TestFailure($"스테이지 '{stageId}'를 찾을 수 없음");
            return new StageSession(st);
        }

        static ExploreSpot Spot(StageSession s, string spotId)
        {
            var sp = s.Stage.spots.FirstOrDefault(x => x.id == spotId);
            if (sp == null) throw new TestFailure($"{s.Stage.stageId}: 탐색 장소 '{spotId}'가 없음");
            return sp;
        }

        /// <summary>오브젝트를 조사해서 물건이 나올 때까지 탭한다 (파기는 여러 번). times번 물건을 찾는다.</summary>
        static void Search(StageSession s, string spotId, int times = 1, string tool = null)
        {
            var sp = Spot(s, spotId);
            for (int i = 0; i < times; i++)
            {
                SpotResult r;
                int guard = 0;
                do { r = s.Interact(sp, tool != null ? I(tool) : null); }
                while (r == SpotResult.Progress && ++guard < 20);
                Check(r == SpotResult.Found, $"{sp.label} 조사 {i + 1}번째: 예상 Found, 실제 {r}");
            }
        }

        /// <summary>가방의 물건을 탐색 오브젝트에 가져가서 바꾸기 (빈 병 → 웅덩이)</summary>
        static void Use(StageSession s, string spotId, string itemId, string expectedOutput)
        {
            var sp = Spot(s, spotId);
            var r = s.Interact(sp, I(itemId));
            Check(r == SpotResult.Changed, $"{I(itemId).displayName}을(를) {sp.label}에 가져갔는데 바뀌지 않음 ({r})");
            Check(s.Inventory.Count(I(expectedOutput)) > 0, $"{sp.label}에서 {I(expectedOutput).displayName}이(가) 생기지 않음");
        }

        static CraftResult Craft(StageSession s, string a, string b, CraftOutcome expected, string expectedResult = null)
        {
            var r = s.Craft(I(a), I(b));
            Check(r.outcome == expected,
                $"{I(a).displayName} + {I(b).displayName}: 예상 {expected}, 실제 {r.outcome}" +
                (r.result ? $" ({r.result.displayName})" : ""));
            if (expectedResult != null)
                Check(r.result == I(expectedResult),
                    $"{I(a).displayName} + {I(b).displayName}: 예상 결과 {I(expectedResult).displayName}, 실제 {(r.result ? r.result.displayName : "없음")}");
            return r;
        }

        // ───────── 테스트 ─────────

        static void TestData()
        {
            Check(stages.Keys.Count(k => k.StartsWith("1-")) == 11, $"챕터 1 스테이지가 11개여야 하는데 {stages.Keys.Count(k => k.StartsWith("1-"))}개");
            Check(stages.Keys.Count(k => k.StartsWith("2-")) == 11, $"챕터 2 스테이지가 11개여야 하는데 {stages.Keys.Count(k => k.StartsWith("2-"))}개");
            Check(items.Count >= 30, $"물건이 30개 이상이어야 하는데 {items.Count}개");
            Line($"       (물건 {items.Count}개)");
            foreach (var st in stages.Values)
            {
                Check(st.goal != null, $"{st.stageId}: 목표가 비어 있음");
                Check(st.recipeBook != null, $"{st.stageId}: 조합표가 비어 있음");
                Check(st.recipeBook.recipes.All(r => r != null && r.a && r.b && r.result),
                    $"{st.stageId}: 조합표에 빈 칸이 있는 레시피가 있음");
                Check(st.spots.Count >= 4, $"{st.stageId}: 탐색 장소가 4곳 이상이어야 함");
                foreach (var sp in st.spots)
                {
                    Check((sp.decoy || sp.finds.Count > 0 || sp.transforms.Count > 0) && sp.finds.All(f => f != null), $"{st.stageId}/{sp.id}: 찾을 물건도, 가져가 바꿀 것도 없음");
                    Check(sp.action != SpotAction.UseTool || sp.requiredTool != null, $"{st.stageId}/{sp.id}: 도구가 지정되지 않음");
                    Check(sp.action != SpotAction.UseTool || st.spots.Any(o => o.finds.Contains(sp.requiredTool)) || st.startItems.Any(x => x.item == sp.requiredTool)
                        || st.recipeBook.recipes.Any(r => r != null && r.result == sp.requiredTool),
                        $"{st.stageId}/{sp.id}: 필요한 도구({sp.requiredTool?.displayName})를 구할 곳이 없음");
                }
            }
        }

        static void TestAllStagesSolvableAtStart()
        {
            foreach (var id in new[] { "1-1", "1-2", "1-3", "1-4", "1-5", "1-6", "1-7", "1-8", "1-9", "1-10", "1-11" })
            {
                var s = NewSession(id);
                Check(s.CanReachGoal(),
                    $"{id}: 시작 상태에서 목표({s.Stage.goal.displayName})에 도달할 수 없음");
            }
        }

        static void TestToolSpot()
        {
            var s = NewSession("1-1");
            var palm = Spot(s, "palm");
            Check(s.Interact(palm) == SpotResult.NeedTool, "긴 막대기 없이 야자수를 조사했는데 잠기지 않음");
            Search(s, "twig");
            Check(s.Interact(palm, I("branch")) == SpotResult.WrongTool, "나뭇가지로 야자수를 털 수 있음 (긴 막대기여야 함)");
            Search(s, "wreck");
            Search(s, "palm", 1, "long_stick");
            Check(s.Inventory.Count(I("dry_leaf")) == 1, "야자수에서 마른 야자잎이 나오지 않음");
            Check(s.Inventory.Count(I("long_stick")) == 1, "긴 막대기가 쓰고 나서 사라짐");
        }

        static void TestDigSpot()
        {
            var s = NewSession("1-1");
            var crab = Spot(s, "crab");
            Check(s.Interact(crab) == SpotResult.Progress, "1번 쫓았는데 진행 상태가 아님");
            Check(s.Interact(crab) == SpotResult.Progress, "2번 쫓았는데 진행 상태가 아님");
            Check(s.Interact(crab) == SpotResult.Found, "3번 쫓았는데 돌이 나오지 않음");
            Check(s.Inventory.Count(I("stone")) == 1, "소라게 자리에서 돌이 나오지 않음");
        }

        static void TestDecoySpot()
        {
            var s = NewSession("1-1");
            int decoys = 0;
            foreach (var sp in s.Stage.spots)
            {
                if (!sp.decoy) continue;
                decoys++;
                Check(s.Interact(sp) == SpotResult.Empty, $"꽝 오브젝트({sp.label})에서 빈 결과가 아님");
                Check(!string.IsNullOrEmpty(sp.emptyMessage), $"꽝 오브젝트({sp.label})에 운수 한마디가 없음");
            }
            Check(decoys >= 5, $"1-1에 꽝 오브젝트가 5개 이상이어야 하는데 {decoys}개");
            Check(s.Inventory.UsedSlots == 0 && s.LivesLeft == StageSession.MaxLives, "꽝을 눌렀는데 가방이나 목숨이 바뀜");
        }

        static void TestEmptySpot()
        {
            var s = NewSession("1-1");
            Search(s, "nest");
            Check(s.Interact(Spot(s, "nest")) == SpotResult.Empty, "다 뒤진 둥지에서 또 물건이 나옴");
            Check(s.Inventory.Count(I("branch")) == 1, "둥지에서 나뭇가지 1개가 나와야 함");
        }

        static void Clear_1_1(StageSession s)
        {
            Search(s, "twig");
            Search(s, "nest");
            Search(s, "boot");
            Search(s, "crab");
            Search(s, "wreck");
            Search(s, "palm", 1, "long_stick");
            Craft(s, "stone", "stone", CraftOutcome.Success, "flint");
            Craft(s, "branch", "branch", CraftOutcome.Success, "firewood");
            Craft(s, "dry_leaf", "flint", CraftOutcome.Success, "ember");
            Check(!s.IsCleared, "불씨만 만들었는데 해결 처리됨");
            Craft(s, "ember", "firewood", CraftOutcome.Success, "campfire");
        }

        static void Test_1_1_Clear()
        {
            var s = NewSession("1-1");
            Clear_1_1(s);
            Check(s.IsCleared, "모닥불을 만들었는데 해결되지 않음");
        }

        static void Test_1_1_CoconutTrap()
        {
            var s = NewSession("1-1");
            Search(s, "wreck");
            Search(s, "palm", 2, "long_stick");
            Search(s, "boot");
            Check(s.Inventory.Count(I("coconut")) == 1, "야자수에서 코코넛이 나오지 않음");
            Craft(s, "coconut", "stone", CraftOutcome.FailureItem, "cracked_coconut");
            Check(!s.IsStuck, "목숨이 남았는데 바로 실패 판정이 남");
            Check(s.LivesLeft == StageSession.MaxLives - 1, $"목숨이 하나 줄어야 하는데 {s.LivesLeft}");
            Check(s.Inventory.Count(I("stone")) == 1 && s.Inventory.Count(I("coconut")) == 1, "목숨을 잃었는데 재료가 되돌아오지 않음");
            Check(s.Inventory.Count(I("cracked_coconut")) == 0, "되돌렸는데 실패작이 가방에 남아 있음");
        }

        /// <summary>막히는 조합을 목숨이 다할 때까지 반복하고, 마지막엔 실패 상태가 되는지 확인</summary>
        static void BurnAllLives(StageSession s, string a, string b, string failItem)
        {
            for (int i = 0; i < StageSession.MaxLives; i++)
            {
                Craft(s, a, b, CraftOutcome.FailureItem, failItem);
                Check(!s.IsStuck, $"목숨이 남았는데 실패 판정이 남 ({i + 1}번째)");
            }
            Check(s.LivesLeft == 0, $"목숨을 다 썼는데 {s.LivesLeft}개 남음");
            Craft(s, a, b, CraftOutcome.FailureItem, failItem);
            Check(s.IsStuck, "목숨이 없는데 실패 판정이 안 남");
        }

        static void TestLives()
        {
            var s = NewSession("1-1");
            Search(s, "wreck"); Search(s, "palm", 2, "long_stick"); Search(s, "boot");
            BurnAllLives(s, "coconut", "stone", "cracked_coconut");
            s.ReturnToCheckpoint();
            Check(s.LivesLeft == StageSession.MaxLives, "체크포인트로 돌아갔는데 목숨이 다시 차지 않음");
            Check(!s.IsStuck, "체크포인트 후에도 실패 상태");
        }

        static void Test_1_2_Clear()
        {
            var s = NewSession("1-2");
            Search(s, "boat");
            Search(s, "kite", 2);
            Search(s, "driftwood");
            Search(s, "water", 1, "long_stick");
            Craft(s, "branch", "rope", CraftOutcome.Success, "drying_rack");
            Craft(s, "wet_sail", "drying_rack", CraftOutcome.Success, "dry_cloth");
            Check(s.Inventory.Count(I("drying_rack")) == 1, "건조대(설치물)가 조합 후 사라짐");
            Check(s.Inventory.Count(I("campfire")) == 1, "모닥불(설치물)이 사라짐");
            Craft(s, "wet_sail", "drying_rack", CraftOutcome.Success, "dry_cloth");
            Craft(s, "dry_cloth", "dry_cloth", CraftOutcome.Success, "blanket");
            Check(s.IsCleared, "담요를 만들었는데 해결되지 않음");
        }

        static void Test_1_2_BurntSail()
        {
            var s = NewSession("1-2");
            Search(s, "boat");
            Craft(s, "wet_sail", "campfire", CraftOutcome.FailureItem, "burnt_sail");
            Check(!s.IsStuck && s.LivesLeft == StageSession.MaxLives - 1, "탄 돛 이후 목숨 하나로 막아야 함");
            Check(s.Inventory.Count(I("wet_sail")) == 1, "목숨을 잃었는데 젖은 돛이 돌아오지 않음");
        }

        static void Gather_1_3(StageSession s)
        {
            Search(s, "cooler");
            Search(s, "chair");
            Search(s, "scarecrow");
            Search(s, "hourglass");
        }

        static void Test_1_3_Clear()
        {
            var s = NewSession("1-3");
            Gather_1_3(s);
            Use(s, "tire", "empty_bottle", "muddy_water");
            Craft(s, "branch", "campfire", CraftOutcome.Success, "charcoal");
            Craft(s, "fine_sand", "charcoal", CraftOutcome.Success, "filter_layer");
            Craft(s, "filter_layer", "cloth_scrap", CraftOutcome.Success, "water_filter");
            Craft(s, "muddy_water", "water_filter", CraftOutcome.Success, "filtered_water");
            Check(!s.IsCleared, "걸러진 물만으로 해결 처리됨 (끓여야 함)");
            Craft(s, "filtered_water", "campfire", CraftOutcome.Success, "drinking_water");
            Check(s.IsCleared, "마실 물을 만들었는데 해결되지 않음");
        }

        static void Test_1_3_FailContinueCheckpoint()
        {
            var s = NewSession("1-3");
            Gather_1_3(s);
            Use(s, "shore", "empty_bottle", "seawater_bottle");
            BurnAllLives(s, "seawater_bottle", "campfire", "salt");

            Check(s.AdContinuesLeft == 2, $"처음 이어하기 횟수가 2여야 하는데 {s.AdContinuesLeft}");
            Check(s.ContinueWithAd(), "1번째 이어하기 실패");
            Check(!s.IsStuck, "이어하기 후에도 실패 상태");
            Check(s.Inventory.Count(I("seawater_bottle")) == 1, "이어하기 후 바닷물 병이 돌아오지 않음");

            Craft(s, "seawater_bottle", "campfire", CraftOutcome.FailureItem, "salt");
            Check(s.ContinueWithAd(), "2번째 이어하기 실패");
            Check(s.AdContinuesLeft == 0, $"이어하기 2번 후 남은 횟수가 0이어야 하는데 {s.AdContinuesLeft}");

            Craft(s, "seawater_bottle", "campfire", CraftOutcome.FailureItem, "salt");
            Check(!s.ContinueWithAd(), "이어하기를 3번째에도 쓸 수 있음 (최대 2번이어야 함)");
            Check(s.IsStuck, "이어하기 불가인데 실패 상태가 풀림");

            s.ReturnToCheckpoint();
            Check(!s.IsStuck, "체크포인트 복귀 후에도 실패 상태");
            Check(s.Inventory.Count(I("campfire")) == 1 && s.Inventory.Count(I("blanket")) == 1,
                "체크포인트 복귀 후 시작 아이템(모닥불, 담요)이 없음");
            Check(s.Inventory.Count(I("seawater_bottle")) == 0 && s.Inventory.Count(I("salt")) == 0,
                "체크포인트 복귀 후 이전 아이템이 남아 있음");
            Check(s.FoundCount(Spot(s, "cooler")) == 0 && s.FoundCount(Spot(s, "hourglass")) == 0,
                "체크포인트 복귀 후 탐색 장소가 원래대로 돌아오지 않음");
            Check(s.AdContinuesLeft == 0, "체크포인트 복귀로 이어하기 횟수가 초기화됨 (스테이지당 2번이어야 함)");
            Check(s.LivesLeft == StageSession.MaxLives, "체크포인트 복귀 후 목숨이 다시 차지 않음");
        }

        static void Test_1_3_UnknownCombo()
        {
            var s = NewSession("1-3");
            Craft(s, "blanket", "campfire", CraftOutcome.FailureItem, "strange_lump");
            Check(s.Inventory.Count(I("blanket")) == 0, "조합표에 없는 조합인데 재료가 사라지지 않음");
            Check(s.Inventory.Count(I("campfire")) == 1, "설치물(모닥불)이 사라짐");
            Check(!s.IsStuck && s.LivesLeft == StageSession.MaxLives, "담요는 1-3 목표에 필요 없는데 목숨이 줄거나 실패 판정이 남");
        }

        static void Test_1_3_Salt()
        {
            var s = NewSession("1-3");
            Gather_1_3(s);
            Use(s, "shore", "empty_bottle", "seawater_bottle");
            Craft(s, "seawater_bottle", "campfire", CraftOutcome.FailureItem, "salt");
            Check(!s.IsStuck && s.LivesLeft == StageSession.MaxLives - 1, "하나뿐인 병을 소금으로 날렸으니 목숨 하나로 막아야 함");
            Check(s.Inventory.Count(I("seawater_bottle")) == 1, "목숨을 잃었는데 바닷물 병이 돌아오지 않음");
        }

        static void Test_1_3_Bottle()
        {
            var s = NewSession("1-3");
            Search(s, "cooler");
            Use(s, "shore", "empty_bottle", "seawater_bottle");
            Check(s.Inventory.Count(I("empty_bottle")) == 0, "물을 떴는데 빈 병이 남아 있음");
            Use(s, "shore", "seawater_bottle", "empty_bottle");
            Use(s, "tire", "empty_bottle", "muddy_water");
            Check(s.Interact(Spot(s, "tire")) != SpotResult.Found, "빈손으로 웅덩이를 눌렀는데 물건이 나옴");
            Use(s, "shore", "muddy_water", "empty_bottle");
        }

        static void Test_1_3_BoiledMud()
        {
            var s = NewSession("1-3");
            Gather_1_3(s);
            Use(s, "tire", "empty_bottle", "muddy_water");
            Craft(s, "muddy_water", "campfire", CraftOutcome.FailureItem, "boiled_mud");
            Check(!s.IsStuck && s.LivesLeft == StageSession.MaxLives - 1, "흙탕물을 바로 끓였으면 목숨 하나로 막아야 함");
            Check(s.Inventory.Count(I("muddy_water")) == 1, "목숨을 잃었는데 흙탕물 병이 돌아오지 않음");
        }

        static void TestHintFollow_1_3()
        {
            var s = NewSession("1-3");
            Gather_1_3(s);
            for (int guard = 0; guard < 10 && !s.IsCleared; guard++)
            {
                var step = s.NextHintStep();
                Check(step != null, "해결 전에 힌트 단계가 사라짐");
                if (step.IsCraft)
                {
                    var r = s.Craft(step.recipe.a, step.recipe.b);
                    Check(r.outcome == CraftOutcome.Success, $"힌트대로 {step.recipe.a.displayName}+{step.recipe.b.displayName} 했는데 성공이 아님");
                }
                else FollowChange(s, step);
            }
            Check(s.IsCleared, "힌트만 따라갔는데 1-3이 해결되지 않음");
        }

        static void FollowChange(StageSession s, PlanStep step)
        {
            if (step.change.IsToolUse)
            {
                SpotResult r; int guard = 0;
                do { r = s.Interact(step.spot, step.change.input); } while (r == SpotResult.Progress && ++guard < 20);
                Check(r == SpotResult.Found, $"힌트대로 {step.change.input.displayName}을(를) {step.spot.label}에 썼는데 아무것도 안 나옴 ({r})");
            }
            else
            {
                var r = s.Interact(step.spot, step.change.input);
                Check(r == SpotResult.Changed, $"힌트대로 {step.change.input.displayName}을(를) {step.spot.label}에 가져갔는데 안 바뀜");
            }
        }

        /// <summary>만든 도구로 여는 오브젝트(바다·끼룩이·게)가 있는 스테이지도 힌트만 따라가면 깰 수 있어야 한다</summary>
        static void TestHintToolStages()
        {
            var gather = new Dictionary<string, string[]>
            {
                { "1-5", new[] { "ladder", "anchor", "sneaker", "bucket", "net" } },
                { "1-6", new[] { "snowman", "snowman", "dinghy", "towel", "bucket", "bucket", "bucket" } },
                { "1-7", new[] { "broom", "net", "nest", "newspaper" } },
            };
            foreach (var kv in gather)
            {
                var s = NewSession(kv.Key);
                foreach (var id in kv.Value) Search(s, id);
                for (int guard = 0; guard < 12 && !s.IsCleared; guard++)
                {
                    var step = s.NextHintStep();
                    Check(step != null, $"{kv.Key}: 해결 전에 힌트 단계가 사라짐");
                    if (step.IsCraft)
                    {
                        var r = s.Craft(step.recipe.a, step.recipe.b);
                        Check(r.outcome == CraftOutcome.Success, $"{kv.Key}: 힌트대로 {step.recipe.a.displayName}+{step.recipe.b.displayName} 했는데 {r.outcome}");
                    }
                    else FollowChange(s, step);
                }
                Check(s.IsCleared, $"{kv.Key}: 힌트만 따라갔는데 해결되지 않음");
                Check(s.LivesLost == 0, $"{kv.Key}: 정답대로 했는데 목숨을 잃음");
            }
        }


        // ───────── 챕터 2 ─────────

        static readonly string[] C2 = { "2-1", "2-2", "2-3", "2-4", "2-5", "2-6", "2-7", "2-8", "2-9", "2-10", "2-11" };

        static void Test_C2_Solvable()
        {
            foreach (var id in C2)
            {
                var s = NewSession(id);
                Check(s.CanReachGoal(), $"{id}: 시작 상태에서 목표({s.Stage.goal.displayName})에 도달할 수 없음");
                Check(s.Stage.background != null, $"{id}: 배경 그림이 없음");
            }
        }

        /// <summary>도구 없이 열리는 곳을 전부 뒤진 뒤 힌트대로 끝까지</summary>
        static StageSession C2Solve(string id)
        {
            var s = NewSession(id);
            foreach (var sp in s.Stage.spots)
            {
                if (sp.decoy || sp.action == SpotAction.UseTool) continue;
                for (int i = 0; i < sp.finds.Count; i++)
                {
                    SpotResult r; int guard = 0;
                    do { r = s.Interact(sp); } while (r == SpotResult.Progress && ++guard < 20);
                    Check(r == SpotResult.Found, $"{id}/{sp.id}: 예상 Found, 실제 {r}");
                }
            }
            for (int guard = 0; guard < 14 && !s.IsCleared; guard++)
            {
                var step = s.NextHintStep();
                Check(step != null, $"{id}: 해결 전에 힌트 단계가 사라짐");
                if (step.IsCraft)
                {
                    var r = s.Craft(step.recipe.a, step.recipe.b);
                    Check(r.outcome == CraftOutcome.Success, $"{id}: 힌트대로 {step.recipe.a.displayName}+{step.recipe.b.displayName} 했는데 {r.outcome}");
                }
                else FollowChange(s, step);
            }
            return s;
        }

        static void Test_C2_HintClear()
        {
            foreach (var id in C2)
            {
                var s = C2Solve(id);
                Check(s.IsCleared, $"{id}: 힌트만 따라갔는데 해결되지 않음");
                Check(s.LivesLost == 0, $"{id}: 정답대로 했는데 목숨을 잃음");
                Check(s.Rating == 3, $"{id}: 힌트 없이 정답이면 끼룩이 3마리여야 하는데 {s.Rating}");
            }
        }

        static void Test_C2_Traps()
        {
            int traps = 0;
            foreach (var id in C2)
            {
                var st = stages[id];
                foreach (var rec in st.recipeBook.recipes)
                {
                    if (rec == null || !rec.result.isFailure) continue;
                    traps++;
                    var s = NewSession(id);
                    // 재료를 직접 넣어 함정을 재현한다
                    if (!rec.a.isStructure || s.Inventory.Count(rec.a) == 0) s.Inventory.ForceAdd(rec.a);
                    if (!rec.b.isStructure || s.Inventory.Count(rec.b) == 0) s.Inventory.ForceAdd(rec.b);
                    var r = s.Craft(rec.a, rec.b);
                    Check(r.outcome == CraftOutcome.FailureItem, $"{id}: {rec.a.displayName}+{rec.b.displayName} → 실패작이 아님 ({r.outcome})");
                }
                Check(st.recipeBook.recipes.Any(r => r != null && r.result.isFailure), $"{id}: 함정 조합이 하나도 없음");
            }
            Line($"       (챕터 2 함정 {traps}개)");
        }

        static void Test_C2_ShirtDryClears()
        {
            var s = NewSession("2-5");
            Search(s, "broom"); Search(s, "hangers");
            Craft(s, "broom", "wire_hanger", CraftOutcome.Success, "hook_pole");
            Search(s, "shirt", 1, "hook_pole");
            Check(s.Inventory.Count(I("hook_pole")) == 1, "갈고리 장대가 쓰고 나서 사라짐");
            Use(s, "ac", "wet_shirt", "dry_shirt");
            Check(s.IsCleared, "마른 셔츠가 생겼는데 해결되지 않음");
        }

        static void Test_C2_SeagullTool()
        {
            var s = NewSession("2-6");
            var gull = Spot(s, "gull");
            Check(s.Interact(gull) == SpotResult.NeedTool, "맨손으로 끼룩이에게 다가갔는데 잠기지 않음");
            Search(s, "sofa"); Search(s, "grill");
            Check(s.Interact(gull, I("shrimp_chips")) == SpotResult.WrongTool, "봉지째 새우깡으로 열쇠를 받아냄 (접시에 담아야 함)");
            Craft(s, "shrimp_chips", "paper_plate", CraftOutcome.Success, "shrimp_bait");
            Search(s, "gull", 1, "shrimp_bait");
            Check(s.IsCleared, "열쇠가 떨어졌는데 해결되지 않음");
        }

        static void Test_C2_ChapterUnlock()
        {
            Progress.Chapter = 0;
            Progress.MarkCleared(0, 11);
            Check(Progress.UnlockedStage == 1, "챕터 1에서 1-2가 열리지 않음");
            Progress.Chapter = 1;
            Check(Progress.UnlockedStage == 0, "챕터 2 진행이 챕터 1과 섞임");
            Progress.MarkCleared(0, 11);
            Check(Progress.UnlockedStage == 1 && Progress.PendingUnlock == 1, "챕터 2에서 2-2가 열리지 않음");
            Progress.Chapter = 0;
            Check(Progress.UnlockedStage == 1, "챕터 2를 진행했더니 챕터 1 진행이 바뀜");
            var content = AssetDatabase.LoadAssetAtPath<GameContent>("Assets/Data/GameContent.asset");
            Check(content != null && content.chapters.Count >= 2, "GameContent에 챕터 2가 없음");
            Check(content.chapters[1].stages.Count == 11, "챕터 2 스테이지가 11개가 아님");
            Check(content.chapters[1].opening.Count > 0 && content.chapters[1].ending.Count > 0, "챕터 2 오프닝·엔딩 컷이 없음");
            Progress.Chapter = 0;
        }

        static void Test_1_4_BagLimit()
        {
            var s = NewSession("1-4");
            Check(s.Inventory.UsedSlots == 1, $"시작 가방 칸이 1(담요)이어야 하는데 {s.Inventory.UsedSlots}");
            Search(s, "flag");
            Search(s, "toyboat");
            Search(s, "hammock");
            Search(s, "palm", 2, "long_stick");
            Check(s.Inventory.UsedSlots == 5, $"가방 칸이 5여야 하는데 {s.Inventory.UsedSlots}");
            Check(s.Interact(Spot(s, "palm"), I("long_stick")) == SpotResult.BagFull, "가방이 꽉 찼는데 코코넛이 들어감");
            Check(!s.IsStuck, "가방이 꽉 찬 것만으로 실패 판정이 남");
        }

        static void Test_1_4_Clear()
        {
            var s = NewSession("1-4");
            Search(s, "flag");
            Search(s, "toyboat");
            Search(s, "hammock");
            Search(s, "palm", 2, "long_stick");
            Craft(s, "branch", "rope", CraftOutcome.Success, "frame");
            Craft(s, "palm_leaf", "palm_leaf", CraftOutcome.Success, "leaf_bundle");
            Craft(s, "frame", "leaf_bundle", CraftOutcome.Success, "shelter");
            Check(s.IsCleared, "오두막을 만들었는데 해결되지 않음");
        }

        static void Test_1_5_Clear()
        {
            var s = NewSession("1-11");
            Search(s, "hut");
            Search(s, "palm", 1, "long_stick");
            Search(s, "rack", 2);
            Use(s, "shore", "palm_leaf", "wet_palm_leaf");
            Craft(s, "branch", "branch", CraftOutcome.Success, "firewood");
            Craft(s, "firewood", "campfire", CraftOutcome.Success, "big_fire");
            Craft(s, "wet_palm_leaf", "big_fire", CraftOutcome.Success, "smoke_signal");
            Check(s.IsCleared, "연기 신호를 만들었는데 해결되지 않음");
        }

        static void Test_1_5_WeakSmoke()
        {
            var s = NewSession("1-11");
            Search(s, "hut");
            Search(s, "palm", 1, "long_stick");
            Use(s, "shore", "palm_leaf", "wet_palm_leaf");
            Craft(s, "wet_palm_leaf", "campfire", CraftOutcome.FailureItem, "weak_smoke");
            Check(!s.IsStuck && s.LivesLeft == StageSession.MaxLives - 1, "가냘픈 연기 이후 목숨 하나로 막아야 함");
            Check(s.Inventory.Count(I("wet_palm_leaf")) == 1, "목숨을 잃었는데 젖은 야자잎이 돌아오지 않음");
        }

        static void TestDiscovery()
        {
            bool newFound = false;
            var s = NewSession("1-1");
            s.Crafted += (item, first) => newFound = first;
            Search(s, "twig"); Search(s, "nest");
            Craft(s, "branch", "branch", CraftOutcome.Success, "firewood");
            Check(newFound, "장작을 처음 만들었는데 새로 등록으로 표시되지 않음");

            var s2 = NewSession("1-1");
            s2.Crafted += (item, first) => newFound = first;
            Search(s2, "twig"); Search(s2, "nest");
            Craft(s2, "branch", "branch", CraftOutcome.Success, "firewood");
            Check(!newFound, "장작을 두 번째 만들었는데 또 새로 등록으로 표시됨");
        }

        static void TestGold()
        {
            int before = Progress.Gold;
            var s = NewSession("1-1");
            Clear_1_1(s);
            Check(Progress.Gold == before + stages["1-1"].goldReward,
                $"1-1 해결 후 골드가 {stages["1-1"].goldReward} 늘어야 하는데 {Progress.Gold - before} 늘어남");
        }

        static void TestHintPlan()
        {
            var s = NewSession("1-1");
            var r = s.NextHintStep();
            Check(r != null, "1-1 시작 때 힌트 조합이 없음");
            // 따라가 보며 매번 힌트 조합을 할 수 있으면 그대로 만들어 끝까지 가는지
            Search(s, "twig"); Search(s, "nest"); Search(s, "boot"); Search(s, "crab"); Search(s, "wreck"); Search(s, "palm", 1, "long_stick");
            for (int guard = 0; guard < 8 && !s.IsCleared; guard++)
            {
                var step = s.NextHintStep();
                Check(step != null && step.IsCraft, "해결 전에 힌트 조합이 사라짐");
                var next = step.recipe;
                Check(Crafting.HasIngredients(s.Inventory, next.a, next.b), $"재료를 다 모았는데 힌트 조합({next.a.displayName}+{next.b.displayName})을 바로 할 수 없음");
                var res = s.Craft(next.a, next.b);
                Check(res.outcome == CraftOutcome.Success, "힌트대로 했는데 성공이 아님");
            }
            Check(s.IsCleared, "힌트만 따라갔는데 해결되지 않음");
            Check(s.NextHintStep() == null, "해결 후에도 힌트 조합이 남아 있음");
            var s2 = NewSession("1-1");
            Check(s2.SpotWith(I("dry_leaf"))?.id == "palm", "마른 야자잎을 찾을 곳이 야자수로 나오지 않음");
        }

        static void TestRating()
        {
            var a = NewSession("1-1"); Clear_1_1(a);
            Check(a.Rating == 3, $"깔끔하게 깼는데 평가가 3이 아님 ({a.Rating})");

            var b = NewSession("1-1"); b.PaidHintsUsed = 1; Clear_1_1(b);
            Check(b.Rating == 2, $"유료 힌트를 썼는데 평가가 2가 아님 ({b.Rating})");

            var c = NewSession("1-1");
            Search(c, "wreck"); Search(c, "palm", 2, "long_stick"); Search(c, "boot");
            BurnAllLives(c, "coconut", "stone", "cracked_coconut");
            Check(c.ContinueWithAd(), "이어하기 실패");
            Search(c, "twig"); Search(c, "nest"); Search(c, "crab");
            Craft(c, "stone", "stone", CraftOutcome.Success, "flint");
            Craft(c, "branch", "branch", CraftOutcome.Success, "firewood");
            Craft(c, "dry_leaf", "flint", CraftOutcome.Success, "ember");
            Craft(c, "ember", "firewood", CraftOutcome.Success, "campfire");
            Check(c.Rating == 1, $"이어하기를 썼는데 평가가 1이 아님 ({c.Rating})");

            var d = NewSession("1-1");
            Search(d, "wreck"); Search(d, "palm", 2, "long_stick"); Search(d, "boot");
            Craft(d, "coconut", "stone", CraftOutcome.FailureItem, "cracked_coconut"); // 목숨 -1, 되돌림
            Search(d, "twig"); Search(d, "nest"); Search(d, "crab");
            Craft(d, "stone", "stone", CraftOutcome.Success, "flint");
            Craft(d, "branch", "branch", CraftOutcome.Success, "firewood");
            Craft(d, "dry_leaf", "flint", CraftOutcome.Success, "ember");
            Craft(d, "ember", "firewood", CraftOutcome.Success, "campfire");
            Check(d.Rating == 2, $"목숨을 하나 잃었는데 평가가 2가 아님 ({d.Rating})");
        }

        static void TestUnlock()
        {
            Check(Progress.UnlockedStage == 0, "처음에 첫 스테이지만 열려 있어야 함");
            Progress.MarkCleared(0, 5);
            Check(Progress.UnlockedStage == 1 && Progress.PendingUnlock == 1, "1-1 클리어 후 1-2가 열리고 자물쇠 연출이 예약돼야 함");
            Progress.PendingUnlock = -1;
            Progress.MarkCleared(0, 5);
            Check(Progress.PendingUnlock == -1, "이미 연 스테이지를 다시 깼는데 자물쇠 연출이 또 예약됨");
            Progress.MarkCleared(4, 5);
            Check(Progress.UnlockedStage == 1, "마지막 스테이지 클리어가 잠금 상태를 망가뜨림");
            Check(Progress.SetRating("1-1", 2) && !Progress.SetRating("1-1", 1) && Progress.GetRating("1-1") == 2, "평가는 더 높을 때만 기록돼야 함");
        }

        static void TestIntroLines()
        {
            foreach (var st in stages.Values)
                Check(!string.IsNullOrEmpty(st.introLine), $"{st.stageId}: 운수 첫마디가 비어 있음");
        }

        static void Test_Fishing()
        {
            var s = NewSession("1-5");
            Search(s, "ladder"); Search(s, "anchor"); Search(s, "sneaker"); Search(s, "bucket"); Search(s, "net");
            Check(s.Interact(Spot(s, "sea")) == SpotResult.NeedTool, "맨손으로 바다에서 물고기를 잡을 수 있음");
            Craft(s, "long_stick", "rope", CraftOutcome.Success, "fishing_rod");
            Craft(s, "shell", "stone", CraftOutcome.Success, "shell_hook");
            Craft(s, "fishing_rod", "shell_hook", CraftOutcome.Success, "hook_rod");
            Check(s.Interact(Spot(s, "sea"), I("hook_rod")) == SpotResult.WrongTool, "미끼 없는 낚싯대로 물고기가 잡힘");
            Craft(s, "hook_rod", "bait", CraftOutcome.Success, "bait_rod");
            Search(s, "sea", 1, "bait_rod");
            Check(s.Inventory.Count(I("bait_rod")) == 1, "낚싯대가 쓰고 나서 사라짐");
            Craft(s, "fish", "campfire", CraftOutcome.Success, "grilled_fish");
            Check(s.IsCleared, "구운 생선을 만들었는데 해결되지 않음");
        }

        static void Test_FishingTrap()
        {
            var s = NewSession("1-5");
            Search(s, "sneaker");
            Craft(s, "bait", "campfire", CraftOutcome.FailureItem, "grilled_worm");
            Check(!s.IsStuck && s.LivesLeft == StageSession.MaxLives - 1, "미끼를 구웠으면 목숨 하나로 막아야 함");
            Check(s.Inventory.Count(I("bait")) == 1, "목숨을 잃었는데 미끼가 돌아오지 않음");
        }

        static void Test_Slingshot()
        {
            var s = NewSession("1-6");
            Search(s, "snowman", 2); Search(s, "dinghy"); Search(s, "towel"); Search(s, "bucket", 3);
            Craft(s, "stone", "stone", CraftOutcome.Success, "flint");
            Craft(s, "rubber_tube", "flint", CraftOutcome.Success, "rubber_band");
            Craft(s, "y_branch", "rubber_band", CraftOutcome.Success, "slingshot_frame");
            Craft(s, "slingshot_frame", "cloth_scrap", CraftOutcome.Success, "slingshot");
            Check(s.Interact(Spot(s, "seagull"), I("slingshot")) == SpotResult.WrongTool, "돌 없는 새총으로 끼룩이를 쫓았음");
            Craft(s, "slingshot", "stone", CraftOutcome.Success, "loaded_slingshot");
            Search(s, "seagull", 1, "loaded_slingshot");
            Check(s.Inventory.Count(I("dusty_fish")) == 1, "끼룩이가 생선을 떨어뜨리지 않음");
            Use(s, "shore", "dusty_fish", "washed_fish");
            Craft(s, "washed_fish", "branch", CraftOutcome.Success, "fish_skewer");
            Check(s.IsCleared, "생선 꼬치를 만들었는데 해결되지 않음");
        }

        static void Test_SlingshotLocked()
        {
            var s = NewSession("1-6");
            Check(s.Interact(Spot(s, "seagull")) == SpotResult.NeedTool, "맨손으로 끼룩이에게서 생선을 되찾을 수 있음");
            Search(s, "snowman");
            Check(s.Interact(Spot(s, "seagull"), I("y_branch")) == SpotResult.WrongTool, "Y자 가지만으로 생선을 되찾을 수 있음");
        }

        static void Test_Spear()
        {
            var s = NewSession("1-7");
            Search(s, "broom"); Search(s, "net"); Search(s, "nest"); Search(s, "newspaper");
            Craft(s, "stone", "stone", CraftOutcome.Success, "flint");
            Check(s.Interact(Spot(s, "crab"), I("long_stick")) == SpotResult.WrongTool, "뾰족하지 않은 막대로 게가 잡힘");
            Craft(s, "long_stick", "flint", CraftOutcome.Success, "tipped_stick");
            Craft(s, "tipped_stick", "rope", CraftOutcome.Success, "spear");
            Search(s, "crab", 1, "spear");
            Craft(s, "crab", "campfire", CraftOutcome.Success, "grilled_crab");
            Check(s.IsCleared, "게 구이를 만들었는데 해결되지 않음");
        }

        static void Test_Torch()
        {
            var s = NewSession("1-8");
            Search(s, "socks"); Search(s, "fence"); Search(s, "cairn", 2);
            Check(s.Interact(Spot(s, "tree")) == SpotResult.NeedTool, "맨손으로 진액을 얻을 수 있음");
            Craft(s, "stone", "stone", CraftOutcome.Success, "flint");
            Search(s, "tree", 1, "flint");
            Craft(s, "cloth_scrap", "resin", CraftOutcome.Success, "torch_head");
            Craft(s, "long_stick", "torch_head", CraftOutcome.Success, "torch");
            Craft(s, "torch", "campfire", CraftOutcome.Success, "lit_torch");
            Check(s.IsCleared, "횃불을 만들었는데 해결되지 않음");
        }

        static void Test_SOS()
        {
            var s = NewSession("1-9");
            Search(s, "stepping", 2); Search(s, "clam", 2); Search(s, "hut"); Search(s, "buoy");
            Craft(s, "pebble", "pebble", CraftOutcome.Success, "letter_s");
            Craft(s, "log", "rope", CraftOutcome.Success, "letter_o");
            Check(!s.IsCleared, "S 하나와 O만으로 해결됨");
            Craft(s, "letter_s", "letter_o", CraftOutcome.NoReaction);
            Craft(s, "pebble", "pebble", CraftOutcome.Success, "letter_s");
            Check(s.IsCleared, "S 두 개와 O를 다 만들었는데 SOS가 완성되지 않음");
            Check(s.LivesLost == 0, "SOS 정답대로 했는데 목숨을 잃음");
        }

        static void Test_SOSTrap()
        {
            var s = NewSession("1-9");
            Search(s, "stepping", 2);
            Craft(s, "pebble", "campfire", CraftOutcome.FailureItem, "hot_pebble");
            Check(!s.IsStuck && s.LivesLeft == StageSession.MaxLives - 1, "자갈을 구웠으면(자갈 4개가 다 필요) 목숨 하나로 막아야 함");
        }

        static void Test_Raft()
        {
            var s = NewSession("1-10");
            Search(s, "dock", 3); Search(s, "picnic", 3); Search(s, "flagpole"); Search(s, "ladder");
            Craft(s, "stone", "stone", CraftOutcome.Success, "flint");
            Search(s, "vines", 2, "flint");
            Craft(s, "vine", "vine", CraftOutcome.Success, "vine_rope");
            Craft(s, "log", "rope", CraftOutcome.Success, "log_bundle");
            Craft(s, "log", "vine_rope", CraftOutcome.Success, "log_bundle");
            Craft(s, "log_bundle", "log_bundle", CraftOutcome.Success, "raft_base");
            Craft(s, "long_stick", "dry_cloth", CraftOutcome.Success, "mast");
            Craft(s, "raft_base", "mast", CraftOutcome.Success, "raft");
            Check(s.IsCleared, "뗏목을 만들었는데 해결되지 않음");
        }

        static void TestMeaningless()
        {
            var s = NewSession("1-2");
            Craft(s, "campfire", "campfire", CraftOutcome.NoReaction);
            Check(s.Inventory.Count(I("campfire")) == 1 && s.LivesLeft == StageSession.MaxLives, "모닥불+모닥불 뒤에 뭔가 바뀜");
            Search(s, "boat");
            s.Inventory.ForceAdd(I("wet_sail"));
            Craft(s, "wet_sail", "wet_sail", CraftOutcome.NoReaction);
            Check(s.Inventory.Count(I("wet_sail")) == 2, "같은 물건 둘(조합표에 없음)을 붙였는데 재료가 사라짐");
            var t = NewSession("1-1");
            Search(t, "twig"); Search(t, "nest");
            Craft(t, "branch", "branch", CraftOutcome.Success, "firewood"); // 조합표에 있는 같은 물건 둘은 정상
        }
    }
}

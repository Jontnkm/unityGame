using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Survive.EditorTools
{
    /// <summary>
    /// 상단 메뉴 Survive → 챕터 1 데이터 만들기.
    /// 시나리오 콘티의 챕터 1(무인도) 물건, 조합표, 스테이지 1-1 ~ 1-5를 에셋으로 만든다.
    /// 여러 번 실행해도 기존 에셋을 덮어쓰기만 하니 안전하다.
    /// (인스펙터에서 직접 고친 값도 덮어쓰니, 데이터를 손으로 다듬기 시작한 뒤에는 실행하지 마세요.)
    /// </summary>
    public static partial class Chapter1DataBuilder
    {
        const string Root1 = "Assets/Data/Chapter1";
        /// <summary>지금 만드는 챕터의 데이터 폴더 (물건·조합 에셋 경로에 쓰임)</summary>
        static string Root = Root1;

        [MenuItem("Survive/챕터 1 데이터 만들기")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("챕터 1 데이터", "▶ 재생을 먼저 정지한 뒤에 다시 눌러주세요.\n(재생 중에는 씬을 만들 수 없어요)", "확인");
                return;
            }
            BuildInternal(true);
        }

        /// <summary>자동 테스트용: 대화상자와 씬 수정 없이 데이터만 만든다.</summary>
        public static void BuildSilently() => BuildInternal(false);

        /// <summary>신호 파일용: 대화상자 없이 데이터를 만들고 Game 씬을 만들어 연다. 열린 씬은 자동 저장.</summary>
        public static void SetupGameSceneSilently()
        {
            BuildInternal(false);
            var content = AssetDatabase.LoadAssetAtPath<GameContent>("Assets/Data/GameContent.asset");
            if (content == null) throw new System.Exception("GameContent를 만들지 못했어요.");
            SetupGameScene(content, false);
        }

        static void BuildInternal(bool interactive)
        {
            Root = Root1;
            touched.Clear();
            EnsureFolder("Assets", "Data");
            EnsureFolder("Assets/Data", "Chapter1");
            EnsureFolder(Root, "Items");
            EnsureFolder(Root, "Recipes");
            EnsureFolder(Root, "Stages");

            // ───────── 물건 ─────────
            // 1-1 추위
            var branch = Item("branch", "나뭇가지", "마른 나뭇가지. 두 개면 뭔가 할 수 있을 것 같다.");
            var stone = Item("stone", "돌", "평범한 돌. 단단하다. 다른 돌이랑 부딪히면...?");
            var flint = Item("flint", "부싯돌", "돌끼리 부딪혀 날을 세운 돌. 불꽃이 튄다.");
            var firewood = Item("firewood", "장작", "나뭇가지를 엮어 만든 장작. 불씨만 있으면 된다.");
            var longStick = Item("long_stick", "긴 막대기", "난파 잔해에 끼어 있던 긴 막대기. 높은 곳이나 먼 곳에 닿는다. 장면의 높은 곳에 끌어다 대 보세요.", tool: true);
            var dryLeaf = Item("dry_leaf", "마른 야자잎", "바싹 마른 잎. 불이 아주 잘 붙을 것 같다.");
            var coconut = Item("coconut", "코코넛", "단단한 코코넛. 지금은 별 쓸모가 없어 보인다.");
            var ember = Item("ember", "불씨", "마른 잎에 옮겨 붙은 작은 불씨. 빨리 뭔가에 옮겨야 한다!");
            var campfire = Item("campfire", "모닥불", "따뜻하다. 뭔가를 말리거나 끓일 수 있을 것 같다.", structure: true);
            // 1-2 젖은 옷
            var wetSail = Item("wet_sail", "젖은 돛", "찢어진 돛 조각. 흠뻑 젖어 있다. 이대로는 못 쓴다.");
            var rope = Item("rope", "밧줄", "나무 상자 속에 있던 밧줄. 뭔가를 묶을 수 있다.");
            var dryingRack = Item("drying_rack", "건조대", "나뭇가지에 밧줄을 맨 건조대. 모닥불 옆에 세웠다.", structure: true);
            var dryCloth = Item("dry_cloth", "마른 천", "바짝 마른 돛 조각. 한 장 더 있으면 좋겠다.");
            var blanket = Item("blanket", "담요", "돛으로 만든 담요. 삼각김밥 같지만 따뜻하다.");
            // 1-3 마실 물 (바닷물은 끓여도 소금만 남는다 → 고인 빗물을 걸러서 끓인다)
            var emptyBottle = Item("empty_bottle", "빈 병", "모래 속에서 파낸 병. 편지는 없다. 뭔가를 담아 올 수 있다.");
            var seawaterBottle = Item("seawater_bottle", "바닷물 병", "바닷물을 담은 병. 짜다. 끓이면... 소금만 남겠지?");
            var muddyWater = Item("muddy_water", "흙탕물 병", "바위 틈에 고인 빗물. 짜진 않지만 흙투성이다.");
            var fineSand = Item("fine_sand", "고운 모래", "물가에서 퍼 온 고운 모래. 물을 거르는 데 쓴다던데.");
            var charcoal = Item("charcoal", "숯", "나뭇가지를 모닥불에 태워 만든 숯. 냄새와 찌꺼기를 잡아준다.");
            var clothScrap = Item("cloth_scrap", "천 조각", "나무에 걸려 있던 천 조각. 거름망으로 딱이다.");
            var filterLayer = Item("filter_layer", "모래숯 층", "고운 모래와 숯을 켜켜이 쌓았다. 받쳐줄 게 필요하다.");
            var waterFilter = Item("water_filter", "여과기", "천 위에 모래와 숯을 쌓은 여과기. 흙탕물을 부어보자.", structure: true);
            var filteredWater = Item("filtered_water", "걸러진 물", "맑아졌다! 하지만 세균이 있을지도. 한 번 끓이자.");
            var drinkingWater = Item("drinking_water", "마실 물", "걸러서 끓인 물. 세상에서 제일 맛있다.");
            // 1-4 쉼터
            var palmLeaf = Item("palm_leaf", "야자잎", "넓고 싱싱한 야자잎. 비를 막을 수 있을 것 같다.");
            var frame = Item("frame", "뼈대", "나뭇가지를 밧줄로 묶은 뼈대.");
            var leafBundle = Item("leaf_bundle", "야자잎 묶음", "야자잎을 겹쳐 묶었다. 지붕으로 쓰기 좋다.");
            var shelter = Item("shelter", "오두막", "서울 원룸보다 넓다. 지붕엔 갈매기가 산다.", structure: true);
            // 1-5 구조 신호
            var wetPalmLeaf = Item("wet_palm_leaf", "젖은 야자잎", "젖어서 불이 잘 안 붙는다. 대신 태우면 연기가 많이 날 것 같다.");
            var seaweed = Item("seaweed", "해초", "미끈미끈한 해초. 냄새가 고향 바다 같다.");
            var bigFire = Item("big_fire", "큰 불", "장작을 더 넣어 키운 불. 이 정도면 멀리서도 보이겠지?", structure: true);
            var smokeSignal = Item("smoke_signal", "연기 신호", "하늘로 솟는 하얀 연기 기둥.");

            // 1-5 배고픔 (낚시)
            var bait = Item("bait", "갯지렁이", "꿈틀꿈틀. 물고기가 좋아한다. 나는 싫다.");
            var shellItem = Item("shell", "조개껍데기", "단단한 조개껍데기. 돌에 갈면 뾰족해질 것 같다.");
            var shellHook = Item("shell_hook", "조개 바늘", "조개를 갈아 만든 낚싯바늘. 생각보다 날카롭다.");
            var fishingRod = Item("fishing_rod", "낚싯대", "막대에 밧줄을 매달았다. 바늘이 없다.");
            var hookRod = Item("hook_rod", "바늘 낚싯대", "바늘까지 달았다. 이제 미끼만 있으면...");
            var baitRod = Item("bait_rod", "미끼 낚싯대", "미끼까지 단 완성품. 바다에 끌어다 써보자.", tool: true);
            var fish = Item("fish", "물고기", "펄떡펄떡. 날로 먹을 용기는 없다.");
            var grilledFish = Item("grilled_fish", "구운 생선", "노릇노릇. 생애 최고의 아침 식사.");
            // 1-6 끼룩이의 습격 (새총)
            var yBranch = Item("y_branch", "Y자 가지", "갈라진 나뭇가지. 뭔가를 튕기기 좋은 모양이다.");
            var rubberTube = Item("rubber_tube", "고무 튜브 조각", "찢어진 구명 튜브. 쭉쭉 늘어난다.");
            var rubberBand = Item("rubber_band", "고무줄", "튜브를 길게 잘랐다. 탄력이 대단하다.");
            var slingshotFrame = Item("slingshot_frame", "새총 틀", "가지에 고무줄을 맸다. 돌을 감쌀 데가 없다.");
            var slingshot = Item("slingshot", "새총", "완성된 새총. 그런데 쏠 게 없다. 돌을 끼워야지.");
            var loadedSlingshot = Item("loaded_slingshot", "돌 끼운 새총", "돌까지 끼웠다. 겁만 주는 용도입니다. 진짜로.", tool: true);
            var dustyFish = Item("dusty_fish", "모래 묻은 생선", "끼룩이가 떨어뜨린 생선. 모래 범벅이다.");
            var washedFish = Item("washed_fish", "씻은 생선", "바닷물에 헹궜다. 간도 딱 맞다.");
            var fishSkewer = Item("fish_skewer", "생선 꼬치", "되찾은 생선을 꼬치에 끼웠다. 승리의 맛.");
            // 1-7 작살 사냥
            var tippedStick = Item("tipped_stick", "날 붙인 막대", "막대 끝에 부싯돌을 올렸다. 흔들흔들, 묶어야 한다.");
            var spear = Item("spear", "작살", "날을 단단히 묶은 작살. 바위 틈에 써보자.", tool: true);
            var crab = Item("crab", "게", "커다란 게. 아직도 집게발을 휘두른다.");
            var grilledCrab = Item("grilled_crab", "게 구이", "껍데기까지 빨갛게 익었다. 물린 손가락이 아물 맛.");
            // 1-8 밤의 불청객 (횃불)
            var resin = Item("resin", "나무 진액", "끈적한 호박색 진액. 불이 잘 붙는다.");
            var torchHead = Item("torch_head", "진액 바른 천", "천에 진액을 듬뿍 먹였다. 오래 탈 것 같다.");
            var torch = Item("torch", "횃불 막대", "막대 끝에 진액 천을 감았다. 불만 붙이면 된다.");
            var litTorch = Item("lit_torch", "횃불", "활활 타오르는 횃불. 게들아 덤벼라.");
            // 1-9 하늘에 SOS
            var pebble = Item("pebble", "자갈", "동글동글한 자갈. 많이 모으면 글씨도 쓸 수 있겠다.");
            var letterS = Item("letter_s", "자갈 S", "자갈로 만든 S. 삐뚤빼뚤하다.", structure: true);
            var log = Item("log", "통나무", "묵직한 통나무. 물에 잘 뜬다.");
            var letterO = Item("letter_o", "통나무 O", "통나무를 동그랗게 놓고 밧줄로 묶었다.", structure: true);
            var sosSign = Item("sos_sign", "SOS 표시", "하늘에서도 보이는 커다란 SOS.");
            // 1-10 뗏목
            var vine = Item("vine", "덩굴", "질긴 덩굴. 꼬면 밧줄이 될 것 같다.");
            var vineRope = Item("vine_rope", "덩굴 밧줄", "덩굴을 꼬아 만든 밧줄. 진짜 밧줄 못지않다.");
            var logBundle = Item("log_bundle", "통나무 묶음", "통나무에 끈을 감아 묶었다.");
            var raftBase = Item("raft_base", "뗏목 바닥", "통나무 묶음 두 개를 이었다. 물에 뜬다!");
            var mast = Item("mast", "돛대", "막대에 천을 달았다. 바람을 받을 수 있다.");
            var raft = Item("raft", "뗏목", "완성된 뗏목. ...정말 괜찮겠지?");

            // 실패작
            var grilledWorm = Item("grilled_worm", "구운 지렁이", "...먹을까 잠깐 고민했다. 진짜 잠깐.", failure: true);
            var meltedRubber = Item("melted_rubber", "녹은 고무", "불에 대니 녹아버렸다. 냄새가... 끔찍하다.", failure: true);
            var crushedCrab = Item("crushed_crab", "박살 난 게", "작살로 마구 찔렀더니 먹을 데가 없다.", failure: true);
            var burntRope = Item("burnt_rope", "탄 밧줄", "밧줄이 타버렸다. 이제 아무것도 못 묶는다.", failure: true);
            var burntCloth = Item("burnt_cloth", "타버린 천", "불에 대자마자 재가 됐다.", failure: true);
            var flaredResin = Item("flared_resin", "확 타버린 진액", "확 타올랐다가 끝. 눈썹이 조금 그을렸다.", failure: true);
            var burntLog = Item("burnt_log", "탄 통나무", "통나무가 숯이 됐다. 아깝다.", failure: true);
            var hotPebble = Item("hot_pebble", "달군 자갈", "...왜 구웠지. 뜨거워서 만질 수도 없다.", failure: true);
            var crackedCoconut = Item("cracked_coconut", "깨진 코코넛", "돌로 깼더니 물이 다 쏟아졌다. 돌도 같이 깨졌다.", failure: true);
            var burntSail = Item("burnt_sail", "탄 돛", "불에 바로 갖다 댔더니 구멍이 숭숭. 말리는 거랑 굽는 건 다르다.", failure: true);
            var wetFlag = Item("wet_flag", "젖은 깃발", "항복하라는 뜻인가.", failure: true);
            var soggyLump = Item("soggy_lump", "축축한 덩어리", "뭔지 모르겠다. 축축하다.", failure: true);
            var brokenBottle = Item("broken_bottle", "깨진 병", "왜 깨뜨렸지, 나.", failure: true);
            var salt = Item("salt", "소금", "바닷물을 끓였더니 물은 날아가고 소금만 남았다. 이게 현실이다.", failure: true);
            var boiledMud = Item("boiled_mud", "끓인 흙탕물", "끓였더니 흙맛 수프가 됐다. 먼저 걸러야 한다.", failure: true);
            var burntLeaf = Item("burnt_leaf", "타버린 잎", "확 타고 끝났다. 연기는 거의 안 났다.", failure: true);
            var grilledSeaweed = Item("grilled_seaweed", "구운 해초", "맛있다. 밥만 있으면 완벽하다. 하지만 지금은 아니다.", failure: true);
            var weakSmoke = Item("weak_smoke", "가냘픈 연기", "모락모락... 배에서는 절대 안 보이겠다. 불이 더 커야 한다.", failure: true);
            var strangeLump = Item("strange_lump", "정체불명의 덩어리", "조합표에 없는 조합을 하면 나온다.", failure: true);

            // ───────── 조합표 ─────────
            recipeIds.Clear();
            var recipes = new List<RecipeData>
            {
                // 1-1 추위: 돌+돌=부싯돌, 나뭇가지+나뭇가지=장작, 마른 잎+부싯돌=불씨, 불씨+장작=모닥불
                Recipe("flint", stone, stone, flint),
                Recipe("firewood", branch, branch, firewood),
                Recipe("ember", dryLeaf, flint, ember),
                Recipe("campfire", ember, firewood, campfire),
                Recipe("fail_cracked_coconut", coconut, stone, crackedCoconut),
                // 1-2 젖은 옷: 나뭇가지+밧줄=건조대, 젖은 돛+건조대=마른 천, 마른 천+마른 천=담요
                Recipe("drying_rack", branch, rope, dryingRack),
                Recipe("dry_cloth", wetSail, dryingRack, dryCloth),
                Recipe("blanket", dryCloth, dryCloth, blanket),
                Recipe("fail_burnt_sail", wetSail, campfire, burntSail),
                Recipe("fail_wet_flag", wetSail, branch, wetFlag),
                Recipe("fail_soggy_sail", wetSail, stone, soggyLump),
                // 1-3 마실 물: 숯 → 모래숯 층 → 여과기 → 걸러진 물 → 끓이기
                Recipe("charcoal", branch, campfire, charcoal),
                Recipe("filter_layer", fineSand, charcoal, filterLayer),
                Recipe("water_filter", filterLayer, clothScrap, waterFilter),
                Recipe("filtered_water", muddyWater, waterFilter, filteredWater),
                Recipe("drinking_water", filteredWater, campfire, drinkingWater),
                Recipe("fail_broken_bottle", seawaterBottle, stone, brokenBottle),
                Recipe("fail_salt", seawaterBottle, campfire, salt),
                Recipe("fail_boiled_mud", muddyWater, campfire, boiledMud),
                // 1-4 쉼터
                Recipe("frame", branch, rope, frame),
                Recipe("leaf_bundle", palmLeaf, palmLeaf, leafBundle),
                Recipe("shelter", frame, leafBundle, shelter),
                Recipe("fail_burnt_leaf", palmLeaf, campfire, burntLeaf),
                // 1-5 구조 신호: 장작+모닥불=큰 불, 야자잎+바닷물=젖은 야자잎, 젖은 야자잎+큰 불=연기 신호
                Recipe("big_fire", firewood, campfire, bigFire),
                Recipe("smoke_signal", wetPalmLeaf, bigFire, smokeSignal),
                Recipe("fail_weak_smoke", wetPalmLeaf, campfire, weakSmoke),
                Recipe("fail_grilled_seaweed", seaweed, campfire, grilledSeaweed),
                Recipe("fail_soggy_leaf", wetPalmLeaf, stone, soggyLump),
                // 1-5 낚시: 막대+밧줄=낚싯대, 조개+돌=조개 바늘, 낚싯대+바늘, +미끼, 바다에서 물고기 → 굽기
                Recipe("fishing_rod", longStick, rope, fishingRod),
                Recipe("shell_hook", shellItem, stone, shellHook),
                Recipe("hook_rod", fishingRod, shellHook, hookRod),
                Recipe("bait_rod", hookRod, bait, baitRod),
                Recipe("grilled_fish", fish, campfire, grilledFish),
                Recipe("fail_grilled_worm", bait, campfire, grilledWorm),
                // 1-6 새총: 돌+돌=부싯돌, 튜브+부싯돌=고무줄, Y자 가지+고무줄=새총 틀, +천=새총
                Recipe("rubber_band", rubberTube, flint, rubberBand),
                Recipe("slingshot_frame", yBranch, rubberBand, slingshotFrame),
                Recipe("slingshot", slingshotFrame, clothScrap, slingshot),
                Recipe("loaded_slingshot", slingshot, stone, loadedSlingshot),
                Recipe("fish_skewer", washedFish, branch, fishSkewer),
                Recipe("fail_melted_rubber", rubberTube, campfire, meltedRubber),
                // 1-7 작살: 막대+부싯돌=날 붙인 막대, +밧줄=작살 → 게 → 굽기
                Recipe("tipped_stick", longStick, flint, tippedStick),
                Recipe("spear", tippedStick, rope, spear),
                Recipe("grilled_crab", crab, campfire, grilledCrab),
                Recipe("fail_crushed_crab", crab, spear, crushedCrab),
                Recipe("fail_burnt_rope", rope, campfire, burntRope),
                // 1-8 횃불: 천+진액=진액 바른 천, 막대+진액 천=횃불 막대, +모닥불=횃불
                Recipe("torch_head", clothScrap, resin, torchHead),
                Recipe("torch", longStick, torchHead, torch),
                Recipe("lit_torch", torch, campfire, litTorch),
                Recipe("fail_burnt_cloth", clothScrap, campfire, burntCloth),
                Recipe("fail_flared_resin", resin, campfire, flaredResin),
                // 1-9 SOS: 자갈+자갈=S, 통나무+밧줄=O, S+O=SO, SO+S=SOS
                Recipe("letter_s", pebble, pebble, letterS),
                Recipe("letter_o", log, rope, letterO),
                Recipe("fail_burnt_log", log, campfire, burntLog),
                Recipe("fail_hot_pebble", pebble, campfire, hotPebble),
                // 1-10 뗏목: 덩굴+덩굴=덩굴 밧줄, 통나무+밧줄(또는 덩굴 밧줄)=묶음, 묶음+묶음=바닥, 막대+천=돛대, 바닥+돛대=뗏목
                Recipe("vine_rope", vine, vine, vineRope),
                Recipe("log_bundle", log, rope, logBundle),
                Recipe("log_bundle_vine", log, vineRope, logBundle),
                Recipe("raft_base", logBundle, logBundle, raftBase),
                Recipe("mast", longStick, dryCloth, mast),
                Recipe("raft", raftBase, mast, raft),
            };
            // 1-2의 건조대와 1-4의 뼈대는 재료가 같다(나뭇가지+밧줄). 스테이지마다 다른 조합표를 쓰도록 나눈다.
            var commonFails = new[] { "fail_cracked_coconut", "fail_wet_flag", "fail_soggy_sail", "fail_broken_bottle", "fail_salt", "fail_burnt_leaf", "fail_grilled_seaweed", "fail_soggy_leaf" };

            RecipeBook BookFor(string bookId, params string[] ids)
            {
                var b = GetOrCreate<RecipeBook>($"{Root}/RecipeBook_{bookId}.asset");
                var set = new HashSet<string>(ids);
                foreach (var f in commonFails) set.Add(f);
                b.recipes = recipes.FindAll(r => set.Contains(recipeIds[r]));
                b.genericFailure = strangeLump;
                EditorUtility.SetDirty(b);
                return b;
            }

            var book11 = BookFor("1-1", "flint", "firewood", "ember", "campfire");
            var book12 = BookFor("1-2", "drying_rack", "dry_cloth", "blanket", "fail_burnt_sail", "flint", "firewood");
            var book13 = BookFor("1-3", "charcoal", "filter_layer", "water_filter", "filtered_water", "drinking_water", "fail_boiled_mud", "flint", "firewood");
            var book14 = BookFor("1-4", "frame", "leaf_bundle", "shelter", "flint", "firewood");
            var book15 = BookFor("1-5", "fishing_rod", "shell_hook", "hook_rod", "bait_rod", "grilled_fish", "fail_grilled_worm", "fail_burnt_rope");
            var book16 = BookFor("1-6", "flint", "rubber_band", "slingshot_frame", "slingshot", "loaded_slingshot", "fish_skewer", "fail_melted_rubber");
            var book17 = BookFor("1-7", "flint", "tipped_stick", "spear", "grilled_crab", "fail_crushed_crab", "fail_burnt_rope");
            var book18 = BookFor("1-8", "flint", "torch_head", "torch", "lit_torch", "fail_burnt_cloth", "fail_flared_resin");
            var book19 = BookFor("1-9", "letter_s", "letter_o", "fail_burnt_log", "fail_hot_pebble", "fail_burnt_rope");
            var book110 = BookFor("1-10", "flint", "vine_rope", "log_bundle", "log_bundle_vine", "raft_base", "mast", "raft", "fail_burnt_log", "fail_burnt_rope");
            var book111 = BookFor("1-11", "big_fire", "smoke_signal", "fail_weak_smoke", "flint", "firewood");

            // ───────── 스테이지 ─────────
            // 위치는 배경(3:2) 기준 0~1, 왼쪽 아래가 (0,0)
            var stages = new List<StageData>
            {
                Stage("1-1", "밤이 됐는데 너무 추워요",
                    "해가 진 백사장. 반팔만 입은 운수가 덜덜 떨고 있다. 구석구석 확대해서 뒤져보자.",
                    "불은 세 박자다. 불꽃, 불쏘시개, 땔감. 돌도 돌끼리 만나면 쓸모가 생긴다.",
                    "표류 1일째. 불을 피웠다. 돌 두 개로. 원시인 선배님들 존경합니다.",
                    8, 30, campfire, book11,
                    start: new ItemStack[0],
                    spots: new[]
                    {
                        // 오밀조밀한 백사장: 물건은 뻔하지 않은 곳에 숨어 있고, 나머지는 꽝(운수 한마디)
                        // 그리는 순서 = 목록 순서 (뒤에 있을수록 위에서 눌린다)
                        Decoy("rocks", "갯바위", 0.87f, 0.55f, 0.26f, 0.36f, SpotFx.Stone, "미끄러운 바위. 따개비만 잔뜩 붙어 있다."),
                        Decoy("bush", "덤불", 0.09f, 0.55f, 0.18f, 0.36f, SpotFx.Leaves, "덤불 속엔 모기만 잔뜩... 벌써 가렵다."),
                        Spot("palm", "야자수", 0.19f, 0.855f, 0.36f, 0.29f, SpotAction.UseTool, fx: SpotFx.Leaves, tool: longStick,
                            finds: new[] { dryLeaf, coconut },
                            locked: "꼭대기 잎이 바싹 말랐다. 손이 안 닿는다... 긴 게 있으면 털어볼 텐데."),
                        Decoy("umbrella", "부러진 파라솔", 0.215f, 0.584f, 0.19f, 0.32f, SpotFx.Wood, "살이 다 부러진 파라솔. 오늘 내 인생 같다."),
                        Spot("wreck", "난파 잔해", 0.56f, 0.56f, 0.33f, 0.22f, SpotAction.Dig, fx: SpotFx.Wood, taps: 3, finds: new[] { longStick },
                            progress: "꽉 낀 막대를 당기는 중... 끄응!", emptyMsg: "나머지 나무는 다 젖어서 못 쓰겠다."),
                        Decoy("castle", "모래성", 0.348f, 0.53f, 0.11f, 0.15f, SpotFx.Sand, "누가 만든 모래성이지? ...무너뜨리긴 미안하다."),
                        Spot("twig", "모래성 깃대", 0.348f, 0.632f, 0.05f, 0.09f, SpotAction.Search, fx: SpotFx.Wood, finds: new[] { branch },
                            remove: new Vector4(0.318f, 0.580f, 0.378f, 0.682f)),
                        Spot("nest", "새 둥지", 0.558f, 0.666f, 0.10f, 0.09f, SpotAction.Dig, fx: SpotFx.Wood, taps: 2, finds: new[] { branch },
                            progress: "미안, 새야... 하나만 빌려 갈게.", emptyMsg: "둥지는 남겨 두자. 집 잃는 서러움은 내가 안다."),
                        Spot("boot", "장화", 0.148f, 0.336f, 0.16f, 0.13f, SpotAction.Search, fx: SpotFx.Sand, finds: new[] { stone },
                            emptyMsg: "한 짝뿐인 장화. 주인도 나처럼 떠내려왔나."),
                        Spot("crab", "소라게", 0.324f, 0.373f, 0.09f, 0.09f, SpotAction.Dig, fx: SpotFx.Sand, taps: 3, finds: new[] { stone },
                            remove: new Vector4(0.277f, 0.316f, 0.374f, 0.424f),
                            progress: "소라게가 집게를 휘두른다! 깔고 앉은 돌을 안 내놓네..."),
                        Decoy("fishbone", "생선 뼈", 0.276f, 0.26f, 0.16f, 0.09f, SpotFx.Stone, "누군가의 저녁이었겠지. 먹을 데는 하나도 안 남았다."),
                        Decoy("seaweed", "해초 더미", 0.65f, 0.30f, 0.30f, 0.20f, SpotFx.Water, "미끈미끈 해초. 지금은 쓸 데가 없다."),
                        Decoy("bottle", "유리병", 0.487f, 0.25f, 0.11f, 0.17f, SpotFx.Water, "편지다! ...'살려주세요'. 저도요."),
                        Decoy("coconuts", "코코넛 더미", 0.723f, 0.383f, 0.15f, 0.15f, SpotFx.Wood, "코코넛이 너무 단단하다. 맨손으론 무리."),
                        Decoy("starfish", "불가사리", 0.708f, 0.145f, 0.08f, 0.08f, SpotFx.Sand, "별이 떨어져 있다. 소원: 집에 보내 주세요."),
                        Decoy("conch", "소라 껍데기", 0.063f, 0.21f, 0.10f, 0.10f, SpotFx.Sand, "소라를 귀에 대니 '출근하세요' 소리가 들린다."),
                    },
                    places: new[] { Place(campfire, 0.42f, 0.13f, 0.13f, 0.20f) }),

                Stage("1-2", "젖은 옷 때문에 떨려요",
                    "새벽. 모닥불은 타고 있지만 젖은 옷 때문에 오들오들 떨린다.",
                    "젖은 건 불에 들이밀지 마라. 걸어서 말려라. 기다릴 줄 아는 자만이 산다.",
                    "표류 2일째. 돛으로 담요를 만들었다. 패션은 포기했다. 갈매기가 비웃었다. 확실히 비웃었다.",
                    8, 40, blanket, book12,
                    start: new[] { S(campfire, 1) },
                    spots: new[]
                    {
                        // 비 갠 새벽 해변. 돛은 뒤집힌 보트 밑과 물 위, 연에서 뼈대(가지)와 연줄(밧줄)
                        Decoy("palm", "젖은 야자수", 0.95f, 0.85f, 0.10f, 0.30f, SpotFx.Leaves, "야자수가 젖어서 미끌미끌하다. 오를 생각도 마라."),
                        Decoy("rocks", "갯바위", 0.88f, 0.40f, 0.16f, 0.12f, SpotFx.Stone, "바위 틈에 게 구멍만 가득하다."),
                        Spot("boat", "뒤집힌 보트", 0.15f, 0.60f, 0.30f, 0.27f, SpotAction.Dig, fx: SpotFx.Wood, taps: 2, finds: new[] { wetSail },
                            progress: "무거워... 보트 밑에 뭔가 있다!", emptyMsg: "보트 밑엔 이제 게 한 마리뿐이다."),
                        Spot("kite", "덤불에 걸린 연", 0.16f, 0.89f, 0.12f, 0.15f, SpotAction.Search, fx: SpotFx.Leaves, finds: new[] { branch, rope },
                            emptyMsg: "연은 뼈대랑 줄만 빌렸다. 날개는 너덜너덜."),
                        Spot("water", "물에 뜬 돛", 0.66f, 0.68f, 0.17f, 0.11f, SpotAction.UseTool, fx: SpotFx.Water, tool: longStick, finds: new[] { wetSail },
                            remove: new Vector4(0.570f, 0.610f, 0.752f, 0.752f),
                            locked: "돛 조각이 물에 둥둥 떠 있다. 들어가면 또 젖는다... 뭔가로 건져낼 수 없을까?"),
                        Spot("trap", "통발", 0.40f, 0.555f, 0.14f, 0.13f, SpotAction.Search, fx: SpotFx.Wood, finds: new[] { stone },
                            emptyMsg: "빈 통발. 가라앉으라고 넣어 둔 돌만 있었다."),
                        Spot("driftwood", "떠밀려온 나무", 0.05f, 0.455f, 0.10f, 0.09f, SpotAction.Dig, fx: SpotFx.Wood, taps: 2, finds: new[] { longStick },
                            progress: "젖은 나무 더미에서 긴 걸 뽑는 중...", emptyMsg: "나머지는 너무 짧거나 썩었다."),
                        Decoy("flipflops", "쪼리", 0.28f, 0.40f, 0.15f, 0.08f, SpotFx.Sand, "쪼리 한 켤레. 지금 신고 있는 거랑 똑같다."),
                        Decoy("ball", "비치볼", 0.32f, 0.30f, 0.11f, 0.12f, SpotFx.Sand, "바람 빠진 비치볼. 나도 지금 이런 상태다."),
                        Decoy("can", "깡통", 0.40f, 0.20f, 0.08f, 0.07f, SpotFx.Stone, "빈 깡통. 유통기한 2019년."),
                        Decoy("jelly", "해파리", 0.53f, 0.16f, 0.08f, 0.08f, SpotFx.Water, "해파리다! 만지면 큰일 난다."),
                        Decoy("conch", "소라", 0.36f, 0.12f, 0.08f, 0.07f, SpotFx.Sand, "소라 안에서 '야근' 소리가 들린다."),
                        Decoy("starfish", "불가사리", 0.78f, 0.11f, 0.08f, 0.07f, SpotFx.Sand, "불가사리. 오늘은 소원 안 빈다."),
                        Decoy("footprints", "발자국", 0.68f, 0.30f, 0.07f, 0.07f, SpotFx.Sand, "발자국이다! ...내 거다."),
                    },
                    places: new[] { Place(campfire, 0.10f, 0.14f, 0.16f, 0.20f), Place(dryingRack, 0.60f, 0.40f, 0.14f, 0.22f) }),

                Stage("1-3", "마실 물이 필요해요",
                    "한낮. 입술이 바짝 말랐다. 바닷물은 끓여도 소금만 남는다던데...",
                    "짠물은 잊어라. 고인 빗물을 모래와 숯으로 걸러라. 그리고 반드시 끓여라.",
                    "표류 3일째. 빗물을 걸러서 끓여 마셨다. 과학 선생님, 수업 시간에 졸아서 죄송했습니다.",
                    8, 50, drinkingWater, book13,
                    start: new[] { S(campfire, 1), S(blanket, 1) },
                    spots: new[]
                    {
                        // 한낮의 백사장. 빈 병은 아이스박스, 고운 모래는 깨진 모래시계, 빗물은 폐타이어
                        Spot("shore", "물가", 0.52f, 0.74f, 0.40f, 0.10f, SpotAction.Search, fx: SpotFx.Water, finds: new ItemData[0],
                            emptyMsg: "파도가 철썩인다. 담을 게 있으면 물을 뜰 수 있겠다.",
                            changes: new[]
                            {
                                Change(emptyBottle, seawaterBottle, "바닷물을 떴다. ...근데 이거 마셔도 되나?"),
                                Change(seawaterBottle, emptyBottle, "바닷물을 도로 쏟았다.", undo: true),
                                Change(muddyWater, emptyBottle, "흙탕물을 쏟아버렸다.", undo: true),
                            }),
                        Spot("chair", "부서진 접이 의자", 0.78f, 0.55f, 0.30f, 0.28f, SpotAction.Search, fx: SpotFx.Wood, finds: new[] { branch },
                            emptyMsg: "의자는 이제 앉을 수도 없다."),
                        Spot("scarecrow", "허수아비", 0.85f, 0.82f, 0.18f, 0.30f, SpotAction.Search, fx: SpotFx.Wood, finds: new[] { clothScrap },
                            emptyMsg: "더 찢으면 허수아비가 추워 보인다."),
                        Spot("tire", "빗물 고인 타이어", 0.26f, 0.495f, 0.27f, 0.18f, SpotAction.Search, fx: SpotFx.Water, finds: new ItemData[0],
                            emptyMsg: "타이어에 빗물이 고였다. 흙탕물이지만 짜진 않겠지? 담을 게 있으면...",
                            changes: new[] { Change(emptyBottle, muddyWater, "빗물을 떴다! 흙투성이지만 짜지는 않아.") }),
                        Spot("cooler", "아이스박스", 0.095f, 0.65f, 0.17f, 0.16f, SpotAction.Dig, fx: SpotFx.Sand, taps: 2, finds: new[] { emptyBottle },
                            progress: "뚜껑이 꽉 끼었다... 으랏차!", emptyMsg: "아이스박스는 텅 비었다. 얼음이라도 있었으면."),
                        Spot("hourglass", "깨진 모래시계", 0.225f, 0.33f, 0.17f, 0.16f, SpotAction.Search, fx: SpotFx.Sand, finds: new[] { fineSand },
                            emptyMsg: "모래시계는 이제 텅 비었다. 시간이 멈췄다. 내 인생처럼."),
                        Decoy("turtle", "거북 등껍질", 0.30f, 0.66f, 0.12f, 0.08f, SpotFx.Stone, "거북이 등껍질... 주인은 어디 갔지?"),
                        Decoy("bucket", "양동이", 0.92f, 0.38f, 0.12f, 0.18f, SpotFx.Sand, "구멍 난 양동이. 물 담기는 글렀다."),
                        Decoy("hat", "밀짚모자", 0.83f, 0.23f, 0.20f, 0.15f, SpotFx.Sand, "밀짚모자. 쓰니까 좀 낫다. 그래도 목마르다."),
                        Decoy("starfish", "불가사리", 0.18f, 0.15f, 0.13f, 0.12f, SpotFx.Sand, "불가사리가 일광욕 중이다. 부럽다."),
                        Decoy("coconut", "코코넛", 0.06f, 0.39f, 0.11f, 0.12f, SpotFx.Wood, "코코넛! ...너무 단단하다. 깰 힘도 없다."),
                        Decoy("feather", "깃털", 0.37f, 0.35f, 0.11f, 0.05f, SpotFx.Sand, "갈매기 깃털. 끼룩이 것인가?"),
                        Decoy("conch", "소라 껍데기", 0.05f, 0.24f, 0.10f, 0.08f, SpotFx.Sand, "소라를 귀에 대니 '물 좀 줘' 소리가 들린다."),
                    },
                    places: new[] { Place(campfire, 0.46f, 0.20f, 0.13f, 0.20f), Place(waterFilter, 0.58f, 0.40f, 0.11f, 0.20f) }),

                Stage("1-4", "비가 와요, 쉴 곳이 필요해요",
                    "먹구름이 몰려온다. 우산 안 챙기면 늘 이래. 섬에서도. 가방이 작으니 순서를 잘 생각하자.",
                    "뼈대를 먼저 세워라. 묶을 건 묶어라. 잎은 많을수록 좋다.",
                    "표류 4일째. 집이 생겼다. 서울 원룸보다 넓다. 월세는 갈매기가 받는 것 같다.",
                    5, 60, shelter, book14,
                    start: new[] { S(campfire, 1), S(blanket, 1) },
                    spots: new[]
                    {
                        // 폭풍 직전. 밧줄은 해먹, 긴 막대기는 깃대, 나뭇가지는 장난감 배의 돛대
                        Decoy("bush", "덤불", 0.90f, 0.68f, 0.20f, 0.30f, SpotFx.Leaves, "덤불이 비바람에 흔들린다. 들어가 숨기엔 좁다."),
                        Spot("palm", "야자수", 0.20f, 0.88f, 0.40f, 0.25f, SpotAction.UseTool, fx: SpotFx.Leaves, tool: longStick,
                            finds: new[] { palmLeaf, palmLeaf, coconut },
                            locked: "싱싱한 야자잎이 높이 달려 있다. 흔들어도 꿈쩍 않는다."),
                        Spot("hammock", "해먹", 0.25f, 0.50f, 0.28f, 0.30f, SpotAction.Dig, fx: SpotFx.Wood, taps: 3, finds: new[] { rope },
                            progress: "매듭이 단단하다... 하나씩 풀자.", emptyMsg: "해먹은 한쪽 줄만 빌렸다. 이제 진짜 못 눕는다."),
                        Spot("flag", "깃대", 0.35f, 0.66f, 0.10f, 0.34f, SpotAction.Dig, fx: SpotFx.Wood, taps: 2, finds: new[] { longStick },
                            remove: new Vector4(0.305f, 0.475f, 0.432f, 0.862f),
                            progress: "모래에 깊이 박혀 있다... 끄응!"),
                        Spot("toyboat", "장난감 배", 0.43f, 0.45f, 0.08f, 0.12f, SpotAction.Search, fx: SpotFx.Wood, finds: new[] { branch },
                            remove: new Vector4(0.392f, 0.408f, 0.472f, 0.535f)),
                        Decoy("chest", "보물상자", 0.62f, 0.53f, 0.18f, 0.16f, SpotFx.Wood, "보물상자! ...텅 비었다. 역시 내 인생."),
                        Decoy("lifebuoy", "구명 튜브", 0.76f, 0.51f, 0.14f, 0.11f, SpotFx.Sand, "구명 튜브. 크루즈에서 이게 있었으면..."),
                        Decoy("tire", "타이어", 0.77f, 0.36f, 0.15f, 0.09f, SpotFx.Stone, "타이어. 바퀴 달린 게 그립다."),
                        Decoy("crate", "나무 상자", 0.92f, 0.37f, 0.12f, 0.14f, SpotFx.Wood, "상자 안엔 젖은 신문뿐이다."),
                        Decoy("crab", "게", 0.83f, 0.21f, 0.07f, 0.07f, SpotFx.Sand, "게가 노려본다. 오늘은 봐준다."),
                        Decoy("net", "엉킨 그물", 0.10f, 0.08f, 0.20f, 0.14f, SpotFx.Wood, "엉킨 그물. 풀다가 해 지겠다."),
                        Decoy("logs", "젖은 나무", 0.12f, 0.25f, 0.22f, 0.10f, SpotFx.Wood, "젖은 통나무들. 너무 무거워서 못 든다."),
                        Decoy("conch", "커다란 소라", 0.88f, 0.14f, 0.12f, 0.12f, SpotFx.Sand, "커다란 소라. 집으로 쓰기엔 작다."),
                    },
                    places: new[] { Place(campfire, 0.52f, 0.15f, 0.12f, 0.15f) }),

                Stage("1-5", "배가 고파요",
                    "아침. 배에서 꼬르륵 소리가 난다. 얕은 바다에 물고기가 보인다.",
                    "막대에 줄을 매고, 조개로 바늘을 깎아라. 미끼 없이는 아무도 안 문다.",
                    "표류 5일째. 생애 첫 낚시에 성공했다. 구워 먹으니 회사 구내식당보다 맛있다.",
                    8, 70, grilledFish, book15,
                    start: new[] { S(campfire, 1) },
                    spots: new[]
                    {
                        // 아침 바다. 막대는 부서진 사다리, 밧줄은 닻, 미끼는 낡은 운동화 속
                        Decoy("rocks", "갯바위", 0.80f, 0.75f, 0.20f, 0.15f, SpotFx.Stone, "미끄러운 바위. 조심조심."),
                        Decoy("pool", "물웅덩이", 0.85f, 0.58f, 0.20f, 0.15f, SpotFx.Water, "웅덩이에 작은 물고기들. 너무 작아서 안 잡힌다."),
                        Spot("sea", "얕은 바다", 0.585f, 0.755f, 0.28f, 0.22f, SpotAction.UseTool, fx: SpotFx.Water, tool: baitRod, finds: new[] { fish },
                            remove: new Vector4(0.595f, 0.705f, 0.665f, 0.775f),
                            locked: "물고기가 보인다! 맨손으로는 절대 못 잡겠다."),
                        Spot("net", "그물 덮인 바위", 0.33f, 0.78f, 0.25f, 0.24f, SpotAction.Search, fx: SpotFx.Stone, finds: new[] { stone },
                            emptyMsg: "그물 추로 달린 돌은 떼어 왔다. 그물은 구멍투성이다."),
                        Spot("anchor", "녹슨 닻", 0.20f, 0.71f, 0.16f, 0.32f, SpotAction.Dig, fx: SpotFx.Stone, taps: 2, finds: new[] { rope },
                            progress: "닻에 감긴 밧줄을 푸는 중...", emptyMsg: "닻만 남았다. 무거워서 들 수도 없다."),
                        Spot("ladder", "부서진 사다리", 0.14f, 0.38f, 0.28f, 0.30f, SpotAction.Dig, fx: SpotFx.Wood, taps: 2, finds: new[] { longStick },
                            progress: "사다리 다리를 뜯는 중... 삐걱!", emptyMsg: "사다리는 이제 반쪽짜리다."),
                        Spot("sneaker", "낡은 운동화", 0.30f, 0.465f, 0.16f, 0.10f, SpotAction.Dig, fx: SpotFx.Sand, taps: 3, finds: new[] { bait },
                            progress: "운동화 안에서 뭔가 꿈틀거린다...", emptyMsg: "운동화는 비었다. 다시는 신지 말자."),
                        Spot("bucket", "장난감 양동이", 0.475f, 0.58f, 0.09f, 0.13f, SpotAction.Search, fx: SpotFx.Sand, finds: new[] { shellItem },
                            emptyMsg: "나머지 조개는 다 깨져 있다."),
                        Decoy("gull", "말뚝 위 갈매기", 0.08f, 0.88f, 0.10f, 0.20f, SpotFx.Wood, "갈매기가 노려본다. 끼룩이는 아니다."),
                        Decoy("urchin", "성게", 0.36f, 0.59f, 0.06f, 0.07f, SpotFx.Stone, "성게! 맨발로 밟을 뻔했다."),
                        Decoy("coconut", "코코넛", 0.16f, 0.53f, 0.07f, 0.08f, SpotFx.Wood, "코코넛. 깰 도구가 없다."),
                        Decoy("flipflop", "쪼리", 0.24f, 0.17f, 0.13f, 0.10f, SpotFx.Sand, "쪼리 한 짝. 한 짝으로는 의미가 없다."),
                    },
                    places: new[] { Place(campfire, 0.55f, 0.25f, 0.13f, 0.20f) }),

                Stage("1-6", "끼룩이가 생선을 훔쳐갔어요",
                    "저녁으로 하나 더 구워 둔 생선을, 한 입 먹으려는 순간 끼룩이가 낚아채 야자수 꼭대기로 날아갔다!",
                    "높은 곳엔 멀리 쏘는 게 답이다. 갈래 가지, 질긴 끈, 돌을 감쌀 천. 그리고 쏠 돌! 다치게 하진 말 것.",
                    "표류 6일째. 새총을 만들었다. 끼룩이를 맞히진 않았다. 겁만 줬다. 생선은 모래 맛이 조금 났다.",
                    8, 80, fishSkewer, book16,
                    start: new[] { S(campfire, 1) },
                    spots: new[]
                    {
                        // 해 질 녘. Y자 가지는 모래 눈사람의 팔, 고무는 바람 빠진 보트, 천은 비치 타월
                        Decoy("wreck", "먼 난파선", 0.60f, 0.72f, 0.30f, 0.12f, SpotFx.Wood, "멀리 보이는 난파선. 내가 탄 배는 아니다."),
                        Decoy("bush", "꽃 덤불", 0.15f, 0.80f, 0.30f, 0.35f, SpotFx.Leaves, "꽃이 예쁘다. 먹을 순 없다."),
                        Spot("seagull", "야자수 위 끼룩이", 0.915f, 0.935f, 0.11f, 0.11f, SpotAction.UseTool, fx: SpotFx.Leaves, tool: loadedSlingshot, finds: new[] { dustyFish },
                            remove: new Vector4(0.870f, 0.880f, 0.966f, 1.0f),
                            locked: "끼룩이가 내 생선을 물고 꼭대기에 앉아 있다. 너무 높다! 그리고 부리가 무섭다."),
                        Spot("shore", "물가", 0.75f, 0.56f, 0.20f, 0.10f, SpotAction.Search, fx: SpotFx.Water, finds: new ItemData[0],
                            emptyMsg: "파도가 철썩인다. 뭔가 씻을 게 있으면...",
                            changes: new[] { Change(dustyFish, washedFish, "모래 묻은 생선을 바닷물에 헹궜다. 간도 딱 맞다.") }),
                        Spot("dinghy", "바람 빠진 고무보트", 0.18f, 0.53f, 0.32f, 0.15f, SpotAction.Dig, fx: SpotFx.Sand, taps: 2, finds: new[] { rubberTube },
                            progress: "질긴 고무를 잘라내는 중...", emptyMsg: "보트에 구멍이 났다. 원래도 나 있었다."),
                        Spot("towel", "비치 타월", 0.25f, 0.37f, 0.40f, 0.16f, SpotAction.Search, fx: SpotFx.Sand, finds: new[] { clothScrap },
                            emptyMsg: "수건 귀퉁이만 찢었다. 주인님 죄송합니다."),
                        Spot("snowman", "모래 눈사람", 0.415f, 0.57f, 0.12f, 0.15f, SpotAction.Search, fx: SpotFx.Sand, finds: new[] { yBranch, branch },
                            remove: new Vector4(0.352f, 0.550f, 0.487f, 0.640f), emptyMsg: "팔 없는 눈사람... 미안."),
                        Spot("bucket", "녹슨 양동이", 0.635f, 0.40f, 0.09f, 0.14f, SpotAction.Search, fx: SpotFx.Stone, finds: new[] { stone, stone, stone },
                            emptyMsg: "녹슨 빈 양동이. 왜 돌을 담아 놨던 걸까."),
                        Decoy("sunglasses", "선글라스", 0.30f, 0.27f, 0.08f, 0.06f, SpotFx.Sand, "선글라스. 쓰니까 내 미래가 더 어둡다."),
                        Decoy("sandal", "샌들", 0.20f, 0.22f, 0.10f, 0.08f, SpotFx.Sand, "샌들 한 짝. 사이즈가 안 맞는다."),
                        Decoy("coconut", "코코넛", 0.75f, 0.39f, 0.09f, 0.11f, SpotFx.Wood, "코코넛. 끼룩이한테 던지고 싶다. 참자."),
                        Decoy("crab", "게", 0.87f, 0.35f, 0.09f, 0.07f, SpotFx.Sand, "게가 웃는 것 같다. 기분 탓이겠지."),
                        Decoy("conch", "큰 소라", 0.86f, 0.14f, 0.10f, 0.10f, SpotFx.Sand, "큰 소라. 안에 아무도 없다."),
                    },
                    places: new[] { Place(campfire, 0.47f, 0.17f, 0.13f, 0.20f) }),

                Stage("1-7", "게가 먹고 싶어요",
                    "해 질 녘. 바위 틈에서 커다란 게가 집게발을 흔들고 있다.",
                    "끝이 뾰족해야 찌른다. 날카로운 돌을 묶어라. 단단히!",
                    "표류 7일째. 작살로 게를 잡았다. 손가락도 한 번 잡혔다. 게 구이는 그럴 가치가 있었다.",
                    8, 90, grilledCrab, book17,
                    start: new[] { S(campfire, 1) },
                    spots: new[]
                    {
                        // 노을 진 갯바위. 막대는 빗자루 자루, 돌은 둥지 속 '알'과 신문 위 문진, 밧줄은 엉킨 그물
                        Spot("crab", "바위 틈의 게", 0.87f, 0.575f, 0.18f, 0.19f, SpotAction.UseTool, fx: SpotFx.Stone, tool: spear, finds: new[] { crab },
                            remove: new Vector4(0.755f, 0.438f, 0.983f, 0.707f),
                            locked: "집게발이 무섭다. 맨손은 절대 안 돼."),
                        Spot("net", "엉킨 그물", 0.42f, 0.58f, 0.17f, 0.34f, SpotAction.Dig, fx: SpotFx.Wood, taps: 2, finds: new[] { rope },
                            progress: "엉킨 그물에서 밧줄을 푸는 중...", emptyMsg: "남은 그물은 구멍투성이다."),
                        Spot("broom", "빗자루", 0.565f, 0.70f, 0.12f, 0.50f, SpotAction.Search, fx: SpotFx.Wood, finds: new[] { longStick },
                            remove: new Vector4(0.500f, 0.432f, 0.636f, 0.962f)),
                        Spot("nest", "갈매기 둥지", 0.81f, 0.87f, 0.12f, 0.09f, SpotAction.Search, fx: SpotFx.Wood, finds: new[] { stone },
                            remove: new Vector4(0.787f, 0.853f, 0.847f, 0.912f), emptyMsg: "갈매기가 째려본다. 알인 줄 알았냐고."),
                        Spot("newspaper", "신문지", 0.59f, 0.22f, 0.17f, 0.15f, SpotAction.Search, fx: SpotFx.Sand, finds: new[] { stone },
                            remove: new Vector4(0.547f, 0.185f, 0.642f, 0.273f), emptyMsg: "3년 전 신문이다. 날아가려 한다."),
                        Decoy("octopus", "문어", 0.21f, 0.42f, 0.12f, 0.08f, SpotFx.Water, "문어가 노려본다. 오늘 메뉴는 게다."),
                        Decoy("coconut", "코코넛", 0.59f, 0.50f, 0.08f, 0.10f, SpotFx.Wood, "코코넛. 게보다 단단하다."),
                        Decoy("starfish", "불가사리", 0.71f, 0.31f, 0.08f, 0.07f, SpotFx.Sand, "불가사리. 게 친구인가?"),
                        Decoy("anchor", "녹슨 닻", 0.84f, 0.32f, 0.12f, 0.17f, SpotFx.Stone, "녹슨 닻. 들 수도 없다."),
                        Decoy("shells", "조개 무더기", 0.88f, 0.12f, 0.12f, 0.10f, SpotFx.Sand, "조개들이 입을 꾹 다물었다."),
                    },
                    places: new[] { Place(campfire, 0.20f, 0.15f, 0.13f, 0.20f) }),

                Stage("1-8", "게 떼가 몰려와요",
                    "밤. 어제 잡은 게의 친구들이 복수하러 몰려온다!",
                    "들고 다닐 수 있는 불을 만들어라. 천에 진액을 먹이면 오래 탄다.",
                    "표류 8일째. 횃불로 게 떼를 쫓아냈다. 복수는 아무것도 해결하지 못한다고 게들에게 전하고 싶다.",
                    8, 90, litTorch, book18,
                    start: new[] { S(campfire, 1) },
                    spots: new[]
                    {
                        // 달밤. 천은 빨랫줄의 양말, 막대는 울타리, 돌은 돌탑. 티키 횃불은 꽝(힌트)
                        Decoy("crabs", "게 떼", 0.88f, 0.25f, 0.24f, 0.40f, SpotFx.Sand, "으악, 너무 많아! 맨손으론 못 이긴다."),
                        Decoy("wreck", "난파선 조각", 0.57f, 0.63f, 0.25f, 0.10f, SpotFx.Wood, "난파선 조각. 게들의 아지트 같다."),
                        Spot("tree", "진액 흐르는 나무", 0.10f, 0.76f, 0.20f, 0.40f, SpotAction.UseTool, fx: SpotFx.Wood, tool: flint, finds: new[] { resin },
                            locked: "끈적한 진액이 굳어 있다. 날카로운 걸로 껍질을 긁어야 나올 것 같다."),
                        Spot("fence", "나무 울타리", 0.28f, 0.55f, 0.22f, 0.26f, SpotAction.Dig, fx: SpotFx.Wood, taps: 2, finds: new[] { longStick },
                            progress: "울타리에서 긴 막대를 뽑는 중...", emptyMsg: "울타리 한 칸이 비었다. 게들이 그리로 들어오진 않겠지."),
                        Spot("socks", "빨랫줄 양말", 0.305f, 0.74f, 0.10f, 0.16f, SpotAction.Search, fx: SpotFx.Leaves, finds: new[] { clothScrap },
                            remove: new Vector4(0.250f, 0.665f, 0.320f, 0.845f), emptyMsg: "남은 한 짝은 남겨 두자. 짝 잃는 서러움..."),
                        Spot("cairn", "돌탑", 0.43f, 0.58f, 0.07f, 0.17f, SpotAction.Dig, fx: SpotFx.Stone, taps: 2, finds: new[] { stone, stone },
                            progress: "무너지지 않게 조심조심...", emptyMsg: "아래 돌은 너무 크다. 탑은 이제 반토막."),
                        Decoy("tiki", "불 꺼진 횃불대", 0.78f, 0.66f, 0.06f, 0.38f, SpotFx.Wood, "불 꺼진 횃불대. 바를 게 없어서 안 붙는다."),
                        Decoy("lantern", "깨진 램프", 0.24f, 0.29f, 0.17f, 0.15f, SpotFx.Stone, "깨진 기름 램프. 기름이 한 방울도 없다."),
                        Decoy("coconut", "코코넛", 0.36f, 0.43f, 0.06f, 0.07f, SpotFx.Wood, "코코넛. 게한테 던질까? ...아깝다."),
                        Decoy("basket", "빈 바구니", 0.03f, 0.34f, 0.08f, 0.14f, SpotFx.Wood, "빈 바구니."),
                    },
                    places: new[] { Place(campfire, 0.50f, 0.28f, 0.13f, 0.20f) }),

                Stage("1-9", "하늘에 SOS를 써야 해요",
                    "어디선가 비행기 소리가 들린다. 저 높이에서도 보이게 크게 써야 한다!",
                    "세 글자면 된다. 자갈로 S, 통나무로 O. S는 두 개! 만들면 모래사장에 놓인다.",
                    "표류 9일째. 해변에 SOS를 썼다. 비행기는 그냥 지나갔다. 끼룩이가 O 안에 둥지를 틀었다.",
                    8, 100, sosSign, book19,
                    goalParts: new[] { S(letterS, 2), S(letterO, 1) },
                    start: new[] { S(campfire, 1) },
                    spots: new[]
                    {
                        // 넓은 백사장 가운데는 SOS 자리. 자갈은 징검다리와 큰 조개, 통나무는 무너진 오두막, 밧줄은 구명 튜브 말뚝
                        Decoy("plane", "비행기 그림자", 0.68f, 0.73f, 0.18f, 0.10f, SpotFx.Sand, "비행기 그림자! 위를 봐도 너무 높다."),
                        Spot("stepping", "징검다리", 0.09f, 0.42f, 0.18f, 0.42f, SpotAction.Search, fx: SpotFx.Stone, finds: new[] { pebble, pebble },
                            emptyMsg: "작은 돌은 다 빼 왔다. 건너긴 아직 괜찮다."),
                        Spot("clam", "커다란 조개", 0.115f, 0.755f, 0.17f, 0.20f, SpotAction.Dig, fx: SpotFx.Stone, taps: 2, finds: new[] { pebble, pebble },
                            progress: "조개가 입을 다물려고 한다!", emptyMsg: "조개가 입을 꾹 다물었다... 는 기분이다."),
                        Spot("hut", "무너진 오두막", 0.88f, 0.64f, 0.26f, 0.32f, SpotAction.Dig, fx: SpotFx.Wood, taps: 2, finds: new[] { log },
                            progress: "무너진 오두막에서 통나무를 빼내는 중...", emptyMsg: "남은 건 잔가지뿐이다."),
                        Spot("buoy", "구명 튜브 말뚝", 0.93f, 0.285f, 0.12f, 0.29f, SpotAction.Dig, fx: SpotFx.Wood, taps: 2, finds: new[] { rope },
                            progress: "말뚝에 묶인 밧줄을 푸는 중...", emptyMsg: "구명 튜브는 남겨 두자. 혹시 모르니까."),
                        Decoy("gull", "갈매기", 0.25f, 0.85f, 0.06f, 0.07f, SpotFx.Sand, "갈매기가 비행기를 쳐다본다. 나도 본다."),
                        Decoy("crab", "게", 0.75f, 0.16f, 0.08f, 0.07f, SpotFx.Sand, "게가 옆으로 지나간다. 바빠 보인다."),
                        Decoy("coconut", "코코넛", 0.83f, 0.47f, 0.06f, 0.07f, SpotFx.Wood, "코코넛. O로 쓰기엔 너무 작다."),
                        Decoy("conch", "커다란 소라", 0.17f, 0.15f, 0.10f, 0.10f, SpotFx.Sand, "커다란 소라. 확성기로 쓰면 들릴까?"),
                        Decoy("flower", "히비스커스", 0.04f, 0.13f, 0.08f, 0.12f, SpotFx.Leaves, "꽃이 예쁘다. 머리에 꽂을까... 말자."),
                    },
                    places: new[]
                    {
                        Place(campfire, 0.45f, 0.20f, 0.12f, 0.18f),
                        Place(letterS, 0.37f, 0.47f, 0.12f, 0.22f),
                        Place(letterO, 0.51f, 0.47f, 0.13f, 0.22f),
                        Place(letterS, 0.65f, 0.47f, 0.12f, 0.22f, 2),
                    }),

                Stage("1-10", "뗏목으로 탈출해요",
                    "아무도 안 온다면, 내가 간다. 통나무는 충분하다.",
                    "통나무는 묶어야 뜬다. 끈이 모자라면 덩굴을 꼬아라. 돛도 잊지 말고.",
                    "표류 10일째. 뗏목을 띄웠다. 정확히 3분 떴다. 끼룩이가 배를 잡고 웃었다. 다음엔 연기를 피워야겠다.",
                    8, 110, raft, book110,
                    start: new[] { S(campfire, 1) },
                    spots: new[]
                    {
                        // 맑은 아침 포구. 통나무는 부서진 선착장, 돌·마른 천은 피크닉 돗자리, 밧줄은 줄사다리, 막대는 깃대
                        Decoy("yacht", "먼 요트", 0.61f, 0.78f, 0.05f, 0.05f, SpotFx.Water, "저 멀리 요트! 손 흔들어도 못 본다."),
                        Spot("vines", "덩굴", 0.10f, 0.80f, 0.20f, 0.38f, SpotAction.UseTool, fx: SpotFx.Leaves, tool: flint, finds: new[] { vine, vine },
                            locked: "질긴 덩굴이다. 맨손으론 안 끊어진다. 날카로운 게 필요해."),
                        Spot("ladder", "줄사다리", 0.19f, 0.73f, 0.06f, 0.34f, SpotAction.Dig, fx: SpotFx.Wood, taps: 2, finds: new[] { rope },
                            progress: "줄사다리 한쪽 줄을 푸는 중...", emptyMsg: "사다리는 한쪽 줄로 겨우 매달려 있다."),
                        Spot("dock", "부서진 선착장", 0.42f, 0.59f, 0.36f, 0.22f, SpotAction.Search, fx: SpotFx.Wood, finds: new[] { log, log, log },
                            emptyMsg: "더 뜯으면 선착장이 무너진다."),
                        Spot("picnic", "피크닉 돗자리", 0.15f, 0.40f, 0.28f, 0.16f, SpotAction.Search, fx: SpotFx.Sand, finds: new[] { stone, stone, dryCloth },
                            emptyMsg: "돗자리는 반만 잘라 왔다. 소풍은 다음에."),
                        Spot("flagpole", "깃대", 0.82f, 0.56f, 0.08f, 0.56f, SpotAction.Dig, fx: SpotFx.Wood, taps: 2, finds: new[] { longStick },
                            remove: new Vector4(0.775f, 0.232f, 0.878f, 0.856f), progress: "모래에 깊이 박힌 깃대를 뽑는 중..."),
                        Decoy("crab", "게", 0.18f, 0.24f, 0.09f, 0.07f, SpotFx.Sand, "게가 뗏목 구경 왔다."),
                        Decoy("bottle", "유리병", 0.29f, 0.18f, 0.12f, 0.08f, SpotFx.Water, "편지다. '여기 와이파이 안 터짐.' 그건 나도 안다."),
                        Decoy("sunglasses", "선글라스", 0.34f, 0.37f, 0.06f, 0.04f, SpotFx.Sand, "선글라스. 항해할 때 쓰자."),
                        Decoy("coconut", "코코넛", 0.29f, 0.40f, 0.06f, 0.07f, SpotFx.Wood, "코코넛. 비상식량으로 남겨 두자."),
                        Decoy("starfish", "불가사리", 0.07f, 0.16f, 0.07f, 0.06f, SpotFx.Sand, "불가사리. 바다로 돌려보내 줬다... 는 생각만 했다."),
                        Decoy("lantern", "기름 램프", 0.93f, 0.32f, 0.06f, 0.09f, SpotFx.Stone, "기름 램프. 기름이 없다."),
                        Decoy("gull", "갈매기", 0.37f, 0.92f, 0.06f, 0.08f, SpotFx.Stone, "갈매기가 비웃는다. 어디 한번 떠 보라는 표정."),
                    },
                    places: new[] { Place(campfire, 0.52f, 0.20f, 0.13f, 0.20f) }),

                Stage("1-11", "구조 신호를 보내야 해요",
                    "맑은 아침. 수평선에 배 한 척! 그런데 아무도 운수를 못 본다.",
                    "멀리서 보이는 건 불이 아니라 연기다. 큰 불에 젖은 잎을 얹어라!",
                    "표류 11일째. 연기를 피웠더니 배가 왔다. 드디어 집에 간다. 이 일지도 여기서 끝.",
                    7, 80, smokeSignal, book111,
                    start: new[] { S(campfire, 1), S(shelter, 1) },
                    spots: new[]
                    {
                        // 구조 아침. 지난 이야기 소품(건조대, SOS, 부서진 뗏목)이 남아 있다
                        Decoy("ship", "수평선의 배", 0.91f, 0.66f, 0.05f, 0.06f, SpotFx.Water, "배다! 저기요!! ...못 본다."),
                        Decoy("raft", "부서진 뗏목", 0.82f, 0.52f, 0.22f, 0.10f, SpotFx.Wood, "어제 그 뗏목... 3분 동안 고마웠다."),
                        Decoy("sos", "어제 쓴 SOS", 0.80f, 0.36f, 0.30f, 0.10f, SpotFx.Sand, "어제 쓴 SOS. 반은 파도가 지웠다."),
                        Spot("hut", "오두막", 0.17f, 0.66f, 0.34f, 0.42f, SpotAction.Search, fx: SpotFx.Leaves, finds: new[] { longStick },
                            emptyMsg: "지붕은 무사하다. 갈매기도 무사하다."),
                        Spot("palm", "야자수", 0.54f, 0.92f, 0.16f, 0.12f, SpotAction.UseTool, fx: SpotFx.Leaves, tool: longStick,
                            finds: new[] { palmLeaf }, remove: new Vector4(0.482f, 0.824f, 0.645f, 1.0f),
                            locked: "남은 잎은 꼭대기에 하나뿐이다. 손이 안 닿는다."),
                        Spot("rack", "낡은 건조대", 0.56f, 0.62f, 0.18f, 0.28f, SpotAction.Search, fx: SpotFx.Wood, finds: new[] { branch, branch },
                            emptyMsg: "건조대를 해체했다. 고마웠어, 건조대."),
                        Spot("seaweed", "해초 더미", 0.79f, 0.14f, 0.38f, 0.22f, SpotAction.Dig, fx: SpotFx.Leaves, taps: 2, finds: new[] { seaweed },
                            remove: new Vector4(0.585f, 0.0f, 1.0f, 0.27f), progress: "미끌미끌..."),
                        Spot("shore", "물가", 0.88f, 0.43f, 0.22f, 0.14f, SpotAction.Search, fx: SpotFx.Water, finds: new ItemData[0],
                            emptyMsg: "파도가 철썩인다. 뭔가 적실 게 있으면...",
                            changes: new[] { Change(palmLeaf, wetPalmLeaf, "야자잎을 바닷물에 푹 적셨다.") }),
                        Decoy("gull", "지붕 위 끼룩이", 0.17f, 0.89f, 0.06f, 0.07f, SpotFx.Leaves, "끼룩이가 지붕 위에서 구경 중이다."),
                        Decoy("crab", "게", 0.47f, 0.30f, 0.06f, 0.05f, SpotFx.Sand, "게야, 그동안 미안했다."),
                        Decoy("coconut", "코코넛", 0.36f, 0.33f, 0.06f, 0.07f, SpotFx.Wood, "코코넛. 기념품으로 가져갈까?"),
                        Decoy("starfish", "불가사리", 0.39f, 0.23f, 0.06f, 0.05f, SpotFx.Sand, "불가사리야, 잘 있어."),
                    },
                    places: new[] { Place(campfire, 0.28f, 0.13f, 0.12f, 0.18f), Place(bigFire, 0.28f, 0.13f, 0.16f, 0.24f) }),
            };

            RemoveStaleAssets();
            foreach (var st in stages)
            {
                st.introStealItem = null; st.introStealSpot = "";
                switch (st.stageId)
                {
                    case "1-1": st.introMood = Mood.Cold; st.introLine = "으으, 추워... 주변을 좀 뒤져볼까?"; break;
                    case "1-2": st.introMood = Mood.Cold; st.introLine = "옷이 축축해... 이러다 감기 걸리겠어."; break;
                    case "1-3": st.introMood = Mood.Annoyed; st.introLine = "물... 물이 마시고 싶다. 바닷물 말고."; break;
                    case "1-4": st.introMood = Mood.Shock; st.introLine = "비 온다! 비 피할 데가 필요해!"; break;
                    case "1-5": st.introMood = Mood.Annoyed; st.introLine = "배에서 꼬르륵... 물고기 잡아서 구워 먹자!"; break;
                    case "1-6": st.introMood = Mood.Shock; st.introLine = "앗! 내 생선!! 끼룩이 이 녀석!"; st.introStealItem = grilledFish; st.introStealSpot = "seagull"; break;
                    case "1-7": st.introMood = Mood.Think; st.introLine = "생선만 먹었더니 질린다... 저 게, 맛있겠다."; break;
                    case "1-8": st.introMood = Mood.Shock; st.introLine = "뭐, 뭐야 저 게 떼는?! 어제 그 게의 친구들인가?"; break;
                    case "1-9": st.introMood = Mood.Shock; st.introLine = "비행기 소리다! 하늘에서 보이게 크게 써야 해!"; break;
                    case "1-10": st.introMood = Mood.Proud; st.introLine = "기다리기만 할 순 없어. 뗏목 타고 직접 나간다!"; break;
                    case "1-11": st.introMood = Mood.Shock; st.introLine = "배다! 저기 배가 지나간다!"; break;
                }
                EditorUtility.SetDirty(st);
            }
            ApplyStageArt(stages);
            var content = BuildContent(stages);

            // 챕터 2 · 옥상 (Chapter2DataBuilder.cs)
            var ch2 = BuildChapter2();
            Root = Root1;
            content.chapters = new List<ChapterContent>
            {
                new ChapterContent
                {
                    name = "무인도", tagline = "인생 첫 당첨, 유효기간 사흘.",
                    poster = content.chapterPosters.Count > 0 ? content.chapterPosters[0] : null,
                    stages = new List<StageData>(stages), opening = content.prologue, ending = content.ending,
                    music = content.music,
                },
                ch2,
            };
            EditorUtility.SetDirty(content);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (!interactive) return;

            bool sceneReady = SetupGameScene(content);

            EditorUtility.DisplayDialog("챕터 1 데이터",
                $"물건 {AssetCount<ItemData>()}개, 스테이지 5개와 그림을 연결했어요.\n" +
                (sceneReady
                    ? "Game 씬을 열었어요. ▶ 재생을 누르면 타이틀 화면부터 시작해요."
                    : "Game 씬은 만들지 않았어요 (현재 씬 저장을 취소함)."), "확인");
        }

        // ───────── 그림과 콘텐츠 ─────────

        const string ArtRoot = "Assets/Art";

        static void ApplyStageArt(List<StageData> stages)
        {
            for (int i = 0; i < stages.Count; i++)
            {
                var s = stages[i];
                s.background = LoadSprite($"{ArtRoot}/Backgrounds/BG_{s.stageId}.png");
                s.lockedThumb = AssetDatabase.LoadMainAssetAtPath($"{ArtRoot}/Backgrounds/Thumb_{s.stageId}_locked.png") != null
                    ? LoadSprite($"{ArtRoot}/Backgrounds/Thumb_{s.stageId}_locked.png") : null;
                s.cleanBackground = AssetDatabase.LoadMainAssetAtPath($"{ArtRoot}/Backgrounds/BG_{s.stageId}_clean.png") != null
                    ? LoadSprite($"{ArtRoot}/Backgrounds/BG_{s.stageId}_clean.png") : null;
                string solved = s.stageId switch
                {
                    "1-1" => "S1", "1-2" => "S2", "1-3" => "S3", "1-4" => "S4", "1-11" => "S5",
                    _ => "Solved_" + s.stageId,
                };
                s.solvedImage = LoadSprite($"{ArtRoot}/Cuts/{solved}.png");
                EditorUtility.SetDirty(s);
            }
        }

        static GameContent BuildContent(List<StageData> stages)
        {
            var c = GetOrCreate<GameContent>("Assets/Data/GameContent.asset");
            c.gameTitle = "생존일지";
            // 굵은 글자는 진짜 굵은 글꼴을 쓴다.
            // '굵게 설정'으로 흉내 낸 굵은 글씨는 번져 보여서 쓰지 않는다.
            // 작은 글씨가 또렷하도록 글꼴을 '힌트 적용 부드럽게'로 가져온다.
            foreach (var fp in new[] { "Assets/Fonts/Pretendard-Medium.ttf", "Assets/Fonts/Pretendard-Bold.ttf", "Assets/Fonts/GowunDodum-Regular.ttf", "Assets/Fonts/NotoSansKR-Bold.otf" })
            {
                var fi = AssetImporter.GetAtPath(fp) as TrueTypeFontImporter;
                if (fi != null && fi.fontRenderingMode != FontRenderingMode.HintedSmooth)
                {
                    fi.fontRenderingMode = FontRenderingMode.HintedSmooth;
                    fi.SaveAndReimport();
                }
            }
            // 본문: 프리텐다드 Medium (작게 봐도 또렷함). 제목·버튼: 프리텐다드 Bold. 둘 다 OFL.
            c.regularFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/Pretendard-Medium.ttf")
                            ?? AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/GowunDodum-Regular.ttf");
            c.boldFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/Pretendard-Bold.ttf")
                         ?? AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/NotoSansKR-Bold.otf") ?? c.regularFont;
            c.stages = new List<StageData>(stages);
            c.titleArt = LoadSprite($"{ArtRoot}/Cuts/P6.png");
            c.loadingArt = LoadSprite($"{ArtRoot}/UI/Loading.png");
            c.chapterPosters = new List<Sprite>();
            // 순서가 곧 챕터 번호: 0=챕터1, 1=챕터2(잠금 티저). 그림이 없으면 null 자리만 둔다.
            for (int ch = 1; ch <= 2; ch++)
            {
                string pp = $"{ArtRoot}/UI/Chapter{ch}_Poster.png";
                c.chapterPosters.Add(AssetDatabase.LoadMainAssetAtPath(pp) != null ? LoadSprite(pp) : null);
            }
            c.loadBarFrame = LoadSprite($"{ArtRoot}/UI/ui_loadbar_frame.png");
            c.loadBarFill = LoadSprite($"{ArtRoot}/UI/ui_loadbar_fill.png");
            c.loadBarStripes = LoadSprite($"{ArtRoot}/UI/ui_loadbar_stripes.png");
            c.unsuFaces = new List<Sprite>();
            foreach (var f in new[] { "neutral", "happy", "proud", "shock", "cry", "annoyed", "think", "cold" })
                c.unsuFaces.Add(LoadSprite($"{ArtRoot}/UI/face_{f}.png"));
            Sprite ui(string n) => LoadSprite($"{ArtRoot}/UI/{n}.png");
            c.ratingOn = ui("ui_rating_on"); c.ratingOff = ui("ui_rating_off");
            c.lockClosed = ui("ui_lock"); c.lockBroken = ui("ui_lock_broken");
            c.iconMenu = ui("ui_menu"); c.iconHome = ui("ui_home"); c.iconBook = ui("ui_book"); c.iconSound = ui("ui_sound");
            c.iconGold = ui("ui_gold"); c.iconAd = ui("ui_ad"); c.iconHint = ui("ui_hint"); c.iconRetry = ui("ui_retry");
            c.heartFull = ui("ui_heart"); c.iconBag = ui("ui_bag"); c.heartEmpty = ui("ui_heart_empty");
            c.sounds = new List<NamedSound>();
            foreach (var n in new[] { "tap", "dig", "found", "tool", "locked", "craft_ok", "craft_fail", "clear", "unlock", "button", "popup", "rating", "title_in" })
            {
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/Audio/{n}.wav");
                if (clip != null) c.sounds.Add(new NamedSound { name = n, clip = clip });
            }
            c.music = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/music_island.ogg");
            c.musicTitle = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/music_title.ogg");
            c.musicMap = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/music_map.ogg");

            Sprite cut(string n) => LoadSprite($"{ArtRoot}/Cuts/{n}.png");
            c.prologue = new List<Cut>
            {
                new Cut(cut("P2"), "오운수, 28세.\n이름에 '운'이 두 번 들어간다.\n실제 운은 0번."),
                new Cut(cut("P2"), "사회자: “1등, 크루즈 여행! 오운수 씨!”\n운수: “...제가요?”"),
                new Cut(cut("P3"), "운수: “드디어 내 인생에도 볕이 드는구나.”"),
                new Cut(cut("P3b"), "그날 밤, 맑음이라던 하늘이 뒤집혔다.\n\n방송: “승객 여러분, 구명조끼를 받아\n갑판으로 모여 주세요!”"),
                new Cut(cut("P3b"), "...마지막 조끼는\n운수 바로 앞 사람에게 돌아갔다."),
                new Cut(cut("P4"), "운수: “잠깐, 구명조끼 제 거는요?!”"),
                new Cut(cut("P4"), "인생 첫 당첨의 유효기간은\n딱 사흘이었다."),
                new Cut(cut("P6"), "운수: “...역시.”"),
            };
            c.ending = new List<Cut>
            {
                new Cut(cut("E1"), "운수: “잘 있어라, 집주인.”"),
                new Cut(null, "3주 뒤, 서울.\n운수의 유명세는 딱 15초였다.\n\n운수: “이제 평범하게 살 거야.”"),
                new Cut(null, "옥상에서 빨래를 너는 운수.\n\n운수: “일기예보 맑음이래. 그럼 괜찮겠지.”"),
                new Cut(cut("E4"), "운수: “...역시.”"),
                new Cut(cut("E5"), "수첩: “또 만났군. 이번엔 옥상인가?”\n운수: “누구세요 도대체?!”\n\n<size=36>챕터 2 · 옥상</size>"),
            };
            EditorUtility.SetDirty(c);
            return c;
        }

        /// <summary>그림 파일을 스프라이트로 가져오도록 설정하고 불러온다.</summary>
        static Sprite LoadSprite(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Debug.LogWarning($"[Survive] 그림을 찾을 수 없어요: {path}");
                return null;
            }
            if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single || importer.mipmapEnabled)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.maxTextureSize = 2048;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        const string GameScenePath = "Assets/Scenes/Game.unity";

        /// <summary>Game 씬을 만들거나 열고, GameRoot에 콘텐츠를 연결한다. 빌드 목록 맨 앞에 넣는다.</summary>
        static bool SetupGameScene(GameContent content, bool askToSave = true)
        {
            if (askToSave)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
            }
            else
            {
                EditorSceneManager.SaveOpenScenes();
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(GameScenePath) != null)
            {
                EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);
            }
            else
            {
                EnsureFolder("Assets", "Scenes");
                var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                var cam = Camera.main;
                if (cam != null)
                {
                    cam.clearFlags = CameraClearFlags.SolidColor;
                    cam.backgroundColor = new Color(0.17f, 0.17f, 0.16f);
                }
                EditorSceneManager.SaveScene(scene, GameScenePath);
            }

            var root = Object.FindAnyObjectByType<Survive.UI.GameRoot>();
            if (root == null)
            {
                var go = new GameObject("GameRoot");
                root = go.AddComponent<Survive.UI.GameRoot>();
            }
            root.content = content;
            EditorUtility.SetDirty(root);
            EditorSceneManager.MarkSceneDirty(root.gameObject.scene);
            EditorSceneManager.SaveScene(root.gameObject.scene);

            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            scenes.RemoveAll(s => s.path == GameScenePath);
            scenes.Insert(0, new EditorBuildSettingsScene(GameScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            return true;
        }

        [MenuItem("Survive/버튼 테스트 화면 배치 (현재 씬)")]
        static void PlaceDebugPlayerMenu()
        {
            var stages = new List<StageData>();
            foreach (var id in new[] { "1-1", "1-2", "1-3", "1-4", "1-5", "1-6", "1-7", "1-8", "1-9", "1-10", "1-11" })
            {
                var s = AssetDatabase.LoadAssetAtPath<StageData>($"{Root}/Stages/Stage_{id}.asset");
                if (s != null) stages.Add(s);
            }
            if (stages.Count == 0)
            {
                EditorUtility.DisplayDialog("버튼 테스트 화면", "먼저 Survive → 챕터 1 데이터 만들기를 실행하세요.", "확인");
                return;
            }
            PlaceDebugPlayer(stages);
        }

        // ───────── 도우미 ─────────

        static ItemStack S(ItemData item, int count) => new ItemStack(item, count);

        static int AssetCount<T>() where T : Object => AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { Root }).Length;

        static ExploreSpot Spot(string id, string label, float x, float y, float w, float h, SpotAction action,
            ItemData[] finds, int taps = 1, ItemData tool = null, string locked = null, string progress = null, string emptyMsg = null,
            SpotFx fx = SpotFx.Sand, Vector4? remove = null, ItemTransform[] changes = null)
        {
            var sp = new ExploreSpot
            {
                id = id, label = label, position = new Vector2(x, y), size = new Vector2(w, h),
                action = action, tapsPerFind = taps, requiredTool = tool, finds = new List<ItemData>(finds),
                lockedMessage = locked ?? "",
                fx = fx, removeOnEmpty = remove.HasValue, removeRect = remove ?? Vector4.zero,
                transforms = changes != null ? new List<ItemTransform>(changes) : new List<ItemTransform>(),
            };
            if (progress != null) sp.progressMessage = progress;
            if (emptyMsg != null) sp.emptyMessage = emptyMsg;
            return sp;
        }

        /// <summary>꽝 오브젝트: 눌러도 아무것도 없고 운수가 한마디만 한다</summary>
        static ExploreSpot Decoy(string id, string label, float x, float y, float w, float h, SpotFx fx, string line)
        {
            var sp = Spot(id, label, x, y, w, h, SpotAction.Search, new ItemData[0], fx: fx, emptyMsg: line);
            sp.decoy = true;
            return sp;
        }

        static ItemTransform Change(ItemData input, ItemData output, string line, bool undo = false)
            => new ItemTransform { input = input, output = output, line = line, undo = undo };

        static StructurePlace Place(ItemData item, float x, float y, float w, float h, int minCount = 1)
            => new StructurePlace { item = item, position = new Vector2(x, y), size = new Vector2(w, h), minCount = minCount };

        static ItemData Item(string id, string name, string desc, bool structure = false, bool failure = false, bool tool = false)
        {
            var item = GetOrCreate<ItemData>($"{Root}/Items/Item_{id}.asset");
            item.id = id;
            item.displayName = name;
            item.description = desc;
            item.isStructure = structure;
            item.isFailure = failure;
            item.isTool = tool;
            item.icon = LoadSprite($"{ArtRoot}/Icons/{id}.png");
            EditorUtility.SetDirty(item);
            return item;
        }

        static readonly Dictionary<RecipeData, string> recipeIds = new Dictionary<RecipeData, string>();
        static readonly HashSet<string> touched = new HashSet<string>();

        /// <summary>이번 실행에서 만들지 않은 옛 물건·조합·조합표 에셋을 지운다 (설계가 바뀐 경우).</summary>
        static void RemoveStaleAssets()
        {
            foreach (var folder in new[] { $"{Root}/Items", $"{Root}/Recipes", Root })
            {
                foreach (var guid in AssetDatabase.FindAssets("t:ScriptableObject", new[] { folder }))
                {
                    var path = AssetDatabase.GUIDToAssetPath(guid);
                    if (System.IO.Path.GetDirectoryName(path).Replace('\\', '/') != folder) continue;
                    var t = AssetDatabase.GetMainAssetTypeAtPath(path);
                    if (t != typeof(ItemData) && t != typeof(RecipeData) && t != typeof(RecipeBook)) continue;
                    if (!touched.Contains(path)) AssetDatabase.DeleteAsset(path);
                }
            }
            touched.Clear();
        }

        static RecipeData Recipe(string id, ItemData a, ItemData b, ItemData result)
        {
            var r = GetOrCreate<RecipeData>($"{Root}/Recipes/Recipe_{id}.asset");
            recipeIds[r] = id;
            r.a = a;
            r.b = b;
            r.result = result;
            EditorUtility.SetDirty(r);
            return r;
        }

        static StageData Stage(string id, string title, string text, string hint, string journal,
            int capacity, int gold, ItemData goal, RecipeBook book, ItemStack[] start, ExploreSpot[] spots, StructurePlace[] places = null, ItemStack[] goalParts = null)
        {
            var s = GetOrCreate<StageData>($"{Root}/Stages/Stage_{id}.asset");
            s.stageId = id;
            s.situationTitle = title;
            s.situationText = text;
            s.notebookHint = hint;
            s.journalEntry = journal;
            s.bagCapacity = capacity;
            s.goldReward = gold;
            s.goal = goal;
            s.recipeBook = book;
            s.startItems = new List<ItemStack>(start);
            s.goalParts = goalParts != null ? new List<ItemStack>(goalParts) : new List<ItemStack>();
            s.spots = new List<ExploreSpot>(spots);
            s.structurePlaces = places != null ? new List<StructurePlace>(places) : new List<StructurePlace>();
            EditorUtility.SetDirty(s);
            return s;
        }

        static T GetOrCreate<T>(string path) where T : ScriptableObject
        {
            touched.Add(path);
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        static void EnsureFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder($"{parent}/{name}"))
                AssetDatabase.CreateFolder(parent, name);
        }

        static void PlaceDebugPlayer(List<StageData> stages)
        {
            var player = Object.FindAnyObjectByType<DebugPlayer>();
            if (player == null)
            {
                var go = new GameObject("DebugPlayer");
                player = go.AddComponent<DebugPlayer>();
                Undo.RegisterCreatedObjectUndo(go, "Create DebugPlayer");
            }
            player.stages = stages;
            EditorUtility.SetDirty(player);
            EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
        }
    }
}

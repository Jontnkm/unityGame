using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Survive.EditorTools
{
    /// <summary>챕터 2 · 옥상: 물건, 조합표, 스테이지 2-1 ~ 2-11. (Ch2/tools/spec.py에서 만든 코드)</summary>
    public static partial class Chapter1DataBuilder
    {
        const string Root2 = "Assets/Data/Chapter2";

        static ChapterContent BuildChapter2()
        {
            Root = Root2;
            touched.Clear();
            EnsureFolder("Assets/Data", "Chapter2");
            EnsureFolder(Root, "Items");
            EnsureFolder(Root, "Recipes");
            EnsureFolder(Root, "Stages");

            var kimchiVinyl = Item("kimchi_vinyl", "김장 비닐", "장독을 덮고 있던 커다란 김장 비닐. 비는 확실히 막는다. 머리가 들어갈 구멍만 있으면...");
            var clothespin = Item("clothespin", "빨래집게", "비둘기 둥지에서 꺼낸 빨래집게. 뭔가를 꽉 집어 둘 수 있다.");
            var boxCutter = Item("box_cutter", "커터칼", "택배 상자에 같이 들어 있던 커터칼. 비닐 정도는 쉽게 자른다.");
            var chili = Item("chili", "풋고추", "화분에서 딴 고추. 맵다는 소문만 무성하다.");
            var holedVinyl = Item("holed_vinyl", "구멍 낸 비닐", "가운데에 머리 구멍을 냈다. 그런데 자꾸 흘러내린다. 집어 둘 게 필요하다.");
            var raincoat = Item("raincoat", "비닐 우비", "김장 비닐 우비. 김치 냄새가 살짝 난다. 비는 완벽하게 막는다.");
            var remote = Item("remote", "리모컨", "소파 틈에서 나온 리모컨. 건전지 뚜껑이 꽉 잠겨 있다. 납작한 게 있으면 열 수 있겠다.");
            var coin = Item("coin", "100원 동전", "화분 흙 속에서 나온 동전. 납작해서 뭔가를 비틀어 열기 좋다.");
            var flashlightEmpty = Item("flashlight_empty", "빈 손전등", "대야 밑에 있던 손전등. 건전지가 없다.");
            var battery = Item("battery", "건전지", "리모컨에서 빼낸 건전지 두 개. 아직 살아 있다.");
            var flashlight = Item("flashlight", "손전등", "불이 들어온다! 문명의 빛이다.");
            var umbrella = Item("umbrella", "우산", "물탱크 사다리에 걸려 있던 우산. 바람에 뒤집히면 그릇 같아진다.");
            var bucket = Item("bucket", "양동이", "고추 화분 받침으로 쓰던 양동이. 뭔가를 받쳐 세우기 좋다.");
            var mug = Item("mug", "머그컵", "장독 뚜껑 위에 놓여 있던 머그컵. 뭔가를 담아 올 수 있다.");
            var coffeeFilter = Item("coffee_filter", "커피 필터", "캠핑 의자 텀블러 속에 있던 커피 필터. 물을 거르는 데 딱이다.");
            var wetNewspaper = Item("wet_newspaper", "젖은 신문", "흠뻑 젖은 신문. 운세란: 오늘은 물조심.");
            var rainCatcher = Item("rain_catcher", "빗물 받이", "뒤집은 우산을 양동이에 꽂았다. 빗물이 쏙쏙 모인다.", structure: true);
            var rainCup = Item("rain_cup", "빗물 컵", "빗물 받이에서 받은 빗물. 먼지가 동동 떠 있다. 걸러야겠다.");
            var cleanRain = Item("clean_rain", "마실 물", "필터로 거른 빗물. 서울 하늘 맛이 난다.");
            var butane = Item("butane", "부탄가스", "장독 속에 왜 이게... 집주인의 비밀 창고였나.");
            var burner = Item("burner", "휴대용 버너", "스티로폼 텃밭 밑에서 나온 버너. 가스만 끼우면 된다.");
            var pot = Item("pot", "냄비", "화분 받침으로 쓰이던 양은 냄비. 라면은 역시 양은 냄비.");
            var ramenPack = Item("ramen_pack", "라면 봉지", "비상 상자 속 라면. 유통기한... 괜찮다, 라면은 안 상한다.");
            var litBurner = Item("lit_burner", "켠 버너", "파란 불꽃이 올라온다. 뭐든 올려 끓일 수 있다.", structure: true);
            var waterPot = Item("water_pot", "물 냄비", "빗물을 받은 냄비. 끓이기만 하면 된다.");
            var boilingWater = Item("boiling_water", "끓는 물", "보글보글. 이제 넣기만 하면 된다.");
            var ramen = Item("ramen", "라면", "태풍 속 옥상 라면. 인생 라면이다.");
            var broom = Item("broom", "빗자루", "창고 문에 기대 있던 빗자루. 자루가 길다.");
            var wireHanger = Item("wire_hanger", "철사 옷걸이", "빨랫줄 끝에 걸린 철사 옷걸이. 구부리면 갈고리가 된다.");
            var hookPole = Item("hook_pole", "갈고리 장대", "빗자루 끝에 옷걸이 갈고리를 달았다. 높은 곳에 걸린 걸 끌어내릴 수 있다.", tool: true);
            var wetShirt = Item("wet_shirt", "젖은 셔츠", "안테나에서 되찾은 셔츠. 물을 한 바가지 먹었다. 따뜻한 바람이 있으면 마를 텐데.");
            var dryShirt = Item("dry_shirt", "마른 셔츠", "바삭하게 마른 셔츠. 남의 집 실외기 바람 덕분이다.");
            var shrimpChips = Item("shrimp_chips", "새우깡", "소파 밑에서 나온 새우깡. 손이 가요 손이 가.");
            var paperPlate = Item("paper_plate", "종이 접시", "바비큐 그릴 속 종이 접시. 뭔가를 담아 내밀 수 있다.");
            var beerCan = Item("beer_can", "미지근한 맥주", "테이블 위에 있던 맥주. 미지근하다. 새우깡이랑 잘 어울리겠지만... 참자.");
            var shrimpBait = Item("shrimp_bait", "새우깡 접시", "새우깡을 접시에 수북이 담았다. 갈매기라면 못 참는다.", tool: true);
            var keySplash = Item("key_splash", "배수구로 간 열쇠", "끼룩이가 새우깡에 정신 팔린 사이 열쇠를 떨어뜨렸다. 퐁당. 배수구로.");
            var magnet = Item("magnet", "냉장고 자석", "버려진 냉장고 문에 붙어 있던 자석. 쇠붙이를 끌어당긴다.");
            var fishingLine = Item("fishing_line", "낚싯줄", "화분 지지대에 감겨 있던 투명 낚싯줄. 질기다.");
            var chopsticks = Item("chopsticks", "나무젓가락", "짜장면 그릇에 남아 있던 새 젓가락. 길고 곧다.");
            var magnetLine = Item("magnet_line", "자석 줄", "자석에 낚싯줄을 묶었다. 손잡이가 있으면 낚시가 되겠다.");
            var magnetRod = Item("magnet_rod", "자석 낚싯대", "젓가락 끝에 자석 줄을 달았다. 좁은 틈 속 쇠붙이를 낚을 수 있다.", tool: true);
            var storageKey = Item("storage_key", "창고 열쇠", "건져 냈다! 녹슨 창고 열쇠. 끼룩이 침이 묻어 있다.");
            var phoneLow = Item("phone_low", "휴대폰 (3%)", "배터리 3%. 쓰는 순간 꺼질 것 같다. 아끼는 중.");
            var handRadio = Item("hand_radio", "손잡이 라디오", "손잡이를 돌리면 전기가 생기는 비상 라디오. 충전 단자가 있다.");
            var cable = Item("cable", "충전 케이블", "엉킨 전선 뭉치에서 찾은 휴대폰 케이블. 단자가 맞는다!");
            var charger = Item("charger", "손잡이 충전기", "라디오에 케이블을 꽂았다. 손잡이를 돌리면 충전이 된다.");
            var phoneCharged = Item("phone_charged", "충전된 휴대폰", "팔 빠지게 돌려서 40%. 집주인 답장: \"월세 내일까지\".");
            var stringLights = Item("string_lights", "전구 줄", "크리스마스 장식 전구. 전기만 있으면 반짝인다.");
            var powerBank = Item("power_bank", "보조배터리", "캐리어 앞주머니에 있던 보조배터리. 꽉 차 있다! 휴대폰 단자는 안 맞는다.");
            var foamBoard = Item("foam_board", "스티로폼 판", "텃밭 상자 뚜껑. 넓고 가볍다. 뭔가를 쓰거나 꽂기 좋다.");
            var marker = Item("marker", "매직", "굵은 검정 매직. 크게 쓰면 멀리서도 보인다.");
            var helpBoard = Item("help_board", "HELP 판", "스티로폼에 HELP라고 크게 썼다. 밤에는 안 보이겠다.");
            var litLights = Item("lit_lights", "켠 전구 줄", "보조배터리에 꽂았더니 반짝반짝! 크리스마스가 왔다.");
            var helpSign = Item("help_sign", "빛나는 HELP 간판", "전구로 테두리를 두른 HELP 간판. 하늘에서도 보인다.", structure: true);
            var foldingLadder = Item("folding_ladder", "접이 사다리", "창고 뒤에 숨어 있던 알루미늄 사다리. 펴면 꽤 길다.");
            var nylonRope = Item("nylon_rope", "빨랫줄", "건조대에서 푼 파란 빨랫줄. 사다리를 묶어 고정할 수 있다.");
            var brick = Item("brick", "벽돌", "쌓여 있던 벽돌 하나. 무겁고 단단하다.");
            var tiedLadder = Item("tied_ladder", "묶은 사다리", "사다리를 쭉 펴고 빨랫줄로 묶었다. 난간에 걸쳐 볼까?");
            var ladderBridge = Item("ladder_bridge", "사다리 다리", "옆 옥상까지 걸쳤다! ...50cm 모자라지만.", structure: true);
            var ladder = Item("ladder", "사다리", "사다리 다리를 다시 거둬 왔다. 높은 데 오르는 데는 문제없다.", tool: true);
            var signalBar = Item("signal_bar", "안테나 한 칸", "물탱크 꼭대기에서 잡힌 안테나 한 칸. 놓치면 안 된다!");
            var call119 = Item("call_119", "119 신고", "\"옥상에 갇혔어요. 네, 밤새요.\"");
            var chiliGreenhouse = Item("chili_greenhouse", "고추 비닐하우스", "비닐로 고추를 덮어 줬다. 고추는 행복해졌다. 나는 젖었다.", failure: true);
            var coinFlashlight = Item("coin_flashlight", "동전 낀 손전등", "건전지 자리에 동전을 넣었다. 빠지지도 않는다.", failure: true);
            var inkWater = Item("ink_water", "신문 잉크물", "신문지로 걸렀더니 잉크가 다 녹아 나왔다. 오늘의 뉴스 맛.", failure: true);
            var chiliSoup = Item("chili_soup", "고추만 끓인 물", "라면도 없이 고추만 끓였다. 눈물이 나는 건 매워서다.", failure: true);
            var burntRamen = Item("burnt_ramen", "봉지째 탄 라면", "봉지를 안 뜯고 불에 올렸다. 비닐 타는 냄새.", failure: true);
            var burntShirt = Item("burnt_shirt", "탄 셔츠", "불에 말리려다 구멍이 났다. 이제 크롭티다.", failure: true);
            var emptyChipBag = Item("empty_chip_bag", "빈 새우깡 봉지", "맥주 한 모금에 새우깡 한 줌... 정신 차리니 다 먹었다.", failure: true);
            var deadPhone = Item("dead_phone", "먹통 휴대폰", "자석을 대 봤더니 화면이 이상해졌다. 진짜 3%가 0%가 됐다.", failure: true);
            var drownedPhone = Item("drowned_phone", "물에 빠진 휴대폰", "빗물 받이에 퐁당. 쌀통이 필요하다.", failure: true);
            var shortCircuit = Item("short_circuit", "합선된 전구", "젖은 데 갖다 댔더니 파직! 전구가 다 나갔다.", failure: true);
            var brokenLadder = Item("broken_ladder", "부러진 사다리", "벽돌로 두드려 펴려다 경첩이 부러졌다.", failure: true);
            var meltedPhone = Item("melted_phone", "녹은 휴대폰", "따뜻하게 해 주려다 녹여 버렸다. 배터리가 부풀었다.", failure: true);
            var weirdThing = Item("weird_thing", "정체불명의 물건", "조합표에 없는 조합을 하면 나온다.", failure: true);

            recipeIds.Clear();
            var recipes = new List<RecipeData>
            {
                Recipe("holed_vinyl", boxCutter, kimchiVinyl, holedVinyl),
                Recipe("raincoat", holedVinyl, clothespin, raincoat),
                Recipe("fail_chili_greenhouse", kimchiVinyl, chili, chiliGreenhouse),
                Recipe("battery", remote, coin, battery),
                Recipe("flashlight", flashlightEmpty, battery, flashlight),
                Recipe("fail_coin_flashlight", flashlightEmpty, coin, coinFlashlight),
                Recipe("rain_catcher", umbrella, bucket, rainCatcher),
                Recipe("rain_cup", mug, rainCatcher, rainCup),
                Recipe("clean_rain", rainCup, coffeeFilter, cleanRain),
                Recipe("fail_ink_water", rainCup, wetNewspaper, inkWater),
                Recipe("lit_burner", butane, burner, litBurner),
                Recipe("water_pot", pot, rainCatcher, waterPot),
                Recipe("boiling_water", waterPot, litBurner, boilingWater),
                Recipe("ramen", boilingWater, ramenPack, ramen),
                Recipe("fail_chili_soup", boilingWater, chili, chiliSoup),
                Recipe("fail_burnt_ramen", ramenPack, litBurner, burntRamen),
                Recipe("hook_pole", broom, wireHanger, hookPole),
                Recipe("fail_burnt_shirt", wetShirt, litBurner, burntShirt),
                Recipe("shrimp_bait", shrimpChips, paperPlate, shrimpBait),
                Recipe("fail_empty_chip_bag", shrimpChips, beerCan, emptyChipBag),
                Recipe("magnet_line", magnet, fishingLine, magnetLine),
                Recipe("magnet_rod", magnetLine, chopsticks, magnetRod),
                Recipe("fail_dead_phone", magnet, phoneLow, deadPhone),
                Recipe("charger", handRadio, cable, charger),
                Recipe("phone_charged", charger, phoneLow, phoneCharged),
                Recipe("fail_drowned_phone", phoneLow, rainCatcher, drownedPhone),
                Recipe("help_board", foamBoard, marker, helpBoard),
                Recipe("lit_lights", stringLights, powerBank, litLights),
                Recipe("help_sign", helpBoard, litLights, helpSign),
                Recipe("fail_short_circuit", stringLights, rainCatcher, shortCircuit),
                Recipe("tied_ladder", foldingLadder, nylonRope, tiedLadder),
                Recipe("fail_broken_ladder", foldingLadder, brick, brokenLadder),
                Recipe("call_119", phoneCharged, signalBar, call119),
                Recipe("fail_melted_phone", phoneCharged, litBurner, meltedPhone),
            };

            RecipeBook BookFor(string bookId, params string[] ids)
            {
                var b = GetOrCreate<RecipeBook>($"{Root}/RecipeBook_{bookId}.asset");
                var set = new HashSet<string>(ids);
                b.recipes = recipes.FindAll(r => set.Contains(recipeIds[r]));
                b.genericFailure = weirdThing;
                EditorUtility.SetDirty(b);
                return b;
            }

            var stages = new List<StageData>
            {
                Stage("2-1", "비를 피해야 해요",
                    "해 질 녘 옥상. 빨래를 걷으러 올라왔더니 문이 잠겼다. 빗방울이 굵어진다.",
                    "비닐은 우산보다 넓다. 머리 들어갈 구멍 하나, 꽉 집어 줄 것 하나면 옷이 된다.",
                    "옥상 1시간째. 김장 비닐로 우비를 만들었다. 김치 냄새가 나는 우비. 따뜻하다.",
                    6, 40, raincoat, BookFor("2-1", "holed_vinyl", "raincoat", "fail_chili_greenhouse"),
                    start: new ItemStack[0],
                    spots: new[]
                    {
                        Decoy("shed", "창고", 0.885f, 0.600f, 0.150f, 0.320f, SpotFx.Stone, "창고는 자물쇠로 잠겨 있다. 열쇠는... 집주인한테 있겠지."),
                        Decoy("door", "옥상 문", 0.330f, 0.600f, 0.110f, 0.360f, SpotFx.Stone, "철컥철컥... 안 열린다. 분명히 잠겼다."),
                        Decoy("tank", "물탱크", 0.190f, 0.920f, 0.150f, 0.120f, SpotFx.Water, "물탱크. 올라가 봤자 비만 더 맞는다."),
                        Decoy("antenna", "TV 안테나", 0.340f, 0.920f, 0.100f, 0.120f, SpotFx.Stone, "안테나. 오늘 저녁 드라마는 글렀다."),
                        Decoy("laundry", "빨래", 0.610f, 0.660f, 0.220f, 0.120f, SpotFx.Water, "빨래! ...다 젖었다. 이것 때문에 올라온 건데."),
                        Decoy("ac", "실외기", 0.155f, 0.490f, 0.150f, 0.110f, SpotFx.Stone, "실외기. 따뜻한 바람... 남의 집 거다."),
                        Decoy("planters", "상추 텃밭", 0.850f, 0.360f, 0.180f, 0.090f, SpotFx.Leaves, "상추. 생으로는 좀..."),
                        Decoy("pigeons", "비둘기", 0.670f, 0.310f, 0.130f, 0.110f, SpotFx.Leaves, "비둘기들도 비 맞는 중. 동지들이다."),
                        Decoy("basin", "빨간 대야", 0.860f, 0.240f, 0.140f, 0.080f, SpotFx.Water, "빨간 대야. 빗물이 벌써 반이다."),
                        Decoy("hose", "호스", 0.950f, 0.180f, 0.100f, 0.080f, SpotFx.Water, "호스. 지금은 물이 넘쳐 난다."),
                        Decoy("slipper", "슬리퍼", 0.835f, 0.120f, 0.100f, 0.060f, SpotFx.Stone, "슬리퍼 한 짝. 나머지는 4층 아래로 떨어졌나."),
                        Decoy("drain", "배수구", 0.680f, 0.050f, 0.160f, 0.070f, SpotFx.Water, "배수구. 물이 콸콸 빠진다."),
                        Decoy("jars", "장독", 0.270f, 0.170f, 0.150f, 0.300f, SpotFx.Stone, "장독. 된장 냄새가 솔솔."),
                        Spot("jar", "비닐 덮인 장독", 0.120f, 0.360f, 0.230f, 0.130f, SpotAction.Dig, finds: new ItemData[] { kimchiVinyl }, taps: 2, progress: "벽돌이 무거워... 비닐을 빼내는 중!", emptyMsg: "비닐 벗긴 장독. 김치야 미안, 잠깐만 빌릴게.", fx: SpotFx.Water),
                        Spot("nest", "비둘기 둥지", 0.155f, 0.575f, 0.130f, 0.070f, SpotAction.Dig, finds: new ItemData[] { clothespin }, taps: 2, progress: "구구구! 비둘기가 째려본다... 하나만!", emptyMsg: "둥지는 남겨 두자. 집 없는 서러움은 내가 잘 안다.", fx: SpotFx.Leaves),
                        Spot("box", "택배 상자", 0.410f, 0.440f, 0.080f, 0.090f, SpotAction.Search, finds: new ItemData[] { boxCutter }, emptyMsg: "빈 상자. 수신인: 집주인. 미안합니다.", fx: SpotFx.Wood),
                        Spot("chili", "고추 화분", 0.955f, 0.470f, 0.090f, 0.180f, SpotAction.Search, finds: new ItemData[] { chili }, emptyMsg: "고추가 비를 맞고 신났다.", fx: SpotFx.Leaves),
                    },
                    places: null),
                Stage("2-2", "정전, 너무 어두워요",
                    "번쩍! 쾅! 동네 전체가 정전됐다. 아무것도 안 보인다.",
                    "빛은 멀리 있지 않다. 리모컨 속에도 힘이 산다. 뚜껑은 납작한 것으로 비틀어라.",
                    "옥상 3시간째. 리모컨 건전지로 손전등을 켰다. TV는 못 보지만 앞은 보인다.",
                    6, 40, flashlight, BookFor("2-2", "battery", "flashlight", "fail_coin_flashlight"),
                    start: new[] { S(raincoat, 1) },
                    spots: new[]
                    {
                        Decoy("shed", "창고", 0.910f, 0.500f, 0.170f, 0.320f, SpotFx.Stone, "창고. 아직도 잠겨 있다."),
                        Decoy("door", "옥상 문", 0.210f, 0.600f, 0.110f, 0.340f, SpotFx.Stone, "철컥철컥. 여전히 안 열린다."),
                        Decoy("tank", "물탱크", 0.160f, 0.910f, 0.150f, 0.100f, SpotFx.Water, "물탱크에서 빗물이 줄줄."),
                        Decoy("laundry", "빨래", 0.470f, 0.650f, 0.300f, 0.120f, SpotFx.Water, "빨래는 이제 포기했다."),
                        Decoy("lamp", "가로등", 0.800f, 0.760f, 0.050f, 0.120f, SpotFx.Stone, "가로등도 꺼졌다."),
                        Decoy("windows", "이웃 창문", 0.950f, 0.750f, 0.090f, 0.070f, SpotFx.Stone, "저 집은 왜 불이 들어와? 발전기라도 있나."),
                        Decoy("cat", "고양이", 0.650f, 0.600f, 0.060f, 0.060f, SpotFx.Leaves, "반짝이는 눈 두 개... 야옹? 깜짝이야."),
                        Decoy("ac", "실외기", 0.375f, 0.490f, 0.100f, 0.100f, SpotFx.Stone, "실외기도 멈췄다."),
                        Decoy("jars", "장독", 0.080f, 0.370f, 0.150f, 0.200f, SpotFx.Stone, "장독. 어둠 속에서 보니 무섭다."),
                        Decoy("chair", "부러진 의자", 0.800f, 0.360f, 0.110f, 0.120f, SpotFx.Wood, "부러진 의자. 앉으면 나도 부러진다."),
                        Decoy("planters", "마른 화분", 0.930f, 0.270f, 0.130f, 0.260f, SpotFx.Leaves, "말라 죽은 화분. 나랑 처지가 비슷하다."),
                        Decoy("drain", "배수구", 0.760f, 0.080f, 0.110f, 0.060f, SpotFx.Water, "배수구. 물소리만 들린다."),
                        Spot("sofa", "버려진 소파", 0.610f, 0.430f, 0.320f, 0.150f, SpotAction.Dig, finds: new ItemData[] { remote }, taps: 2, progress: "쿠션 틈을 뒤지는 중... 과자 부스러기만...", emptyMsg: "소파 틈엔 이제 먼지뿐이다.", fx: SpotFx.Wood),
                        Spot("pot", "시든 화분", 0.435f, 0.180f, 0.100f, 0.180f, SpotAction.Dig, finds: new ItemData[] { coin }, taps: 2, progress: "흙 속에 뭔가 반짝...", emptyMsg: "흙만 남았다. 식물아 미안.", fx: SpotFx.Sand),
                        Spot("basin", "엎어진 대야", 0.210f, 0.150f, 0.190f, 0.130f, SpotAction.Search, finds: new ItemData[] { flashlightEmpty }, emptyMsg: "대야 밑엔 이제 달팽이뿐.", fx: SpotFx.Water),
                    },
                    places: null),
                Stage("2-3", "목말라요",
                    "빗줄기가 거세다. 물은 하늘에서 쏟아지는데 마실 물이 없다.",
                    "하늘의 물은 공짜다. 거꾸로 선 우산에 받고, 반드시 걸러 마셔라. 종이라고 다 필터는 아니다.",
                    "옥상 4시간째. 빗물을 받아 커피 필터로 걸러 마셨다. 서울 하늘 맛이 났다.",
                    7, 50, cleanRain, BookFor("2-3", "rain_catcher", "rain_cup", "clean_rain", "fail_ink_water"),
                    start: new[] { S(raincoat, 1), S(flashlight, 1) },
                    spots: new[]
                    {
                        Decoy("shed", "창고", 0.890f, 0.700f, 0.150f, 0.300f, SpotFx.Stone, "창고. 열쇠가 필요하다."),
                        Decoy("door", "옥상 문", 0.120f, 0.600f, 0.100f, 0.380f, SpotFx.Stone, "문에 귀를 대 봤다. 아무도 없다."),
                        Decoy("tank", "물탱크", 0.150f, 0.950f, 0.150f, 0.080f, SpotFx.Water, "물탱크. 수도는 끊겼다."),
                        Decoy("laundry", "빨래", 0.460f, 0.680f, 0.260f, 0.120f, SpotFx.Water, "빨래는... 이제 포기했다."),
                        Decoy("ac", "실외기", 0.760f, 0.500f, 0.100f, 0.160f, SpotFx.Stone, "실외기에서 물이 뚝뚝."),
                        Decoy("planters", "파 텃밭", 0.600f, 0.480f, 0.200f, 0.100f, SpotFx.Leaves, "파가 쑥쑥 자랐다. 파는 행복하다."),
                        Decoy("toolbox", "공구함", 0.970f, 0.510f, 0.050f, 0.050f, SpotFx.Stone, "공구함. 비어 있다. 누가 다 빌려 갔다."),
                        Decoy("snail", "달팽이", 0.040f, 0.660f, 0.040f, 0.050f, SpotFx.Leaves, "달팽이야, 너도 갇혔구나."),
                        Decoy("jar", "장독", 0.100f, 0.190f, 0.200f, 0.240f, SpotFx.Stone, "장독 뚜껑에 빗물이 고였다. 흙먼지 범벅이다."),
                        Decoy("puddle", "웅덩이", 0.520f, 0.140f, 0.300f, 0.140f, SpotFx.Water, "웅덩이. 흙탕물이다. 이건 아니다."),
                        Decoy("drain", "막힌 배수구", 0.290f, 0.070f, 0.160f, 0.100f, SpotFx.Water, "막힌 배수구. 낙엽이 꽉 찼다."),
                        Decoy("chilipot", "고추 화분", 0.905f, 0.380f, 0.130f, 0.200f, SpotFx.Leaves, "고추가 비를 맞고 신났다."),
                        Spot("umbrella", "사다리의 우산", 0.247f, 0.690f, 0.060f, 0.180f, SpotAction.Search, finds: new ItemData[] { umbrella }, emptyMsg: "사다리엔 이제 빗물만 흐른다.", fx: SpotFx.Water, remove: new Vector4(0.219f, 0.600f, 0.276f, 0.781f)),
                        Spot("mug", "머그컵", 0.085f, 0.340f, 0.080f, 0.080f, SpotAction.Search, finds: new ItemData[] { mug }, emptyMsg: "장독 뚜껑 위엔 이제 빗물만.", fx: SpotFx.Stone, remove: new Vector4(0.045f, 0.305f, 0.125f, 0.385f)),
                        Spot("chair", "캠핑 의자", 0.400f, 0.450f, 0.150f, 0.240f, SpotAction.Search, finds: new ItemData[] { coffeeFilter }, emptyMsg: "텀블러 속엔 이제 빗물뿐.", fx: SpotFx.Wood),
                        Spot("bucket", "화분 받침", 0.905f, 0.200f, 0.130f, 0.140f, SpotAction.Dig, finds: new ItemData[] { bucket }, taps: 2, progress: "화분을 들어 올리는 중... 무겁다!", emptyMsg: "화분은 바닥에 내려놨다.", fx: SpotFx.Stone),
                        Spot("newspaper", "젖은 신문", 0.765f, 0.100f, 0.210f, 0.130f, SpotAction.Search, finds: new ItemData[] { wetNewspaper }, emptyMsg: "신문은 이미 가져갔다.", fx: SpotFx.Water, remove: new Vector4(0.655f, 0.020f, 0.875f, 0.180f)),
                    },
                    places: new[] { Place(rainCatcher, 0.470f, 0.300f, 0.120f, 0.200f) }),
                Stage("2-4", "배고파요",
                    "비가 조금 잦아들었다. 저녁도 못 먹었다. 배에서 천둥이 친다.",
                    "불, 물, 그리고 면. 순서를 지켜라. 봉지째 불에 올리는 자는 라면을 먹을 자격이 없다.",
                    "옥상 5시간째. 빗물로 라면을 끓였다. 태풍 속에서 먹는 라면은 미슐랭 3스타다.",
                    8, 50, ramen, BookFor("2-4", "lit_burner", "water_pot", "boiling_water", "ramen", "fail_chili_soup", "fail_burnt_ramen"),
                    start: new[] { S(rainCatcher, 1), S(flashlight, 1) },
                    spots: new[]
                    {
                        Decoy("shed", "창고", 0.900f, 0.600f, 0.160f, 0.300f, SpotFx.Stone, "창고. 아직 잠겨 있다."),
                        Decoy("door", "옥상 문", 0.240f, 0.600f, 0.100f, 0.360f, SpotFx.Stone, "문아, 제발..."),
                        Decoy("tank", "물탱크", 0.180f, 0.930f, 0.150f, 0.100f, SpotFx.Water, "물탱크. 꽉 찼겠지."),
                        Decoy("moon", "달", 0.680f, 0.950f, 0.050f, 0.060f, SpotFx.Stone, "달이 라면 그릇처럼 보인다. 배고프다."),
                        Decoy("laundry", "빨래", 0.530f, 0.700f, 0.360f, 0.130f, SpotFx.Water, "빨래가 축 늘어졌다. 나처럼."),
                        Decoy("lamp", "벽등", 0.160f, 0.750f, 0.040f, 0.060f, SpotFx.Stone, "벽등은 켜지는데... 문은 안 열린다."),
                        Decoy("ac", "실외기", 0.590f, 0.480f, 0.080f, 0.100f, SpotFx.Stone, "실외기. 오늘따라 조용하다."),
                        Decoy("stool", "파란 의자", 0.730f, 0.470f, 0.060f, 0.090f, SpotFx.Wood, "플라스틱 의자. 앉아서 먹으면 되겠다."),
                        Decoy("plants", "화분", 0.700f, 0.530f, 0.060f, 0.100f, SpotFx.Leaves, "관상용 화분. 먹을 수 없다."),
                        Decoy("bottles", "소주병", 0.510f, 0.470f, 0.090f, 0.060f, SpotFx.Stone, "빈 소주병들. 전 세입자의 흔적."),
                        Decoy("jars", "장독", 0.070f, 0.200f, 0.130f, 0.300f, SpotFx.Stone, "고추장 장독. 라면엔 아직 이르다."),
                        Decoy("lettuce", "상추", 0.880f, 0.330f, 0.200f, 0.080f, SpotFx.Leaves, "상추. 생으로는 좀..."),
                        Spot("chili", "고추 화분", 0.100f, 0.560f, 0.160f, 0.180f, SpotAction.Search, finds: new ItemData[] { chili }, emptyMsg: "고추는 하나면 충분하다. 아마도.", fx: SpotFx.Leaves),
                        Spot("openjar", "열린 장독", 0.135f, 0.290f, 0.110f, 0.120f, SpotAction.Dig, finds: new ItemData[] { butane }, taps: 2, progress: "장독 속을 휘젓는 중... 왜 캔 소리가?", emptyMsg: "장독엔 된장만 남았다.", fx: SpotFx.Stone),
                        Spot("box", "비상 상자", 0.350f, 0.470f, 0.100f, 0.100f, SpotAction.Search, finds: new ItemData[] { ramenPack }, emptyMsg: "비상 상자엔 물과 구급약만 남았다.", fx: SpotFx.Wood),
                        Spot("under", "텃밭 상자 밑", 0.860f, 0.150f, 0.180f, 0.120f, SpotAction.Search, finds: new ItemData[] { burner, pot }, emptyMsg: "상자 밑엔 이제 벽돌뿐.", fx: SpotFx.Stone),
                    },
                    places: new[] { Place(rainCatcher, 0.420f, 0.220f, 0.120f, 0.200f), Place(litBurner, 0.600f, 0.200f, 0.110f, 0.160f) }),
                Stage("2-5", "셔츠가 안테나에 걸렸어요",
                    "자정. 바람이 미친 듯이 분다. 내일 면접 셔츠가 안테나 꼭대기로 날아갔다.",
                    "손이 안 닿으면 손을 늘려라. 젖은 건 불이 아니라 바람으로 말린다.",
                    "옥상 6시간째. 셔츠를 되찾아 남의 집 실외기로 말렸다. 면접은 내일 아침이다. 갈 수 있다면.",
                    6, 50, dryShirt, BookFor("2-5", "hook_pole", "fail_burnt_shirt"),
                    start: new[] { S(litBurner, 1), S(flashlight, 1) },
                    spots: new[]
                    {
                        Decoy("shed", "창고", 0.880f, 0.570f, 0.160f, 0.340f, SpotFx.Stone, "창고. 아직도 잠겨 있다."),
                        Decoy("door", "옥상 문", 0.160f, 0.470f, 0.100f, 0.320f, SpotFx.Stone, "바람에 문이 덜컹거린다. 열리진 않는다."),
                        Decoy("tank", "물탱크", 0.140f, 0.750f, 0.150f, 0.140f, SpotFx.Water, "물탱크가 바람에 웅웅 운다."),
                        Decoy("laundry", "빨래", 0.480f, 0.600f, 0.300f, 0.120f, SpotFx.Water, "빨래가 깃발처럼 펄럭인다."),
                        Decoy("antenna", "TV 안테나", 0.200f, 0.800f, 0.150f, 0.300f, SpotFx.Stone, "안테나. 내 셔츠를 인질로 잡고 있다."),
                        Decoy("bag", "날아가는 비닐봉지", 0.690f, 0.800f, 0.080f, 0.090f, SpotFx.Leaves, "비닐봉지가 날아간다. 자유로워 보인다."),
                        Decoy("dish", "위성 안테나", 0.520f, 0.450f, 0.060f, 0.090f, SpotFx.Stone, "위성 안테나. 채널 1번만 나온다."),
                        Decoy("planters", "텃밭", 0.300f, 0.330f, 0.150f, 0.080f, SpotFx.Leaves, "상추가 바람에 눕는다."),
                        Decoy("jars", "장독", 0.100f, 0.220f, 0.180f, 0.300f, SpotFx.Stone, "장독. 이 바람에도 꿈쩍 안 한다. 부럽다."),
                        Decoy("pot", "쓰러진 화분", 0.370f, 0.220f, 0.150f, 0.100f, SpotFx.Sand, "화분이 쓰러졌다. 바람이 장난 아니다."),
                        Decoy("dustpan", "쓰레받기", 0.540f, 0.240f, 0.080f, 0.060f, SpotFx.Stone, "쓰레받기. 지금 청소할 때가 아니다."),
                        Decoy("mop", "대걸레 통", 0.750f, 0.320f, 0.080f, 0.130f, SpotFx.Water, "대걸레. 이 날씨에 청소는 무리."),
                        Decoy("hose", "호스", 0.710f, 0.180f, 0.240f, 0.100f, SpotFx.Water, "호스가 뱀처럼 꿈틀댄다."),
                        Decoy("stool", "날아온 의자", 0.920f, 0.170f, 0.150f, 0.140f, SpotFx.Wood, "의자가 바람에 날아왔다. 누구 거지?"),
                        Decoy("soju", "소주병", 0.565f, 0.120f, 0.090f, 0.050f, SpotFx.Stone, "굴러다니는 소주병. 쨍그랑 하기 전에..."),
                        Decoy("drain", "배수구", 0.760f, 0.050f, 0.120f, 0.060f, SpotFx.Water, "배수구가 꿀꺽꿀꺽."),
                        Spot("ac", "실외기", 0.650f, 0.430f, 0.130f, 0.140f, SpotAction.Search, finds: new ItemData[0], emptyMsg: "따뜻한 바람이 나온다. 젖은 걸 말리기 딱 좋겠다.", fx: SpotFx.Stone, changes: new[] { Change(wetShirt, dryShirt, "실외기 바람에 셔츠가 바삭하게 말랐다. 남의 집 바람이지만.") }),
                        Spot("broom", "빗자루", 0.840f, 0.370f, 0.080f, 0.280f, SpotAction.Search, finds: new ItemData[] { broom }, emptyMsg: "빗자루는 이미 가져갔다.", fx: SpotFx.Wood),
                        Spot("hangers", "옷걸이", 0.735f, 0.610f, 0.090f, 0.070f, SpotAction.Search, finds: new ItemData[] { wireHanger }, emptyMsg: "남은 옷걸이는 바람에 엉켰다.", fx: SpotFx.Stone),
                        Spot("shirt", "안테나 꼭대기 셔츠", 0.405f, 0.900f, 0.150f, 0.180f, SpotAction.UseTool, finds: new ItemData[] { wetShirt }, tool: hookPole, locked: "셔츠가 안테나 꼭대기에서 펄럭인다. 손이 안 닿는다... 끝에 갈고리가 달린 긴 게 있으면.", emptyMsg: "안테나만 휘청인다.", fx: SpotFx.Leaves, remove: new Vector4(0.345f, 0.810f, 0.475f, 0.995f)),
                    },
                    places: new[] { Place(litBurner, 0.300f, 0.120f, 0.110f, 0.160f) }),
                Stage("2-6", "끼룩이가 열쇠를 물고 갔어요",
                    "새벽 2시. 비가 잠깐 그쳤다. 물탱크 위에 끼룩이가 앉아 있다. 부리에 뭔가 반짝인다.",
                    "갈매기의 마음을 얻으려면 새우깡을 주어라. 단, 네가 먼저 먹지 말 것.",
                    "옥상 8시간째. 끼룩이가 새우깡에 넘어가 열쇠를 떨어뜨렸다. 배수구로. 퐁당. ...역시.",
                    6, 50, keySplash, BookFor("2-6", "shrimp_bait", "fail_empty_chip_bag"),
                    start: new[] { S(flashlight, 1) },
                    spots: new[]
                    {
                        Decoy("shed", "창고", 0.850f, 0.600f, 0.180f, 0.300f, SpotFx.Stone, "창고 자물쇠. 끼룩이가 문 게 저 열쇠인가?"),
                        Decoy("door", "옥상 문", 0.100f, 0.500f, 0.110f, 0.350f, SpotFx.Stone, "이 문 열쇠면 좋으련만."),
                        Decoy("moon", "달", 0.640f, 0.930f, 0.060f, 0.080f, SpotFx.Stone, "보름달. 끼룩이 실루엣이 멋있다. 얄밉게."),
                        Decoy("laundry", "빨래", 0.370f, 0.620f, 0.200f, 0.100f, SpotFx.Water, "양말 한 짝이 없다. 끼룩이 짓인가."),
                        Decoy("pigeons", "비둘기 떼", 0.640f, 0.570f, 0.330f, 0.060f, SpotFx.Leaves, "비둘기 떼. 끼룩이랑 사이가 나쁘다."),
                        Decoy("jars", "장독", 0.620f, 0.440f, 0.100f, 0.120f, SpotFx.Stone, "장독. 오늘은 신경 끄자."),
                        Decoy("planters", "상추 텃밭", 0.760f, 0.400f, 0.180f, 0.100f, SpotFx.Leaves, "상추. 끼룩이는 채식을 안 한다."),
                        Decoy("ac", "실외기", 0.950f, 0.400f, 0.080f, 0.150f, SpotFx.Stone, "실외기. 조용하다."),
                        Decoy("ball", "축구공", 0.765f, 0.330f, 0.040f, 0.060f, SpotFx.Stone, "축구공. 끼룩이를 맞힐까? ...아니다, 4층이다."),
                        Decoy("pots", "빈 화분들", 0.920f, 0.250f, 0.100f, 0.180f, SpotFx.Sand, "빈 화분. 아무것도 없다."),
                        Decoy("hose", "호스", 0.920f, 0.090f, 0.160f, 0.100f, SpotFx.Water, "호스. 끼룩이한테 물 뿌리면... 동물 학대다."),
                        Decoy("can", "물뿌리개", 0.270f, 0.400f, 0.040f, 0.060f, SpotFx.Water, "물뿌리개. 비 오는 날엔 실업자다."),
                        Decoy("drain", "배수구", 0.710f, 0.070f, 0.090f, 0.060f, SpotFx.Water, "배수구. 왠지 불길하다."),
                        Spot("table", "접이식 테이블", 0.190f, 0.240f, 0.300f, 0.200f, SpotAction.Search, finds: new ItemData[] { beerCan }, emptyMsg: "테이블엔 재떨이만 남았다.", fx: SpotFx.Wood),
                        Spot("grill", "바비큐 그릴", 0.490f, 0.340f, 0.150f, 0.200f, SpotAction.Search, finds: new ItemData[] { paperPlate }, emptyMsg: "그릴 속엔 기름 냄새만 남았다.", fx: SpotFx.Stone),
                        Spot("sofa", "소파 밑", 0.390f, 0.420f, 0.240f, 0.100f, SpotAction.Dig, finds: new ItemData[] { shrimpChips }, taps: 2, progress: "소파 밑이 어둡다... 바스락 소리가!", emptyMsg: "소파 밑엔 먼지 뭉치뿐.", fx: SpotFx.Wood),
                        Spot("gull", "물탱크 위 끼룩이", 0.155f, 0.930f, 0.090f, 0.100f, SpotAction.UseTool, finds: new ItemData[] { keySplash }, tool: shrimpBait, locked: "끼룩이가 열쇠를 물고 째려본다. 맨손으로 다가가면 날아갈 것 같다... 좋아하는 걸로 꾀어 볼까?", emptyMsg: "끼룩이는 새우깡 먹느라 바쁘다.", fx: SpotFx.Leaves, remove: new Vector4(0.095f, 0.875f, 0.195f, 0.990f)),
                    },
                    places: null),
                Stage("2-7", "배수구에 빠진 열쇠",
                    "새벽 3시. 배수구 깊은 곳에 열쇠가 반짝인다. 손가락이 안 들어간다.",
                    "쇠는 쇠를 부른다. 냉장고에 붙어 살던 녀석을 줄에 매달아 낚아라. 전화기는 멀리.",
                    "옥상 9시간째. 냉장고 자석으로 열쇠를 낚았다. 강태공 운수. 창고 문이 열렸다.",
                    6, 60, storageKey, BookFor("2-7", "magnet_line", "magnet_rod", "fail_dead_phone"),
                    start: new[] { S(phoneLow, 1), S(flashlight, 1) },
                    spots: new[]
                    {
                        Decoy("shed", "창고", 0.860f, 0.620f, 0.140f, 0.300f, SpotFx.Stone, "창고 자물쇠. 열쇠만 건지면..."),
                        Decoy("door", "옥상 문", 0.240f, 0.640f, 0.120f, 0.360f, SpotFx.Stone, "이 문 말고, 창고 열쇠다."),
                        Decoy("tank", "물탱크", 0.200f, 0.950f, 0.140f, 0.100f, SpotFx.Water, "물탱크. 끼룩이는 어디 갔지."),
                        Decoy("house", "옆집", 0.800f, 0.880f, 0.120f, 0.120f, SpotFx.Stone, "옆집 불이 켜져 있다. 아무도 안 내다본다."),
                        Decoy("ac", "실외기", 0.390f, 0.550f, 0.100f, 0.120f, SpotFx.Stone, "실외기. 오늘 많이 고생한다."),
                        Decoy("wheel", "자전거 바퀴", 0.830f, 0.500f, 0.110f, 0.220f, SpotFx.Stone, "자전거 바퀴. 자전거는 어디 갔지?"),
                        Decoy("tires", "폐타이어", 0.950f, 0.450f, 0.080f, 0.200f, SpotFx.Stone, "폐타이어. 고무 냄새."),
                        Decoy("jars", "장독", 0.080f, 0.400f, 0.150f, 0.250f, SpotFx.Stone, "장독. 이제 정이 든다."),
                        Decoy("planters", "텃밭", 0.100f, 0.120f, 0.200f, 0.160f, SpotFx.Leaves, "새싹이 올라온다. 희망적이다."),
                        Decoy("crate", "플라스틱 상자", 0.720f, 0.340f, 0.160f, 0.100f, SpotFx.Wood, "빈 우유 상자. 앉기 딱 좋다."),
                        Decoy("can", "참치캔", 0.770f, 0.270f, 0.040f, 0.040f, SpotFx.Stone, "빈 참치캔. 고양이가 다녀갔다."),
                        Decoy("umbrella", "망가진 우산", 0.900f, 0.200f, 0.180f, 0.160f, SpotFx.Water, "망가진 우산. 오늘 우산 운이 없다."),
                        Spot("fridge", "버려진 냉장고", 0.530f, 0.580f, 0.110f, 0.220f, SpotAction.Search, finds: new ItemData[] { magnet }, emptyMsg: "냉장고 안은... 열지 말 걸 그랬다.", fx: SpotFx.Stone),
                        Spot("stakes", "화분 지지대", 0.690f, 0.640f, 0.140f, 0.260f, SpotAction.Search, finds: new ItemData[] { fishingLine }, emptyMsg: "토마토가 혼자 서 있다.", fx: SpotFx.Leaves),
                        Spot("bowl", "짜장면 그릇", 0.720f, 0.420f, 0.100f, 0.070f, SpotAction.Dig, finds: new ItemData[] { chopsticks }, taps: 2, progress: "불어터진 짜장면 사이로... 으, 언제 거지.", emptyMsg: "짜장면은 그냥 두자.", fx: SpotFx.Stone),
                        Spot("drain", "배수구", 0.480f, 0.140f, 0.320f, 0.180f, SpotAction.UseTool, finds: new ItemData[] { storageKey }, tool: magnetRod, locked: "배수구 깊은 곳에 열쇠가 반짝. 손이 안 들어간다... 쇠를 끌어당길 수 있다면.", emptyMsg: "배수구엔 이제 낙엽뿐.", fx: SpotFx.Water),
                    },
                    places: null),
                Stage("2-8", "휴대폰을 살려요",
                    "새벽 4시. 창고가 열렸다! 휴대폰 배터리는 3%. 집주인에게 연락해야 한다.",
                    "전기는 팔에서도 나온다. 손잡이를 돌려라. 단, 물 근처에 전화기를 두지 마라.",
                    "옥상 10시간째. 라디오 손잡이를 돌려 충전했다. 집주인 답장: \"월세 내일까지\". ...그게 다예요?",
                    6, 60, phoneCharged, BookFor("2-8", "charger", "phone_charged", "fail_drowned_phone"),
                    start: new[] { S(phoneLow, 1), S(rainCatcher, 1) },
                    spots: new[]
                    {
                        Decoy("door", "옥상 문", 0.300f, 0.620f, 0.070f, 0.380f, SpotFx.Stone, "옥상 문. 집주인만 연락되면..."),
                        Decoy("tank", "물탱크", 0.320f, 0.930f, 0.120f, 0.120f, SpotFx.Water, "물탱크. 오늘 밤의 증인."),
                        Decoy("ac", "실외기", 0.060f, 0.500f, 0.110f, 0.170f, SpotFx.Stone, "실외기. 여기 사람이 사나?"),
                        Decoy("jars", "장독", 0.180f, 0.470f, 0.130f, 0.170f, SpotFx.Stone, "장독. 손전등으로 비추니 더 무섭다."),
                        Decoy("planters", "텃밭", 0.120f, 0.200f, 0.250f, 0.200f, SpotFx.Leaves, "텃밭. 여기서 농사짓는 집주인... 부지런하다."),
                        Decoy("can", "물뿌리개", 0.190f, 0.080f, 0.080f, 0.130f, SpotFx.Water, "물뿌리개. 오늘은 쉰다."),
                        Decoy("xmas", "크리스마스 상자", 0.590f, 0.630f, 0.150f, 0.130f, SpotFx.Wood, "크리스마스 장식 상자. 지금 12월이지... 아, 맞네."),
                        Decoy("lantern", "랜턴", 0.625f, 0.770f, 0.040f, 0.080f, SpotFx.Stone, "기름 없는 랜턴."),
                        Decoy("cert", "표창장", 0.810f, 0.740f, 0.070f, 0.110f, SpotFx.Wood, "표창장: 집주인 아들 3학년 2반 개근상."),
                        Decoy("bike", "실내 자전거", 0.800f, 0.450f, 0.150f, 0.300f, SpotFx.Stone, "실내 자전거. 옷걸이로 쓰이던 녀석이다."),
                        Decoy("carpet", "둘둘 만 카펫", 0.920f, 0.550f, 0.080f, 0.450f, SpotFx.Wood, "둘둘 만 카펫. 안엔 아무것도 없다. 다행이다."),
                        Decoy("shoes", "등산화", 0.930f, 0.200f, 0.100f, 0.100f, SpotFx.Stone, "등산화. 냄새가 등산 중이다."),
                        Decoy("paint", "페인트 통", 0.560f, 0.300f, 0.100f, 0.100f, SpotFx.Stone, "페인트 통. 굳었다."),
                        Decoy("toolbox", "공구함", 0.650f, 0.310f, 0.080f, 0.080f, SpotFx.Stone, "공구함. 드라이버 하나 없다."),
                        Decoy("mat", "발판", 0.710f, 0.160f, 0.250f, 0.080f, SpotFx.Wood, "발판. \"WELCOME\"... 들어갈 수가 없는데."),
                        Spot("radio", "빨간 라디오", 0.565f, 0.770f, 0.090f, 0.090f, SpotAction.Search, finds: new ItemData[] { handRadio }, emptyMsg: "선반엔 랜턴만 남았다.", fx: SpotFx.Stone, remove: new Vector4(0.520f, 0.725f, 0.610f, 0.820f)),
                        Spot("cables", "엉킨 전선", 0.590f, 0.470f, 0.170f, 0.130f, SpotAction.Dig, finds: new ItemData[] { cable }, taps: 3, progress: "엉킨 전선을 푸는 중... 이건 이어폰, 이건 구형 충전기...", emptyMsg: "나머지는 다 구형 단자다.", fx: SpotFx.Stone),
                    },
                    places: new[] { Place(rainCatcher, 0.330f, 0.200f, 0.120f, 0.200f) }),
                Stage("2-9", "헬기가 지나가요",
                    "동틀 무렵. 두두두두... 헬기 소리! 저 높은 데서 보이게 신호를 보내야 한다.",
                    "글씨는 크게, 빛은 밝게. 하늘은 반짝이는 것을 먼저 본다. 젖은 곳에 전기를 대지 마라.",
                    "옥상 11시간째. 크리스마스 전구로 HELP 간판을 만들었다. 헬기는 그냥 지나갔다. 그래도 예뻤다.",
                    7, 60, helpSign, BookFor("2-9", "help_board", "lit_lights", "help_sign", "fail_short_circuit"),
                    start: new[] { S(rainCatcher, 1) },
                    spots: new[]
                    {
                        Decoy("heli", "헬기", 0.885f, 0.955f, 0.060f, 0.050f, SpotFx.Stone, "헬기! 여기요!! ...지나간다."),
                        Decoy("sun", "해", 0.870f, 0.770f, 0.050f, 0.060f, SpotFx.Stone, "해가 뜬다. 밤새 버텼다."),
                        Decoy("granny", "옆 옥상 할머니", 0.930f, 0.670f, 0.050f, 0.130f, SpotFx.Stone, "옆 옥상 할머니. 쳐다만 보신다."),
                        Decoy("door", "옥상 문", 0.130f, 0.630f, 0.110f, 0.330f, SpotFx.Stone, "옥상 문. 해가 떠도 안 열린다."),
                        Decoy("tank", "물탱크", 0.130f, 0.940f, 0.150f, 0.100f, SpotFx.Water, "물탱크에 노을이 비친다."),
                        Decoy("laundry", "빨래", 0.360f, 0.700f, 0.200f, 0.120f, SpotFx.Water, "수건이 노을빛에 물들었다."),
                        Decoy("shelves", "창고 선반", 0.660f, 0.550f, 0.110f, 0.250f, SpotFx.Wood, "창고 선반. 쓸 만한 건 이미 다 꺼냈다."),
                        Decoy("jars", "장독", 0.480f, 0.430f, 0.130f, 0.180f, SpotFx.Stone, "장독. 이제 친구 같다."),
                        Decoy("ac", "실외기", 0.270f, 0.460f, 0.120f, 0.150f, SpotFx.Stone, "실외기. 고생 많았다."),
                        Decoy("broom", "빗자루", 0.110f, 0.420f, 0.060f, 0.200f, SpotFx.Wood, "빗자루. 또 너냐."),
                        Decoy("plants", "화분들", 0.900f, 0.270f, 0.150f, 0.200f, SpotFx.Leaves, "고추 모종. 하나 따 갈까... 아니다."),
                        Decoy("puddle", "웅덩이", 0.400f, 0.080f, 0.250f, 0.080f, SpotFx.Water, "웅덩이에 노을이 비친다. 예쁘다. 춥다."),
                        Spot("lights", "전구 상자", 0.660f, 0.370f, 0.170f, 0.120f, SpotAction.Search, finds: new ItemData[] { stringLights }, emptyMsg: "상자엔 망가진 장식만 남았다.", fx: SpotFx.Wood),
                        Spot("suitcase", "버려진 캐리어", 0.800f, 0.250f, 0.230f, 0.170f, SpotAction.Dig, finds: new ItemData[] { powerBank }, taps: 2, progress: "지퍼가 뻑뻑하다... 끄응!", emptyMsg: "캐리어엔 헌 옷뿐.", fx: SpotFx.Stone),
                        Spot("lid", "스티로폼 뚜껑", 0.460f, 0.330f, 0.090f, 0.170f, SpotAction.Search, finds: new ItemData[] { foamBoard }, emptyMsg: "뚜껑 없는 상자. 채소가 숨을 쉰다.", fx: SpotFx.Stone),
                        Spot("marker", "택배 상자 위 매직", 0.300f, 0.300f, 0.180f, 0.170f, SpotAction.Search, finds: new ItemData[] { marker }, emptyMsg: "빈 택배 상자.", fx: SpotFx.Wood, remove: new Vector4(0.255f, 0.280f, 0.355f, 0.330f)),
                    },
                    places: new[] { Place(rainCatcher, 0.420f, 0.160f, 0.120f, 0.200f), Place(helpSign, 0.620f, 0.200f, 0.220f, 0.180f) }),
                Stage("2-10", "옆 옥상으로 건너가요",
                    "이른 아침. 비가 갰다. 옆 옥상 문은 열려 있다! 저기까지 건너가기만 하면...",
                    "사다리는 펴면 다리가 된다. 묶어야 버틴다. 벽돌로 두들기지 말고.",
                    "옥상 12시간째. 사다리 다리를 놨다. 50cm 모자랐다. 옆 옥상 할머니가 혀를 찼다.",
                    6, 60, ladderBridge, BookFor("2-10", "tied_ladder", "fail_broken_ladder"),
                    start: new ItemStack[0],
                    spots: new[]
                    {
                        Decoy("door", "옥상 문", 0.120f, 0.620f, 0.090f, 0.330f, SpotFx.Stone, "이 문은 이제 쳐다보기도 싫다."),
                        Decoy("tank", "물탱크", 0.170f, 0.930f, 0.120f, 0.080f, SpotFx.Water, "물탱크. 반짝반짝 빛난다."),
                        Decoy("antenna", "안테나", 0.920f, 0.790f, 0.050f, 0.070f, SpotFx.Stone, "옆집 안테나. 저쪽은 TV 나오겠지."),
                        Decoy("granny", "옆 옥상 할머니", 0.935f, 0.580f, 0.060f, 0.110f, SpotFx.Stone, "할머니: \"총각, 거기서 뭐 혀?\""),
                        Decoy("chilies", "말리는 고추", 0.850f, 0.560f, 0.120f, 0.040f, SpotFx.Leaves, "고추 말리는 중. 냄새가 매콤하다."),
                        Decoy("ac", "실외기", 0.680f, 0.470f, 0.100f, 0.110f, SpotFx.Stone, "실외기. 밤새 수고했다."),
                        Decoy("box", "택배 상자", 0.740f, 0.400f, 0.090f, 0.090f, SpotFx.Wood, "택배 상자. 수신인: 집주인. 또?"),
                        Decoy("steam", "김", 0.270f, 0.380f, 0.060f, 0.100f, SpotFx.Water, "바닥에서 김이 난다. 해가 뜨긴 떴다."),
                        Decoy("boots", "장화", 0.190f, 0.440f, 0.050f, 0.080f, SpotFx.Stone, "장화. 이제 와서?"),
                        Decoy("jars", "장독", 0.060f, 0.300f, 0.120f, 0.250f, SpotFx.Stone, "장독. 밤새 같이 버틴 동지들."),
                        Decoy("planters", "텃밭", 0.180f, 0.100f, 0.330f, 0.150f, SpotFx.Leaves, "상추가 반짝반짝. 비 맞고 컸다."),
                        Decoy("puddle", "웅덩이", 0.550f, 0.150f, 0.300f, 0.100f, SpotFx.Water, "웅덩이에 하늘이 비친다."),
                        Decoy("pigeon1", "비둘기", 0.310f, 0.270f, 0.070f, 0.080f, SpotFx.Leaves, "비둘기. 너도 밤새 고생했다."),
                        Decoy("pigeon2", "비둘기", 0.670f, 0.330f, 0.060f, 0.080f, SpotFx.Leaves, "구구구. 아침 인사인가."),
                        Decoy("pigeon3", "난간 비둘기", 0.950f, 0.420f, 0.060f, 0.080f, SpotFx.Leaves, "저 비둘기는 저쪽으로 쉽게 날아간다. 부럽다."),
                        Spot("ladder", "창고 옆 사다리", 0.280f, 0.570f, 0.060f, 0.200f, SpotAction.Dig, finds: new ItemData[] { foldingLadder }, taps: 2, progress: "사다리가 끼어 있다... 당겨!", emptyMsg: "창고 옆엔 삽만 남았다.", fx: SpotFx.Stone, remove: new Vector4(0.262f, 0.480f, 0.305f, 0.690f)),
                        Spot("rope", "건조대 빨랫줄", 0.600f, 0.660f, 0.140f, 0.080f, SpotAction.Search, finds: new ItemData[] { nylonRope }, emptyMsg: "빨래는 건조대에 그냥 걸쳐 놨다.", fx: SpotFx.Stone),
                        Spot("bricks", "벽돌 더미", 0.600f, 0.470f, 0.080f, 0.120f, SpotAction.Search, finds: new ItemData[] { brick }, emptyMsg: "벽돌은 하나면 됐다.", fx: SpotFx.Stone),
                        Spot("gap", "난간 틈", 0.860f, 0.380f, 0.120f, 0.160f, SpotAction.Search, finds: new ItemData[0], emptyMsg: "옆 옥상까지 2미터쯤. 뭔가 걸칠 게 있으면 건너갈 수 있겠다.", fx: SpotFx.Stone, changes: new[] { Change(tiedLadder, ladderBridge, "영차! 사다리를 걸쳤다! ...어? 50cm 모자라잖아?!") }),
                    },
                    places: new[] { Place(ladderBridge, 0.840f, 0.450f, 0.220f, 0.120f) }),
                Stage("2-11", "구조 요청",
                    "맑은 아침. 아래로 소방차가 지나간다. 신호만 잡히면 119에 전화할 수 있다!",
                    "전파는 높은 곳을 좋아한다. 가장 높은 곳에 올라라. 전화기를 불 가까이 두지 마라.",
                    "옥상 13시간째. 물탱크 위에서 119에 전화했다. 소방관이 온다. 살았다.",
                    6, 80, call119, BookFor("2-11", "call_119", "fail_melted_phone"),
                    start: new[] { S(phoneCharged, 1), S(litBurner, 1) },
                    spots: new[]
                    {
                        Decoy("door", "옥상 문", 0.130f, 0.480f, 0.100f, 0.320f, SpotFx.Stone, "옥상 문. 곧 열린다. 기다려라."),
                        Decoy("tower", "롯데타워", 0.490f, 0.770f, 0.040f, 0.130f, SpotFx.Stone, "저 높은 데서는 신호가 잘 터지겠지."),
                        Decoy("river", "한강", 0.620f, 0.650f, 0.160f, 0.050f, SpotFx.Water, "한강이 보인다. 뷰 하나는 최고다."),
                        Decoy("truck", "소방차", 0.770f, 0.420f, 0.050f, 0.070f, SpotFx.Stone, "소방차! ...우리 동네는 아니다."),
                        Decoy("moto", "배달 오토바이", 0.770f, 0.330f, 0.040f, 0.050f, SpotFx.Stone, "배달 오토바이. 짜장면 배달인가."),
                        Decoy("laundry", "빨래", 0.470f, 0.610f, 0.250f, 0.080f, SpotFx.Water, "빨래가 다 말랐다. 이제야."),
                        Decoy("shed", "창고", 0.920f, 0.300f, 0.120f, 0.380f, SpotFx.Stone, "창고. 고마웠다."),
                        Decoy("shelf", "선반", 0.040f, 0.470f, 0.070f, 0.250f, SpotFx.Wood, "물뿌리개 선반. 정리 잘 돼 있다."),
                        Decoy("stool", "파란 의자", 0.080f, 0.270f, 0.050f, 0.080f, SpotFx.Wood, "플라스틱 의자. 앉아서 구조를 기다리자."),
                        Decoy("jars", "장독", 0.340f, 0.380f, 0.200f, 0.180f, SpotFx.Stone, "장독. 잘 있어라."),
                        Decoy("lettuce", "텃밭", 0.440f, 0.290f, 0.200f, 0.100f, SpotFx.Leaves, "상추. 마지막까지 생으로는 좀..."),
                        Decoy("chili", "고추", 0.520f, 0.430f, 0.100f, 0.150f, SpotFx.Leaves, "고추. 오늘 하루 고추 많이 봤다."),
                        Decoy("ac", "실외기", 0.600f, 0.380f, 0.100f, 0.130f, SpotFx.Stone, "실외기. 너도 고생 많았다."),
                        Decoy("can", "물뿌리개", 0.560f, 0.240f, 0.050f, 0.070f, SpotFx.Water, "초록 물뿌리개."),
                        Decoy("pigeon1", "비둘기", 0.150f, 0.240f, 0.050f, 0.070f, SpotFx.Leaves, "비둘기야, 나 이제 간다."),
                        Decoy("pigeon2", "비둘기", 0.110f, 0.170f, 0.060f, 0.060f, SpotFx.Leaves, "구구. 잘 가라는 건가."),
                        Spot("bridge", "사다리 다리", 0.750f, 0.590f, 0.320f, 0.080f, SpotAction.Dig, finds: new ItemData[] { ladder }, taps: 2, progress: "사다리 이음새를 푸는 중... 영차!", emptyMsg: "알고 보니 2단 사다리였다. 한 단은 다리로 두고 한 단만 빼 왔다.", fx: SpotFx.Stone),
                        Spot("tank", "물탱크", 0.165f, 0.880f, 0.200f, 0.200f, SpotAction.UseTool, finds: new ItemData[] { signalBar }, tool: ladder, locked: "물탱크 꼭대기. 이 옥상에서 제일 높은 곳이다. 저기라면 신호가... 근데 너무 높다.", emptyMsg: "물탱크 위. 안테나 한 칸이 겨우 잡힌다.", fx: SpotFx.Water),
                    },
                    places: new[] { Place(litBurner, 0.300f, 0.120f, 0.110f, 0.160f) }),
            };

            RemoveStaleAssets();
            foreach (var st in stages)
            {
                st.introStealItem = null; st.introStealSpot = "";
                switch (st.stageId)
                {
                    case "2-1": st.introMood = Mood.Shock; st.introLine = "어? 문이... 왜 안 열려?! 비까지 오잖아!"; break;
                    case "2-2": st.introMood = Mood.Shock; st.introLine = "으악, 정전이다! 아무것도 안 보여..."; break;
                    case "2-3": st.introMood = Mood.Annoyed; st.introLine = "목말라... 물은 이렇게 많은데 마실 물이 없네."; break;
                    case "2-4": st.introMood = Mood.Annoyed; st.introLine = "꼬르륵... 라면 하나만 있으면 소원이 없겠다."; break;
                    case "2-5": st.introMood = Mood.Shock; st.introLine = "안 돼, 내일 면접 셔츠!! 저 꼭대기에..."; break;
                    case "2-6": st.introMood = Mood.Shock; st.introLine = "끼룩이?! 너 섬에서부터 따라온 거야? 그 열쇠 뭐야!"; break;
                    case "2-7": st.introMood = Mood.Think; st.introLine = "저기 반짝이는 거... 열쇠다! 근데 손이 안 들어가."; break;
                    case "2-8": st.introMood = Mood.Proud; st.introLine = "창고가 열렸다! 휴대폰 충전할 게 있을까?"; break;
                    case "2-9": st.introMood = Mood.Shock; st.introLine = "헬기다! 여기요! 여기!! ...안 들리겠지."; break;
                    case "2-10": st.introMood = Mood.Proud; st.introLine = "옆 옥상 문이 열려 있잖아! 건너가면 된다!"; break;
                    case "2-11": st.introMood = Mood.Shock; st.introLine = "소방차다! 근데 신호가... 안테나가 하나도 없어!"; break;
                }
                st.background = LoadSprite($"{ArtRoot}/Backgrounds/BG_{st.stageId}.png");
                st.lockedThumb = AssetDatabase.LoadMainAssetAtPath($"{ArtRoot}/Backgrounds/Thumb_{st.stageId}_locked.png") != null
                    ? LoadSprite($"{ArtRoot}/Backgrounds/Thumb_{st.stageId}_locked.png") : null;
                st.cleanBackground = AssetDatabase.LoadMainAssetAtPath($"{ArtRoot}/Backgrounds/BG_{st.stageId}_clean.png") != null
                    ? LoadSprite($"{ArtRoot}/Backgrounds/BG_{st.stageId}_clean.png") : null;
                string solvedPath = $"{ArtRoot}/Cuts/Solved_{st.stageId}.png";
                st.solvedImage = AssetDatabase.LoadMainAssetAtPath(solvedPath) != null ? LoadSprite(solvedPath) : st.background;
                EditorUtility.SetDirty(st);
            }

            Sprite cut(string n) => AssetDatabase.LoadMainAssetAtPath($"{ArtRoot}/Cuts/{n}.png") != null ? LoadSprite($"{ArtRoot}/Cuts/{n}.png") : null;
            Sprite bg(string id) => stages.Find(s => s.stageId == id)?.background;
            var chapter = new ChapterContent
            {
                name = "옥상",
                tagline = "맑음이라더니.",
                poster = AssetDatabase.LoadMainAssetAtPath($"{ArtRoot}/UI/Chapter2_Poster.png") != null ? LoadSprite($"{ArtRoot}/UI/Chapter2_Poster.png") : null,
                stages = stages,
                music = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/music_rooftop.ogg"),
                credits = "주연  오운수   ·   끼룩이   ·   옆 옥상 할머니\n각본  일기예보   ·   조명  번개   ·   음악  빗소리\n<size=24>이 옥상 문은 실제로 잠겨 있지 않았습니다.</size>",
                opening = new List<Cut>
                {
                    new Cut(cut("E4"), "일기예보: “오늘 서울, 하루 종일 맑음.”"),
                    new Cut(cut("C2-1") ?? bg("2-1"), "철컥. 철컥철컥.\n\n운수: “...문이 왜 안 열려?”"),
                    new Cut(cut("E5"), "수첩: “또 만났군. 이번엔 옥상인가?”\n운수: “누구세요 도대체?!”"),
                    new Cut(cut("C2-3") ?? bg("2-6"), "끼룩이: “끼룩.”\n운수: “너... 섬에서부터 따라온 거야?!”"),
                    new Cut(null, "휴대폰 배터리 3%.\n집주인 부재중.\n\n태풍은 이제 시작이었다."),
                },
                ending = new List<Cut>
                {
                    new Cut(cut("E2-1") ?? bg("2-11"), "삐뽀삐뽀.\n\n소방관: “신고하신 분?”\n운수: “살았다...!”"),
                    new Cut(bg("2-11"), "소방관이 옥상 문손잡이를 잡더니\n당긴다.\n\n끼익. 문이 그냥 열린다."),
                    new Cut(cut("E2-3") ?? bg("2-1"), "문에 붙은 스티커: ‘당기시오’\n\n운수: “...역시.”\n끼룩이: “끼룩.”"),
                    new Cut(bg("2-11"), "휴대폰 알림: 집주인 “월세는요?”\n\n수첩: “넌 생존보다 글 읽기부터 배워라.”"),
                    new Cut(cut("E2-5"), "부장님: “이번 워크숍은 설악산 1박 2일! 전원 참석”\n운수: “...또?”\n\n<size=36>챕터 3 · 설산 (준비 중)</size>"),
                },
            };
            return chapter;
        }
    }
}

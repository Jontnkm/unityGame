using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Survive.UI
{
    /// <summary>
    /// 게임의 모든 화면을 코드로 만들고 흐름을 관리한다.
    /// 타이틀 → 프롤로그 → 스테이지(탐색·조합대·가방) → 해결/실패 팝업 → 다음 스테이지 → 엔딩.
    /// 편집 모드에서도 만들 수 있어서, 스냅샷 도구가 화면을 PNG로 찍어 점검할 수 있다.
    /// </summary>
    public partial class GameUI : MonoBehaviour
    {
        GameContent content;
        Canvas canvas;
        RectTransform root;
        RectTransform screenLayer;
        RectTransform popupLayer;
        RectTransform dragLayer;

        // 스테이지 상태
        public StageSession Session { get; private set; }
        int stageIndex;
        readonly ItemData[] craftSlots = new ItemData[2];

        // 스테이지 화면 요소
        Text goldText;
        readonly List<Image> heartImages = new List<Image>();
        RectTransform sceneImage;
        RectTransform hotspotLayer;
        RectTransform bagGrid;
        Text bagCountText;
        readonly RectTransform[] craftSlotRects = new RectTransform[2];
        readonly Image[] craftSlotIcons = new Image[2];
        readonly Text[] craftSlotLabels = new Text[2];
        Button craftButton;
        Image toastPanel;
        Text toastText;
        Coroutine toastRoutine;
        RectTransform dragGhost;
        ItemData dragItem;              // 지금 끌고 있는 물건
        PointerEventData lastDragEvent; // 마지막 끌기 위치 (놓기 안전장치용)
        int releasedFrames;

        // 컷씬 상태
        List<Cut> cutList;
        int cutIndex;
        Action cutDone;

        // ───────────────────────── 초기화 ─────────────────────────

        /// <summary>
        /// worldSpaceCamera를 넘기면 월드 공간 캔버스(1080x1920)로 만든다. 스냅샷 도구용.
        /// 넘기지 않으면 일반 게임용 화면 캔버스로 만든다.
        /// </summary>
        public void Init(GameContent gameContent, Camera worldSpaceCamera = null)
        {
            content = gameContent;
            UIKit.Regular = content.regularFont;
            UIKit.Bold = content.boldFont != null ? content.boldFont : content.regularFont;

            var go = new GameObject("GameCanvas", typeof(RectTransform));
            go.layer = 5;
            go.transform.SetParent(transform, false);
            canvas = go.AddComponent<Canvas>();
            root = (RectTransform)go.transform;

            if (worldSpaceCamera != null)
            {
                canvas.renderMode = RenderMode.WorldSpace;
                canvas.worldCamera = worldSpaceCamera;
                root.sizeDelta = new Vector2(1080, 1920);
                root.position = Vector3.zero;
                root.localScale = Vector3.one;
            }
            else
            {
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                var scaler = go.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1080, 1920);
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                scaler.matchWidthOrHeight = 0f;
            }
            go.AddComponent<GraphicRaycaster>();

            screenLayer = UIKit.Stretch(UIKit.Node(root, "Screen"));
            popupLayer = UIKit.Stretch(UIKit.Node(root, "Popups"));
            dragLayer = UIKit.Stretch(UIKit.Node(root, "Drag"));

            Sfx.Init(gameObject, content);

            if (Application.isPlaying && FindAnyObjectByType<EventSystem>() == null)
            {
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            }
        }

        // ───────── 챕터 ─────────
        int ChapterCount => content.chapters != null && content.chapters.Count > 0 ? content.chapters.Count : 1;
        int ChapterIdx => Mathf.Clamp(Progress.Chapter, 0, ChapterCount - 1);
        ChapterContent ChapterAt(int ch) => content.chapters != null && ch >= 0 && ch < content.chapters.Count ? content.chapters[ch] : null;
        ChapterContent CurrentChapter => ChapterAt(ChapterIdx);
        List<StageData> StagesOf(int ch)
        {
            var c = ChapterAt(ch);
            if (c != null && c.stages != null && c.stages.Count > 0) return c.stages;
            return ch == 0 ? content.stages : new List<StageData>();
        }
        /// <summary>지금 챕터의 스테이지들</summary>
        List<StageData> Stages => StagesOf(ChapterIdx);

        /// <summary>챕터가 열렸는가: 첫 챕터는 늘, 나머지는 앞 챕터를 다 깨고 스테이지가 있을 때</summary>
        bool ChapterOpen(int ch)
        {
            if (ch <= 0) return true;
            if (StagesOf(ch).Count == 0) return false;
            foreach (var st in StagesOf(ch - 1)) if (Progress.GetRating(st.stageId) <= 0) return false;
            return StagesOf(ch - 1).Count > 0;
        }

        /// <summary>테스트·스냅샷용: 챕터 고르기</summary>
        public void SelectChapter(int ch) => Progress.Chapter = Mathf.Clamp(ch, 0, ChapterCount - 1);

        void ClearAll()
        {
            UIKit.ClearChildren(screenLayer);
            UIKit.ClearChildren(popupLayer);
            popupShown = false; pendingSay = null;
            UIKit.ClearChildren(dragLayer);
            StopAllCoroutines();
            toastPanel = null;
            camFace = null; camRoot = null; bubble = null; menuRow = null;
            structureViews.Clear(); structureLayer = null;
            bagDrawer = null; drawerDim = null; bagOpen = false; bagButton = null; bagButtonCount = null;
            floatingToken = null; floatingItem = null; heldItem = null; swipeHint = null;
            spotViews.Clear(); fxLayer = null;
            toolGuideShown.Clear(); toolGuideRoutine = null;
            carouselArea = null; carouselBackdrop = null; carouselDots = null; stageCards.Clear(); posterArt = null;
            chapterPages = null; chapterDots = null; nextPeek = null; nextPadlock = null; chapterPageList.Clear(); nextLockGroup = null; lockedPage = -1; chapterBusy = false;
            sceneZoom = null;
        }

        // ───────────────────────── 컷씬 ─────────────────────────

        /// <summary>배경음 전환 (ClearAll이 코루틴을 멈추므로 화면을 만든 뒤에 부른다)</summary>
        void Music(AudioClip clip)
        {
            if (Application.isPlaying && clip != null) StartCoroutine(Sfx.FadeTo(clip));
        }

        public void PlayCutscene(List<Cut> cuts, Action onDone, int startIndex = 0)
        {
            if (cuts == null || cuts.Count == 0) { onDone?.Invoke(); return; }
            cutList = cuts;
            cutDone = onDone;
            cutIndex = Mathf.Clamp(startIndex, 0, cuts.Count - 1);
            DrawCut();
        }

        void DrawCut()
        {
            ClearAll();
            var cut = cutList[cutIndex];

            // 화면 아무 곳이나 탭하면 다음 컷
            var bg = UIKit.Img(screenLayer, "Background", UIKit.Dark);
            UIKit.Stretch(bg.rectTransform);
            bg.raycastTarget = true;
            var tap = bg.gameObject.AddComponent<Button>();
            tap.transition = Selectable.Transition.None;
            tap.onClick.AddListener(NextCut);

            if (cut.image != null)
            {
                var img = UIKit.Img(screenLayer, "CutImage", Color.white, cut.image);
                UIKit.Top(img.rectTransform, 240, 611, 40);
            }

            var caption = UIKit.Txt(screenLayer, "Caption", cut.text, 46, Color.white, TextAnchor.MiddleCenter);
            UIKit.Top(caption.rectTransform, cut.image != null ? 900 : 700, 360, 70);

            // 진행 점
            var dots = UIKit.Node(screenLayer, "Dots");
            UIKit.Top(dots, 1300, 24);
            float total = cutList.Count * 36f;
            for (int i = 0; i < cutList.Count; i++)
            {
                var d = UIKit.Panel(dots, "Dot" + i, i == cutIndex ? Color.white : UIKit.Hex("7A7A75"), 0.3f);
                UIKit.Box(d.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-total / 2 + 18 + i * 36, 0),
                    new Vector2(i == cutIndex ? 32 : 16, 16));
            }

            var hint = UIKit.Txt(screenLayer, "Hint", "탭해서 넘기기", 32, UIKit.Hex("A9A9A3"), TextAnchor.MiddleCenter);
            UIKit.Bottom(hint.rectTransform, 140, 60, 40);

            var skip = UIKit.Btn(screenLayer, "Skip", "건너뛰기", FinishCutscene, UIKit.Hex("444441"), Color.white, 34);
            UIKit.Box((RectTransform)skip.transform, new Vector2(1, 1), new Vector2(-150, -110), new Vector2(240, 96));
        }

        void NextCut()
        {
            cutIndex++;
            if (cutIndex >= cutList.Count) FinishCutscene();
            else DrawCut();
        }

        void FinishCutscene()
        {
            var done = cutDone;
            cutDone = null;
            done?.Invoke();
        }

        // ───────────────────────── 스테이지 ─────────────────────────

        public void StartStage(int index)
        {
            stageIndex = Mathf.Clamp(index, 0, Stages.Count - 1);
            Progress.CurrentStage = stageIndex;
            Session = new StageSession(Stages[stageIndex]);
            Session.Message += msg => Say(Mood.Think, msg);
            Session.Crafted += ReactCrafted;
            Session.Cleared += OnCleared;
            Session.Stuck += () => { ReactStuck(); ShowFailPopup(); };
            Session.LifeLost += OnLifeLost;
            Session.ItemChanged += (sp, t) =>
            {
                if (Application.isPlaying && spotViews.TryGetValue(sp, out var sv)) StartCoroutine(FlyToBag(sv, t.output));
                if (UsableInScene(t.output)) ShowFloating(t.output);
            };
            ResetHints();
            baseMood = Session.Stage.introMood == Mood.Cold ? Mood.Cold : Mood.Neutral;
            Session.Inventory.Changed += RefreshBag;
            Session.SpotFound += OnSpotFound;
            craftSlots[0] = craftSlots[1] = null;
            BuildStageScreen();
        }

        void BuildStageScreen()
        {
            ClearAll();
            var st = Session.Stage;

            var bg = UIKit.Img(screenLayer, "Background", UIKit.Dark);
            UIKit.Stretch(bg.rectTransform);

            // 탐색 장면: 화면 전체, 좌우로 밀어서 둘러보기
            BuildScene(st);
            structureHintShown = false;
            BuildSpots();
            BuildStructures();

            // 머리 줄 (흰 글씨, 장면 위에)
            var header = UIKit.Node(screenLayer, "Header");
            UIKit.Top(header, 16, 84, 40);
            header.offsetMax = new Vector2(-(CamSize + 40), header.offsetMax.y); // 오른쪽은 운수 자리
            var stageLabel = UIKit.Txt(header, "Stage", $"챕터 {ChapterIdx + 1} · {st.stageId}", 38, Color.white, TextAnchor.MiddleLeft, true);
            UIKit.Stretch(stageLabel.rectTransform);
            stageLabel.gameObject.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.6f);
            heartImages.Clear();
            for (int h = 0; h < StageSession.MaxLives; h++)
            {
                var heart = UIKit.Img(header, "Heart" + h, Color.white, content.heartFull);
                UIKit.Box(heart.rectTransform, new Vector2(0.5f, 0.5f), new Vector2((h - 1) * 74, 0), new Vector2(64, 64));
                heartImages.Add(heart);
            }
            RefreshHearts();
            goldText = UIKit.Txt(header, "Gold", "", 38, UIKit.Hex("FAC775"), TextAnchor.MiddleRight, true);
            UIKit.Stretch(goldText.rectTransform);
            goldText.gameObject.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.6f);
            RefreshGold();

            BuildSituation(st);

            toastPanel = UIKit.Panel(screenLayer, "Toast", new Color(1, 1, 1, 0.95f));
            UIKit.Bottom(toastPanel.rectTransform, BottomBand + 24, 88, 60);
            toastText = UIKit.Txt(toastPanel.transform, "Text", "", 34, UIKit.Ink, TextAnchor.MiddleCenter, true);
            UIKit.Stretch(toastText.rectTransform, 24, 0, 24, 0);
            toastPanel.gameObject.SetActive(false);

            BuildFloatingToken();
            BuildBottomButtons();
            BuildBagDrawer();
            RefreshBag();

            BuildReactionCam();
            Music(CurrentChapter != null && CurrentChapter.music != null ? CurrentChapter.music : content.music);
            SetMood(baseMood);
            if (Application.isPlaying && Session.Stage.introStealItem != null) StartCoroutine(StealIntro());
            else Say(Session.Stage.introMood, Session.Stage.introLine);
        }

        /// <summary>
        /// 1-6 시작 연출: 운수가 구운 생선을 먹으려는 순간 끼룩이가 날아와 낚아채고
        /// 야자수 꼭대기로 날아간다. 그 뒤에 탐색 장면의 끼룩이가 나타난다.
        /// </summary>
        IEnumerator StealIntro()
        {
            var st = Session.Stage;
            var targetSpot = st.spots.Find(x => x.id == st.introStealSpot);
            SpotView target = null;
            if (targetSpot != null) spotViews.TryGetValue(targetSpot, out target);
            if (target == null || dragLayer == null) { Say(st.introMood, st.introLine); yield break; }
            if (target.clean != null) target.clean.alpha = 1f; // 그림 속 끼룩이는 잠깐 숨김
            yield return null; yield return null;

            // 1) 모닥불 앞에 구운 생선
            Vector3 fishPos = dragLayer.position + new Vector3(0, -dragLayer.rect.height * 0.08f * dragLayer.lossyScale.y, 0);
            var shown = structureViews.Find(v => v.shown && v.root != null);
            if (shown != null) fishPos = shown.root.position + new Vector3(0, shown.root.rect.height * 0.9f * shown.root.lossyScale.y, 0);
            var fish = UIKit.Img(dragLayer, "StolenFish", Color.white, st.introStealItem.icon);
            fish.raycastTarget = false; fish.preserveAspect = true;
            var fr = fish.rectTransform; fr.sizeDelta = new Vector2(170, 170); fr.position = fishPos;
            Say(Mood.Happy, "다 구웠다~ 잘 먹겠습...");
            for (float t = 0; t < 1.1f && fr != null; t += Time.unscaledDeltaTime)
            {
                fr.localScale = Vector3.one * (t < 0.25f ? Mathf.Lerp(0.3f, 1f, t / 0.25f) : 1f + 0.04f * Mathf.Sin(t * 12f));
                yield return null;
            }

            // 2) 끼룩이가 왼쪽 위에서 휙 날아와 낚아챔
            var gull = UIKit.Img(dragLayer, "Gull", Color.white, content.ratingOn);
            gull.raycastTarget = false; gull.preserveAspect = true;
            var gr = gull.rectTransform; gr.sizeDelta = new Vector2(190, 190);
            float s = dragLayer.lossyScale.x;
            Vector3 from = dragLayer.position + new Vector3(-700 * s, 700 * s, 0);
            Sfx.Play("tool");
            for (float t = 0; t < 0.55f && gr != null; t += Time.unscaledDeltaTime)
            {
                float k = t / 0.55f; k = k * k;
                gr.position = Vector3.Lerp(from, fishPos, k) + new Vector3(0, Mathf.Sin(k * Mathf.PI) * 160 * s, 0);
                gr.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(-30, 0, k));
                yield return null;
            }
            Sfx.Play("locked");
            SetMood(Mood.Shock);

            // 3) 생선을 물고 야자수 꼭대기로. 장면도 그쪽으로 따라간다.
            if (sceneZoom != null) sceneZoom.FocusOn(target.spot.position, 0f, false, 3.5f);
            for (float t = 0; t < 1.0f && gr != null; t += Time.unscaledDeltaTime)
            {
                float k = t / 1.0f; float e = 1f - (1f - k) * (1f - k);
                Vector3 to = target.area.position;
                gr.position = Vector3.Lerp(fishPos, to, e) + new Vector3(0, Mathf.Sin(k * Mathf.PI) * 220 * s, 0);
                gr.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(k * Mathf.PI * 4f) * 10f);
                if (fr != null) { fr.position = gr.position + new Vector3(-60 * s, -40 * s, 0); fr.localScale = Vector3.one * Mathf.Lerp(1f, 0.6f, k); }
                gr.localScale = Vector3.one * Mathf.Lerp(1f, 0.7f, k);
                yield return null;
            }

            // 4) 내려앉으면 그림 속 끼룩이로 바뀜
            for (float t = 0; t < 0.3f; t += Time.unscaledDeltaTime)
            {
                float k = t / 0.3f;
                if (target.clean != null) target.clean.alpha = 1f - k;
                if (gull != null) gull.color = new Color(1, 1, 1, 1f - k);
                if (fish != null) fish.color = new Color(1, 1, 1, 1f - k);
                yield return null;
            }
            if (target.clean != null) target.clean.alpha = Session.IsSpotEmpty(target.spot) ? 1f : 0f;
            if (gull != null) Destroy(gull.gameObject);
            if (fish != null) Destroy(fish.gameObject);
            Shake(target);
            Say(st.introMood, st.introLine);
        }

        void RefreshHearts()
        {
            if (Session == null) return;
            for (int h = 0; h < heartImages.Count; h++)
            {
                if (heartImages[h] == null) continue;
                bool full = h < Session.LivesLeft;
                heartImages[h].sprite = full ? content.heartFull : content.heartEmpty;
                if (heartImages[h].sprite == null) heartImages[h].color = full ? UIKit.Hex("D7263D") : UIKit.Line;
            }
        }

        /// <summary>막히는 조합을 했지만 목숨 하나로 되돌림</summary>
        void OnLifeLost(ItemData culprit)
        {
            Sfx.Play("locked");
            int lost = Session.LivesLeft; // 방금 잃은 하트 자리
            string n = culprit != null ? culprit.displayName : "그거";
            Say(Mood.Cry, Session.LivesLeft > 0
                ? $"아차, {n}... 이러면 못 깨. 재료는 돌려받았다."
                : $"아차, {n}... 마지막 목숨이었는데! 재료는 돌려받았다.");
            if (Application.isPlaying && lost < heartImages.Count && heartImages[lost] != null)
                StartCoroutine(HeartBreak(heartImages[lost].rectTransform));
            else RefreshHearts();
        }

        IEnumerator HeartBreak(RectTransform heart)
        {
            for (float t = 0; t < 0.35f && heart != null; t += Time.unscaledDeltaTime)
            {
                float k = t / 0.35f;
                heart.localScale = Vector3.one * (1f + 0.5f * Mathf.Sin(k * Mathf.PI));
                heart.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(k * Mathf.PI * 6f) * 12f);
                yield return null;
            }
            if (heart == null) yield break;
            heart.localScale = Vector3.one; heart.localRotation = Quaternion.identity;
            RefreshHearts();
            for (int i = 0; i < 8; i++)
            {
                var p = UIKit.Panel(heart.parent, "HeartBit", UIKit.Hex(i % 2 == 0 ? "FF6B6B" : "D7263D"), 3f);
                var pr = p.rectTransform;
                pr.anchorMin = pr.anchorMax = new Vector2(0.5f, 0.5f);
                pr.anchoredPosition = heart.anchoredPosition;
                pr.sizeDelta = new Vector2(14, 14);
                StartCoroutine(ParticleRoutine(pr, p, new Vector2(UnityEngine.Random.Range(-260f, 260f), UnityEngine.Random.Range(150f, 420f)), false));
            }
        }

        void OnCleared()
        {
            Sfx.Play("clear");
            ReactCleared();
            if (Application.isPlaying) StartCoroutine(ClearPopupLater());
            else ShowClearPopup();
        }

        IEnumerator ClearPopupLater()
        {
            yield return new WaitForSecondsRealtime(1.1f);
            ShowClearPopup();
        }

        static void AddOutline(GameObject go)
        {
            var o = go.AddComponent<Outline>();
            o.effectColor = UIKit.Line;
            o.effectDistance = new Vector2(2, -2);
        }

        void RefreshGold()
        {
            if (goldText != null) goldText.text = $"골드 {Progress.Gold:N0}";
        }

        // ───────── 탐색 오브젝트 ─────────
        // 글자 없이 그림이 반응한다: 누르면 오브젝트가 통 튀고 모래·잎이 흩날리고,
        // 물건이 튀어나와 가방으로 날아간다. 다 가져간 물건은 그 자리에서 사라진다.

        class SpotView
        {
            public ExploreSpot spot;
            public RectTransform area;   // 탭 영역 (투명)
            public RectTransform punch;  // 오브젝트 부분만 잘라 보여주는 조각 (튀는 연출용)
            public CanvasGroup clean;    // 다 찾으면 덮는 '지운 배경' 조각
            public bool shownEmpty;
            public Coroutine anim;
        }

        readonly Dictionary<ExploreSpot, SpotView> spotViews = new Dictionary<ExploreSpot, SpotView>();
        RectTransform fxLayer;
        float lastInteractTime;
        Coroutine idleHintRoutine;

        static Vector2 SpotMin(ExploreSpot sp) => sp.position - sp.size / 2f;
        static Vector2 SpotMax(ExploreSpot sp) => sp.position + sp.size / 2f;

        /// <summary>배경 그림의 일부(min~max)만 보여주는 부드러운 가장자리 조각을 만든다.</summary>
        RectTransform MakeBackgroundPiece(Transform parent, string name, Sprite sprite, Vector2 min, Vector2 max, Vector2 pivot)
        {
            var holder = UIKit.Node(parent, name);
            holder.anchorMin = min; holder.anchorMax = max;
            holder.offsetMin = holder.offsetMax = Vector2.zero;
            holder.pivot = pivot;
            var mask = holder.gameObject.AddComponent<RectMask2D>();
            mask.softness = new Vector2Int(28, 28);

            var img = UIKit.Img(holder, "Image", Color.white, sprite);
            img.raycastTarget = false;
            var r = img.rectTransform;
            Vector2 size = max - min;
            r.anchorMin = new Vector2(-min.x / size.x, -min.y / size.y);
            r.anchorMax = new Vector2((1 - min.x) / size.x, (1 - min.y) / size.y);
            r.offsetMin = r.offsetMax = Vector2.zero;
            return holder;
        }

        void BuildSpots()
        {
            UIKit.ClearChildren(hotspotLayer);
            spotViews.Clear();
            var st = Session.Stage;
            foreach (var sp in st.spots)
            {
                var v = new SpotView { spot = sp };

                // 튀는 연출용 조각 (평소엔 배경과 똑같아서 안 보임)
                v.punch = MakeBackgroundPiece(hotspotLayer, "Piece_" + sp.id, st.background, SpotMin(sp), SpotMax(sp), new Vector2(0.5f, 0f));

                // 다 찾으면 덮을 '지운 배경' 조각
                if (sp.removeOnEmpty && st.cleanBackground != null)
                {
                    var rr = sp.removeRect;
                    var piece = MakeBackgroundPiece(hotspotLayer, "Clean_" + sp.id, st.cleanBackground,
                        new Vector2(rr.x, rr.y), new Vector2(rr.z, rr.w), new Vector2(0.5f, 0.5f));
                    v.clean = piece.gameObject.AddComponent<CanvasGroup>();
                    v.clean.alpha = 0f;
                    v.clean.blocksRaycasts = false;
                }

                // 탭 영역 (투명, 글자 없음)
                var area = UIKit.Img(hotspotLayer, "Spot_" + sp.id, new Color(1, 1, 1, 0.001f));
                v.area = area.rectTransform;
                v.area.anchorMin = SpotMin(sp); v.area.anchorMax = SpotMax(sp);
                v.area.offsetMin = v.area.offsetMax = Vector2.zero;
                area.raycastTarget = true;
                var btn = area.gameObject.AddComponent<Button>();
                btn.transition = Selectable.Transition.None;
                var captured = sp;
                btn.onClick.AddListener(() => OnSpotTap(captured));

                spotViews[sp] = v;
            }

            // 그리는 순서: 튀는 조각들 → 지운 배경 조각들 → 탭 영역 → 효과
            foreach (var v in spotViews.Values) if (v.clean != null) v.clean.transform.SetAsLastSibling();
            foreach (var v in spotViews.Values) v.area.SetAsLastSibling();
            fxLayer = UIKit.Stretch(UIKit.Node(hotspotLayer, "Fx"));
            RefreshHotspots(true);
            lastInteractTime = Time.unscaledTime;
            if (Application.isPlaying)
            {
                if (idleHintRoutine != null) StopCoroutine(idleHintRoutine);
                idleHintRoutine = StartCoroutine(IdleHintLoop());
            }
        }

        /// <summary>다 찾은 곳의 상태를 그림에 반영. instant면 애니메이션 없이 바로.</summary>
        void RefreshHotspots(bool instant = false)
        {
            foreach (var v in spotViews.Values)
            {
                bool empty = Session.IsSpotEmpty(v.spot);
                if (v.clean == null) { v.shownEmpty = empty; continue; }
                if (empty == v.shownEmpty && !instant) continue;
                v.shownEmpty = empty;
                if (instant || !Application.isPlaying)
                {
                    v.clean.alpha = empty ? 1f : 0f;
                    v.punch.gameObject.SetActive(!empty);
                }
                else if (empty) StartCoroutine(FadeOutObject(v));
            }
        }

        public void OnSpotTap(ExploreSpot spot)
        {
            if (Session == null) return;
            if (UseHeldOnSpot(spot)) return;
            HandleSpotResult(spot, Session.Interact(spot), null);
        }

        /// <summary>가방의 물건을 탐색 오브젝트에 끌어다 놓았을 때. 놓인 곳이 있으면 true.</summary>
        bool TryUseOnSpot(ItemData item, PointerEventData e)
        {
            if (Session == null) return false;
            foreach (var v in spotViews.Values)
            {
                if (v.area != null && RectTransformUtility.RectangleContainsScreenPoint(v.area, e.position, e.pressEventCamera))
                {
                    UseItemOnSpot(item, v.spot);
                    return true;
                }
            }
            return false;
        }

        public void UseItemOnSpot(ItemData item, ExploreSpot spot)
        {
            if (Session == null) return;
            var result = Session.Interact(spot, item);
            HandleSpotResult(spot, result, item);
        }

        void HandleSpotResult(ExploreSpot spot, SpotResult result, ItemData tool)
        {
            lastInteractTime = Time.unscaledTime;
            if (!spotViews.TryGetValue(spot, out var v)) return;
            bool playing = Application.isPlaying;

            switch (result)
            {
                case SpotResult.Found:
                    if (tool != null && playing) { StartCoroutine(ToolSwing(v, tool)); Sfx.Play("tool"); }
                    Sfx.Play(spot.fx == SpotFx.Sand ? "dig" : "tap");
                    Punch(v, 1.08f);
                    Burst(v, 10);
                    break;
                case SpotResult.Progress:
                    Sfx.Play("dig");
                    Punch(v, 1.05f);
                    Burst(v, 6);
                    // 오브젝트마다 정해 둔 한마디가 있으면 그걸로 (예: 소라게가 집게를 휘두른다!)
                    if (!string.IsNullOrEmpty(spot.progressMessage) && spot.progressMessage != "조금만 더..." && Time.unscaledTime - lastSayTime > 1.2f)
                        Say(Mood.Think, spot.progressMessage);
                    else ReactProgress();
                    break;
                case SpotResult.NeedTool:
                    Sfx.Play("locked"); Shake(v); SetMood(Mood.Think);
                    // 도구는 이미 있는데 어떻게 쓰는지 모를 때: 끌어다 대는 시범을 보여준다
                    if (spot.requiredTool != null && Session.Inventory.Count(spot.requiredTool) > 0)
                        StartToolGuide(spot.requiredTool, spot, 1.0f);
                    break;
                case SpotResult.WrongTool when tool != null && tool.id == "slingshot":
                    Sfx.Play("locked"); Shake(v);
                    Say(Mood.Annoyed, "빈 새총으로 뭘 쏘려고... 돌부터 끼우자.");
                    return;
                case SpotResult.WrongTool:
                    Sfx.Play("locked"); Shake(v); SetMood(Mood.Annoyed); break;
                case SpotResult.Empty:
                    // 꽝 오브젝트는 살짝 튀고 한마디. 다 뒤진 곳은 흔들지 않고 한마디만
                    if (spot.decoy) { Sfx.Play("tap", 0.8f); Punch(v, 1.04f); Burst(v, 4); }
                    SetMood(Mood.Think); break;
                case SpotResult.BagFull:
                    Sfx.Play("locked"); Shake(v); SetMood(Mood.Shock); break;
                case SpotResult.Changed:
                    Sfx.Play("found"); Punch(v, 1.06f); Burst(v, 10); SetMood(Mood.Happy); break;
            }
            RefreshHotspots();
        }

        // ───────── 연출 ─────────

        void Punch(SpotView v, float amount)
        {
            if (!Application.isPlaying || v.punch == null || !v.punch.gameObject.activeSelf) return;
            if (v.anim != null) StopCoroutine(v.anim);
            v.anim = StartCoroutine(PunchRoutine(v.punch, amount));
        }

        IEnumerator PunchRoutine(RectTransform r, float amount)
        {
            const float dur = 0.32f;
            for (float t = 0; t < dur; t += Time.unscaledDeltaTime)
            {
                float k = t / dur;
                // 위로 늘어났다가 눌렸다가 돌아오는 탄성
                float s = 1f + (amount - 1f) * Mathf.Sin(k * Mathf.PI * 2f) * (1f - k);
                r.localScale = new Vector3(2f - s, s, 1f);
                yield return null;
            }
            r.localScale = Vector3.one;
        }

        void Shake(SpotView v)
        {
            if (!Application.isPlaying || v.punch == null || !v.punch.gameObject.activeSelf) return;
            if (v.anim != null) StopCoroutine(v.anim);
            v.anim = StartCoroutine(ShakeRoutine(v.punch));
        }

        IEnumerator ShakeRoutine(RectTransform r)
        {
            const float dur = 0.35f;
            for (float t = 0; t < dur; t += Time.unscaledDeltaTime)
            {
                float k = t / dur;
                r.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(k * Mathf.PI * 6f) * 3f * (1f - k));
                yield return null;
            }
            r.localRotation = Quaternion.identity;
        }

        static Color FxColor(SpotFx fx, int i)
        {
            switch (fx)
            {
                case SpotFx.Leaves: return i % 2 == 0 ? UIKit.Hex("5DAA3A") : UIKit.Hex("9BD45E");
                case SpotFx.Wood: return i % 2 == 0 ? UIKit.Hex("8A5A2B") : UIKit.Hex("C49563");
                case SpotFx.Water: return i % 2 == 0 ? UIKit.Hex("BFE8FF") : Color.white;
                case SpotFx.Stone: return i % 2 == 0 ? UIKit.Hex("9C9A93") : UIKit.Hex("D5D2C8");
                default: return i % 2 == 0 ? UIKit.Hex("F2D29B") : UIKit.Hex("E3B66F");
            }
        }

        /// <summary>오브젝트에서 작은 조각들이 튀어 오른다 (모래·잎·나무 부스러기·물방울)</summary>
        void Burst(SpotView v, int count)
        {
            if (!Application.isPlaying || fxLayer == null) return;
            var center = (SpotMin(v.spot) + SpotMax(v.spot)) / 2f;
            for (int i = 0; i < count; i++)
            {
                var p = UIKit.Panel(fxLayer, "P", FxColor(v.spot.fx, i), 3f);
                p.raycastTarget = false;
                var r = p.rectTransform;
                r.anchorMin = r.anchorMax = new Vector2(center.x, SpotMin(v.spot).y + v.spot.size.y * 0.35f);
                float size = UnityEngine.Random.Range(10f, v.spot.fx == SpotFx.Leaves ? 26f : 18f);
                r.sizeDelta = new Vector2(size, v.spot.fx == SpotFx.Leaves ? size * 0.55f : size);
                r.anchoredPosition = new Vector2(UnityEngine.Random.Range(-40f, 40f), UnityEngine.Random.Range(-10f, 20f));
                var vel = new Vector2(UnityEngine.Random.Range(-260f, 260f), UnityEngine.Random.Range(220f, 520f));
                StartCoroutine(ParticleRoutine(r, p, vel, v.spot.fx == SpotFx.Leaves));
            }
        }

        IEnumerator ParticleRoutine(RectTransform r, Image img, Vector2 vel, bool flutter)
        {
            float life = UnityEngine.Random.Range(0.5f, 0.8f);
            var c = img.color;
            float spin = UnityEngine.Random.Range(-360f, 360f);
            for (float t = 0; t < life && r != null; t += Time.unscaledDeltaTime)
            {
                float dt = Time.unscaledDeltaTime;
                vel.y -= (flutter ? 700f : 1500f) * dt;
                if (flutter) vel.x *= 0.97f;
                r.anchoredPosition += vel * dt;
                r.localRotation = Quaternion.Euler(0, 0, spin * t);
                img.color = new Color(c.r, c.g, c.b, 1f - t / life);
                yield return null;
            }
            if (r != null) UIKit.Kill(r.gameObject);
        }

        IEnumerator FadeOutObject(SpotView v)
        {
            yield return new WaitForSecondsRealtime(0.25f);
            const float dur = 0.45f;
            for (float t = 0; t < dur && v.clean != null; t += Time.unscaledDeltaTime)
            {
                v.clean.alpha = t / dur;
                yield return null;
            }
            if (v.clean != null) v.clean.alpha = 1f;
            if (v.punch != null) v.punch.gameObject.SetActive(false);
        }

        /// <summary>도구를 썼을 때: 도구가 오브젝트를 툭 치는 동작</summary>
        IEnumerator ToolSwing(SpotView v, ItemData tool)
        {
            var img = UIKit.Img(fxLayer, "Tool", Color.white, tool.icon);
            img.raycastTarget = false;
            var r = img.rectTransform;
            var c = (SpotMin(v.spot) + SpotMax(v.spot)) / 2f;
            r.anchorMin = r.anchorMax = c;
            r.sizeDelta = new Vector2(220, 220);
            r.pivot = new Vector2(0.2f, 0.2f);
            r.anchoredPosition = new Vector2(-60, -90);
            const float dur = 0.4f;
            for (float t = 0; t < dur && r != null; t += Time.unscaledDeltaTime)
            {
                float k = t / dur;
                r.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(40f, -25f, Mathf.Sin(k * Mathf.PI)));
                img.color = new Color(1, 1, 1, k < 0.7f ? 1f : (1f - k) / 0.3f);
                yield return null;
            }
            if (r != null) UIKit.Kill(r.gameObject);
        }

        /// <summary>찾은 물건이 오브젝트에서 튀어나와 가방으로 날아간다</summary>
        void OnSpotFound(ExploreSpot spot, ItemData item)
        {
            Sfx.Play("found");
            ReactFound(item);
            // 물고기처럼 바로 불에 올릴 수 있는 물건은 가방을 열지 않아도 되게 화면에 띄워 둔다
            if (UsableInScene(item)) ShowFloating(item);
            if (!Application.isPlaying || dragLayer == null || !spotViews.TryGetValue(spot, out var v)) return;
            StartCoroutine(FlyToBag(v, item));
            // 처음 얻은 도구: 어디에 어떻게 쓰는지 한 번 보여준다
            if (item.isTool && !toolGuideShown.Contains(item))
            {
                var target = Session.Stage.spots.Find(sp => sp.action == SpotAction.UseTool && sp.requiredTool == item && !Session.IsSpotEmpty(sp));
                if (target != null) { toolGuideShown.Add(item); StartToolGuide(item, target, 1.5f); }
            }
        }

        // ───────── 도구 사용 안내 ─────────

        readonly HashSet<ItemData> toolGuideShown = new HashSet<ItemData>();
        Coroutine toolGuideRoutine;

        void StartToolGuide(ItemData tool, ExploreSpot spot, float delay)
        {
            if (!Application.isPlaying || dragLayer == null || tool == null || spot == null) return;
            // 튜토리얼: 도구 쓰는 시범은 첫 스테이지(1-1)에서만. 이후엔 스스로 알아내는 재미로 둔다.
            if (stageIndex != 0 || ChapterIdx != 0) return;
            if (toolGuideRoutine != null) StopCoroutine(toolGuideRoutine);
            toolGuideRoutine = StartCoroutine(ToolGuide(tool, spot, delay));
        }

        /// <summary>도구 그림이 손가락과 함께 떠 있는 물건 자리에서 쓸 곳까지 끌려가는 시범 (두 번)</summary>
        IEnumerator ToolGuide(ItemData tool, ExploreSpot spot, float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            if (Session == null || Session.IsCleared || Session.IsSpotEmpty(spot) || Session.Inventory.Count(tool) == 0) yield break;
            if (!spotViews.TryGetValue(spot, out var v) || v.area == null) yield break;
            if (floatingItem != tool) ShowFloating(tool);
            if (bagOpen) SetBag(false);
            if (sceneZoom != null) sceneZoom.FocusOn(spot.position, 0f, false, 4f);
            Say(Mood.Think, $"{Josa(tool.displayName, "을", "를")} 끌어다 {spot.label}에 대 보자!");
            yield return new WaitForSecondsRealtime(0.7f);
            for (int rep = 0; rep < 2 && v.area != null && dragLayer != null; rep++)
            {
                var ghost = UIKit.Img(dragLayer, "GuideTool", new Color(1, 1, 1, 0f), tool.icon);
                ghost.raycastTarget = false;
                var gr = ghost.rectTransform;
                gr.sizeDelta = new Vector2(150, 150);
                var finger = UIKit.Panel(gr, "Finger", new Color(1f, 1f, 1f, 0f), 3f);
                finger.raycastTarget = false;
                UIKit.Box(finger.rectTransform, new Vector2(0.75f, 0.2f), Vector2.zero, new Vector2(60, 60));
                var fo = finger.gameObject.AddComponent<Outline>(); fo.effectColor = UIKit.Accent; fo.effectDistance = new Vector2(4, -4);
                Vector3 from = floatingToken != null && floatingToken.gameObject.activeInHierarchy ? floatingToken.position
                    : bagButton != null ? bagButton.position : dragLayer.position;
                const float dur = 1.3f;
                for (float t = 0; t < dur && gr != null && v.area != null; t += Time.unscaledDeltaTime)
                {
                    float k = Mathf.Clamp01((t - 0.2f) / (dur - 0.45f));
                    float e = k * k * (3f - 2f * k);
                    Vector3 to = v.area.TransformPoint(v.area.rect.center);
                    float lift = Mathf.Sin(e * Mathf.PI) * 120f * root.lossyScale.y;
                    gr.position = Vector3.Lerp(from, to, e) + new Vector3(0, lift, 0);
                    float a = t < 0.2f ? t / 0.2f : t > dur - 0.25f ? (dur - t) / 0.25f : 1f;
                    ghost.color = new Color(1, 1, 1, 0.85f * a);
                    finger.color = new Color(1, 1, 1, 0.9f * a);
                    finger.rectTransform.localScale = Vector3.one * (t < 0.2f ? 1.25f - t : 1f);
                    yield return null;
                }
                if (gr != null) UIKit.Kill(gr.gameObject);
                if (fxLayer != null && v.area != null) yield return Sparkle(v);
                yield return new WaitForSecondsRealtime(0.25f);
            }
            toolGuideRoutine = null;
        }

        IEnumerator FlyToBag(SpotView v, ItemData item)
        {
            var img = UIKit.Img(dragLayer, "Found_" + item.id, Color.white, item.icon);
            img.raycastTarget = false;
            img.preserveAspect = true;
            var r = img.rectTransform;
            r.sizeDelta = new Vector2(170, 170);

            Vector3 start = v.area.TransformPoint(v.area.rect.center);
            Vector3 end = bagButton != null ? bagButton.TransformPoint(bagButton.rect.center) : start;
            r.position = start;

            // 1) 튀어 오르기
            const float pop = 0.35f;
            Vector3 top = start + new Vector3(0, 120f * root.lossyScale.y, 0);
            for (float t = 0; t < pop; t += Time.unscaledDeltaTime)
            {
                float k = t / pop;
                r.position = Vector3.Lerp(start, top, 1f - (1f - k) * (1f - k));
                float s = k < 0.6f ? Mathf.Lerp(0.2f, 1.25f, k / 0.6f) : Mathf.Lerp(1.25f, 1f, (k - 0.6f) / 0.4f);
                r.localScale = Vector3.one * s;
                yield return null;
            }
            yield return new WaitForSecondsRealtime(0.15f);

            // 2) 가방으로 포물선 비행
            const float fly = 0.5f;
            Vector3 ctrl = (top + end) / 2f + new Vector3(0, 200f * root.lossyScale.y, 0);
            for (float t = 0; t < fly && r != null; t += Time.unscaledDeltaTime)
            {
                float k = t / fly; k = k * k;
                var a = Vector3.Lerp(top, ctrl, k);
                var b = Vector3.Lerp(ctrl, end, k);
                r.position = Vector3.Lerp(a, b, k);
                r.localScale = Vector3.one * Mathf.Lerp(1f, 0.55f, k);
                yield return null;
            }
            if (r != null) UIKit.Kill(r.gameObject);
            if (bagButton != null) StartCoroutine(PunchRoutine(bagButton, 1.12f));
        }

        /// <summary>한동안 아무것도 안 누르면, 아직 뒤질 곳 하나가 반짝인다</summary>
        IEnumerator IdleHintLoop()
        {
            while (Session != null)
            {
                yield return new WaitForSecondsRealtime(1f);
                if (Session == null || Session.IsCleared || Session.IsStuck) continue;
                if (Time.unscaledTime - lastInteractTime < 9f) continue;
                var candidates = spotViews.Values.Where(x => !Session.IsSpotEmpty(x.spot)).ToList();
                if (candidates.Count == 0) continue;
                var v = candidates[UnityEngine.Random.Range(0, candidates.Count)];
                ReactIdle();
                yield return Sparkle(v);
                lastInteractTime = Time.unscaledTime - 4f; // 다음 반짝임은 5초 뒤
            }
        }

        IEnumerator Sparkle(SpotView v)
        {
            var c = (SpotMin(v.spot) + SpotMax(v.spot)) / 2f;
            for (int n = 0; n < 3; n++)
            {
                var star = UIKit.Panel(fxLayer, "Sparkle", new Color(1f, 0.97f, 0.75f, 0f), 3f);
                star.raycastTarget = false;
                var r = star.rectTransform;
                r.anchorMin = r.anchorMax = c;
                r.anchoredPosition = new Vector2(UnityEngine.Random.Range(-50f, 50f), UnityEngine.Random.Range(-30f, 40f));
                r.localRotation = Quaternion.Euler(0, 0, 45);
                const float dur = 0.6f;
                for (float t = 0; t < dur && r != null; t += Time.unscaledDeltaTime)
                {
                    float k = t / dur;
                    float s = Mathf.Sin(k * Mathf.PI);
                    r.sizeDelta = new Vector2(26, 26) * (0.4f + s);
                    star.color = new Color(1f, 0.97f, 0.75f, s);
                    yield return null;
                }
                if (r != null) UIKit.Kill(r.gameObject);
            }
        }

        // ───────── 조합대 ─────────

        void BuildCraftPanel()
        {
            // 작은 가방 창 위쪽: [재료] + [재료] [조합하기]. 물건을 탭하면 칸에 올라간다.
            var panel = UIKit.Node(bagDrawer, "CraftPanel");
            UIKit.Top(panel, 46, 170, 24);

            for (int i = 0; i < 2; i++)
            {
                var slot = UIKit.Panel(panel.transform, "Slot" + i, UIKit.Hex("ECECE9"));
                UIKit.Box(slot.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-380 + i * 190, 0), new Vector2(150, 150));
                slot.raycastTarget = true;
                int idx = i;
                var b = slot.gameObject.AddComponent<Button>();
                b.onClick.AddListener(() => ClearCraftSlot(idx));
                craftSlotRects[i] = slot.rectTransform;

                var icon = UIKit.Img(slot.transform, "Icon", Color.white);
                UIKit.Stretch(icon.rectTransform, 18, 40, 18, 8);
                icon.preserveAspect = true;
                craftSlotIcons[i] = icon;

                var name = UIKit.Txt(slot.transform, "Name", "", 26, UIKit.Ink, TextAnchor.MiddleCenter, true);
                UIKit.Bottom(name.rectTransform, 4, 36, 2);
                craftSlotLabels[i] = name;
            }

            var plus = UIKit.Txt(panel.transform, "Plus", "+", 56, UIKit.Sub, TextAnchor.MiddleCenter, true);
            UIKit.Box(plus.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-285, 0), new Vector2(50, 90));

            craftButton = UIKit.Btn(panel.transform, "CraftButton", "조합하기", DoCraft, UIKit.Dark, Color.white, 42);
            UIKit.Box((RectTransform)craftButton.transform, new Vector2(0.5f, 0.5f), new Vector2(30, 0), new Vector2(280, 120));

            RefreshCraftSlots();
        }

        void RefreshCraftSlots()
        {
            for (int i = 0; i < 2; i++)
            {
                var item = craftSlots[i];
                craftSlotIcons[i].sprite = item != null ? item.icon : null;
                craftSlotIcons[i].enabled = item != null;
                craftSlotLabels[i].text = item != null ? item.displayName : "?";
                craftSlotLabels[i].color = item != null ? UIKit.Ink : UIKit.Hex("A9A9A3");
            }
            if (craftButton != null)
            {
                craftButton.interactable = craftSlots[0] != null && craftSlots[1] != null
                                           && !Session.IsCleared && !Session.IsStuck;
            }
        }

        /// <summary>같은 물건을 두 칸에 올릴 수 있는지 (일반 물건은 2개 이상 있어야 함)</summary>
        bool CanPlace(ItemData item, int slot)
        {
            int other = 1 - slot;
            if (craftSlots[other] != item) return true;
            return item.isStructure || Session.Inventory.Count(item) >= 2;
        }

        public void PlaceInCraftSlot(ItemData item, int slot)
        {
            if (Session == null || Session.IsCleared || Session.IsStuck) return;
            if (!CanPlace(item, slot))
            {
                ShowToast($"{item.displayName}이(가) 하나뿐이에요.");
                return;
            }
            craftSlots[slot] = item;
            RefreshCraftSlots();
            RefreshBag();
        }

        public void OnBagTap(ItemData item)
        {
            if (Session == null) return;
            int placedCount = (craftSlots[0] == item ? 1 : 0) + (craftSlots[1] == item ? 1 : 0);
            bool canAddAnother = item.isStructure || Session.Inventory.Count(item) > placedCount;

            // 이미 올라가 있고 더 올릴 수 없으면 내리기
            if (placedCount > 0 && (!canAddAnother || placedCount == 2))
            {
                for (int i = 1; i >= 0; i--)
                {
                    if (craftSlots[i] == item) { craftSlots[i] = null; break; }
                }
                RefreshCraftSlots();
                RefreshBag();
                return;
            }

            if (craftSlots[0] == null) PlaceInCraftSlot(item, 0);
            else if (craftSlots[1] == null) PlaceInCraftSlot(item, 1);
            else PlaceInCraftSlot(item, 1); // 둘 다 차 있으면 오른쪽 칸을 바꾼다
        }

        void ClearCraftSlot(int slot)
        {
            craftSlots[slot] = null;
            RefreshCraftSlots();
            RefreshBag();
        }

        public void DoCraft()
        {
            if (Session == null || craftSlots[0] == null || craftSlots[1] == null) return;
            var a = craftSlots[0];
            var b = craftSlots[1];
            craftSlots[0] = craftSlots[1] = null;
            int livesBefore = Session.LivesLost;
            var recipeResult = Session.Stage.recipeBook.Find(a, b);
            bool wasKnown = recipeResult != null && Progress.IsDiscovered(recipeResult.result);
            var r = Session.Craft(a, b);
            if (r.outcome == CraftOutcome.FailureItem && !Session.IsStuck && r.result != null)
                ShowCraftResultPopup(r.result, false, Session.LivesLost > livesBefore, false);
            else if (r.outcome == CraftOutcome.Success && !Session.IsCleared && r.result != null)
                ShowCraftResultPopup(r.result, true, false, !wasKnown);
            if (r.outcome == CraftOutcome.NoReaction) { SetMood(Mood.Annoyed); Sfx.Play("locked"); }
            else if (r.outcome == CraftOutcome.Success && !Session.IsCleared) ShowFloating(r.result);
            RefreshGold();
            if (craftButton != null) RefreshCraftSlots();
        }

        // ───────── 끌어서 놓기 ─────────

        /// <summary>
        /// 안전장치: 끌던 물건의 칸이 사라지거나 꺼져서 '놓기'가 안 오면,
        /// 손을 뗀 걸 직접 확인해서 마지막 위치에 놓는다 (물건이 공중에 붙어버리는 문제 방지)
        /// </summary>
        void Update()
        {
            if (dragGhost == null) return;
            bool pressed = AnyPointerPressed();
            if (pressed) { releasedFrames = 0; return; }
            if (++releasedFrames < 3) return; // 정상 놓기가 먼저 처리될 시간을 준다
            EndItemDrag(dragItem, lastDragEvent);
        }

        /// <summary>마우스·터치·펜 중 하나라도 눌려 있는가 (마지막으로 쓴 장치만 보면 터치 중에 잘못 놓일 수 있다)</summary>
        static bool AnyPointerPressed()
        {
            var m = UnityEngine.InputSystem.Mouse.current;
            if (m != null && m.leftButton.isPressed) return true;
            var ts = UnityEngine.InputSystem.Touchscreen.current;
            if (ts != null) foreach (var t in ts.touches) if (t.press.isPressed) return true;
            var pen = UnityEngine.InputSystem.Pen.current;
            if (pen != null && pen.tip.isPressed) return true;
            return false;
        }

        public void BeginItemDrag(ItemData item, PointerEventData e)
        {
            if (dragGhost != null) UIKit.Kill(dragGhost.gameObject);
            var ghost = UIKit.Img(dragLayer, "DragGhost", new Color(1, 1, 1, 0.9f), item.icon);
            ghost.raycastTarget = false; // 끌던 그림이 터치를 가로막지 않게
            dragGhost = ghost.rectTransform;
            dragItem = item;
            lastDragEvent = e;
            releasedFrames = 0;
            dragGhost.sizeDelta = new Vector2(170, 170);
            HighlightStructures(true);
            // 끌기 = 장면에 쓰기: 작은 가방 창을 바로 내려서 장면이 다 보이게 한다
            if (bagOpen) SetBag(false);
            MoveItemDrag(e);
        }

        public void MoveItemDrag(PointerEventData e)
        {
            lastDragEvent = e;
            CloseDrawerIfDraggedOut(e);
            if (dragGhost == null) return;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(dragLayer, e.position, e.pressEventCamera, out var local))
                dragGhost.anchoredPosition = local;
        }

        public void EndItemDrag(ItemData item, PointerEventData e)
        {
            if (dragGhost == null && dragItem == null) return; // 이미 놓기 처리됨 (안전장치와 겹칠 때)
            if (dragGhost != null) UIKit.Kill(dragGhost.gameObject);
            dragGhost = null;
            dragItem = null;
            lastDragEvent = null;
            HighlightStructures(false);
            // 끄는 동안 화면 밖으로 내려가 있던 서랍은 이제 꺼 둔다
            if (!bagOpen && bagDrawer != null && drawerRoutine == null) bagDrawer.gameObject.SetActive(false);
            if (item == null || e == null) return;
            if (TryDropOnStructure(item, e)) return;
            if (TryUseOnSpot(item, e)) return;
            if (!bagOpen)
            {
                Say(Mood.Think, Pick("여기엔 쓸 데가 없나 봐.", "음... 거긴 아닌 것 같아.", "다른 데 써보자."));
                return;
            }
            for (int i = 0; i < 2; i++)
            {
                if (craftSlotRects[i] != null &&
                    RectTransformUtility.RectangleContainsScreenPoint(craftSlotRects[i], e.position, e.pressEventCamera))
                {
                    PlaceInCraftSlot(item, i);
                    return;
                }
            }
        }

        // ───────── 가방 ─────────

        void BuildBagPanel()
        {
            // 작은 가방 창 아래쪽: 물건 칸 (탭 = 조합칸에 올리기, 끌기 = 장면에 바로 쓰기)
            var panel = UIKit.Node(bagDrawer, "BagPanel");
            UIKit.Top(panel, 224, 330, 24);

            var title = UIKit.Txt(panel, "Title", "탭: 조합칸에 올리기 · 끌기: 장면에 쓰기", 28, UIKit.Sub, TextAnchor.MiddleLeft, true);
            UIKit.Top(title.rectTransform, 0, 40, 10);
            bagCountText = UIKit.Txt(panel, "Count", "", 28, UIKit.Sub, TextAnchor.MiddleRight, true);
            UIKit.Top(bagCountText.rectTransform, 0, 40, 10);

            bagGrid = UIKit.Node(panel, "Grid");
            UIKit.Top(bagGrid, 44, 286);
        }

        void RefreshBag()
        {
            if (bagGrid == null || Session == null) return;
            UIKit.ClearChildren(bagGrid);

            var inv = Session.Inventory;
            var list = inv.All.Where(kv => !kv.Key.isStructure).ToList();
            // 장면에 자리가 있는 설치물은 가방이 아니라 장면에 보인다
            list.AddRange(inv.All.Where(kv => kv.Key.isStructure && !HasPlace(kv.Key)));

            int capacityCells = Mathf.Max(inv.Capacity + list.Count(kv => kv.Key.isStructure), list.Count);
            int cells = Mathf.Min(10, Mathf.Max(capacityCells, list.Count));
            bool plusCell = CanExpandBag && cells < 10;
            if (plusCell) cells++;
            const float cell = 138, gap = 12;
            float left = -(5 * cell + 4 * gap) / 2f + cell / 2f;

            for (int i = 0; i < cells; i++)
            {
                int row = i / 5, col = i % 5;
                var pos = new Vector2(left + col * (cell + gap), -cell / 2f - row * (cell + gap));
                if (plusCell && i == cells - 1)
                {
                    var plus = UIKit.Panel(bagGrid, "Expand", new Color(1f, 0.93f, 0.82f, 1f));
                    UIKit.Box(plus.rectTransform, new Vector2(0.5f, 1), pos, new Vector2(cell, cell));
                    plus.raycastTarget = true;
                    var po = plus.gameObject.AddComponent<Outline>();
                    po.effectColor = UIKit.Hex("EF9F27"); po.effectDistance = new Vector2(3, -3);
                    var pt = UIKit.Txt(plus.transform, "Plus", "+", 64, UIKit.Hex("BA7517"), TextAnchor.MiddleCenter, true);
                    UIKit.Stretch(pt.rectTransform, 0, 30, 0, 0);
                    var pl = UIKit.Txt(plus.transform, "Label", "칸 늘리기", 24, UIKit.Hex("BA7517"), TextAnchor.MiddleCenter, true);
                    UIKit.Bottom(pl.rectTransform, 6, 32, 2);
                    var pb = plus.gameObject.AddComponent<Button>();
                    pb.onClick.AddListener(ShowBagExpand);
                    continue;
                }
                if (i >= list.Count)
                {
                    var empty = UIKit.Panel(bagGrid, "Empty" + i, new Color(0, 0, 0, 0.04f));
                    UIKit.Box(empty.rectTransform, new Vector2(0.5f, 1), pos, new Vector2(cell, cell));
                    continue;
                }

                var item = list[i].Key;
                int count = list[i].Value;
                int placed = (craftSlots[0] == item ? 1 : 0) + (craftSlots[1] == item ? 1 : 0);

                var slot = UIKit.Panel(bagGrid, "Item_" + item.id, placed > 0 ? UIKit.Hex("FAECE7") : Color.white);
                UIKit.Box(slot.rectTransform, new Vector2(0.5f, 1), pos, new Vector2(cell, cell));
                slot.raycastTarget = true;
                if (placed > 0)
                {
                    var o = slot.gameObject.AddComponent<Outline>();
                    o.effectColor = UIKit.Accent;
                    o.effectDistance = new Vector2(4, -4);
                }
                else AddOutline(slot.gameObject);

                var icon = UIKit.Img(slot.transform, "Icon", Color.white, item.icon);
                UIKit.Stretch(icon.rectTransform, 16, 38, 16, 8);
                var name = UIKit.Txt(slot.transform, "Name", item.displayName, 24, UIKit.Ink, TextAnchor.MiddleCenter, true);
                name.resizeTextForBestFit = true; name.resizeTextMinSize = 18; name.resizeTextMaxSize = 24;
                name.horizontalOverflow = HorizontalWrapMode.Overflow;
                UIKit.Bottom(name.rectTransform, 4, 32, 4);
                var cnt = UIKit.Txt(slot.transform, "Count", item.isStructure ? "설치" : count.ToString(), 24, UIKit.Sub, TextAnchor.UpperRight, true);
                UIKit.Stretch(cnt.rectTransform, 6, 6, 12, 6);

                var view = slot.gameObject.AddComponent<ItemSlotView>();
                view.item = item;
                view.ui = this;
            }

            bagCountText.text = $"{inv.UsedSlots} / {inv.Capacity}칸";
            RefreshStructures();
            RefreshBagButton();
            RefreshFloating();
        }

        // ───────── 알림 ─────────

        public void ShowToast(string message)
        {
            if (bubble != null) { Say(Mood.Think, message); return; }
            if (toastPanel == null) return;
            toastText.text = message;
            toastPanel.gameObject.SetActive(true);
            if (Application.isPlaying)
            {
                if (toastRoutine != null) StopCoroutine(toastRoutine);
                toastRoutine = StartCoroutine(HideToastLater());
            }
        }

        IEnumerator HideToastLater()
        {
            yield return new WaitForSeconds(2.2f);
            if (toastPanel != null) toastPanel.gameObject.SetActive(false);
        }

        // ───────────────────────── 팝업 ─────────────────────────

        bool popupShown;

        RectTransform OpenPopup(string name, Vector2 size, Color cardColor, bool tapOutsideToClose)
        {
            UIKit.ClearChildren(popupLayer);
            popupShown = true;
            HideBubble();
            CloseMenu();
            var dim = UIKit.Img(popupLayer, name + "_Dim", UIKit.Dim);
            UIKit.Stretch(dim.rectTransform);
            dim.raycastTarget = true;
            if (tapOutsideToClose)
            {
                var b = dim.gameObject.AddComponent<Button>();
                b.transition = Selectable.Transition.None;
                b.onClick.AddListener(ClosePopup);
            }
            var card = UIKit.Panel(popupLayer, name, cardColor, 1.4f);
            card.raycastTarget = true;
            UIKit.Box(card.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, size);
            return card.rectTransform;
        }

        public void ClosePopup()
        {
            UIKit.ClearChildren(popupLayer);
            popupShown = false;
            FlushPendingSay();
        }

        /// <summary>조합 결과(성공작·실패작)를 그림으로 크게 한 번 보여준다</summary>
        void ShowCraftResultPopup(ItemData item, bool success, bool lifeLost, bool firstTime)
        {
            if (bagOpen) SetBag(false);
            // 위에서부터: 표시(70) → 그림(300) → 이름 → 설명 → 안내 → 버튼. 서로 겹치지 않게 칸을 나눈다.
            var card = OpenPopup(success ? "CraftOk" : "FailItem", new Vector2(900, 1180), UIKit.Cream, true);

            string tagText = success ? (firstTime ? "새로 발견!" : "완성!") : "실패작!";
            Color tagColor = success ? (firstTime ? UIKit.Hex("E8A317") : UIKit.Hex("2E9E5B")) : UIKit.Hex("D7263D");
            var tag = UIKit.Panel(card, "Tag", tagColor, 2f);
            UIKit.Box(tag.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -75), new Vector2(firstTime ? 280 : 240, 70));
            var tt = UIKit.Txt(tag.rectTransform, "T", tagText, 38, Color.white, TextAnchor.MiddleCenter, true);
            UIKit.Stretch(tt.rectTransform);

            // 그림 뒤 은은한 둥근 빛 (돌지 않고, 그림 영역 밖으로 번지지 않음)
            var glow = UIKit.Img(card, "Glow", success ? new Color(1f, 0.86f, 0.35f, 0.55f) : new Color(1f, 0.55f, 0.45f, 0.35f), SoftGlowSprite());
            glow.raycastTarget = false;
            UIKit.Box(glow.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -290), new Vector2(330, 330));
            var icon = UIKit.Img(card, "Icon", Color.white, item.icon);
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            UIKit.Box(icon.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -290), new Vector2(280, 280));

            var name = UIKit.Txt(card, "Name", item.displayName, 56, UIKit.Ink, TextAnchor.MiddleCenter, true);
            UIKit.Top(name.rectTransform, 470, 76, 40);
            var desc = UIKit.Txt(card, "Desc", item.description, 34, UIKit.Sub, TextAnchor.MiddleCenter);
            desc.resizeTextForBestFit = true; desc.resizeTextMinSize = 24; desc.resizeTextMaxSize = 34;
            UIKit.Top(desc.rectTransform, 556, 120, 60);

            // 안내 상자: 설명과 버튼 사이에 따로 자리를 잡는다
            var infoBox = UIKit.Panel(card, "InfoBox", success ? UIKit.Hex("E3F2E5") : (lifeLost ? UIKit.Hex("F9E1DE") : UIKit.Hex("ECE6D6")), 1.2f);
            UIKit.Top(infoBox.rectTransform, 696, 180, 56);
            string infoText;
            Color infoColor = UIKit.Sub;
            if (success)
            {
                infoText = item.isStructure
                    ? (UsedAsIngredient(item) ? "장면에 놓았어요\n<size=28>재료를 끌어다 놓으면 써요</size>" : "장면에 놓았어요\n<size=28>모래사장에 잘 보이게 두었어요</size>")
                    : "화면에 띄워 뒀어요\n<size=28>눌러서 쓰거나 끌어다 쓰세요</size>";
                if (firstTime) infoText += "\n<size=26>생존도감에 등록됐어요</size>";
                infoColor = UIKit.Hex("2E7D4F");
            }
            else if (lifeLost)
            {
                infoText = $"목숨 하나를 잃었어요 (남은 목숨 {Session.LivesLeft})\n<size=28>재료는 만들기 전으로 돌려받았어요</size>";
                infoColor = UIKit.Hex("A32D2D");
            }
            else infoText = "이걸로는 안 될 것 같아요\n<size=28>다른 조합을 찾아보세요</size>";
            var info = UIKit.Txt(infoBox.rectTransform, "Info", infoText, 34, infoColor, TextAnchor.MiddleCenter, true);
            info.resizeTextForBestFit = true; info.resizeTextMinSize = 22; info.resizeTextMaxSize = 34;
            UIKit.Stretch(info.rectTransform);
            info.rectTransform.offsetMin = new Vector2(lifeLost ? 90 : 20, 10); info.rectTransform.offsetMax = new Vector2(-20, -10);
            if (!success && lifeLost && content.heartEmpty != null)
            {
                var h = UIKit.Img(infoBox.rectTransform, "Heart", Color.white, content.heartEmpty);
                UIKit.Box(h.rectTransform, new Vector2(0, 0.5f), new Vector2(60, 0), new Vector2(60, 60));
            }

            var ok = UIKit.Btn(card, "Ok", success ? "좋아!" : "다시 해볼게", ClosePopup, success ? UIKit.Hex("2E9E5B") : UIKit.Dark, Color.white, 38);
            UIKit.Bottom((RectTransform)ok.transform, 48, 110, 140);

            if (Application.isPlaying)
                StartCoroutine(success ? SuccessItemPop(icon.rectTransform, glow.rectTransform) : FailItemPop(icon.rectTransform, card));
        }

        static Sprite softGlow;
        /// <summary>가운데만 밝고 가장자리로 갈수록 투명해지는 둥근 빛</summary>
        static Sprite SoftGlowSprite()
        {
            if (softGlow != null) return softGlow;
            const int N = 128;
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float dx = (x + 0.5f) / N * 2f - 1f, dy = (y + 0.5f) / N * 2f - 1f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - d); a = a * a * (3f - 2f * a);
                    px[y * N + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px); tex.Apply();
            softGlow = Sprite.Create(tex, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f));
            softGlow.hideFlags = HideFlags.HideAndDontSave;
            return softGlow;
        }

        IEnumerator SuccessItemPop(RectTransform icon, RectTransform glow)
        {
            // 쑥 튀어나와 통통 튄 뒤 멈춘다. 빛은 제자리에서 살짝 숨쉬기만 한다.
            for (float t = 0; icon != null; t += Time.unscaledDeltaTime)
            {
                if (t < 0.6f)
                {
                    float k = t / 0.6f;
                    float pop = k < 0.4f ? Mathf.Lerp(0.2f, 1.15f, k / 0.4f) : 1f + 0.15f * Mathf.Cos((k - 0.4f) / 0.6f * Mathf.PI * 2f) * (1f - k);
                    icon.localScale = Vector3.one * pop;
                }
                else icon.localScale = Vector3.one;
                if (glow != null) glow.localScale = Vector3.one * (1f + 0.04f * Mathf.Sin(t * 2.5f));
                yield return null;
            }
        }

        IEnumerator FailItemPop(RectTransform icon, RectTransform card)
        {
            for (float t = 0; t < 0.9f && icon != null; t += Time.unscaledDeltaTime)
            {
                float k = t / 0.9f;
                float pop = k < 0.3f ? Mathf.Lerp(0.2f, 1.15f, k / 0.3f) : Mathf.Lerp(1.15f, 1f, Mathf.Clamp01((k - 0.3f) / 0.2f));
                icon.localScale = Vector3.one * pop;
                // 처음엔 크게 흔들리다 잦아드는 '실망' 흔들림
                icon.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(k * Mathf.PI * 7f) * 14f * (1f - k));
                if (card != null) card.anchoredPosition = new Vector2(Mathf.Sin(k * Mathf.PI * 10f) * 10f * Mathf.Max(0, 0.4f - k), 0);
                yield return null;
            }
            if (icon != null) { icon.localScale = Vector3.one; icon.localRotation = Quaternion.identity; }
            if (card != null) card.anchoredPosition = Vector2.zero;
        }

        public void ShowItemInfo(ItemData item)
        {
            var card = OpenPopup("ItemInfo", new Vector2(960, 380), Color.white, true);
            var icon = UIKit.Img(card, "Icon", Color.white, item.icon);
            UIKit.Box(icon.rectTransform, new Vector2(0, 0.5f), new Vector2(150, 0), new Vector2(220, 220));
            var name = UIKit.Txt(card, "Name", item.displayName + (item.isStructure ? "  · 설치물" : item.isFailure ? "  · 실패작" : ""),
                48, UIKit.Ink, TextAnchor.UpperLeft, true);
            name.rectTransform.anchorMin = new Vector2(0, 0); name.rectTransform.anchorMax = new Vector2(1, 1);
            name.rectTransform.offsetMin = new Vector2(300, 200); name.rectTransform.offsetMax = new Vector2(-40, -50);
            var desc = UIKit.Txt(card, "Desc", item.description, 36, UIKit.Sub, TextAnchor.UpperLeft);
            desc.rectTransform.anchorMin = new Vector2(0, 0); desc.rectTransform.anchorMax = new Vector2(1, 1);
            desc.rectTransform.offsetMin = new Vector2(300, 40); desc.rectTransform.offsetMax = new Vector2(-40, -130);
        }

        void ShowFailPopup()
        {
            var card = OpenPopup("Fail", new Vector2(940, 860), Color.white, false);
            var title = UIKit.Txt(card, "Title", "재료가 모자라요", 62, UIKit.Ink, TextAnchor.MiddleCenter, true);
            UIKit.Top(title.rectTransform, 60, 90, 40);
            var desc = UIKit.Txt(card, "Desc", "목숨을 다 썼어요. 남은 재료로는 이번 상황을 해결할 수 없어요.", 36, UIKit.Sub, TextAnchor.MiddleCenter);
            UIKit.Top(desc.rectTransform, 160, 110, 70);

            var lastFail = Session.Inventory.All.Select(kv => kv.Key).LastOrDefault(i => i.isFailure);
            if (lastFail != null)
            {
                var row = UIKit.Panel(card, "FailItem", UIKit.Hex("ECECE9"));
                UIKit.Top(row.rectTransform, 290, 150, 60);
                var icon = UIKit.Img(row.transform, "Icon", Color.white, lastFail.icon);
                UIKit.Box(icon.rectTransform, new Vector2(0, 0.5f), new Vector2(90, 0), new Vector2(120, 120));
                var t = UIKit.Txt(row.transform, "Text", $"실패작: {lastFail.displayName}\n<size=28>생존수첩에 기록됐어요</size>", 38, UIKit.Ink, TextAnchor.MiddleLeft, true);
                UIKit.Stretch(t.rectTransform, 180, 0, 20, 0);
            }

            var cont = UIKit.Btn(card, "Continue",
                $"광고 보고 이어하기 ({Session.AdContinuesLeft}/{StageSession.MaxAdContinues})",
                () => { if (Session.ContinueWithAd()) { ClosePopup(); RefreshHotspots(); RefreshCraftSlots(); } },
                UIKit.Dark, Color.white, 40);
            UIKit.Bottom((RectTransform)cont.transform, 220, 140, 60);
            cont.interactable = Session.AdContinuesLeft > 0;

            var back = UIKit.Btn(card, "Checkpoint", "체크포인트로 돌아가기 (무료)", () =>
            {
                ClosePopup();
                RetryFromCheckpoint();
            }, UIKit.Hex("ECECE9"), UIKit.Ink, 40);
            UIKit.Bottom((RectTransform)back.transform, 60, 140, 60);
        }

        void RetryFromCheckpoint()
        {
            if (Session == null) return;
            Session.ReturnToCheckpoint();
            craftSlots[0] = craftSlots[1] = null;
            RefreshHotspots(true);
            RefreshStructures(true);
            RefreshHearts();
            RefreshCraftSlots();
            RefreshBag();
        }

        void ShowClearPopup()
        {
            RefreshGold();
            var st = Session.Stage;
            var card = OpenPopup("Clear", new Vector2(960, 1460), Color.white, false);

            if (st.solvedImage != null)
            {
                var img = UIKit.Img(card, "Image", Color.white, st.solvedImage);
                UIKit.Top(img.rectTransform, 40, 460, 40);
            }
            var title = UIKit.Txt(card, "Title", "상황 해결!", 68, UIKit.Ink, TextAnchor.MiddleCenter, true);
            UIKit.Top(title.rectTransform, 515, 84, 40);
            var sub = UIKit.Txt(card, "Sub", st.situationTitle, 36, UIKit.Sub, TextAnchor.MiddleCenter);
            UIKit.Top(sub.rectTransform, 598, 52, 40);
            var gold = UIKit.Txt(card, "Gold", $"골드 +{st.goldReward}   ·   보유 {Progress.Gold:N0}", 38, UIKit.Hex("BA7517"), TextAnchor.MiddleCenter, true);
            UIKit.Top(gold.rectTransform, 805, 56, 40);

            // 끼룩이 평가
            int rating = Session.Rating;
            bool newBest = Progress.SetRating(st.stageId, rating);
            Progress.MarkCleared(stageIndex, Stages.Count);
            for (int k = 0; k < 3; k++)
            {
                var face = UIKit.Img(card, "Rating" + k, Color.white, k < rating ? content.ratingOn : content.ratingOff);
                UIKit.Box(face.rectTransform, new Vector2(0.5f, 1), new Vector2((k - 1) * 150, -725), new Vector2(124, 124));
                if (Application.isPlaying && k < rating) StartCoroutine(RatingPop(face.rectTransform, 0.35f + k * 0.3f));
            }
            var why = UIKit.Txt(card, "RatingWhy", RatingReason(rating) + (newBest ? "  · 최고 기록!" : ""), 28, UIKit.Sub, TextAnchor.MiddleCenter);
            UIKit.Top(why.rectTransform, 1188, 44, 40);

            var journal = UIKit.Panel(card, "Journal", UIKit.Cream);
            UIKit.Top(journal.rectTransform, 875, 300, 48);
            var jh = UIKit.Txt(journal.transform, "Head", "운수의 일지", 32, UIKit.Hex("8A5A2B"), TextAnchor.MiddleLeft, true);
            UIKit.Top(jh.rectTransform, 24, 50, 36);
            var jt = UIKit.Txt(journal.transform, "Text", st.journalEntry, 38, UIKit.Hex("3F3F3C"), TextAnchor.UpperLeft);
            UIKit.Top(jt.rectTransform, 80, 210, 36);

            bool last = stageIndex + 1 >= Stages.Count;
            var retry = UIKit.Btn(card, "Replay", rating < 3 ? "다시하기 (끼룩이 3마리 도전)" : "다시하기", () => StartStage(stageIndex),
                UIKit.Hex("ECECE9"), UIKit.Ink, 34);
            var rr = (RectTransform)retry.transform;
            rr.anchorMin = new Vector2(0, 0); rr.anchorMax = new Vector2(0.5f, 0); rr.pivot = new Vector2(0.5f, 0);
            rr.offsetMin = new Vector2(48, 48); rr.offsetMax = new Vector2(-10, 198);
            var next = UIKit.Btn(card, "Next", last ? "엔딩 보기" : "계속", () =>
            {
                if (last) PlayCutscene(CurrentChapter != null && CurrentChapter.ending != null && CurrentChapter.ending.Count > 0 ? CurrentChapter.ending : content.ending, ShowChapterSelect);
                else ShowStageSelect();
            }, UIKit.Dark, Color.white, 46);
            var nr = (RectTransform)next.transform;
            nr.anchorMin = new Vector2(0.5f, 0); nr.anchorMax = new Vector2(1, 0); nr.pivot = new Vector2(0.5f, 0);
            nr.offsetMin = new Vector2(10, 48); nr.offsetMax = new Vector2(-48, 198);
        }

        static string RatingReason(int rating)
        {
            switch (rating)
            {
                case 3: return "완벽한 생존! 힌트도, 이어하기도 없이";
                case 2: return "이어하기 없이 해결 · 힌트·목숨 잃기 없이 실패작 1개 이하면 3마리";
                default: return "해결! · 이어하기 없이 깨면 끼룩이 2마리";
            }
        }

        IEnumerator RatingPop(RectTransform r, float delay)
        {
            r.localScale = Vector3.zero;
            yield return new WaitForSecondsRealtime(delay);
            Sfx.Play("rating");
            for (float t = 0; t < 0.3f && r != null; t += Time.unscaledDeltaTime)
            {
                float k = t / 0.3f;
                r.localScale = Vector3.one * (k < 0.6f ? Mathf.Lerp(0f, 1.3f, k / 0.6f) : Mathf.Lerp(1.3f, 1f, (k - 0.6f) / 0.4f));
                yield return null;
            }
            if (r != null) r.localScale = Vector3.one;
        }
    }
}

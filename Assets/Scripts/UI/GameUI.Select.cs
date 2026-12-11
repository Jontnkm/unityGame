using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Survive.UI
{
    /// <summary>
    /// 챕터 선택(영화 포스터 한 장)과 스테이지 선택(넘겨 보는 카드).
    /// 스테이지 카드: 가운데가 지금 스테이지, 양옆은 작고 흐리게.
    /// 스테이지를 깨고 돌아오면 다음 카드로 저절로 넘어가 자물쇠가 깨지며 열린다.
    /// </summary>
    public partial class GameUI
    {
        // ───────────────────────── 챕터 선택: 영화 포스터 ─────────────────────────

        static readonly string[] ChapterNames = { "무인도", "옥상", "설산", "엘리베이터", "사막" };
        static readonly string[] ChapterTaglines =
        {
            "인생 첫 당첨, 유효기간 사흘.",
            "맑음이라더니.",
            "", "", "",
        };

        RectTransform posterArt;

        // 챕터 페이지: 열린 챕터들 + 바로 다음 챕터 하나만 (흐리게, 자물쇠). 그 뒤 챕터는 아예 안 보여 준다.
        RectTransform chapterPages;
        readonly List<RectTransform> chapterPageList = new List<RectTransform>();
        RectTransform chapterDots, nextPeek, nextPadlock;
        CanvasGroup nextLockGroup;
        int lockedPage = -1;
        float chapterPos, chapterTarget, chapterVel;
        bool chapterDragging, chapterBusy;
        const float ChapterPeek = 64f;   // 옆 챕터가 화면 가장자리로 살짝 보이는 폭

        string ChapterName(int ch)
        {
            var c = ChapterAt(ch);
            if (c != null && !string.IsNullOrEmpty(c.name)) return c.name;
            return ch < ChapterNames.Length ? ChapterNames[ch] : "???";
        }

        string ChapterTagline(int ch)
        {
            var c = ChapterAt(ch);
            if (c != null && !string.IsNullOrEmpty(c.tagline)) return c.tagline;
            return ch < ChapterTaglines.Length ? ChapterTaglines[ch] : "";
        }

        Sprite ChapterPoster(int ch)
        {
            var c = ChapterAt(ch);
            if (c != null && c.poster != null) return c.poster;
            return content.chapterPosters != null && ch < content.chapterPosters.Count ? content.chapterPosters[ch] : null;
        }

        public void ShowChapterSelect()
        {
            ClearAll();
            Session = null;
            chapterPageList.Clear();
            chapterDragging = false; chapterBusy = false;
            lockedPage = -1; nextLockGroup = null;
            var bg = UIKit.Img(screenLayer, "Background", UIKit.Hex("0D0F16"));
            UIKit.Stretch(bg.rectTransform);
            Music(content.musicMap);

            chapterPages = UIKit.Stretch(UIKit.Node(screenLayer, "ChapterPages"));
            var hit = chapterPages.gameObject.AddComponent<Image>();
            hit.color = new Color(0, 0, 0, 0.001f);
            var relay = chapterPages.gameObject.AddComponent<DragRelay>();
            relay.onBegin = () => { if (!chapterBusy) chapterDragging = true; };
            relay.onDrag = dx =>
            {
                if (!chapterDragging) return;
                float w = Mathf.Max(1f, ChapterPageWidth());
                float max = chapterPageList.Count - 1;
                float next = chapterPos - dx / w;
                if (next < 0 || next > max) next = chapterPos - dx / w * 0.35f;
                chapterPos = Mathf.Clamp(next, -0.3f, max + 0.3f);
            };
            relay.onEnd = v =>
            {
                if (!chapterDragging) return;
                chapterDragging = false;
                float flick = Mathf.Clamp(-v / ChapterPageWidth() * 0.2f, -1f, 1f);
                SlideChapter(Mathf.RoundToInt(chapterPos + flick));
            };

            // 열린 챕터 수, 이번에 새로 열린 챕터 (자물쇠 깨지는 연출)
            int open = 1;
            while (open < ChapterCount && ChapterOpen(open)) open++;
            int fresh = -1;
            for (int ch = 1; ch < open; ch++)
                if (!Progress.GetFlag("chapterUnlocked_" + ch)) { fresh = ch; break; }

            Text firstTitle = null; RectTransform firstPlay = null;
            int current = Mathf.Clamp(Progress.Chapter, 0, open - 1);
            for (int ch = 0; ch < open; ch++)
            {
                if (ch == fresh)
                {
                    // 아직 연출 전: 잠긴 페이지로 만들어 두고, 연출 때 열린 페이지로 바꾼다
                    BuildLockedChapterPage(ch);
                    continue;
                }
                var t = BuildOpenChapterPage(ch, out var pl, ch == current);
                if (ch == current) { firstTitle = t; firstPlay = pl; }
            }
            if (fresh < 0) BuildLockedChapterPage(open);

            // 상단: 골드 · 도감 · 소리 (페이지 위에 고정)
            var gold = UIKit.Txt(screenLayer, "Gold", $"골드 {Progress.Gold:N0}", 36, UIKit.Hex("FAC775"), TextAnchor.MiddleLeft, true);
            UIKit.Top(gold.rectTransform, 70, 70, 56);
            Shadowed(gold);
            var bookBtn = RoundIconButton(screenLayer, "Book", content.iconBook, "도감", ShowCollection);
            var br = (RectTransform)bookBtn.transform;
            br.anchorMin = br.anchorMax = new Vector2(1, 1);
            br.anchoredPosition = new Vector2(-48 - MenuButton / 2f - MenuButton - 20, -60 - MenuButton / 2f + 15);
            var soundBtn = RoundIconButton(screenLayer, "Sound", content.iconSound, "소리", () => Sfx.SetSound(!Progress.SoundOn));
            var sr = (RectTransform)soundBtn.transform;
            sr.anchorMin = sr.anchorMax = new Vector2(1, 1);
            sr.anchoredPosition = new Vector2(-48 - MenuButton / 2f, -60 - MenuButton / 2f + 15);

            // 페이지 점
            chapterDots = UIKit.Node(screenLayer, "ChapterDots");
            UIKit.Top(chapterDots, 196, 30, 0);
            for (int i = 0; i < chapterPageList.Count; i++)
            {
                var dot = UIKit.Panel(chapterDots, "Dot" + i, new Color(1, 1, 1, 0.35f), 3f);
                UIKit.Box(dot.rectTransform, new Vector2(0.5f, 0.5f), new Vector2((i - (chapterPageList.Count - 1) / 2f) * 44f, 0), new Vector2(18, 18));
            }

            int start = fresh >= 0 ? fresh - 1 : current;
            chapterPos = chapterTarget = start;
            chapterVel = 0;
            LayoutChapters();
            if (fresh >= 0 && !Application.isPlaying)
            {
                // 스냅샷(편집 모드): 연출 없이 열린 상태로
                Progress.SetFlag("chapterUnlocked_" + fresh);
                ShowChapterSelect();
                return;
            }
            if (Application.isPlaying)
            {
                if (firstTitle != null) StartCoroutine(PosterRoutine(firstTitle, firstPlay));
                StartCoroutine(ChapterLoop());
                if (fresh >= 0) StartCoroutine(ChapterUnlockRoutine(fresh));
            }
        }

        float ChapterPageWidth()
        {
            float w = chapterPages != null ? chapterPages.rect.width : 0f;
            if (w <= 1f) w = 1080f;
            return w - ChapterPeek;
        }

        /// <summary>열린 챕터: 영화 포스터 한 장</summary>
        Text BuildOpenChapterPage(int chapter, out RectTransform playRect, bool animate)
        {
            var page = UIKit.Stretch(UIKit.Node(chapterPages, "Chapter_" + (chapter + 1)));
            chapterPageList.Add(page);
            int pageIndex = chapterPageList.Count - 1;
            var pageBg = UIKit.Img(page, "PageBg", UIKit.Hex("0D0F16"));
            UIKit.Stretch(pageBg.rectTransform);
            pageBg.raycastTarget = false;

            // 포스터 그림: 화면을 꽉 채우고 아주 천천히 다가온다
            Sprite art = ChapterPoster(chapter);
            if (art == null && chapter == 0) art = content.loadingArt;
            var holder = UIKit.Stretch(UIKit.Node(page, "Poster"));
            holder.gameObject.AddComponent<RectMask2D>();
            if (art != null)
            {
                var img = UIKit.Img(holder, "Art", Color.white, art);
                img.preserveAspect = false;
                img.raycastTarget = false;
                UIKit.Stretch(img.rectTransform);
                var fit = img.gameObject.AddComponent<AspectRatioFitter>();
                fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fit.aspectRatio = art.rect.width / art.rect.height;
                if (animate) posterArt = img.rectTransform;
            }
            // 위·아래 어둡게 (글씨가 잘 보이게)
            ShadeBand(page, "TopShade", new Color(0.03f, 0.03f, 0.06f, 0.75f), 0f, 0.34f, true);
            ShadeBand(page, "BottomShade", new Color(0.02f, 0.02f, 0.04f, 0.92f), 0f, 0.42f, false);

            // 제목 블록 (포스터 윗부분 하늘에)
            var kicker = UIKit.Txt(page, "Kicker", $"생존일지  ·  CHAPTER {chapter + 1}", 34, UIKit.Hex("FFE8B0"), TextAnchor.MiddleCenter, true);
            kicker.raycastTarget = false;
            UIKit.Top(kicker.rectTransform, 250, 60, 40);
            Shadowed(kicker);
            var title = UIKit.Txt(page, "ChapterTitle", ChapterName(chapter), 190, Color.white, TextAnchor.MiddleCenter, true);
            title.raycastTarget = false;
            UIKit.Top(title.rectTransform, 310, 240, 20);
            var to = title.gameObject.AddComponent<Outline>(); to.effectColor = new Color(0.1f, 0.05f, 0.02f, 0.65f); to.effectDistance = new Vector2(5, -5);
            var ts = title.gameObject.AddComponent<Shadow>(); ts.effectColor = new Color(0, 0, 0, 0.5f); ts.effectDistance = new Vector2(0, -14);
            var tag = UIKit.Txt(page, "Tagline", ChapterTagline(chapter), 44, UIKit.Hex("F4EFE6"), TextAnchor.MiddleCenter, true);
            tag.raycastTarget = false;
            UIKit.Top(tag.rectTransform, 560, 70, 40);
            Shadowed(tag);

            // 하단: 진행도 · 시작 버튼 · 포스터식 크레딧
            var stages = StagesOf(chapter);
            int got = 0, cleared = 0;
            foreach (var st in stages) { int r = Progress.GetRating(st.stageId); got += r; if (r > 0) cleared++; }
            var prog = UIKit.Node(page, "Progress");
            UIKit.Bottom(prog, 470, 90, 0);
            var face = UIKit.Img(prog, "Rating", Color.white, content.ratingOn);
            face.raycastTarget = false;
            UIKit.Box(face.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-150, 0), new Vector2(84, 84));
            var sum = UIKit.Txt(prog, "Sum", $"{got} / {stages.Count * 3}     상황 {cleared} / {stages.Count}", 38, Color.white, TextAnchor.MiddleLeft, true);
            sum.raycastTarget = false;
            UIKit.Box(sum.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(120, 0), new Vector2(460, 80));
            Shadowed(sum);

            var play = UIKit.Btn(page, "Play", cleared == 0 ? "생존 시작" : "이어서 하기", () => OnChapterPageTap(pageIndex, chapter),
                UIKit.Hex("E8833A"), Color.white, 56);
            UIKit.Box((RectTransform)play.transform, new Vector2(0.5f, 0), new Vector2(0, 360), new Vector2(620, 150));
            var po = play.gameObject.AddComponent<Shadow>(); po.effectColor = new Color(0, 0, 0, 0.45f); po.effectDistance = new Vector2(0, -10);

            var cc = ChapterAt(chapter);
            string creditText = cc != null && !string.IsNullOrEmpty(cc.credits) ? cc.credits
                : "주연  오운수   ·   끼룩이\n각본  운명   ·   촬영  갈매기   ·   음악  파도 소리\n<size=24>이 이야기는 실화가 아닙니다. 아마도.</size>";
            var credits = UIKit.Txt(page, "Credits", creditText, 28, new Color(1, 1, 1, 0.62f), TextAnchor.MiddleCenter, false);
            credits.raycastTarget = false;
            UIKit.Bottom(credits.rectTransform, 120, 150, 60);
            credits.lineSpacing = 1.3f;

            var opening = ChapterOpening(chapter);
            if (opening != null && opening.Count > 0)
            {
                var replay = UIKit.Btn(page, "Prologue", chapter == 0 ? "프롤로그 다시 보기" : "오프닝 다시 보기",
                    () => PlayCutscene(opening, ShowChapterSelect), new Color(1, 1, 1, 0.14f), Color.white, 30);
                UIKit.Bottom((RectTransform)replay.transform, 36, 76, 330);
            }

            // 포스터 전체를 눌러도 시작 (옆으로 밀려나 있을 땐 이 챕터로 넘기기)
            var tapArea = holder.gameObject.AddComponent<Image>();
            tapArea.color = new Color(0, 0, 0, 0.001f);
            tapArea.raycastTarget = true;
            var tb = holder.gameObject.AddComponent<Button>();
            tb.transition = Selectable.Transition.None;
            tb.onClick.AddListener(() => OnChapterPageTap(pageIndex, chapter));
            holder.SetAsFirstSibling();
            pageBg.transform.SetAsFirstSibling();

            playRect = play.transform as RectTransform;
            return title;
        }

        List<Cut> ChapterOpening(int ch)
        {
            if (ch == 0) return content.prologue;
            var c = ChapterAt(ch);
            return c != null ? c.opening : null;
        }

        /// <summary>다음 챕터: 포스터는 흐리게, 가운데 자물쇠. 제목과 한 줄만 슬쩍 보여 준다.</summary>
        void BuildLockedChapterPage(int chapter)
        {
            if (chapter >= Mathf.Max(ChapterNames.Length, ChapterCount)) return;
            var page = UIKit.Stretch(UIKit.Node(chapterPages, "Chapter_" + (chapter + 1)));
            chapterPageList.Add(page);
            int pageIndex = chapterPageList.Count - 1;
            lockedPage = pageIndex;
            var pageBg = UIKit.Img(page, "PageBg", UIKit.Hex("141A28"));
            UIKit.Stretch(pageBg.rectTransform);
            pageBg.raycastTarget = true;
            var pb = pageBg.gameObject.AddComponent<Button>();
            pb.transition = Selectable.Transition.None;
            pb.onClick.AddListener(() => OnChapterPageTap(pageIndex, -1));

            Sprite art = ChapterPoster(chapter);
            var holder = UIKit.Stretch(UIKit.Node(page, "BlurPoster"));
            holder.gameObject.AddComponent<RectMask2D>();
            var raw = UIKit.Stretch(UIKit.Node(holder, "Art")).gameObject.AddComponent<RawImage>();
            raw.raycastTarget = false;
            raw.texture = PosterBlurOf(art);
            raw.color = art != null ? new Color(0.78f, 0.8f, 0.9f, 1f) : new Color(0.35f, 0.4f, 0.55f, 1f);
            if (raw.texture == null) raw.enabled = false;
            var rfit = raw.gameObject.AddComponent<AspectRatioFitter>();
            rfit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            rfit.aspectRatio = art != null ? art.rect.width / art.rect.height : 0.5625f;
            var veil = UIKit.Img(page, "Veil", new Color(0.05f, 0.07f, 0.12f, 0.35f));
            veil.raycastTarget = false;
            UIKit.Stretch(veil.rectTransform);
            ShadeBand(page, "TopShade", new Color(0.03f, 0.04f, 0.08f, 0.8f), 0f, 0.34f, true);
            ShadeBand(page, "BottomShade", new Color(0.02f, 0.03f, 0.06f, 0.92f), 0f, 0.42f, false);

            // 잠금 막 (해금 연출 때 통째로 걷힌다)
            var lockLayer = UIKit.Stretch(UIKit.Node(page, "LockLayer"));
            nextLockGroup = lockLayer.gameObject.AddComponent<CanvasGroup>();
            nextLockGroup.blocksRaycasts = false;

            var kicker = UIKit.Txt(lockLayer, "Kicker", $"생존일지  ·  CHAPTER {chapter + 1}", 34, new Color(1f, 0.91f, 0.69f, 0.75f), TextAnchor.MiddleCenter, true);
            kicker.raycastTarget = false;
            UIKit.Top(kicker.rectTransform, 250, 60, 40);
            Shadowed(kicker);
            var title = UIKit.Txt(lockLayer, "ChapterTitle", ChapterName(chapter), 190, new Color(1, 1, 1, 0.55f), TextAnchor.MiddleCenter, true);
            title.raycastTarget = false;
            UIKit.Top(title.rectTransform, 310, 240, 20);
            var ts = title.gameObject.AddComponent<Shadow>(); ts.effectColor = new Color(0, 0, 0, 0.5f); ts.effectDistance = new Vector2(0, -10);
            var tag = UIKit.Txt(lockLayer, "Tagline", ChapterTagline(chapter), 44, new Color(0.96f, 0.94f, 0.9f, 0.7f), TextAnchor.MiddleCenter, true);
            tag.raycastTarget = false;
            UIKit.Top(tag.rectTransform, 560, 70, 40);
            Shadowed(tag);

            var lockImg = UIKit.Img(lockLayer, "Padlock", Color.white, content.lockClosed);
            lockImg.raycastTarget = false;
            nextPadlock = lockImg.rectTransform;
            UIKit.Box(nextPadlock, new Vector2(0.5f, 0.5f), new Vector2(0, -60), new Vector2(300, 300));
            if (lockImg.sprite == null) lockImg.color = new Color(1, 1, 1, 0.2f);

            var prevStages = StagesOf(chapter - 1);
            int cleared = 0;
            foreach (var st in prevStages) if (Progress.GetRating(st.stageId) > 0) cleared++;
            bool allDone = prevStages.Count > 0 && cleared >= prevStages.Count;
            var cond = UIKit.Txt(lockLayer, "Condition",
                allDone ? "곧 열려요. 운수는 아직 회복 중." : $"{ChapterName(chapter - 1)}의 상황을 모두 해결하면 열려요",
                42, Color.white, TextAnchor.MiddleCenter, true);
            cond.raycastTarget = false;
            UIKit.Bottom(cond.rectTransform, 430, 70, 40);
            Shadowed(cond);
            var count = UIKit.Txt(lockLayer, "Count", $"상황 {cleared} / {prevStages.Count}", 36, UIKit.Hex("FAC775"), TextAnchor.MiddleCenter, true);
            count.raycastTarget = false;
            UIKit.Bottom(count.rectTransform, 360, 60, 40);
            Shadowed(count);

            // 옆으로 비껴 있을 때 가장자리에 보이는 작은 자물쇠
            var peekImg = UIKit.Img(lockLayer, "PeekLock", Color.white, content.lockClosed);
            peekImg.raycastTarget = false;
            nextPeek = peekImg.rectTransform;
            UIKit.Box(nextPeek, new Vector2(0f, 0.5f), new Vector2(ChapterPeek / 2f, 0), new Vector2(46, 46));
            if (peekImg.sprite == null) peekImg.color = new Color(1, 1, 1, 0.4f);
        }

        /// <summary>챕터 페이지를 눌렀을 때: 가운데가 아니면 넘기고, 열린 챕터면 들어가고, 잠겼으면 자물쇠가 흔들린다</summary>
        void OnChapterPageTap(int page, int chapter)
        {
            if (chapterBusy) return;
            int center = Mathf.RoundToInt(chapterTarget);
            if (page != center) { Sfx.Play("tap", 0.7f); SlideChapter(page); return; }
            if (chapter >= 0) { Sfx.Play("button"); EnterChapter(chapter); return; }
            Sfx.Play("locked");
            if (Application.isPlaying && nextPadlock != null) StartCoroutine(LockWiggle(nextPadlock));
        }

        /// <summary>챕터에 들어가기: 처음이면 오프닝 컷부터</summary>
        void EnterChapter(int chapter)
        {
            Progress.Chapter = chapter;
            var opening = ChapterOpening(chapter);
            if (chapter > 0 && opening != null && opening.Count > 0 && !Progress.GetFlag("chapterOpening_" + chapter))
            {
                Progress.SetFlag("chapterOpening_" + chapter);
                PlayCutscene(opening, ShowStageSelect);
                return;
            }
            ShowStageSelect();
        }

        /// <summary>스냅샷용: 챕터 페이지를 바로 옮긴다</summary>
        public void DebugChapterPage(int page)
        {
            chapterPos = chapterTarget = page;
            LayoutChapters();
        }

        void SlideChapter(int page)
        {
            int clamped = Mathf.Clamp(page, 0, Mathf.Max(0, chapterPageList.Count - 1));
            if (clamped != Mathf.RoundToInt(chapterTarget)) Sfx.Play("popup", 0.35f);
            chapterTarget = clamped;
        }

        IEnumerator ChapterLoop()
        {
            while (chapterPages != null)
            {
                if (!chapterDragging)
                    chapterPos = Mathf.SmoothDamp(chapterPos, chapterTarget, ref chapterVel, 0.18f, Mathf.Infinity, Time.unscaledDeltaTime);
                else chapterVel = 0;
                LayoutChapters();
                yield return null;
            }
        }

        readonly List<RectTransform> chapterOrder = new List<RectTransform>();

        void LayoutChapters()
        {
            if (chapterPages == null) return;
            float w = ChapterPageWidth();
            chapterOrder.Clear();
            for (int i = 0; i < chapterPageList.Count; i++)
            {
                var p = chapterPageList[i];
                if (p == null) continue;
                p.anchoredPosition = new Vector2((i - chapterPos) * w, 0);
                chapterOrder.Add(p);
            }
            // 가운데에 가까운 페이지가 위로
            chapterOrder.Sort((a, b) =>
                Mathf.Abs(chapterPageList.IndexOf(b) - chapterPos).CompareTo(Mathf.Abs(chapterPageList.IndexOf(a) - chapterPos)));
            for (int i = 0; i < chapterOrder.Count; i++) chapterOrder[i].SetSiblingIndex(i);

            float away = lockedPage >= 0 ? Mathf.Clamp01(Mathf.Abs(lockedPage - chapterPos)) : 0f;
            if (nextPeek != null)
            {
                nextPeek.GetComponent<Image>().color = new Color(1, 1, 1, away * 0.95f);
                nextPeek.localScale = Vector3.one * (1f + 0.08f * Mathf.Sin(Time.unscaledTime * 3f) * away);
            }
            if (nextPadlock != null && !chapterBusy) nextPadlock.localScale = Vector3.one * Mathf.Lerp(1f, 0.6f, away);
            int center = Mathf.Clamp(Mathf.RoundToInt(chapterPos), 0, Mathf.Max(0, chapterPageList.Count - 1));
            if (chapterDots != null)
                for (int i = 0; i < chapterDots.childCount; i++)
                {
                    var dot = chapterDots.GetChild(i) as RectTransform;
                    bool on = i == center;
                    dot.GetComponent<Image>().color = on ? UIKit.Hex("FAC775") : new Color(1, 1, 1, 0.35f);
                    dot.sizeDelta = on ? new Vector2(38, 18) : new Vector2(18, 18);
                }
        }

        /// <summary>앞 챕터를 다 깨고 돌아왔을 때: 다음 챕터로 넘어가 자물쇠가 깨지고 포스터가 선명해진다</summary>
        IEnumerator ChapterUnlockRoutine(int chapter)
        {
            chapterBusy = true;
            yield return new WaitForSecondsRealtime(0.9f);
            Sfx.Play("popup", 0.5f);
            chapterTarget = lockedPage;
            for (float t = 0; t < 1.6f && Mathf.Abs(chapterPos - lockedPage) > 0.01f; t += Time.unscaledDeltaTime) yield return null;
            yield return new WaitForSecondsRealtime(0.3f);
            var pad = nextPadlock;
            if (pad != null)
            {
                for (float t = 0; t < 0.8f && pad != null; t += Time.unscaledDeltaTime)
                {
                    pad.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 55f) * (5f + t * 16f));
                    pad.localScale = Vector3.one * (1f + t * 0.15f);
                    yield return null;
                }
                if (pad != null)
                {
                    pad.localRotation = Quaternion.identity;
                    Sfx.Play("unlock");
                    var li = pad.GetComponent<Image>();
                    if (li != null && content.lockBroken != null) li.sprite = content.lockBroken;
                    for (int i = 0; i < 24; i++)
                    {
                        var piece = UIKit.Panel(pad.parent, "Shard", i % 2 == 0 ? UIKit.Hex("FAC775") : UIKit.Hex("EF9F27"), 0.5f);
                        var pr = piece.rectTransform;
                        pr.anchorMin = pr.anchorMax = new Vector2(0.5f, 0.5f);
                        pr.anchoredPosition = pad.anchoredPosition;
                        pr.sizeDelta = new Vector2(Random.Range(18f, 36f), Random.Range(18f, 36f));
                        StartCoroutine(ParticleRoutine(pr, piece, new Vector2(Random.Range(-700f, 700f), Random.Range(300f, 900f)), false));
                    }
                    for (float t = 0; t < 0.3f && pad != null; t += Time.unscaledDeltaTime)
                    {
                        pad.localScale = Vector3.one * Mathf.Lerp(1.5f, 1f, t / 0.3f);
                        yield return null;
                    }
                }
            }
            // 막이 걷히고 진짜 포스터가 떠오른다
            if (nextLockGroup != null)
                for (float t = 0; t < 0.6f && nextLockGroup != null; t += Time.unscaledDeltaTime)
                {
                    nextLockGroup.alpha = 1f - t / 0.6f;
                    yield return null;
                }
            Progress.SetFlag("chapterUnlocked_" + chapter);
            Progress.Chapter = chapter;
            Sfx.Play("rating", 0.8f);
            yield return new WaitForSecondsRealtime(0.15f);
            ShowChapterSelect();
        }

        IEnumerator LockWiggle(RectTransform r)
        {
            for (float t = 0; t < 0.45f && r != null; t += Time.unscaledDeltaTime)
            {
                r.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 60f) * 12f * (1f - t / 0.45f));
                yield return null;
            }
            if (r != null) r.localRotation = Quaternion.identity;
        }

        /// <summary>포스터용 흐림: 형체는 어렴풋이 남게 (스테이지 카드보다 약하게)</summary>
        static readonly Dictionary<Texture, RenderTexture> posterBlurCache = new Dictionary<Texture, RenderTexture>();
        static Texture PosterBlurOf(Sprite s)
        {
            if (s == null || s.texture == null) return null;
            var tex = s.texture;
            if (posterBlurCache.TryGetValue(tex, out var cached) && cached != null && cached.IsCreated()) return cached;
            int w = tex.width, h = tex.height;
            RenderTexture prev = null;
            Texture src = tex;
            // 반씩 여러 번 줄여서 계단 없이 부드럽게
            for (int k = 0; k < 3; k++)
            {
                w = Mathf.Max(8, w / 2); h = Mathf.Max(8, h / 2);
                var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
                rt.filterMode = FilterMode.Bilinear;
                Graphics.Blit(src, rt);
                if (prev != null) RenderTexture.ReleaseTemporary(prev);
                prev = rt; src = rt;
            }
            var small = new RenderTexture(Mathf.Max(8, w * 2 / 3), Mathf.Max(8, h * 2 / 3), 0, RenderTextureFormat.ARGB32)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave,
            };
            Graphics.Blit(src, small);
            if (prev != null) RenderTexture.ReleaseTemporary(prev);
            posterBlurCache[tex] = small;
            return small;
        }

        IEnumerator PosterRoutine(Text title, RectTransform play)
        {
            // 제목이 스르르, 그림은 천천히 확대 (켄 번즈)
            for (float t = 0; posterArt != null; t += Time.unscaledDeltaTime)
            {
                float s = 1.04f + 0.04f * Mathf.Sin(t * 0.18f);
                posterArt.localScale = Vector3.one * s;
                if (title != null)
                {
                    float k = Mathf.Clamp01(t / 0.9f);
                    title.color = new Color(1, 1, 1, k);
                    title.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.15f, 1f, 1f - (1f - k) * (1f - k));
                }
                if (play != null) play.localScale = Vector3.one * (1f + 0.025f * Mathf.Sin(t * 3f));
                yield return null;
            }
        }

        static void Shadowed(Text t)
        {
            var s = t.gameObject.AddComponent<Shadow>();
            s.effectColor = new Color(0, 0, 0, 0.7f);
            s.effectDistance = new Vector2(0, -3);
        }

        /// <summary>위 또는 아래에서 투명해지는 그림자 띠</summary>
        void ShadeBand(RectTransform parent, string name, Color color, float from, float height, bool fromTop)
        {
            var img = UIKit.Img(parent, name, Color.white);
            img.sprite = GradientSprite;
            img.type = Image.Type.Simple;
            img.preserveAspect = false;
            img.color = color;
            var r = img.rectTransform;
            r.anchorMin = new Vector2(0, fromTop ? 1f - from - height : from);
            r.anchorMax = new Vector2(1, fromTop ? 1f - from : from + height);
            r.offsetMin = r.offsetMax = Vector2.zero;
            r.localScale = new Vector3(1, fromTop ? -1 : 1, 1);
        }

        static Sprite gradientSprite;
        static Sprite GradientSprite
        {
            get
            {
                if (gradientSprite != null) return gradientSprite;
                var tex = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
                for (int y = 0; y < 64; y++)
                {
                    float a = 1f - y / 63f;
                    tex.SetPixel(0, y, new Color(1, 1, 1, a * a * (3f - 2f * a)));
                }
                tex.Apply();
                tex.hideFlags = HideFlags.HideAndDontSave;
                gradientSprite = Sprite.Create(tex, new Rect(0, 0, 1, 64), new Vector2(0.5f, 0.5f), 100f);
                gradientSprite.hideFlags = HideFlags.HideAndDontSave;
                return gradientSprite;
            }
        }

        // ───────────────────────── 스테이지 선택: 넘겨 보는 카드 ─────────────────────────

        class StageCardView
        {
            public int index;
            public bool locked;
            public RectTransform root;
            public CanvasGroup group;
            public Image thumb;
            public RawImage blur;
            public Image shade;
            public CanvasGroup lockGroup;
            public RectTransform padlock;
            public Text title;
            public RectTransform ratingRow;
            public Button start;
        }

        readonly List<StageCardView> stageCards = new List<StageCardView>();
        RectTransform carouselArea;
        RawImage carouselBackdrop;
        RectTransform carouselDots;
        float carouselPos, carouselTarget, carouselVel;
        bool carouselDragging, carouselBusy;
        int backdropIndex = -1;

        const float CardW = 720f, CardH = 1130f, CardSpacing = 650f;
        static readonly Dictionary<Texture, RenderTexture> blurCache = new Dictionary<Texture, RenderTexture>();

        public void ShowStageSelect()
        {
            ClearAll();
            Session = null;
            stageCards.Clear();
            backdropIndex = -1;
            carouselBusy = false;
            carouselDragging = false;
            Music(content.musicMap);

            var bg = UIKit.Img(screenLayer, "Background", UIKit.Hex("10151F"));
            UIKit.Stretch(bg.rectTransform);
            // 지금 카드의 그림을 화면 가득 흐리게 깐다
            var bd = UIKit.Node(screenLayer, "Backdrop");
            UIKit.Stretch(bd);
            carouselBackdrop = bd.gameObject.AddComponent<RawImage>();
            carouselBackdrop.raycastTarget = false;
            carouselBackdrop.color = new Color(0.55f, 0.55f, 0.6f, 1f);
            var bdFit = bd.gameObject.AddComponent<AspectRatioFitter>();
            bdFit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            bdFit.aspectRatio = 1.5f;
            var veil = UIKit.Img(screenLayer, "Veil", new Color(0.04f, 0.05f, 0.09f, 0.45f));
            UIKit.Stretch(veil.rectTransform);

            // 머리: ← 챕터 1 · 무인도 / 끼룩이 합계 · 골드 / 도감 · 소리
            var back = UIKit.Btn(screenLayer, "Back", "←", ShowChapterSelect, new Color(1, 1, 1, 0.14f), Color.white, 64);
            UIKit.Box((RectTransform)back.transform, new Vector2(0, 1), new Vector2(48 + 50, -60 - 45), new Vector2(100, 100));
            var head = UIKit.Txt(screenLayer, "Chapter", $"챕터 {ChapterIdx + 1} · {ChapterName(ChapterIdx)}", 56, Color.white, TextAnchor.MiddleLeft, true);
            UIKit.Top(head.rectTransform, 60, 90, 48);
            head.rectTransform.offsetMin = new Vector2(170, head.rectTransform.offsetMin.y);
            Shadowed(head);
            int total = 0;
            foreach (var st in Stages) total += Progress.GetRating(st.stageId);
            var sumText = UIKit.Txt(screenLayer, "Sum", $"끼룩이 {total} / {Stages.Count * 3}", 36, UIKit.Hex("FAC775"), TextAnchor.MiddleLeft, true);
            UIKit.Top(sumText.rectTransform, 160, 56, 48);
            var gold = UIKit.Txt(screenLayer, "Gold", $"골드 {Progress.Gold:N0}", 36, UIKit.Hex("FAC775"), TextAnchor.MiddleRight, true);
            UIKit.Top(gold.rectTransform, 160, 56, 48);
            var bookBtn = RoundIconButton(screenLayer, "Book", content.iconBook, "도감", ShowCollection);
            var br = (RectTransform)bookBtn.transform;
            br.anchorMin = br.anchorMax = new Vector2(1, 1);
            br.anchoredPosition = new Vector2(-48 - MenuButton / 2f - MenuButton - 20, -60 - MenuButton / 2f + 15);
            var soundBtn = RoundIconButton(screenLayer, "Sound", content.iconSound, Progress.SoundOn ? "소리" : "꺼짐", () => Sfx.SetSound(!Progress.SoundOn));
            var sr = (RectTransform)soundBtn.transform;
            sr.anchorMin = sr.anchorMax = new Vector2(1, 1);
            sr.anchoredPosition = new Vector2(-48 - MenuButton / 2f, -60 - MenuButton / 2f + 15);

            // 카드 영역 (가로로 끌어 넘긴다)
            carouselArea = UIKit.Node(screenLayer, "StageCarousel");
            carouselArea.anchorMin = Vector2.zero; carouselArea.anchorMax = Vector2.one;
            carouselArea.offsetMin = new Vector2(0, 190); carouselArea.offsetMax = new Vector2(0, -250);
            var hit = carouselArea.gameObject.AddComponent<Image>();
            hit.color = new Color(1, 1, 1, 0.001f);
            var relay = carouselArea.gameObject.AddComponent<DragRelay>();
            relay.onBegin = () => { if (!carouselBusy) carouselDragging = true; };
            relay.onDrag = dx =>
            {
                if (!carouselDragging) return;
                float max = Stages.Count - 1;
                float next = carouselPos - dx / CardSpacing;
                // 끝에서는 고무줄처럼 덜 움직인다
                if (next < 0 || next > max) next = carouselPos - dx / CardSpacing * 0.35f;
                carouselPos = Mathf.Clamp(next, -0.45f, max + 0.45f);
            };
            relay.onEnd = v =>
            {
                if (!carouselDragging) return;
                carouselDragging = false;
                float flick = Mathf.Clamp(-v / CardSpacing * 0.18f, -1.2f, 1.2f);
                SlideTo(Mathf.RoundToInt(carouselPos + flick));
            };

            int unlocked = Mathf.Clamp(Progress.UnlockedStage, 0, Stages.Count - 1);
            int pending = Progress.PendingUnlock;
            if (pending >= Stages.Count) pending = -1;
            for (int i = 0; i < Stages.Count; i++)
                stageCards.Add(BuildStageCard(i, i > unlocked || i == pending));

            // 아래: 점 표시
            carouselDots = UIKit.Node(screenLayer, "Dots");
            UIKit.Bottom(carouselDots, 150, 40, 0);
            for (int i = 0; i < Stages.Count; i++)
            {
                var dot = UIKit.Panel(carouselDots, "Dot" + i, new Color(1, 1, 1, 0.3f), 3f);
                UIKit.Box(dot.rectTransform, new Vector2(0.5f, 0.5f), new Vector2((i - (Stages.Count - 1) / 2f) * 40f, 0), new Vector2(18, 18));
            }

            var openingCuts = ChapterOpening(ChapterIdx);
            if (openingCuts != null && openingCuts.Count > 0)
            {
                var replay = UIKit.Btn(screenLayer, "Prologue", ChapterIdx == 0 ? "프롤로그 다시 보기" : "오프닝 다시 보기",
                    () => PlayCutscene(openingCuts, ShowStageSelect), new Color(1, 1, 1, 0.14f), Color.white, 30);
                UIKit.Bottom((RectTransform)replay.transform, 36, 80, 330);
            }

            // 처음 위치: 방금 열린 스테이지가 있으면 그 앞 카드에서 시작해 저절로 넘어간다
            int focus = pending >= 0 ? Mathf.Max(0, pending - 1) : unlocked;
            carouselPos = carouselTarget = focus;
            carouselVel = 0;
            if (pending >= 0)
            {
                Progress.PendingUnlock = -1;
                if (Application.isPlaying) StartCoroutine(AutoAdvanceAndUnlock(pending));
                else
                {
                    // 스냅샷(편집 모드): 연출 없이 열린 상태로
                    var c = stageCards[pending];
                    OpenCard(c);
                    carouselPos = carouselTarget = pending;
                }
            }
            LayoutCarousel();
            if (Application.isPlaying) StartCoroutine(CarouselLoop());
        }

        StageCardView BuildStageCard(int index, bool locked)
        {
            var st = Stages[index];
            var v = new StageCardView { index = index, locked = locked };
            var bgPanel = UIKit.Panel(carouselArea, "Stage_" + st.stageId, UIKit.Hex("FBF6EC"), 1.4f);
            bgPanel.raycastTarget = true;
            v.root = bgPanel.rectTransform;
            UIKit.Box(v.root, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(CardW, CardH));
            v.group = bgPanel.gameObject.AddComponent<CanvasGroup>();
            var sh = bgPanel.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, 0.45f); sh.effectDistance = new Vector2(0, -14);

            // 그림 (위쪽 큼직하게)
            var holder = UIKit.Node(v.root, "Thumb");
            UIKit.Top(holder, 18, 700, 18);
            holder.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(4, 4);
            var sprite = locked && st.lockedThumb != null ? st.lockedThumb : st.background;
            v.thumb = UIKit.Img(holder, "Image", Color.white, sprite);
            v.thumb.preserveAspect = false;
            UIKit.Stretch(v.thumb.rectTransform);
            var fit = v.thumb.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = sprite != null ? sprite.rect.width / sprite.rect.height : 1.5f;
            var bl = UIKit.Node(holder, "Blur");
            UIKit.Stretch(bl);
            v.blur = bl.gameObject.AddComponent<RawImage>();
            v.blur.raycastTarget = false;
            v.blur.texture = BlurOf(sprite);
            var bfit = bl.gameObject.AddComponent<AspectRatioFitter>();
            bfit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            bfit.aspectRatio = fit.aspectRatio;
            if (v.blur.texture == null) v.blur.enabled = false;

            // 스테이지 번호 딱지
            var badge = UIKit.Panel(v.root, "Badge", new Color(0.08f, 0.08f, 0.12f, 0.78f), 2f);
            UIKit.Box(badge.rectTransform, new Vector2(0, 1), new Vector2(18 + 30 + 80, -18 - 30 - 34), new Vector2(160, 68));
            var idText = UIKit.Txt(badge.transform, "Id", st.stageId, 38, Color.white, TextAnchor.MiddleCenter, true);
            UIKit.Stretch(idText.rectTransform);

            v.title = UIKit.Txt(v.root, "Title", locked ? "???" : st.situationTitle, 52, UIKit.Ink, TextAnchor.MiddleCenter, true);
            UIKit.Top(v.title.rectTransform, 740, 130, 40);

            v.ratingRow = UIKit.Node(v.root, "Ratings");
            UIKit.Top(v.ratingRow, 870, 100, 0);
            int rating = Progress.GetRating(st.stageId);
            for (int k = 0; k < 3; k++)
            {
                var f = UIKit.Img(v.ratingRow, "Rating" + k, Color.white, k < rating ? content.ratingOn : content.ratingOff);
                if (f.sprite == null) f.color = k < rating ? UIKit.Hex("FAC775") : UIKit.Line;
                UIKit.Box(f.rectTransform, new Vector2(0.5f, 0.5f), new Vector2((k - 1) * 110, 0), new Vector2(96, 96));
            }
            v.ratingRow.gameObject.SetActive(!locked);

            v.start = UIKit.Btn(v.root, "Start", rating > 0 ? "다시 도전" : "시작하기", () => OnStageCardTap(v), UIKit.Hex("E8833A"), Color.white, 46);
            UIKit.Bottom((RectTransform)v.start.transform, 30, 120, 120);
            v.start.gameObject.SetActive(!locked);

            // 자물쇠 막
            if (locked)
            {
                var dim = UIKit.Panel(v.root, "Lock", new Color(0.05f, 0.06f, 0.1f, 0.72f), 1.4f);
                dim.raycastTarget = false;
                UIKit.Stretch(dim.rectTransform);
                v.lockGroup = dim.gameObject.AddComponent<CanvasGroup>();
                v.lockGroup.blocksRaycasts = false;
                var lockImg = UIKit.Img(dim.transform, "Padlock", Color.white, content.lockClosed);
                v.padlock = lockImg.rectTransform;
                UIKit.Box(v.padlock, new Vector2(0.5f, 1), new Vector2(0, -18 - 350), new Vector2(230, 230));
                if (lockImg.sprite == null)
                {
                    var t = UIKit.Txt(dim.transform, "LockText", "잠김", 60, Color.white, TextAnchor.MiddleCenter, true);
                    UIKit.Stretch(t.rectTransform);
                }
                var hintText = UIKit.Txt(dim.transform, "Hint", "앞 상황을 해결하면 열려요", 36, UIKit.Hex("E6E2F5"), TextAnchor.MiddleCenter, true);
                UIKit.Bottom(hintText.rectTransform, 60, 70, 40);
            }

            // 흐린 양옆 카드를 덮는 그늘
            v.shade = UIKit.Panel(v.root, "Shade", new Color(0.03f, 0.04f, 0.08f, 0f), 1.4f);
            v.shade.raycastTarget = false;
            UIKit.Stretch(v.shade.rectTransform);

            var btn = bgPanel.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(() => OnStageCardTap(v));
            return v;
        }

        void OnStageCardTap(StageCardView v)
        {
            if (carouselBusy) return;
            int center = Mathf.RoundToInt(carouselTarget);
            if (v.index != center) { Sfx.Play("tap", 0.7f); SlideTo(v.index); return; }
            if (v.locked)
            {
                Sfx.Play("locked");
                if (Application.isPlaying) StartCoroutine(ShakeRoutine(v.root));
                return;
            }
            Sfx.Play("button");
            StartStage(v.index);
        }

        void SlideTo(int index)
        {
            int clamped = Mathf.Clamp(index, 0, Stages.Count - 1);
            if (clamped != Mathf.RoundToInt(carouselTarget)) Sfx.Play("popup", 0.35f);
            carouselTarget = clamped;
        }

        IEnumerator CarouselLoop()
        {
            while (carouselArea != null)
            {
                if (!carouselDragging)
                    carouselPos = Mathf.SmoothDamp(carouselPos, carouselTarget, ref carouselVel, 0.16f, Mathf.Infinity, Time.unscaledDeltaTime);
                else carouselVel = 0;
                LayoutCarousel();
                yield return null;
            }
        }

        readonly List<StageCardView> cardOrder = new List<StageCardView>();

        void LayoutCarousel()
        {
            if (carouselArea == null) return;
            foreach (var v in stageCards)
            {
                if (v.root == null) continue;
                float d = v.index - carouselPos;
                float ad = Mathf.Abs(d);
                // 바로 옆 카드는 살짝 보이게, 더 먼 카드는 뒤로 겹쳐 숨긴다
                float x = Mathf.Sign(d) * (Mathf.Min(ad, 1f) * CardSpacing + Mathf.Max(0f, ad - 1f) * CardSpacing * 0.45f);
                float s = Mathf.Lerp(1f, 0.8f, Mathf.Clamp01(ad));
                v.root.anchoredPosition = new Vector2(x, -Mathf.Clamp01(ad) * 20f);
                v.root.localScale = new Vector3(s, s, 1f);
                float blurK = Mathf.Clamp01(ad * 1.3f);
                if (v.blur != null) v.blur.color = new Color(1, 1, 1, blurK);
                if (v.shade != null) v.shade.color = new Color(0.03f, 0.04f, 0.08f, Mathf.Clamp01(ad) * 0.5f);
                v.group.alpha = 1f - Mathf.Clamp01(ad - 1.4f);
                v.group.blocksRaycasts = ad < 1.5f;
                if (v.start != null) v.start.interactable = ad < 0.2f;
            }
            // 가운데에 가까운 카드가 위로
            cardOrder.Clear();
            cardOrder.AddRange(stageCards);
            cardOrder.Sort((a, b) => Mathf.Abs(b.index - carouselPos).CompareTo(Mathf.Abs(a.index - carouselPos)));
            for (int i = 0; i < cardOrder.Count; i++) if (cardOrder[i].root != null) cardOrder[i].root.SetSiblingIndex(i);

            int center = Mathf.Clamp(Mathf.RoundToInt(carouselPos), 0, stageCards.Count - 1);
            if (carouselDots != null)
                for (int i = 0; i < carouselDots.childCount; i++)
                {
                    var dot = carouselDots.GetChild(i) as RectTransform;
                    bool on = i == center;
                    dot.GetComponent<Image>().color = on ? UIKit.Hex("FAC775") : new Color(1, 1, 1, stageCards[i].locked ? 0.18f : 0.45f);
                    dot.sizeDelta = on ? new Vector2(34, 18) : new Vector2(18, 18);
                }
            if (center != backdropIndex && carouselBackdrop != null && stageCards.Count > 0)
            {
                backdropIndex = center;
                var st = Stages[center];
                var sprite = stageCards[center].locked && st.lockedThumb != null ? st.lockedThumb : st.background;
                carouselBackdrop.texture = BlurOf(sprite);
                carouselBackdrop.enabled = carouselBackdrop.texture != null;
                var fit = carouselBackdrop.GetComponent<AspectRatioFitter>();
                if (fit != null && sprite != null) fit.aspectRatio = sprite.rect.width / sprite.rect.height;
            }
        }

        /// <summary>스테이지를 깨고 돌아왔을 때: 다음 카드로 넘어가서 자물쇠가 깨진다</summary>
        IEnumerator AutoAdvanceAndUnlock(int index)
        {
            carouselBusy = true;
            yield return new WaitForSecondsRealtime(0.7f);
            Sfx.Play("popup", 0.5f);
            carouselTarget = index;
            for (float t = 0; t < 1.5f && Mathf.Abs(carouselPos - index) > 0.01f; t += Time.unscaledDeltaTime) yield return null;
            var v = index < stageCards.Count ? stageCards[index] : null;
            if (v == null || v.padlock == null || v.lockGroup == null) { carouselBusy = false; yield break; }

            yield return new WaitForSecondsRealtime(0.25f);
            // 1) 덜덜 떨기
            for (float t = 0; t < 0.7f && v.padlock != null; t += Time.unscaledDeltaTime)
            {
                v.padlock.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 55f) * (5f + t * 16f));
                v.padlock.localScale = Vector3.one * (1f + t * 0.12f);
                yield return null;
            }
            if (v.padlock == null) { carouselBusy = false; yield break; }
            v.padlock.localRotation = Quaternion.identity;

            // 2) 쨍그랑
            Sfx.Play("unlock");
            var lockImg = v.padlock.GetComponent<Image>();
            if (lockImg != null && content.lockBroken != null) lockImg.sprite = content.lockBroken;
            for (int i = 0; i < 18; i++)
            {
                var piece = UIKit.Panel(v.lockGroup.transform, "Shard", i % 2 == 0 ? UIKit.Hex("FAC775") : UIKit.Hex("EF9F27"), 0.5f);
                var pr = piece.rectTransform;
                pr.anchorMin = pr.anchorMax = new Vector2(0.5f, 1f);
                pr.anchoredPosition = v.padlock.anchoredPosition;
                pr.sizeDelta = new Vector2(Random.Range(16f, 32f), Random.Range(16f, 32f));
                StartCoroutine(ParticleRoutine(pr, piece, new Vector2(Random.Range(-650f, 650f), Random.Range(250f, 800f)), false));
            }
            for (float t = 0; t < 0.3f; t += Time.unscaledDeltaTime)
            {
                v.padlock.localScale = Vector3.one * Mathf.Lerp(1.45f, 1f, t / 0.3f);
                yield return null;
            }
            yield return new WaitForSecondsRealtime(0.2f);

            // 3) 그림이 드러나고 막이 걷힌다
            var st = Stages[index];
            if (v.thumb != null && st.background != null)
            {
                v.thumb.sprite = st.background;
                var fit = v.thumb.GetComponent<AspectRatioFitter>();
                if (fit != null) fit.aspectRatio = st.background.rect.width / st.background.rect.height;
            }
            if (v.blur != null) v.blur.texture = BlurOf(st.background);
            for (float t = 0; t < 0.45f && v.lockGroup != null; t += Time.unscaledDeltaTime)
            {
                v.lockGroup.alpha = 1f - t / 0.45f;
                if (v.padlock != null) v.padlock.anchoredPosition += new Vector2(0, -900f * Time.unscaledDeltaTime);
                yield return null;
            }
            OpenCard(v);
            backdropIndex = -1;
            Sfx.Play("rating", 0.7f);
            StartCoroutine(PunchRoutine(v.root, 1.04f));
            carouselBusy = false;

            // 4) 시작 버튼이 콩콩
            var sb = v.start != null ? (RectTransform)v.start.transform : null;
            for (float t = 0; t < 1.6f && sb != null; t += Time.unscaledDeltaTime)
            {
                sb.localScale = Vector3.one * (1f + 0.06f * Mathf.Abs(Mathf.Sin(t * 6f)) * (1f - t / 1.6f));
                yield return null;
            }
            if (sb != null) sb.localScale = Vector3.one;
        }

        /// <summary>잠긴 카드를 열린 상태로 바꾼다</summary>
        void OpenCard(StageCardView v)
        {
            v.locked = false;
            var st = Stages[v.index];
            if (v.lockGroup != null) { UIKit.Kill(v.lockGroup.gameObject); v.lockGroup = null; v.padlock = null; }
            if (v.thumb != null && st.background != null)
            {
                v.thumb.sprite = st.background;
                var fit = v.thumb.GetComponent<AspectRatioFitter>();
                if (fit != null) fit.aspectRatio = st.background.rect.width / st.background.rect.height;
            }
            if (v.blur != null) { v.blur.texture = BlurOf(st.background); v.blur.enabled = v.blur.texture != null; }
            if (v.title != null) v.title.text = st.situationTitle;
            if (v.ratingRow != null) v.ratingRow.gameObject.SetActive(true);
            if (v.start != null) v.start.gameObject.SetActive(true);
        }

        /// <summary>그림을 아주 작게 줄였다가 늘려서 흐린 그림을 만든다 (한 번 만들면 재사용)</summary>
        static Texture BlurOf(Sprite s)
        {
            if (s == null || s.texture == null) return null;
            var tex = s.texture;
            if (blurCache.TryGetValue(tex, out var cached) && cached != null && cached.IsCreated()) return cached;
            int mw = Mathf.Max(8, tex.width / 4), mh = Mathf.Max(8, tex.height / 4);
            var mid = RenderTexture.GetTemporary(mw, mh, 0, RenderTextureFormat.ARGB32);
            mid.filterMode = FilterMode.Bilinear;
            Graphics.Blit(tex, mid);
            var mid2 = RenderTexture.GetTemporary(Mathf.Max(8, mw / 4), Mathf.Max(8, mh / 4), 0, RenderTextureFormat.ARGB32);
            mid2.filterMode = FilterMode.Bilinear;
            Graphics.Blit(mid, mid2);
            var small = new RenderTexture(Mathf.Max(8, tex.width / 40), Mathf.Max(8, tex.height / 40), 0, RenderTextureFormat.ARGB32)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave,
            };
            Graphics.Blit(mid2, small);
            RenderTexture.ReleaseTemporary(mid);
            RenderTexture.ReleaseTemporary(mid2);
            blurCache[tex] = small;
            return small;
        }
    }
}

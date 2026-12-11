using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Survive.UI
{
    /// <summary>
    /// 로딩(타이틀) 화면과 스테이지 선택 화면.
    /// 흐름: 로딩 → (처음이면 프롤로그) → 스테이지 선택 → 스테이지 → 해결 → 스테이지 선택(다음 자물쇠 깨짐)
    /// </summary>
    public partial class GameUI
    {
        // ───────── 로딩 화면 ─────────

        public void ShowTitle() => ShowLoading();

        static readonly string[] LoadingTips =
        {
            "실패작도 생존도감에 차곡차곡 기록돼요",
            "막히면 하트 하나로 조합 직전으로 되돌아가요",
            "모닥불 같은 설치물엔 재료를 끌어다 놓으세요",
            "빈 병은 물가나 웅덩이에 끌어다 놓아 물을 떠요",
            "끼룩이 3마리: 힌트·하트 없이, 실패작은 1개까지",
            "운수를 콕 찌르면... 싫어해요",
        };

        public void ShowLoading()
        {
            ClearAll();
            Session = null;
            var bg = UIKit.Img(screenLayer, "Background", UIKit.Night);
            UIKit.Stretch(bg.rectTransform);
            Music(content.musicTitle);
            Sfx.Play("title_in", 0.8f);

            if (content.loadingArt != null)
            {
                var art = UIKit.Img(screenLayer, "LoadingArt", Color.white, content.loadingArt);
                art.preserveAspect = false;
                UIKit.Stretch(art.rectTransform);
                var fit = art.gameObject.AddComponent<AspectRatioFitter>();
                fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fit.aspectRatio = content.loadingArt.rect.width / content.loadingArt.rect.height;
            }
            // 아래쪽을 살짝 어둡게 (로딩바와 글씨가 잘 보이게)
            var shade = UIKit.Img(screenLayer, "BottomShade", new Color(0.05f, 0.04f, 0.12f, 0.55f));
            var shr = shade.rectTransform;
            shr.anchorMin = new Vector2(0, 0); shr.anchorMax = new Vector2(1, 0.26f);
            shr.offsetMin = shr.offsetMax = Vector2.zero;

            // 제목: 위쪽 빈 하늘에 크게
            var title = UIKit.Txt(screenLayer, "Title", content.gameTitle, 156, Color.white, TextAnchor.MiddleCenter, true);
            UIKit.Top(title.rectTransform, 190, 210, 40);
            var o = title.gameObject.AddComponent<Outline>();
            o.effectColor = UIKit.Hex("26215C"); o.effectDistance = new Vector2(7, -7);
            var sh = title.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0, 0, 0, 0.45f); sh.effectDistance = new Vector2(0, -16);
            var sub = UIKit.Txt(screenLayer, "Sub", "어쩌다 또 조난당한 남자의 생존 기록", 40, UIKit.Hex("FFE8B0"), TextAnchor.MiddleCenter, true);
            UIKit.Top(sub.rectTransform, 400, 60, 40);
            sub.gameObject.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.6f);

            // 로딩바: 금테 틀 + 광택 채움 + 흐르는 줄무늬 + 끝에서 달리는 끼룩이
            const float barW = 760, barH = 60, inX = 9, inY = 13, fillW = 742, fillH = 38;
            var bar = UIKit.Node(screenLayer, "LoadBar");
            bar.anchorMin = bar.anchorMax = new Vector2(0.5f, 0);
            bar.sizeDelta = new Vector2(barW, barH);
            bar.anchoredPosition = new Vector2(0, 260);
            var frame = UIKit.Img(bar, "Frame", Color.white, content.loadBarFrame);
            frame.preserveAspect = false;
            UIKit.Stretch(frame.rectTransform);
            if (content.loadBarFrame == null) frame.color = UIKit.Hex("1B1840");

            var mask = UIKit.Node(bar, "FillMask");
            mask.anchorMin = mask.anchorMax = new Vector2(0, 0);
            mask.pivot = new Vector2(0, 0);
            mask.anchoredPosition = new Vector2(inX, inY);
            mask.sizeDelta = new Vector2(0, fillH);
            mask.gameObject.AddComponent<RectMask2D>();
            var fill = UIKit.Img(mask, "Fill", Color.white, content.loadBarFill);
            fill.preserveAspect = false;
            var fr = fill.rectTransform;
            fr.anchorMin = fr.anchorMax = new Vector2(0, 0.5f); fr.pivot = new Vector2(0, 0.5f);
            fr.sizeDelta = new Vector2(fillW, fillH); fr.anchoredPosition = Vector2.zero;
            if (content.loadBarFill == null) fill.color = UIKit.Hex("FAC775");
            RawImage stripes = null;
            if (content.loadBarStripes != null)
            {
                var sgo = UIKit.Node(mask, "Stripes");
                stripes = sgo.gameObject.AddComponent<RawImage>();
                stripes.texture = content.loadBarStripes.texture;
                stripes.texture.wrapMode = TextureWrapMode.Repeat;
                stripes.raycastTarget = false;
                sgo.anchorMin = sgo.anchorMax = new Vector2(0, 0.5f); sgo.pivot = new Vector2(0, 0.5f);
                sgo.sizeDelta = new Vector2(fillW, fillH); sgo.anchoredPosition = Vector2.zero;
                stripes.uvRect = new Rect(0, 0, fillW / content.loadBarStripes.rect.width, 1);
            }
            var runner = UIKit.Img(bar, "Runner", Color.white, content.ratingOn);
            var rr = runner.rectTransform;
            rr.anchorMin = rr.anchorMax = new Vector2(0, 0.5f);
            rr.sizeDelta = new Vector2(86, 86);
            rr.anchoredPosition = new Vector2(inX, 4);

            var percent = UIKit.Txt(screenLayer, "Percent", "0%", 40, Color.white, TextAnchor.MiddleRight, true);
            var pr = percent.rectTransform;
            pr.anchorMin = pr.anchorMax = new Vector2(0.5f, 0); pr.sizeDelta = new Vector2(barW - 40, 56);
            pr.anchoredPosition = new Vector2(0, 260 + barH / 2f + 40);
            percent.gameObject.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.6f);
            var loadingLabel = UIKit.Txt(screenLayer, "LoadingLabel", "짐 싸는 중...", 36, UIKit.Hex("FFE8B0"), TextAnchor.MiddleLeft, true);
            var lr = loadingLabel.rectTransform;
            lr.anchorMin = lr.anchorMax = new Vector2(0.5f, 0); lr.sizeDelta = new Vector2(barW - 40, 56);
            lr.anchoredPosition = new Vector2(0, 260 + barH / 2f + 40);
            loadingLabel.gameObject.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.6f);

            var tip = UIKit.Txt(screenLayer, "Tip", "팁 · " + LoadingTips[0], 32, UIKit.Hex("D9D4F5"), TextAnchor.MiddleCenter);
            UIKit.Bottom(tip.rectTransform, 150, 56, 60);

            var tapText = UIKit.Txt(screenLayer, "TapToStart", "화면을 눌러 시작", 48, Color.white, TextAnchor.MiddleCenter, true);
            UIKit.Bottom(tapText.rectTransform, 70, 70, 40);
            var to = tapText.gameObject.AddComponent<Outline>();
            to.effectColor = UIKit.Hex("26215C"); to.effectDistance = new Vector2(3, -3);

            var tapArea = UIKit.Img(screenLayer, "Tap", new Color(0, 0, 0, 0.001f));
            UIKit.Stretch(tapArea.rectTransform);
            tapArea.raycastTarget = true;
            var btn = tapArea.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.interactable = false;
            btn.onClick.AddListener(() =>
            {
                Sfx.Play("button");
                if (!Progress.SeenPrologue)
                {
                    PlayCutscene(content.prologue, () => { Progress.SeenPrologue = true; ShowChapterSelect(); });
                }
                else ShowChapterSelect();
            });

            if (!Application.isPlaying)
            {
                mask.sizeDelta = new Vector2(fillW, fillH);
                rr.anchoredPosition = new Vector2(inX + fillW, 4);
                percent.text = "100%";
                loadingLabel.text = "준비 완료!";
                btn.interactable = true;
                return;
            }
            tapText.enabled = false;
            StartCoroutine(LoadingRoutine(mask, fillW, fillH, inX, rr, stripes, percent, loadingLabel, tip, tapText, btn));
        }

        IEnumerator LoadingRoutine(RectTransform mask, float fillW, float fillH, float inX, RectTransform runner, RawImage stripes,
                                   Text percent, Text label, Text tip, Text tapText, Button btn)
        {
            const float dur = 2.4f;
            string[] steps = { "짐 싸는 중...", "구명조끼 찾는 중...", "끼룩이 깨우는 중...", "섬 그리는 중..." };
            float tipTimer = 0; int tipIndex = 0;
            for (float t = 0; t < dur && mask != null; t += Time.unscaledDeltaTime)
            {
                float k = t / dur;
                // 부드럽게 차오르다 끝에서 살짝 멈칫
                float p = k < 0.75f ? Mathf.SmoothStep(0, 0.82f, k / 0.75f) : Mathf.Lerp(0.82f, 1f, Mathf.SmoothStep(0, 1, (k - 0.75f) / 0.25f));
                mask.sizeDelta = new Vector2(fillW * p, fillH);
                runner.anchoredPosition = new Vector2(inX + fillW * p, 4 + Mathf.Abs(Mathf.Sin(t * 14f)) * 10f);
                runner.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 14f) * 8f);
                if (stripes != null) { var uv = stripes.uvRect; uv.x -= Time.unscaledDeltaTime * 1.4f; stripes.uvRect = uv; }
                percent.text = $"{Mathf.RoundToInt(p * 100)}%";
                label.text = steps[Mathf.Min(steps.Length - 1, (int)(k * steps.Length))];
                tipTimer += Time.unscaledDeltaTime;
                if (tipTimer > 1.2f) { tipTimer = 0; tipIndex = (tipIndex + 1) % LoadingTips.Length; tip.text = "팁 · " + LoadingTips[tipIndex]; }
                yield return null;
            }
            if (mask == null) yield break;
            mask.sizeDelta = new Vector2(fillW, fillH);
            runner.anchoredPosition = new Vector2(inX + fillW, 4);
            runner.localRotation = Quaternion.identity;
            percent.text = "100%";
            label.text = "준비 완료!";
            Sfx.Play("rating", 0.6f);
            btn.interactable = true;
            tapText.enabled = true;
            float t2 = 0;
            while (tapText != null)
            {
                t2 += Time.unscaledDeltaTime;
                tapText.color = new Color(1, 1, 1, 0.55f + 0.45f * Mathf.Abs(Mathf.Sin(t2 * 2.4f)));
                tapText.rectTransform.localScale = Vector3.one * (1f + 0.03f * Mathf.Sin(t2 * 2.4f));
                if (stripes != null) { var uv = stripes.uvRect; uv.x -= Time.unscaledDeltaTime * 0.8f; stripes.uvRect = uv; }
                tipTimer += Time.unscaledDeltaTime;
                if (tipTimer > 2.4f) { tipTimer = 0; tipIndex = (tipIndex + 1) % LoadingTips.Length; tip.text = "팁 · " + LoadingTips[tipIndex]; }
                yield return null;
            }
        }

        // ───────── 스테이지 선택 ─────────

        public void ShowStageSelect()
        {
            ClearAll();
            Session = null;
            var bg = UIKit.Img(screenLayer, "Background", UIKit.Hex("1E2A3A"));
            UIKit.Stretch(bg.rectTransform);
            Music(content.musicMap);

            var back = UIKit.Btn(screenLayer, "Back", "←", ShowChapterSelect, new Color(1, 1, 1, 0.12f), Color.white, 64);
            UIKit.Box((RectTransform)back.transform, new Vector2(0, 1), new Vector2(48 + 50, -60 - 45), new Vector2(100, 100));
            var head = UIKit.Txt(screenLayer, "Chapter", "챕터 1 · 무인도", 56, Color.white, TextAnchor.MiddleLeft, true);
            UIKit.Top(head.rectTransform, 60, 90, 48);
            head.rectTransform.offsetMin = new Vector2(170, head.rectTransform.offsetMin.y);
            int total = 0;
            foreach (var st in content.stages) total += Progress.GetRating(st.stageId);
            var sumText = UIKit.Txt(screenLayer, "Sum", $"끼룩이 {total} / {content.stages.Count * 3}", 34, UIKit.Hex("FAC775"), TextAnchor.MiddleLeft, true);
            UIKit.Top(sumText.rectTransform, 150, 56, 48);
            var gold = UIKit.Txt(screenLayer, "Gold", $"골드 {Progress.Gold:N0}", 34, UIKit.Hex("FAC775"), TextAnchor.MiddleRight, true);
            UIKit.Top(gold.rectTransform, 150, 56, 48);

            // 오른쪽 위: 도감, 소리
            var bookBtn = RoundIconButton(screenLayer, "Book", content.iconBook, "도감", ShowCollection);
            var br = (RectTransform)bookBtn.transform;
            br.anchorMin = br.anchorMax = new Vector2(1, 1);
            br.anchoredPosition = new Vector2(-48 - MenuButton / 2f - MenuButton - 20, -60 - MenuButton / 2f + 15);
            var soundBtn = RoundIconButton(screenLayer, "Sound", content.iconSound, Progress.SoundOn ? "소리" : "꺼짐", () => Sfx.SetSound(!Progress.SoundOn));
            var sr = (RectTransform)soundBtn.transform;
            sr.anchorMin = sr.anchorMax = new Vector2(1, 1);
            sr.anchoredPosition = new Vector2(-48 - MenuButton / 2f, -60 - MenuButton / 2f + 15);

            int unlocked = Mathf.Clamp(Progress.UnlockedStage, 0, content.stages.Count - 1);
            int pending = Progress.PendingUnlock;
            const float cardH = 250, gap = 24, top = 0;

            // 스테이지가 많아서 위아래로 스크롤
            var view = UIKit.Node(screenLayer, "StageList");
            view.anchorMin = Vector2.zero; view.anchorMax = Vector2.one;
            view.offsetMin = new Vector2(0, 150); view.offsetMax = new Vector2(0, -240);
            view.gameObject.AddComponent<RectMask2D>();
            var hit = view.gameObject.AddComponent<Image>(); hit.color = new Color(1, 1, 1, 0.001f);
            listContent = UIKit.Node(view, "Content");
            listContent.anchorMin = new Vector2(0, 1); listContent.anchorMax = new Vector2(1, 1); listContent.pivot = new Vector2(0.5f, 1);
            listContent.sizeDelta = new Vector2(0, content.stages.Count * (cardH + gap) + 20);
            var scroll = view.gameObject.AddComponent<ScrollRect>();
            scroll.content = listContent; scroll.horizontal = false; scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40;
            // 다음에 할 스테이지가 보이게
            int focus = Mathf.Clamp(Mathf.Max(unlocked, pending) - 1, 0, content.stages.Count - 1);
            listContent.anchoredPosition = new Vector2(0, focus * (cardH + gap));

            for (int i = 0; i < content.stages.Count; i++)
            {
                bool locked = i > unlocked || i == pending;
                var cardRt = BuildStageCard(i, top + i * (cardH + gap), cardH, locked, out var lockGroup);
                if (i == pending && lockGroup != null)
                {
                    Progress.PendingUnlock = -1;
                    if (Application.isPlaying) StartCoroutine(UnlockRoutine(lockGroup, cardRt, i));
                    else UnityEngine.Object.DestroyImmediate(lockGroup.gameObject);
                }
            }

            var replay = UIKit.Btn(screenLayer, "Prologue", "프롤로그 다시 보기", () => PlayCutscene(content.prologue, ShowStageSelect),
                new Color(1, 1, 1, 0.12f), Color.white, 32);
            UIKit.Bottom((RectTransform)replay.transform, 36, 90, 300);
        }

        RectTransform listContent;

        RectTransform BuildStageCard(int index, float top, float height, bool locked, out CanvasGroup lockGroup)
        {
            var st = content.stages[index];
            var card = UIKit.Panel(listContent, "Stage_" + st.stageId, Color.white, 1.2f);
            card.raycastTarget = true;
            UIKit.Top(card.rectTransform, top, height, 48);
            var cr = card.rectTransform;

            // 썸네일: 탐색 배경의 가운데 부분
            var thumbHolder = UIKit.Node(cr, "Thumb");
            thumbHolder.anchorMin = new Vector2(0, 0); thumbHolder.anchorMax = new Vector2(0, 1);
            thumbHolder.pivot = new Vector2(0, 0.5f);
            thumbHolder.offsetMin = new Vector2(16, 16); thumbHolder.offsetMax = new Vector2(16 + 380, -16);
            thumbHolder.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(6, 6);
            var thumbSprite = locked && st.lockedThumb != null ? st.lockedThumb : st.background;
            if (thumbSprite != null)
            {
                var th = UIKit.Img(thumbHolder, "Image", Color.white, thumbSprite);
                th.preserveAspect = false;
                UIKit.Stretch(th.rectTransform);
                var fit = th.gameObject.AddComponent<AspectRatioFitter>();
                fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fit.aspectRatio = thumbSprite.rect.width / thumbSprite.rect.height;
            }

            var idText = UIKit.Txt(cr, "Id", st.stageId, 34, UIKit.Sub, TextAnchor.UpperLeft, true);
            idText.rectTransform.anchorMin = Vector2.zero; idText.rectTransform.anchorMax = Vector2.one;
            idText.rectTransform.offsetMin = new Vector2(430, 20); idText.rectTransform.offsetMax = new Vector2(-30, -26);
            var title = UIKit.Txt(cr, "Title", locked ? "???" : st.situationTitle, 40, UIKit.Ink, TextAnchor.UpperLeft, true);
            title.rectTransform.anchorMin = Vector2.zero; title.rectTransform.anchorMax = Vector2.one;
            title.rectTransform.offsetMin = new Vector2(430, 20); title.rectTransform.offsetMax = new Vector2(-30, -74);

            // 끼룩이 평가
            int rating = Progress.GetRating(st.stageId);
            for (int k = 0; k < 3 && !locked; k++)
            {
                var face = UIKit.Img(cr, "Rating" + k, Color.white, k < rating ? content.ratingOn : content.ratingOff);
                if (face.sprite == null) { face.color = k < rating ? UIKit.Hex("FAC775") : UIKit.Line; }
                UIKit.Box(face.rectTransform, new Vector2(0, 0), new Vector2(430 + 45 + k * 96, 62), new Vector2(84, 84));
            }

            var btn = card.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            int captured = index;
            btn.onClick.AddListener(() =>
            {
                if (captured > Mathf.Clamp(Progress.UnlockedStage, 0, content.stages.Count - 1))
                {
                    Sfx.Play("locked");
                    if (Application.isPlaying) StartCoroutine(ShakeRoutine(cr));
                    return;
                }
                Sfx.Play("button");
                StartStage(captured);
            });

            lockGroup = null;
            if (locked)
            {
                var dim = UIKit.Panel(cr, "Lock", new Color(0.05f, 0.06f, 0.1f, 0.86f), 1.2f);
                dim.raycastTarget = false;
                UIKit.Stretch(dim.rectTransform);
                lockGroup = dim.gameObject.AddComponent<CanvasGroup>();
                lockGroup.blocksRaycasts = false;
                // 자물쇠는 썸네일 가운데에 (제목을 가리지 않게)
                var lockImg = UIKit.Img(dim.transform, "Padlock", Color.white, content.lockClosed);
                UIKit.Box(lockImg.rectTransform, new Vector2(0, 0.5f), new Vector2(16 + 190, 0), new Vector2(140, 140));
                if (lockImg.sprite == null)
                {
                    var t = UIKit.Txt(dim.transform, "LockText", "잠김", 48, Color.white, TextAnchor.MiddleCenter, true);
                    UIKit.Stretch(t.rectTransform);
                }
            }
            return cr;
        }

        // ───────── 챕터 선택 ─────────

        static readonly string[] ChapterNames = { "무인도", "옥상", "설산", "엘리베이터", "사막" };

        public void ShowChapterSelect()
        {
            ClearAll();
            Session = null;
            var bg = UIKit.Img(screenLayer, "Background", UIKit.Hex("1E2A3A"));
            UIKit.Stretch(bg.rectTransform);
            Music(content.musicMap);

            var head = UIKit.Txt(screenLayer, "Title", content.gameTitle, 64, Color.white, TextAnchor.MiddleLeft, true);
            UIKit.Top(head.rectTransform, 60, 90, 48);
            var gold = UIKit.Txt(screenLayer, "Gold", $"골드 {Progress.Gold:N0}", 34, UIKit.Hex("FAC775"), TextAnchor.MiddleLeft, true);
            UIKit.Top(gold.rectTransform, 150, 56, 48);

            var bookBtn = RoundIconButton(screenLayer, "Book", content.iconBook, "도감", ShowCollection);
            var br = (RectTransform)bookBtn.transform;
            br.anchorMin = br.anchorMax = new Vector2(1, 1);
            br.anchoredPosition = new Vector2(-48 - MenuButton / 2f - MenuButton - 20, -60 - MenuButton / 2f + 15);
            var soundBtn = RoundIconButton(screenLayer, "Sound", content.iconSound, "소리", () => Sfx.SetSound(!Progress.SoundOn));
            var sr = (RectTransform)soundBtn.transform;
            sr.anchorMin = sr.anchorMax = new Vector2(1, 1);
            sr.anchoredPosition = new Vector2(-48 - MenuButton / 2f, -60 - MenuButton / 2f + 15);

            const float cardH = 300, gap = 28, top = 250;
            for (int c = 0; c < ChapterNames.Length; c++)
            {
                bool open = c == 0;
                var card = UIKit.Panel(screenLayer, "Chapter" + (c + 1), open ? Color.white : UIKit.Hex("2C3A4D"), 1.2f);
                card.raycastTarget = true;
                UIKit.Top(card.rectTransform, top + c * (cardH + gap), cardH, 48);
                var cr = card.rectTransform;

                var thumb = UIKit.Node(cr, "Thumb");
                thumb.anchorMin = new Vector2(0, 0); thumb.anchorMax = new Vector2(0, 1); thumb.pivot = new Vector2(0, 0.5f);
                thumb.offsetMin = new Vector2(16, 16); thumb.offsetMax = new Vector2(16 + 420, -16);
                thumb.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(6, 6);
                Sprite art = open && content.stages.Count > 0 ? content.stages[0].background : content.loadingArt;
                if (art != null)
                {
                    var th = UIKit.Img(thumb, "Image", open ? Color.white : new Color(0.35f, 0.38f, 0.45f), art);
                    th.preserveAspect = false;
                    UIKit.Stretch(th.rectTransform);
                    var fit = th.gameObject.AddComponent<AspectRatioFitter>();
                    fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                    fit.aspectRatio = art.rect.width / art.rect.height;
                }

                var num = UIKit.Txt(cr, "Num", $"챕터 {c + 1}", 34, open ? UIKit.Sub : UIKit.Hex("8C9AAE"), TextAnchor.UpperLeft, true);
                num.rectTransform.anchorMin = Vector2.zero; num.rectTransform.anchorMax = Vector2.one;
                num.rectTransform.offsetMin = new Vector2(470, 20); num.rectTransform.offsetMax = new Vector2(-30, -30);
                var name = UIKit.Txt(cr, "Name", open ? ChapterNames[c] : "???", 54, open ? UIKit.Ink : UIKit.Hex("8C9AAE"), TextAnchor.UpperLeft, true);
                name.rectTransform.anchorMin = Vector2.zero; name.rectTransform.anchorMax = Vector2.one;
                name.rectTransform.offsetMin = new Vector2(470, 20); name.rectTransform.offsetMax = new Vector2(-30, -80);

                if (open)
                {
                    int got = 0;
                    foreach (var st in content.stages) got += Progress.GetRating(st.stageId);
                    var face = UIKit.Img(cr, "Rating", Color.white, content.ratingOn);
                    UIKit.Box(face.rectTransform, new Vector2(0, 0), new Vector2(470 + 40, 70), new Vector2(76, 76));
                    var sum = UIKit.Txt(cr, "Sum", $"{got} / {content.stages.Count * 3}", 38, UIKit.Ink, TextAnchor.MiddleLeft, true);
                    UIKit.Box(sum.rectTransform, new Vector2(0, 0), new Vector2(470 + 90 + 110, 70), new Vector2(220, 76));
                    var btn = card.gameObject.AddComponent<Button>();
                    btn.transition = Selectable.Transition.None;
                    btn.onClick.AddListener(() => { Sfx.Play("button"); ShowStageSelect(); });
                }
                else
                {
                    var lockImg = UIKit.Img(cr, "Padlock", Color.white, content.lockClosed);
                    UIKit.Box(lockImg.rectTransform, new Vector2(0, 0.5f), new Vector2(16 + 210, 0), new Vector2(130, 130));
                    var soon = UIKit.Txt(cr, "Soon", "준비 중", 34, UIKit.Hex("8C9AAE"), TextAnchor.LowerLeft, true);
                    soon.rectTransform.anchorMin = Vector2.zero; soon.rectTransform.anchorMax = Vector2.one;
                    soon.rectTransform.offsetMin = new Vector2(470, 40); soon.rectTransform.offsetMax = new Vector2(-30, -30);
                    var btn = card.gameObject.AddComponent<Button>();
                    btn.transition = Selectable.Transition.None;
                    var crCaptured = cr;
                    btn.onClick.AddListener(() => { Sfx.Play("locked"); if (Application.isPlaying) StartCoroutine(ShakeRoutine(crCaptured)); });
                }
            }
        }

        /// <summary>자물쇠가 흔들리다 박살나고, 어두운 막이 걷힌다</summary>
        IEnumerator UnlockRoutine(CanvasGroup lockGroup, RectTransform card, int index)
        {
            var padlock = lockGroup.transform.Find("Padlock") as RectTransform;
            var lockImg = padlock != null ? padlock.GetComponent<Image>() : null;
            yield return new WaitForSecondsRealtime(0.45f);

            // 1) 덜덜 떨기
            for (float t = 0; t < 0.6f && padlock != null; t += Time.unscaledDeltaTime)
            {
                padlock.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 60f) * (6f + t * 14f));
                yield return null;
            }
            if (padlock == null) yield break;
            padlock.localRotation = Quaternion.identity;

            // 2) 박살
            Sfx.Play("unlock");
            if (lockImg != null && content.lockBroken != null) lockImg.sprite = content.lockBroken;
            for (int i = 0; i < 14; i++)
            {
                var piece = UIKit.Panel(lockGroup.transform, "Shard", i % 2 == 0 ? UIKit.Hex("FAC775") : UIKit.Hex("EF9F27"), 0.5f);
                var pr = piece.rectTransform;
                pr.anchorMin = pr.anchorMax = new Vector2(0.5f, 0.5f);
                pr.sizeDelta = new Vector2(Random.Range(14f, 28f), Random.Range(14f, 28f));
                var vel = new Vector2(Random.Range(-600f, 600f), Random.Range(200f, 700f));
                StartCoroutine(ParticleRoutine(pr, piece, vel, false));
            }
            for (float t = 0; t < 0.25f; t += Time.unscaledDeltaTime)
            {
                padlock.localScale = Vector3.one * Mathf.Lerp(1.3f, 1f, t / 0.25f);
                yield return null;
            }
            yield return new WaitForSecondsRealtime(0.25f);

            // 3) 막 걷히기
            for (float t = 0; t < 0.4f && lockGroup != null; t += Time.unscaledDeltaTime)
            {
                lockGroup.alpha = 1f - t / 0.4f;
                yield return null;
            }
            if (lockGroup != null) Destroy(lockGroup.gameObject);
            if (card != null)
            {
                var st = content.stages[index];
                var thumb = card.Find("Thumb/Image")?.GetComponent<Image>();
                if (thumb != null && st.background != null) thumb.sprite = st.background;
                var title = card.Find("Title")?.GetComponent<Text>();
                if (title != null) title.text = st.situationTitle;
                for (int k = 0; k < 3; k++)
                {
                    var face = UIKit.Img(card, "Rating" + k, Color.white, content.ratingOff);
                    UIKit.Box(face.rectTransform, new Vector2(0, 0), new Vector2(430 + 45 + k * 96, 62), new Vector2(84, 84));
                }
                StartCoroutine(PunchRoutine(card, 1.03f));
            }
        }
    }
}

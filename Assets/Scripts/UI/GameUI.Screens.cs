using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Survive.UI
{
    /// <summary>
    /// 로딩(타이틀) 화면. 챕터·스테이지 선택은 GameUI.Select.cs.
    /// 흐름: 로딩 → (처음이면 프롤로그) → 챕터 포스터 → 스테이지 카드 → 스테이지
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
    }
}

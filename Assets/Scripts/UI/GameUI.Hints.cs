using UnityEngine;
using UnityEngine.UI;

namespace Survive.UI
{
    /// <summary>
    /// 단계별 힌트.
    /// 1단계: 생존수첩 낙서 (무료)
    /// 2단계: 다음 조합 재료 하나 공개 (광고 또는 골드)
    /// 3단계: 다음 조합 정답 공개 (광고 또는 골드)
    /// 골드 값은 일부러 비싸게: 스테이지 보상(30~80)과 비교해 아깝게 느껴지고, 광고가 더 끌리게.
    /// 힌트는 '지금 다음 조합' 기준이라, 그 조합을 해내면 다음 조합은 다시 열어야 한다.
    /// </summary>
    public partial class GameUI
    {
        public const int HintIngredientGold = 40;
        public const int HintAnswerGold = 150;

        PlanStep hintStep;      // 공개된 힌트가 가리키는 단계
        int hintLevel;          // 0: 없음, 1: 재료 하나, 2: 정답

        void ResetHints()
        {
            hintStep = null;
            hintLevel = 0;
        }

        /// <summary>다음 조합이 바뀌었으면(이미 해냈으면) 공개한 힌트를 초기화</summary>
        static bool SameStep(PlanStep a, PlanStep b)
        {
            if (a == null || b == null) return a == b;
            if (a.change != null && b.change != null && a.change.IsToolUse && b.change.IsToolUse)
                return a.spot == b.spot; // 도구 오브젝트 단계는 매번 새로 계산되므로 장소로 비교
            return a.recipe == b.recipe && a.change == b.change;
        }

        PlanStep CurrentHintStep()
        {
            var next = Session.NextHintStep();
            if (!SameStep(next, hintStep)) { hintStep = next; hintLevel = 0; }
            return next;
        }

        public void ShowHintPopup()
        {
            if (Session == null) return;
            Sfx.Play("popup");
            var next = CurrentHintStep();
            var card = OpenPopup("Hint", new Vector2(960, 1360), UIKit.Cream, true);

            var head = UIKit.Txt(card, "Head", "생존수첩 힌트", 46, UIKit.Hex("8A5A2B"), TextAnchor.MiddleLeft, true);
            UIKit.Top(head.rectTransform, 36, 70, 56);
            var goldLabel = UIKit.Txt(card, "Gold", $"보유 골드 {Progress.Gold:N0}", 32, UIKit.Hex("BA7517"), TextAnchor.MiddleRight, true);
            UIKit.Top(goldLabel.rectTransform, 36, 70, 56);

            // 1단계: 무료 낙서
            var s1 = HintSection(card, "Step1", 130, 300, "1단계 · 수첩 낙서 (무료)");
            var note = UIKit.Txt(s1, "Text", "“" + Session.Stage.notebookHint + "”", 38, UIKit.Hex("3F3F3C"), TextAnchor.UpperLeft);
            UIKit.Stretch(note.rectTransform, 30, 20, 30, 70);
            var sign = UIKit.Txt(s1, "Sign", "- 생존왕", 30, UIKit.Hex("A32D2D"), TextAnchor.LowerRight, true);
            UIKit.Stretch(sign.rectTransform, 30, 14, 30, 0);

            // 2단계: 재료 하나
            var s2 = HintSection(card, "Step2", 450, 330, "2단계 · 다음 조합 재료 하나");
            if (next == null)
                HintText(s2, "지금은 더 알려줄 게 없어요.");
            else if (hintLevel >= 1)
                ShowIngredientHint(s2, next);
            else
                HintBuyButtons(s2, HintIngredientGold, BuyHint(1));

            // 3단계: 정답
            var s3 = HintSection(card, "Step3", 800, 330, "3단계 · 다음 조합 정답");
            if (next == null)
                HintText(s3, "지금은 더 알려줄 게 없어요.");
            else if (hintLevel >= 2)
                ShowAnswerHint(s3, next);
            else
                HintBuyButtons(s3, HintAnswerGold, BuyHint(2));

            var close = UIKit.Btn(card, "Close", "닫기", ClosePopup, UIKit.Hex("8A5A2B"), Color.white, 40);
            UIKit.Bottom((RectTransform)close.transform, 40, 120, 56);
        }

        RectTransform HintSection(RectTransform card, string name, float top, float height, string title)
        {
            var box = UIKit.Panel(card, name, new Color(1, 1, 1, 0.7f));
            UIKit.Top(box.rectTransform, top, height, 40);
            var t = UIKit.Txt(box.transform, "Title", title, 32, UIKit.Hex("8A5A2B"), TextAnchor.MiddleLeft, true);
            UIKit.Top(t.rectTransform, 12, 50, 30);
            return box.rectTransform;
        }

        void HintText(RectTransform box, string text)
        {
            var t = UIKit.Txt(box, "Text", text, 36, UIKit.Sub, TextAnchor.MiddleCenter);
            UIKit.Stretch(t.rectTransform, 30, 20, 30, 70);
        }

        /// <summary>광고(추천) / 골드 두 버튼. 광고 쪽을 크고 밝게.</summary>
        void HintBuyButtons(RectTransform box, int gold, System.Action<bool> onBuy)
        {
            var ad = UIKit.Btn(box, "Ad", "   광고 보고 열기", () => onBuy(true), UIKit.Hex("E8833A"), Color.white, 38);
            var ar = (RectTransform)ad.transform;
            ar.anchorMin = new Vector2(0, 0); ar.anchorMax = new Vector2(0.6f, 0);
            ar.pivot = new Vector2(0.5f, 0);
            ar.offsetMin = new Vector2(30, 30); ar.offsetMax = new Vector2(-10, 170);
            AddIcon(ad.transform, content.iconAd, new Vector2(60, 0));
            var free = UIKit.Txt(ad.transform, "Free", "무료", 28, Color.white, TextAnchor.UpperRight, true);
            UIKit.Stretch(free.rectTransform, 0, 0, 18, 8);

            bool canPay = Progress.Gold >= gold;
            var g = UIKit.Btn(box, "Gold", $"   {gold}", () => onBuy(false), Color.white, canPay ? UIKit.Ink : UIKit.Hex("A9A9A3"), 38);
            var gr = (RectTransform)g.transform;
            gr.anchorMin = new Vector2(0.6f, 0); gr.anchorMax = new Vector2(1, 0);
            gr.pivot = new Vector2(0.5f, 0);
            gr.offsetMin = new Vector2(10, 30); gr.offsetMax = new Vector2(-30, 170);
            g.interactable = canPay;
            AddIcon(g.transform, content.iconGold, new Vector2(56, 0));
            var o = g.gameObject.AddComponent<Outline>();
            o.effectColor = UIKit.Line; o.effectDistance = new Vector2(2, -2);
        }

        void AddIcon(Transform parent, Sprite icon, Vector2 leftOffset)
        {
            if (icon == null) return;
            var img = UIKit.Img(parent, "Icon", Color.white, icon);
            img.raycastTarget = false;
            img.preserveAspect = true;
            UIKit.Box(img.rectTransform, new Vector2(0, 0.5f), leftOffset, new Vector2(64, 64));
        }

        public void BuyHint(int level, bool withAd)
        {
            if (withAd)
            {
                bool ok = false;
                Ads.ShowRewarded(level == 1 ? "hint_ingredient" : "hint_answer", () => ok = true);
                if (!ok) return;
            }
            else if (!Progress.SpendGold(level == 1 ? HintIngredientGold : HintAnswerGold))
            {
                Say(Mood.Annoyed, "골드가 모자라...");
                return;
            }
            hintLevel = Mathf.Max(hintLevel, level);
            Session.PaidHintsUsed++;
            RefreshGold();
            Sfx.Play("rating");
            ShowHintPopup();
        }

        System.Action<bool> BuyHint(int level) => withAd => BuyHint(level, withAd);

        void ShowIngredientHint(RectTransform box, PlanStep step)
        {
            // 일반 재료를 우선 보여준다 (설치물은 이미 눈에 보이니까)
            var item = step.IsCraft ? (!step.recipe.a.isStructure ? step.recipe.a : step.recipe.b) : step.change.input;
            var icon = UIKit.Img(box, "Icon", Color.white, item.icon);
            icon.preserveAspect = true;
            UIKit.Box(icon.rectTransform, new Vector2(0, 0), new Vector2(130, 125), new Vector2(170, 170));

            string where;
            if (Session.Inventory.Count(item) > 0) where = "가방에 이미 있어요.";
            else
            {
                var sp = Session.SpotWith(item);
                where = sp == null ? "다른 걸 먼저 만들어야 해요."
                      : sp.action == SpotAction.UseTool ? $"{sp.label}에 있어요. 도구가 필요해요."
                      : $"{sp.label}에서 찾을 수 있어요.";
            }
            string head = step.IsCraft ? $"다음 조합에는\n<b>{item.displayName}</b>이(가) 들어가요." : $"다음엔\n<b>{item.displayName}</b>이(가) 필요해요.";
            var t = UIKit.Txt(box, "Text", $"{head}\n<size=30>{where}</size>", 36, UIKit.Ink, TextAnchor.MiddleLeft);
            UIKit.Stretch(t.rectTransform, 240, 20, 30, 64);
        }

        void ShowAnswerHint(RectTransform box, PlanStep step)
        {
            float y = 120;
            if (!step.IsCraft)
            {
                HintIcon(box, step.change.input, new Vector2(-260, y));
                var arrow = UIKit.Txt(box, "Arrow", "→", 64, UIKit.Sub, TextAnchor.MiddleCenter, true);
                UIKit.Box(arrow.rectTransform, new Vector2(0.5f, 0), new Vector2(-40, y), new Vector2(120, 100));
                HintIcon(box, step.change.output, new Vector2(180, y));
                var how = UIKit.Txt(box, "How", step.change.IsToolUse
                    ? $"{step.change.input.displayName}을(를) <b>{step.spot.label}</b>에 끌어다 써보세요"
                    : $"{step.change.input.displayName}을(를) <b>{step.spot.label}</b>에 끌어다 놓으세요", 28, UIKit.Ink, TextAnchor.MiddleCenter);
                UIKit.Top(how.rectTransform, 62, 44, 20);
                return;
            }
            var r = step.recipe;
            HintIcon(box, r.a, new Vector2(-300, y));
            var plus = UIKit.Txt(box, "Plus", "+", 64, UIKit.Sub, TextAnchor.MiddleCenter, true);
            UIKit.Box(plus.rectTransform, new Vector2(0.5f, 0), new Vector2(-150, y), new Vector2(80, 100));
            HintIcon(box, r.b, new Vector2(0, y));
            var eq = UIKit.Txt(box, "Eq", "=", 64, UIKit.Sub, TextAnchor.MiddleCenter, true);
            UIKit.Box(eq.rectTransform, new Vector2(0.5f, 0), new Vector2(150, y), new Vector2(80, 100));
            HintIcon(box, r.result, new Vector2(300, y));
        }

        void HintIcon(RectTransform box, ItemData item, Vector2 pos)
        {
            var img = UIKit.Img(box, "Icon_" + item.id, Color.white, item.icon);
            img.preserveAspect = true;
            UIKit.Box(img.rectTransform, new Vector2(0.5f, 0), pos + new Vector2(0, 20), new Vector2(150, 150));
            var n = UIKit.Txt(box, "Name_" + item.id, item.displayName, 26, UIKit.Ink, TextAnchor.MiddleCenter, true);
            UIKit.Box(n.rectTransform, new Vector2(0.5f, 0), pos + new Vector2(0, -80), new Vector2(240, 40));
        }
    }
}

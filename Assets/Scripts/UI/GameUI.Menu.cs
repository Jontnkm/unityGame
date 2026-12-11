using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Survive.UI
{
    /// <summary>
    /// 플로팅 메뉴: 아래쪽 동그란 버튼을 누르면 위로 세로로 펼쳐진다
    /// (왼쪽으로 펼치면 가방 버튼·떠 있는 물건을 덮어서 위로 바꿈).
    /// [생존도감] [소리] [홈]. 홈은 확인 창을 띄운 뒤 스테이지 선택 화면으로.
    /// </summary>
    public partial class GameUI
    {
        RectTransform menuRow;
        bool menuOpen;
        Coroutine menuRoutine;

        const float MenuButton = 120f;

        /// <summary>parent 안 오른쪽 아래에 플로팅 메뉴 버튼을 만든다</summary>
        void BuildFloatingMenu(RectTransform parent, Vector2 corner)
        {
            menuOpen = false;
            // 펼쳐지는 기둥 (메뉴 버튼 바로 위)
            menuRow = UIKit.Node(parent, "MenuRow");
            menuRow.anchorMin = menuRow.anchorMax = new Vector2(1, 0);
            menuRow.pivot = new Vector2(0.5f, 0f);
            menuRow.sizeDelta = new Vector2(MenuButton, 3 * (MenuButton + 20));
            menuRow.anchoredPosition = corner + new Vector2(-MenuButton / 2f, MenuButton + 20);

            var icons = new[] { content.iconBook, content.iconSound, content.iconHome };
            var labels = new[] { "도감", Progress.SoundOn ? "소리" : "꺼짐", "홈" };
            var actions = new System.Action[]
            {
                () => { CloseMenu(); ShowCollection(); },
                ToggleSound,
                () => { CloseMenu(); ConfirmHome(); },
            };
            for (int i = 0; i < icons.Length; i++)
            {
                var b = RoundIconButton(menuRow, "Menu_" + labels[i], icons[i], labels[i], actions[i]);
                var r = (RectTransform)b.transform;
                r.anchorMin = r.anchorMax = new Vector2(0.5f, 0f);
                // 위에서부터 도감 · 소리 · 홈 (홈이 메뉴 버튼에 가장 가깝다)
                r.anchoredPosition = new Vector2(0, (icons.Length - 1 - i) * (MenuButton + 20) + MenuButton / 2f);
            }
            menuRow.localScale = new Vector3(1f, 0f, 1f);
            menuRow.gameObject.SetActive(false);

            // 메뉴 버튼
            var mb = RoundIconButton(parent, "MenuButton", content.iconMenu, "메뉴", ToggleMenu);
            var mr = (RectTransform)mb.transform;
            mr.anchorMin = mr.anchorMax = new Vector2(1, 0);
            mr.anchoredPosition = corner + new Vector2(-MenuButton / 2f, MenuButton / 2f);
        }

        Button RoundIconButton(RectTransform parent, string name, Sprite icon, string fallbackLabel, System.Action onClick)
        {
            var bg = UIKit.Panel(parent, name, Color.white, 3f);
            bg.raycastTarget = true;
            bg.rectTransform.sizeDelta = new Vector2(MenuButton, MenuButton);
            var sh = bg.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0, 0, 0, 0.2f); sh.effectDistance = new Vector2(0, -4);
            var btn = bg.gameObject.AddComponent<Button>();
            btn.onClick.AddListener(() => { Sfx.Play("button", 0.7f); onClick(); });
            if (icon != null)
            {
                var img = UIKit.Img(bg.transform, "Icon", Color.white, icon);
                UIKit.Stretch(img.rectTransform, 16, 16, 16, 16);
            }
            else
            {
                var t = UIKit.Txt(bg.transform, "Label", fallbackLabel, 30, UIKit.Ink, TextAnchor.MiddleCenter, true);
                UIKit.Stretch(t.rectTransform);
            }
            return btn;
        }

        void ToggleMenu()
        {
            menuOpen = !menuOpen;
            if (!Application.isPlaying)
            {
                menuRow.gameObject.SetActive(menuOpen);
                menuRow.localScale = Vector3.one;
                return;
            }
            if (menuRoutine != null) StopCoroutine(menuRoutine);
            menuRoutine = StartCoroutine(MenuAnim(menuOpen));
        }

        void CloseMenu()
        {
            if (!menuOpen) return;
            if (menuRow == null) { menuOpen = false; return; }
            ToggleMenu();
        }

        IEnumerator MenuAnim(bool open)
        {
            menuRow.gameObject.SetActive(true);
            float from = menuRow.localScale.y, to = open ? 1f : 0f;
            for (float t = 0; t < 0.2f; t += Time.unscaledDeltaTime)
            {
                float k = t / 0.2f;
                k = open ? 1f - (1f - k) * (1f - k) : k * k;
                menuRow.localScale = new Vector3(1f, Mathf.Lerp(from, to, k), 1f);
                yield return null;
            }
            menuRow.localScale = new Vector3(1f, to, 1f);
            if (!open) menuRow.gameObject.SetActive(false);
        }

        void ToggleSound()
        {
            Sfx.SetSound(!Progress.SoundOn);
            Say(Mood.Neutral, Progress.SoundOn ? "소리 켰어요." : "소리 껐어요. 조용히 생존하자.");
        }

        void ConfirmHome()
        {
            var card = OpenPopup("ConfirmHome", new Vector2(860, 520), Color.white, true);
            var t = UIKit.Txt(card, "Title", "홈으로 갈까요?", 54, UIKit.Ink, TextAnchor.MiddleCenter, true);
            UIKit.Top(t.rectTransform, 60, 80, 40);
            var d = UIKit.Txt(card, "Desc", "지금 상황은 처음부터 다시 해야 해요.", 36, UIKit.Sub, TextAnchor.MiddleCenter);
            UIKit.Top(d.rectTransform, 160, 60, 40);

            var no = UIKit.Btn(card, "Cancel", "계속하기", ClosePopup, UIKit.Hex("ECECE9"), UIKit.Ink, 40);
            var nr = (RectTransform)no.transform;
            nr.anchorMin = new Vector2(0, 0); nr.anchorMax = new Vector2(0.5f, 0); nr.pivot = new Vector2(0.5f, 0);
            nr.offsetMin = new Vector2(48, 48); nr.offsetMax = new Vector2(-12, 178);
            var yes = UIKit.Btn(card, "Home", "홈으로", () => { ClosePopup(); ShowStageSelect(); }, UIKit.Dark, Color.white, 40);
            // 홈 = 이 챕터의 스테이지 선택 화면 (거기서 ‹ 로 챕터 선택)
            var yr = (RectTransform)yes.transform;
            yr.anchorMin = new Vector2(0.5f, 0); yr.anchorMax = new Vector2(1, 0); yr.pivot = new Vector2(0.5f, 0);
            yr.offsetMin = new Vector2(12, 48); yr.offsetMax = new Vector2(-48, 178);
        }

        // ───────── 생존도감 ─────────

        /// <summary>지금 챕터에 나오는 모든 물건 (일반 → 실패작 순)</summary>
        List<ItemData> AllItems()
        {
            var set = new List<ItemData>();
            void add(ItemData i) { if (i != null && !set.Contains(i)) set.Add(i); }
            foreach (var st in Stages)
            {
                foreach (var s in st.startItems) add(s.item);
                foreach (var sp in st.spots) foreach (var f in sp.finds) add(f);
                if (st.recipeBook != null)
                {
                    foreach (var r in st.recipeBook.recipes) if (r != null) { add(r.a); add(r.b); add(r.result); }
                    add(st.recipeBook.genericFailure);
                }
            }
            return set.Where(i => !i.isFailure).Concat(set.Where(i => i.isFailure)).ToList();
        }

        public void ShowCollection()
        {
            Sfx.Play("popup");
            var card = OpenPopup("Collection", new Vector2(1000, 1640), UIKit.Cream, false);
            var items = AllItems();
            var normal = items.Where(i => !i.isFailure).ToList();
            var fails = items.Where(i => i.isFailure).ToList();

            var head = UIKit.Txt(card, "Head", "생존도감", 52, UIKit.Hex("8A5A2B"), TextAnchor.MiddleLeft, true);
            UIKit.Top(head.rectTransform, 36, 80, 48);
            int found = items.Count(Progress.IsDiscovered);
            var cnt = UIKit.Txt(card, "Count", $"{found} / {items.Count}", 36, UIKit.Hex("8A5A2B"), TextAnchor.MiddleRight, true);
            UIKit.Top(cnt.rectTransform, 36, 80, 48);

            // 스크롤 영역
            var view = UIKit.Node(card, "View");
            view.anchorMin = Vector2.zero; view.anchorMax = Vector2.one;
            view.offsetMin = new Vector2(30, 420); view.offsetMax = new Vector2(-30, -130);
            view.gameObject.AddComponent<RectMask2D>();
            var hit = view.gameObject.AddComponent<Image>(); hit.color = new Color(1, 1, 1, 0.001f);
            var contentRt = UIKit.Node(view, "Content");
            contentRt.anchorMin = new Vector2(0, 1); contentRt.anchorMax = new Vector2(1, 1); contentRt.pivot = new Vector2(0.5f, 1);
            var scroll = view.gameObject.AddComponent<ScrollRect>();
            scroll.content = contentRt; scroll.horizontal = false; scroll.movementType = ScrollRect.MovementType.Clamped;

            // 아래쪽 상세 칸
            var detail = UIKit.Panel(card, "Detail", Color.white);
            UIKit.Bottom(detail.rectTransform, 190, 210, 40);
            var dIcon = UIKit.Img(detail.transform, "Icon", Color.white);
            UIKit.Box(dIcon.rectTransform, new Vector2(0, 0.5f), new Vector2(110, 0), new Vector2(170, 170));
            dIcon.enabled = false;
            var dText = UIKit.Txt(detail.transform, "Text", "물건을 눌러보세요.", 32, UIKit.Sub, TextAnchor.MiddleLeft);
            UIKit.Stretch(dText.rectTransform, 220, 16, 30, 16);

            float y = 0;
            y = CollectionGroup(contentRt, "찾고 만든 물건", normal, y, dIcon, dText);
            y = CollectionGroup(contentRt, "실패작", fails, y + 30, dIcon, dText);
            contentRt.sizeDelta = new Vector2(0, y + 20);

            var close = UIKit.Btn(card, "Close", "닫기", ClosePopup, UIKit.Hex("8A5A2B"), Color.white, 40);
            UIKit.Bottom((RectTransform)close.transform, 40, 120, 48);
        }

        float CollectionGroup(RectTransform parent, string title, List<ItemData> items, float y, Image dIcon, Text dText)
        {
            int found = items.Count(Progress.IsDiscovered);
            var t = UIKit.Txt(parent, "Group_" + title, $"{title}  {found}/{items.Count}", 34, UIKit.Hex("8A5A2B"), TextAnchor.MiddleLeft, true);
            UIKit.Top(t.rectTransform, y, 60, 10);
            y += 70;
            const int cols = 5; const float cell = 170, gap = 14;
            float left = -(cols * cell + (cols - 1) * gap) / 2f + cell / 2f;
            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                bool known = Progress.IsDiscovered(item);
                int row = i / cols, col = i % cols;
                var slot = UIKit.Panel(parent, "Item_" + item.id, known ? Color.white : new Color(0, 0, 0, 0.06f));
                slot.raycastTarget = true;
                UIKit.Box(slot.rectTransform, new Vector2(0.5f, 1), new Vector2(left + col * (cell + gap), -y - cell / 2f - row * (cell + gap)), new Vector2(cell, cell));
                var icon = UIKit.Img(slot.transform, "Icon", known ? Color.white : new Color(0, 0, 0, 0.18f), item.icon);
                UIKit.Stretch(icon.rectTransform, 18, 18, 18, 18);
                if (!known)
                {
                    var q = UIKit.Txt(slot.transform, "Q", "?", 60, new Color(1, 1, 1, 0.9f), TextAnchor.MiddleCenter, true);
                    UIKit.Stretch(q.rectTransform);
                }
                var b = slot.gameObject.AddComponent<Button>();
                b.transition = Selectable.Transition.None;
                var captured = item;
                b.onClick.AddListener(() =>
                {
                    Sfx.Play("tap", 0.6f);
                    dIcon.enabled = true;
                    dIcon.sprite = captured.icon;
                    dIcon.color = known ? Color.white : new Color(0, 0, 0, 0.18f);
                    dText.color = known ? UIKit.Ink : UIKit.Sub;
                    dText.text = known
                        ? $"<b>{captured.displayName}</b>{(captured.isFailure ? "  · 실패작" : captured.isStructure ? "  · 설치물" : "")}\n<size=28>{captured.description}</size>"
                        : (captured.isFailure ? "아직 못 만든 실패작이에요.\n<size=28>일부러 틀려보는 것도 방법!</size>" : "아직 못 찾은 물건이에요.");
                });
            }
            int rows = (items.Count + cols - 1) / cols;
            return y + rows * (cell + gap);
        }
    }
}

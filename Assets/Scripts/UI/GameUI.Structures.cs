using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Survive.UI
{
    /// <summary>
    /// 설치물(모닥불, 건조대, 여과기 등)은 가방이 아니라 탐색 장면에 놓인다.
    /// 재료를 그쪽으로 끌어다 놓으면 바로 조합하고, 누르면 조합대에 올린다.
    /// 그리고 가방 확장: 빈 칸 옆 '+' 칸 → 골드로, 골드가 모자라면 광고 2개로 한 칸.
    /// </summary>
    public partial class GameUI
    {
        class StructureView
        {
            public StructurePlace place;
            public RectTransform root;
            public Image image;
            public bool shown;
        }

        readonly List<StructureView> structureViews = new List<StructureView>();
        RectTransform structureLayer;
        bool structureHintShown;

        bool HasPlace(ItemData item)
        {
            if (Session == null || item == null) return false;
            foreach (var p in Session.Stage.structurePlaces) if (p.item == item) return true;
            return false;
        }

        void BuildStructures()
        {
            structureViews.Clear();
            structureLayer = UIKit.Stretch(UIKit.Node(hotspotLayer, "Structures"));
            foreach (var place in Session.Stage.structurePlaces)
            {
                if (place.item == null) continue;
                var root = UIKit.Node(structureLayer, "Structure_" + place.item.id);
                root.anchorMin = place.position - place.size / 2f;
                root.anchorMax = place.position + place.size / 2f;
                root.offsetMin = root.offsetMax = Vector2.zero;
                root.pivot = new Vector2(0.5f, 0f);

                var shadow = UIKit.Panel(root, "Shadow", new Color(0, 0, 0, 0.25f), 3f);
                shadow.raycastTarget = false;
                var sr = shadow.rectTransform;
                sr.anchorMin = new Vector2(0.1f, 0f); sr.anchorMax = new Vector2(0.9f, 0.14f);
                sr.offsetMin = sr.offsetMax = Vector2.zero;

                var img = UIKit.Img(root, "Image", Color.white, place.item.icon);
                img.raycastTarget = true;
                UIKit.Stretch(img.rectTransform);
                var btn = img.gameObject.AddComponent<Button>();
                btn.transition = Selectable.Transition.None;
                var captured = place.item;
                btn.onClick.AddListener(() =>
                {
                    Sfx.Play("tap", 0.6f);
                    if (UseHeldOnStructure(captured)) return;
                    // 설치물을 눌러서 조합창으로 들어가지 않는다. 재료를 끌어다 놓는 곳이라고 알려주기만.
                    if (Application.isPlaying) StartCoroutine(PunchRoutine(root, 1.08f));
                    Say(Mood.Think, $"{Josa(captured.displayName, "이다", "다")}. 가방이나 화면의 물건을 끌어다 올려보자.");
                });

                var v = new StructureView { place = place, root = root, image = img };
                root.gameObject.SetActive(false);
                structureViews.Add(v);
            }
            RefreshStructures(true);
        }

        /// <summary>가진 설치물만 장면에 보인다. 같은 자리에 둘이면 나중 것(큰 불)이 앞 것(모닥불)을 가린다.</summary>
        void RefreshStructures(bool instant = false)
        {
            if (Session == null) return;
            for (int i = 0; i < structureViews.Count; i++)
            {
                var v = structureViews[i];
                if (v.root == null) continue;
                bool have = Session.Inventory.Count(v.place.item) >= Mathf.Max(1, v.place.minCount);
                bool covered = false;
                for (int j = i + 1; j < structureViews.Count; j++)
                {
                    var o = structureViews[j];
                    if (Session.Inventory.Count(o.place.item) >= Mathf.Max(1, o.place.minCount) && Vector2.Distance(o.place.position, v.place.position) < 0.05f) covered = true;
                }
                bool show = have && !covered;
                if (show == v.shown) continue;
                v.shown = show;
                v.root.gameObject.SetActive(show);
                if (show && !instant && Application.isPlaying)
                {
                    StartCoroutine(StructureAppear(v.root));
                    // 새 설치물이 놓이면 가방 창을 내리고 장면을 그쪽으로 옮겨서 바로 보이게
                    if (bagOpen) SetBag(false);
                    if (sceneZoom != null) sceneZoom.FocusOn(v.place.position, 0f, false, 4f);
                    if (!structureHintShown && UsedAsIngredient(v.place.item))
                    {
                        structureHintShown = true;
                        Say(Mood.Proud, $"{v.place.item.displayName}은(는) 저기 둘게. 재료를 끌어다 놓으면 돼!");
                    }
                }
            }
        }

        IEnumerator StructureAppear(RectTransform r)
        {
            for (float t = 0; t < 0.35f && r != null; t += Time.unscaledDeltaTime)
            {
                float k = t / 0.35f;
                float s = k < 0.6f ? Mathf.Lerp(0.2f, 1.15f, k / 0.6f) : Mathf.Lerp(1.15f, 1f, (k - 0.6f) / 0.4f);
                r.localScale = new Vector3(s, s, 1);
                yield return null;
            }
            if (r != null) r.localScale = Vector3.one;
        }

        /// <summary>끌던 물건을 장면의 설치물에 놓았으면 바로 조합. 놓였으면 true.</summary>
        /// <summary>이 설치물에 재료를 올려 쓰는 조합이 있는가 (모닥불 O, SOS 글자 X)</summary>
        bool UsedAsIngredient(ItemData structure)
        {
            if (Session == null) return false;
            foreach (var r in Session.Stage.recipeBook.recipes)
                if (r != null && r.result != null && !r.result.isFailure && (r.a == structure || r.b == structure)) return true;
            return false;
        }

        /// <summary>주운 물건을 장면의 설치물(모닥불 등)이나 탐색 장소에 바로 쓸 수 있는가</summary>
        bool UsableInScene(ItemData item)
        {
            if (Session == null || item == null || item.isFailure || item.isStructure) return false;
            foreach (var r in Session.Stage.recipeBook.recipes)
            {
                if (r == null || r.result == null || r.result.isFailure) continue;
                var other = r.a == item ? r.b : (r.b == item ? r.a : null);
                if (other == null || !other.isStructure) continue;
                foreach (var v in structureViews) if (v.place.item == other) return true;
            }
            foreach (var sp in Session.Stage.spots)
            {
                if (Session.IsSpotEmpty(sp) && (sp.transforms == null || sp.transforms.Count == 0)) continue;
                if (sp.action == SpotAction.UseTool && sp.requiredTool == item && !Session.IsSpotEmpty(sp)) return true;
                if (sp.transforms != null) foreach (var t in sp.transforms) if (t != null && !t.undo && t.input == item) return true;
            }
            return false;
        }

        bool TryDropOnStructure(ItemData item, PointerEventData e)
        {
            // 손가락 끝이 살짝 빗나가도 놓이도록, 화면에서 설치물 둘레를 넉넉히 잡는다
            StructureView best = null;
            float bestDist = float.MaxValue;
            var corners = new Vector3[4];
            float pad = 60f * (canvas != null ? canvas.scaleFactor : 1f);
            foreach (var v in structureViews)
            {
                if (!v.shown || v.root == null || !v.root.gameObject.activeInHierarchy) continue;
                v.root.GetWorldCorners(corners);
                Vector2 a = RectTransformUtility.WorldToScreenPoint(e.pressEventCamera, corners[0]);
                Vector2 b = RectTransformUtility.WorldToScreenPoint(e.pressEventCamera, corners[2]);
                var min = Vector2.Min(a, b) - Vector2.one * pad;
                var max = Vector2.Max(a, b) + Vector2.one * pad;
                var p = e.position;
                if (p.x < min.x || p.y < min.y || p.x > max.x || p.y > max.y) continue;
                float d = Vector2.Distance(p, (a + b) / 2f);
                if (d < bestDist) { bestDist = d; best = v; }
            }
            if (best == null) return false;
            CraftWithStructure(item, best.place.item);
            return true;
        }

        public void CraftWithStructure(ItemData item, ItemData structure)
        {
            if (Session == null || Session.IsCleared || Session.IsStuck) return;
            if (item == structure) return;
            craftSlots[0] = item;
            craftSlots[1] = structure;
            DoCraft();
        }

        /// <summary>끄는 동안 설치물이 살짝 커지며 '여기 놓으세요' 표시</summary>
        void HighlightStructures(bool on)
        {
            foreach (var v in structureViews)
                if (v.shown && v.root != null) v.root.localScale = on ? Vector3.one * 1.08f : Vector3.one;
        }

        // ───────── 가방 확장 ─────────

        bool CanExpandBag => Progress.BagBonus < Progress.MaxBagBonus;

        public void ShowBagExpand()
        {
            if (!CanExpandBag) return;
            Sfx.Play("popup");
            int price = Progress.NextBagPrice;
            bool enoughGold = Progress.Gold >= price;
            var card = OpenPopup("BagExpand", new Vector2(900, 760), Color.white, true);

            var icon = UIKit.Img(card, "Icon", Color.white, content.iconBag);
            UIKit.Box(icon.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -130), new Vector2(160, 160));
            var t = UIKit.Txt(card, "Title", "가방 한 칸 늘리기", 52, UIKit.Ink, TextAnchor.MiddleCenter, true);
            UIKit.Top(t.rectTransform, 230, 76, 40);
            var d = UIKit.Txt(card, "Desc", $"모든 상황에서 가방이 한 칸 넓어져요. ({Progress.BagBonus}/{Progress.MaxBagBonus})\n<size=30>보유 골드 {Progress.Gold:N0}</size>", 34, UIKit.Sub, TextAnchor.MiddleCenter);
            UIKit.Top(d.rectTransform, 310, 110, 40);

            if (enoughGold)
            {
                var g = UIKit.Btn(card, "Gold", $"   {price} 골드로 늘리기", () => ExpandBag(false), UIKit.Dark, Color.white, 40);
                UIKit.Bottom((RectTransform)g.transform, 200, 140, 56);
                AddIcon(g.transform, content.iconGold, new Vector2(70, 0));
            }
            else
            {
                var need = UIKit.Txt(card, "Need", $"골드가 모자라요 ({price} 필요)", 30, UIKit.Hex("A32D2D"), TextAnchor.MiddleCenter, true);
                UIKit.Top(need.rectTransform, 420, 44, 40);
                int watched = Progress.BagAdsWatched;
                var ad = UIKit.Btn(card, "Ad", $"   광고 보고 늘리기 ({watched}/2)", () => ExpandBag(true), UIKit.Hex("E8833A"), Color.white, 40);
                UIKit.Bottom((RectTransform)ad.transform, 200, 140, 56);
                AddIcon(ad.transform, content.iconAd, new Vector2(70, 0));
            }
            var close = UIKit.Btn(card, "Close", "다음에", ClosePopup, UIKit.Hex("ECECE9"), UIKit.Ink, 38);
            UIKit.Bottom((RectTransform)close.transform, 44, 130, 56);
        }

        void ExpandBag(bool withAd)
        {
            if (withAd)
            {
                bool ok = false;
                Ads.ShowRewarded("bag_slot", () => ok = true);
                if (!ok) return;
                Progress.BagAdsWatched++;
                if (Progress.BagAdsWatched < 2)
                {
                    ShowBagExpand(); // 한 번 더
                    return;
                }
                Progress.BagAdsWatched = 0;
            }
            else if (!Progress.SpendGold(Progress.NextBagPrice)) return;

            Progress.BagBonus++;
            Sfx.Play("unlock");
            ClosePopup();
            RefreshGold();
            if (Session != null) Session.RefreshCapacity();
            Say(Mood.Happy, "가방이 넓어졌다! 이제 더 들고 다닐 수 있어.");
        }
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Survive.UI
{
    /// <summary>
    /// 플레이 화면 배치: 탐색 장면이 화면 전체를 채우고 좌우로 밀어 둘러본다.
    /// 가방은 아래 버튼으로 여는 서랍(조합대 포함). 방금 만든 물건은 화면에 떠 있어서
    /// 끌어다 쓰거나, 탭해서 손에 든 뒤 쓸 곳을 탭한다.
    /// </summary>
    public partial class GameUI
    {
        ScrollRect sceneScroll;
        RectTransform bagDrawer;
        Image drawerDim;
        bool bagOpen;
        Coroutine drawerRoutine;
        RectTransform bagButton;
        Text bagButtonCount;
        RectTransform floatingToken;
        Image floatingIcon;
        Text floatingLabel;
        ItemSlotView floatingView;
        ItemData floatingItem;
        ItemData heldItem;
        GameObject swipeHint;

        const float DrawerHeight = 1010f;
        // 위·아래 띠: 장면은 그 사이에만 그려서, 글씨·버튼이 탐색 물건을 가리지 않게 한다
        const float TopBand = 210f, BottomBand = 250f;
        const float CardTop = 108f, CardHeight = 84f; // 띠 안의 한 줄짜리 상황 막대
        RectTransform situationDetail;
        Coroutine situationRoutine;

        /// <summary>화면 전체를 채우는 탐색 장면 (세로 높이에 맞추고 좌우로 스크롤)</summary>
        void BuildScene(StageData st)
        {
            var view = UIKit.Stretch(UIKit.Node(screenLayer, "SceneView"));
            view.offsetMin = new Vector2(0, BottomBand);
            view.offsetMax = new Vector2(0, -TopBand);
            view.gameObject.AddComponent<RectMask2D>();
            var hit = view.gameObject.AddComponent<Image>();
            hit.color = new Color(0, 0, 0, 0.001f);

            var sceneImg = UIKit.Img(view, "SceneImage", Color.white);
            sceneImg.sprite = st.background;
            sceneImg.preserveAspect = false;
            sceneImage = sceneImg.rectTransform;
            sceneImage.anchorMin = new Vector2(0, 0); sceneImage.anchorMax = new Vector2(0, 1);
            sceneImage.pivot = new Vector2(0, 0.5f);
            sceneImage.offsetMin = sceneImage.offsetMax = Vector2.zero;
            var fitter = sceneImg.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth;
            fitter.aspectRatio = st.background != null ? st.background.rect.width / st.background.rect.height : 1.5f;

            sceneScroll = view.gameObject.AddComponent<ScrollRect>();
            sceneScroll.content = sceneImage;
            sceneScroll.horizontal = true;
            sceneScroll.vertical = false;
            sceneScroll.movementType = ScrollRect.MovementType.Elastic;
            sceneScroll.elasticity = 0.12f;
            sceneScroll.inertia = true;
            sceneScroll.decelerationRate = 0.12f;
            sceneScroll.scrollSensitivity = 30;

            hotspotLayer = UIKit.Stretch(UIKit.Node(sceneImage, "Hotspots"));

            // 처음엔 가운데부터
            Canvas.ForceUpdateCanvases();
            fitter.SetLayoutHorizontal();
            sceneScroll.horizontalNormalizedPosition = 0.5f;
            if (Application.isPlaying) StartCoroutine(CenterSceneNextFrame());

            // 위·아래 띠 (장면을 가리지 않는 단단한 바탕)
            var topBand = UIKit.Img(screenLayer, "TopBand", UIKit.Hex("1B1A33"));
            UIKit.Top(topBand.rectTransform, 0, TopBand);
            var bottomBand = UIKit.Img(screenLayer, "BottomBand", UIKit.Hex("1B1A33"));
            UIKit.Bottom(bottomBand.rectTransform, 0, BottomBand);
            foreach (var band in new[] { topBand, bottomBand })
            {
                var edge = UIKit.Img(band.rectTransform, "Edge", UIKit.Hex("EF9F27"));
                edge.raycastTarget = false;
                if (band == topBand) UIKit.Bottom(edge.rectTransform, 0, 4); else UIKit.Top(edge.rectTransform, 0, 4);
            }
        }

        /// <summary>
        /// 상황 안내: 위 띠 안의 한 줄 막대(제목). 누르면 자세한 설명이 장면 위로 잠깐 펼쳐진다.
        /// 처음 들어오면 5초간 펼쳐 보여주고 접힌다.
        /// </summary>
        void BuildSituation(StageData st)
        {
            var bar = UIKit.Panel(screenLayer, "SituationCard", new Color(1f, 1f, 1f, 0.10f), 1.2f);
            bar.raycastTarget = true;
            UIKit.Top(bar.rectTransform, CardTop, CardHeight, 24);
            bar.rectTransform.offsetMax = new Vector2(-(CamSize + 40), bar.rectTransform.offsetMax.y);
            var title = UIKit.Txt(bar.rectTransform, "Title", st.situationTitle, 38, UIKit.Hex("EEEDFE"), TextAnchor.MiddleLeft, true);
            title.resizeTextForBestFit = true; title.resizeTextMinSize = 26; title.resizeTextMaxSize = 38;
            UIKit.Stretch(title.rectTransform, 24, 0, 110, 0);
            var more = UIKit.Txt(bar.rectTransform, "More", "자세히", 26, UIKit.NightSub, TextAnchor.MiddleRight, true);
            UIKit.Stretch(more.rectTransform, 0, 0, 22, 0);
            var bb = bar.gameObject.AddComponent<Button>();
            bb.transition = Selectable.Transition.None;
            bb.onClick.AddListener(() => ShowSituationDetail(situationDetail == null || !situationDetail.gameObject.activeSelf));

            var card = UIKit.Panel(screenLayer, "SituationDetail", new Color(0.15f, 0.13f, 0.36f, 0.94f), 1.2f);
            card.raycastTarget = true;
            situationDetail = card.rectTransform;
            UIKit.Top(situationDetail, TopBand + 12, 150, 24);
            var text = UIKit.Txt(situationDetail, "Text", st.situationText, 32, UIKit.Hex("EEEDFE"), TextAnchor.MiddleLeft);
            text.resizeTextForBestFit = true; text.resizeTextMinSize = 22; text.resizeTextMaxSize = 32;
            UIKit.Stretch(text.rectTransform, 30, 14, 30, 14);
            var cb = card.gameObject.AddComponent<Button>();
            cb.transition = Selectable.Transition.None;
            cb.onClick.AddListener(() => ShowSituationDetail(false));
            situationDetail.gameObject.SetActive(false);
            if (Application.isPlaying) ShowSituationDetail(true, 5f);
        }

        void ShowSituationDetail(bool show, float autoHide = 6f)
        {
            if (situationDetail == null) return;
            if (situationRoutine != null) { StopCoroutine(situationRoutine); situationRoutine = null; }
            situationDetail.gameObject.SetActive(show);
            if (show && Application.isPlaying) situationRoutine = StartCoroutine(HideSituationLater(autoHide));
        }

        IEnumerator HideSituationLater(float sec)
        {
            yield return new WaitForSecondsRealtime(sec);
            if (situationDetail != null) situationDetail.gameObject.SetActive(false);
            situationRoutine = null;
        }

        IEnumerator CenterSceneNextFrame()
        {
            yield return null;
            if (sceneScroll != null) sceneScroll.horizontalNormalizedPosition = 0.5f;
            // 처음 한 번: 좌우로 밀어보라는 안내
            if (swipeHint == null && Session != null && stageIndex <= 1)
            {
                var hint = UIKit.Txt(screenLayer, "SwipeHint", "←  화면을 밀어서 둘러보세요  →", 40, Color.white, TextAnchor.MiddleCenter, true);
                UIKit.Box(hint.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -60), new Vector2(1000, 80));
                var o = hint.gameObject.AddComponent<Outline>(); o.effectColor = new Color(0, 0, 0, 0.7f); o.effectDistance = new Vector2(3, -3);
                swipeHint = hint.gameObject;
                for (float t = 0; t < 3.2f && hint != null; t += Time.unscaledDeltaTime)
                {
                    hint.rectTransform.anchoredPosition = new Vector2(Mathf.Sin(t * 4f) * 30f, -60);
                    hint.color = new Color(1, 1, 1, Mathf.Clamp01(3.2f - t));
                    yield return null;
                }
                if (hint != null) Destroy(hint.gameObject);
            }
        }

        /// <summary>아래쪽 버튼 줄: 힌트 · 다시하기 · [가방] · 메뉴</summary>
        void BuildBottomButtons()
        {
            var bottom = UIKit.Node(screenLayer, "BottomBar");
            UIKit.Bottom(bottom, (BottomBand - 170) / 2f, 170, 40);

            var hint = RoundIconButton(bottom, "Hint", content.iconHint, "힌트", ShowHintPopup);
            var hr = (RectTransform)hint.transform;
            hr.anchorMin = hr.anchorMax = new Vector2(0, 0.5f);
            hr.anchoredPosition = new Vector2(MenuButton / 2f, 0);
            var retry = RoundIconButton(bottom, "Retry", content.iconRetry, "다시", RetryFromCheckpoint);
            var rr = (RectTransform)retry.transform;
            rr.anchorMin = rr.anchorMax = new Vector2(0, 0.5f);
            rr.anchoredPosition = new Vector2(MenuButton * 1.5f + 24, 0);

            // 가방: 크게, 가운데
            var bag = UIKit.Panel(bottom, "BagButton", UIKit.Hex("FFF4E0"), 3f);
            bag.raycastTarget = true;
            bagButton = bag.rectTransform;
            UIKit.Box(bagButton, new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(180, 180));
            var bo = bag.gameObject.AddComponent<Outline>(); bo.effectColor = UIKit.Hex("EF9F27"); bo.effectDistance = new Vector2(4, -4);
            var bs = bag.gameObject.AddComponent<Shadow>(); bs.effectColor = new Color(0, 0, 0, 0.35f); bs.effectDistance = new Vector2(0, -8);
            var bagIcon = UIKit.Img(bag.transform, "Icon", Color.white, content.iconBag);
            UIKit.Stretch(bagIcon.rectTransform, 26, 34, 26, 18);
            var badge = UIKit.Panel(bag.transform, "Badge", UIKit.Hex("D7263D"), 2f);
            UIKit.Box(badge.rectTransform, new Vector2(1, 1), new Vector2(-16, -10), new Vector2(92, 52));
            bagButtonCount = UIKit.Txt(badge.transform, "Count", "", 28, Color.white, TextAnchor.MiddleCenter, true);
            UIKit.Stretch(bagButtonCount.rectTransform);
            var bb = bag.gameObject.AddComponent<Button>();
            bb.onClick.AddListener(() => { Sfx.Play("popup"); ToggleBag(); });

            BuildFloatingMenu(bottom, new Vector2(0, (170 - MenuButton) / 2f));
        }

        /// <summary>가방 서랍 (조합대 + 가방 칸). 처음엔 닫혀 있다.</summary>
        void BuildBagDrawer()
        {
            drawerDim = UIKit.Img(screenLayer, "DrawerDim", new Color(0, 0, 0, 0.35f));
            UIKit.Stretch(drawerDim.rectTransform);
            drawerDim.raycastTarget = true;
            var db = drawerDim.gameObject.AddComponent<Button>();
            db.transition = Selectable.Transition.None;
            db.onClick.AddListener(() => SetBag(false));
            drawerDim.gameObject.SetActive(false);

            var drawer = UIKit.Panel(screenLayer, "BagDrawer", UIKit.Paper, 1.6f);
            drawer.raycastTarget = true;
            bagDrawer = drawer.rectTransform;
            bagDrawer.anchorMin = new Vector2(0, 0); bagDrawer.anchorMax = new Vector2(1, 0);
            bagDrawer.pivot = new Vector2(0.5f, 0);
            bagDrawer.sizeDelta = new Vector2(0, DrawerHeight);
            bagDrawer.anchoredPosition = new Vector2(0, -DrawerHeight - 40);
            var ds = drawer.gameObject.AddComponent<Shadow>(); ds.effectColor = new Color(0, 0, 0, 0.3f); ds.effectDistance = new Vector2(0, 8);

            var handle = UIKit.Panel(bagDrawer, "Handle", UIKit.Line, 3f);
            UIKit.Box(handle.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -24), new Vector2(140, 12));
            var close = UIKit.Btn(bagDrawer, "Close", "닫기", () => SetBag(false), UIKit.Hex("ECECE9"), UIKit.Ink, 32);
            UIKit.Box((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-110, -70), new Vector2(160, 76));

            BuildCraftPanel();
            BuildBagPanel();
            bagDrawer.gameObject.SetActive(false);
        }

        public void ToggleBag() => SetBag(!bagOpen);

        public void SetBag(bool open)
        {
            if (bagDrawer == null) return;
            bagOpen = open;
            if (open) { heldItem = null; RefreshFloating(); }
            drawerDim.gameObject.SetActive(open);
            if (!Application.isPlaying)
            {
                bagDrawer.gameObject.SetActive(open);
                bagDrawer.anchoredPosition = new Vector2(0, open ? 0 : -DrawerHeight - 40);
                return;
            }
            if (drawerRoutine != null) StopCoroutine(drawerRoutine);
            drawerRoutine = StartCoroutine(DrawerAnim(open));
        }

        IEnumerator DrawerAnim(bool open)
        {
            bagDrawer.gameObject.SetActive(true);
            float from = bagDrawer.anchoredPosition.y, to = open ? 0 : -DrawerHeight - 40;
            for (float t = 0; t < 0.22f; t += Time.unscaledDeltaTime)
            {
                float k = t / 0.22f; k = 1f - (1f - k) * (1f - k);
                bagDrawer.anchoredPosition = new Vector2(0, Mathf.Lerp(from, to, k));
                yield return null;
            }
            bagDrawer.anchoredPosition = new Vector2(0, to);
            drawerRoutine = null;
            // 서랍에서 끌어낸 물건을 아직 들고 있으면 서랍을 끄지 않는다 (끄면 '놓기' 신호가 사라짐)
            if (!open && dragGhost == null) bagDrawer.gameObject.SetActive(false);
        }

        /// <summary>서랍에서 물건을 끌어 장면 쪽으로 가져가면 서랍이 내려간다</summary>
        void CloseDrawerIfDraggedOut(PointerEventData e)
        {
            if (!bagOpen || bagDrawer == null) return;
            var corners = new Vector3[4];
            bagDrawer.GetWorldCorners(corners);
            var cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            float topY = RectTransformUtility.WorldToScreenPoint(cam, corners[1]).y;
            if (e.position.y > topY + 20) SetBag(false);
        }

        // ───────── 떠 있는 물건 (방금 만든 것) ─────────

        void BuildFloatingToken()
        {
            var token = UIKit.Panel(screenLayer, "FloatingItem", Color.white, 3f);
            token.raycastTarget = true;
            floatingToken = token.rectTransform;
            // 가방 버튼 오른쪽, 아래 띠 안 (장면을 가리지 않음)
            UIKit.Box(floatingToken, new Vector2(0.5f, 0), new Vector2(225, BottomBand / 2f + 12), new Vector2(136, 136));
            var o = token.gameObject.AddComponent<Outline>(); o.effectColor = UIKit.Accent; o.effectDistance = new Vector2(4, -4);
            var sh = token.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, 0.35f); sh.effectDistance = new Vector2(0, -8);
            floatingIcon = UIKit.Img(floatingToken, "Icon", Color.white);
            UIKit.Stretch(floatingIcon.rectTransform, 16, 16, 16, 16);
            floatingLabel = UIKit.Txt(floatingToken, "Label", "", 26, Color.white, TextAnchor.MiddleCenter, true);
            UIKit.Box(floatingLabel.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -24), new Vector2(300, 40));
            var lo = floatingLabel.gameObject.AddComponent<Outline>(); lo.effectColor = new Color(0, 0, 0, 0.75f); lo.effectDistance = new Vector2(2, -2);
            floatingView = token.gameObject.AddComponent<ItemSlotView>();
            floatingView.ui = this;
            floatingView.floating = true;
            floatingToken.gameObject.SetActive(false);
        }

        /// <summary>조합으로 쓸모 있는 물건이 나오면 화면에 띄운다 (설치물은 장면에 놓이므로 제외)</summary>
        void ShowFloating(ItemData item)
        {
            if (item == null || item.isFailure || item.isStructure || floatingToken == null) return;
            floatingItem = item;
            heldItem = null;
            RefreshFloating();
            if (Application.isPlaying) StartCoroutine(PunchRoutine(floatingToken, 1.15f));
        }

        void RefreshFloating()
        {
            if (floatingToken == null) return;
            bool show = floatingItem != null && Session != null && Session.Inventory.Count(floatingItem) > 0 && !Session.IsCleared;
            floatingToken.gameObject.SetActive(show);
            if (!show) { if (heldItem == floatingItem) heldItem = null; return; }
            floatingIcon.sprite = floatingItem.icon;
            floatingView.item = floatingItem;
            bool held = heldItem == floatingItem;
            floatingLabel.text = held ? "쓸 곳을 눌러요" : floatingItem.displayName;
            floatingToken.localScale = held ? Vector3.one * 1.12f : Vector3.one;
            floatingToken.GetComponent<Image>().color = held ? UIKit.Hex("FFE7B3") : Color.white;
        }

        /// <summary>떠 있는 물건을 탭: 손에 들기 / 내려놓기</summary>
        public void OnFloatingTap(ItemData item)
        {
            Sfx.Play("tap", 0.7f);
            heldItem = heldItem == item ? null : item;
            if (heldItem != null) Say(Mood.Think, $"{Josa(item.displayName, "을", "를")} 어디에 쓸까?");
            RefreshFloating();
        }

        /// <summary>손에 든 물건이 있으면 탭한 곳에 쓴다. 썼으면 true.</summary>
        bool UseHeldOnSpot(ExploreSpot spot)
        {
            if (heldItem == null) return false;
            var item = heldItem;
            heldItem = null;
            UseItemOnSpot(item, spot);
            RefreshFloating();
            return true;
        }

        bool UseHeldOnStructure(ItemData structure)
        {
            if (heldItem == null) return false;
            var item = heldItem;
            heldItem = null;
            CraftWithStructure(item, structure);
            RefreshFloating();
            return true;
        }

        void RefreshBagButton()
        {
            if (bagButtonCount == null || Session == null) return;
            bagButtonCount.text = $"{Session.Inventory.UsedSlots}/{Session.Inventory.Capacity}";
        }
    }
}

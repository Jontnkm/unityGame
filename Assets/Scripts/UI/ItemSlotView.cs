using UnityEngine;
using UnityEngine.EventSystems;

namespace Survive.UI
{
    /// <summary>
    /// 가방 칸 하나. 탭하면 조합대에 올리고, 길게 누르면 설명을 보여주고,
    /// 끌어서 조합대 칸에 놓을 수도 있다.
    /// </summary>
    public class ItemSlotView : MonoBehaviour,
        IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public ItemData item;
        public GameUI ui;
        [Tooltip("화면에 떠 있는 물건(방금 만든 것): 탭하면 손에 들기")]
        public bool floating;

        const float LongPressSeconds = 0.45f;

        float downTime;
        bool pressing;
        bool longPressed;
        bool dragging;

        public void OnPointerDown(PointerEventData e)
        {
            pressing = true;
            longPressed = false;
            dragging = false;
            downTime = Time.unscaledTime;
        }

        void Update()
        {
            if (pressing && !dragging && !longPressed && Time.unscaledTime - downTime >= LongPressSeconds)
            {
                longPressed = true;
                ui.ShowItemInfo(item);
            }
        }

        public void OnPointerUp(PointerEventData e)
        {
            bool wasTap = pressing && !dragging && !longPressed;
            pressing = false;
            if (wasTap) { if (floating) ui.OnFloatingTap(item); else ui.OnBagTap(item); }
        }

        public void OnBeginDrag(PointerEventData e)
        {
            if (longPressed) return;
            dragging = true;
            pressing = false;
            ui.BeginItemDrag(item, e);
        }

        public void OnDrag(PointerEventData e)
        {
            if (dragging) ui.MoveItemDrag(e);
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (!dragging) return;
            dragging = false;
            ui.EndItemDrag(item, e);
        }
    }
}

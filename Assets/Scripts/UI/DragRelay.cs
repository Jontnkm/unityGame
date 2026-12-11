using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Survive.UI
{
    /// <summary>
    /// 가로로 끄는 동작만 GameUI에 알려 주는 작은 도우미 (스테이지 카드 넘기기용).
    /// 자식 버튼 위에서 시작한 끌기도 여기로 올라온다. 끌기가 시작되면 버튼 클릭은 취소된다.
    /// </summary>
    public class DragRelay : MonoBehaviour, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public Action onBegin;
        /// <summary>이번 프레임에 끈 가로 거리 (캔버스 단위)</summary>
        public Action<float> onDrag;
        /// <summary>손을 뗄 때 가로 속도 (캔버스 단위/초)</summary>
        public Action<float> onEnd;

        RectTransform rt;
        Vector2 lastLocal;
        float velocity;

        void Awake() { rt = (RectTransform)transform; }

        bool ToLocal(PointerEventData e, out Vector2 p)
            => RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out p);

        public void OnInitializePotentialDrag(PointerEventData e) { e.useDragThreshold = true; }

        public void OnBeginDrag(PointerEventData e)
        {
            if (rt == null) rt = (RectTransform)transform;
            ToLocal(e, out lastLocal);
            velocity = 0;
            onBegin?.Invoke();
        }

        public void OnDrag(PointerEventData e)
        {
            if (!ToLocal(e, out var p)) return;
            float dx = p.x - lastLocal.x;
            lastLocal = p;
            float dt = Mathf.Max(Time.unscaledDeltaTime, 0.001f);
            velocity = Mathf.Lerp(velocity, dx / dt, 0.35f);
            onDrag?.Invoke(dx);
        }

        public void OnEndDrag(PointerEventData e)
        {
            onEnd?.Invoke(velocity);
        }
    }
}

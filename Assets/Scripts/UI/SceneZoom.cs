using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Survive.UI
{
    /// <summary>
    /// 탐색 장면 확대·축소·상하좌우 이동.
    /// - 한 손가락(마우스) 끌기: 이동 (손을 떼면 미끄러지듯 멈춤)
    /// - 두 손가락 벌리기/모으기: 확대·축소 (손가락 사이를 중심으로)
    /// - 마우스 휠: 확대·축소 (에디터 확인용)
    /// 장면 그림(content)의 자식인 탐색 오브젝트·설치물은 그림과 함께 움직인다.
    /// </summary>
    public class SceneZoom : MonoBehaviour, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler
    {
        public RectTransform content;
        public float minZoom = 1f;
        public float maxZoom = 2.6f;
        /// <summary>사용자가 장면을 만질 때마다 (방치 힌트 타이머용)</summary>
        public Action onInteract;

        public float Zoom { get; private set; } = 1f;

        RectTransform view;
        float aspect = 1.5f;
        Vector2 baseSize;
        Vector2 lastViewSize;
        Vector2 velocity;
        bool dragging;
        bool pinching;
        float pinchStartDist, pinchStartZoom;
        Vector2 pinchLastMid;

        // 자동 이동 (연출·안내용)
        bool hasGoal;
        Vector2 goalPos;
        float goalZoom;
        float goalSpeed = 6f;

        /// <summary>그림 비율을 받아 화면 높이에 맞춘다. 편집 모드(스냅샷)에서도 바로 배치된다.</summary>
        public void Setup(RectTransform sceneContent, float imageAspect)
        {
            view = (RectTransform)transform;
            content = sceneContent;
            aspect = imageAspect > 0 ? imageAspect : 1.5f;
            content.anchorMin = content.anchorMax = new Vector2(0.5f, 0.5f);
            content.pivot = new Vector2(0.5f, 0.5f);
            Refit(true);
        }

        void Refit(bool reset)
        {
            if (view == null || content == null) return;
            var vs = view.rect.size;
            if (vs.x <= 1 || vs.y <= 1) return;
            lastViewSize = vs;
            // 기본(최소) 배율: 세로를 꽉 채우고, 그림이 화면보다 좁으면 가로를 채운다
            baseSize = new Vector2(vs.y * aspect, vs.y);
            if (baseSize.x < vs.x) baseSize = new Vector2(vs.x, vs.x / aspect);
            content.sizeDelta = baseSize;
            if (reset) { Zoom = minZoom; content.anchoredPosition = Vector2.zero; }
            Apply(content.anchoredPosition, Zoom);
        }

        void Apply(Vector2 pos, float zoom)
        {
            Zoom = Mathf.Clamp(zoom, minZoom, maxZoom);
            content.localScale = new Vector3(Zoom, Zoom, 1f);
            content.anchoredPosition = Clamp(pos, Zoom);
        }

        Vector2 Clamp(Vector2 pos, float zoom)
        {
            var vs = view.rect.size;
            var cs = baseSize * zoom;
            float mx = Mathf.Max(0, (cs.x - vs.x) / 2f);
            float my = Mathf.Max(0, (cs.y - vs.y) / 2f);
            return new Vector2(Mathf.Clamp(pos.x, -mx, mx), Mathf.Clamp(pos.y, -my, my));
        }

        /// <summary>그림 기준 점(0~1)이 화면 가운데에 오도록 (zoom 0 이하면 배율 유지)</summary>
        public void FocusOn(Vector2 normalized, float zoom = 0f, bool instant = false, float speed = 6f)
        {
            if (view == null || content == null) return;
            float z = zoom > 0 ? Mathf.Clamp(zoom, minZoom, maxZoom) : Zoom;
            var local = new Vector2((normalized.x - 0.5f) * baseSize.x, (normalized.y - 0.5f) * baseSize.y) * z;
            var pos = Clamp(-local, z);
            if (instant || !Application.isPlaying) { hasGoal = false; Apply(pos, z); return; }
            goalPos = pos; goalZoom = z; goalSpeed = speed; hasGoal = true;
            velocity = Vector2.zero;
        }

        public bool IsMoving => hasGoal;

        /// <summary>가로 위치 0~1 (예전 스크롤 값 대신)</summary>
        public float HorizontalNormalized
        {
            get
            {
                float mx = Mathf.Max(0.0001f, (baseSize.x * Zoom - view.rect.width) / 2f);
                return Mathf.Clamp01(0.5f - content.anchoredPosition.x / (2f * mx));
            }
        }

        Vector2 ToLocal(Vector2 screen, Camera cam)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(view, screen, cam, out var p);
            // view의 가운데 기준으로 바꾼다 (content가 가운데 기준이라)
            return p - view.rect.center;
        }

        void ZoomAround(Vector2 viewLocal, float newZoom)
        {
            newZoom = Mathf.Clamp(newZoom, minZoom, maxZoom);
            var pos = content.anchoredPosition;
            var p = viewLocal;
            var next = p - (p - pos) * (newZoom / Zoom);
            Apply(next, newZoom);
        }

        // ───────── 입력 ─────────

        public void OnInitializePotentialDrag(PointerEventData e) { e.useDragThreshold = true; velocity = Vector2.zero; }

        public void OnBeginDrag(PointerEventData e)
        {
            dragging = true;
            hasGoal = false;
            onInteract?.Invoke();
        }

        public void OnDrag(PointerEventData e)
        {
            if (pinching || content == null) return;
            var cam = e.pressEventCamera;
            var now = ToLocal(e.position, cam);
            var prev = ToLocal(e.position - e.delta, cam);
            var d = now - prev;
            Apply(content.anchoredPosition + d, Zoom);
            float dt = Mathf.Max(Time.unscaledDeltaTime, 0.001f);
            velocity = Vector2.Lerp(velocity, d / dt, 0.4f);
        }

        public void OnEndDrag(PointerEventData e)
        {
            dragging = false;
            if (pinching) velocity = Vector2.zero;
        }

        public void OnScroll(PointerEventData e)
        {
            if (content == null) return;
            hasGoal = false;
            float f = e.scrollDelta.y > 0 ? 1.12f : e.scrollDelta.y < 0 ? 1f / 1.12f : 1f;
            ZoomAround(ToLocal(e.position, e.enterEventCamera), Zoom * f);
            onInteract?.Invoke();
        }

        Camera CanvasCamera()
        {
            var c = GetComponentInParent<Canvas>();
            if (c == null) return null;
            c = c.rootCanvas;
            return c.renderMode == RenderMode.ScreenSpaceOverlay ? null : c.worldCamera;
        }

        void Update()
        {
            if (content == null || view == null) return;
            if ((view.rect.size - lastViewSize).sqrMagnitude > 1f) Refit(false);

            // 두 손가락 (터치 화면)
            var ts = Touchscreen.current;
            int pressed = 0;
            Vector2 a = default, b = default;
            if (ts != null)
            {
                foreach (var t in ts.touches)
                {
                    if (!t.press.isPressed) continue;
                    if (pressed == 0) a = t.position.ReadValue(); else if (pressed == 1) b = t.position.ReadValue();
                    pressed++;
                }
            }
            var cam = CanvasCamera();
            if (pressed >= 2)
            {
                float dist = Vector2.Distance(a, b);
                var mid = ToLocal((a + b) / 2f, cam);
                if (!pinching)
                {
                    bool inside = RectTransformUtility.RectangleContainsScreenPoint(view, a, cam) && RectTransformUtility.RectangleContainsScreenPoint(view, b, cam);
                    if (inside && dist > 10f)
                    {
                        pinching = true; hasGoal = false; velocity = Vector2.zero;
                        pinchStartDist = dist; pinchStartZoom = Zoom; pinchLastMid = mid;
                        onInteract?.Invoke();
                    }
                }
                else
                {
                    // 손가락 가운데를 따라 이동 + 벌린 만큼 확대
                    Apply(content.anchoredPosition + (mid - pinchLastMid), Zoom);
                    ZoomAround(mid, pinchStartZoom * dist / Mathf.Max(1f, pinchStartDist));
                    pinchLastMid = mid;
                }
                return;
            }
            if (pinching && pressed == 0) pinching = false;
            if (pinching) return;

            if (hasGoal)
            {
                float k = 1f - Mathf.Exp(-goalSpeed * Time.unscaledDeltaTime);
                float z = Mathf.Lerp(Zoom, goalZoom, k);
                Apply(Vector2.Lerp(content.anchoredPosition, goalPos, k), z);
                if ((content.anchoredPosition - goalPos).sqrMagnitude < 1f && Mathf.Abs(Zoom - goalZoom) < 0.002f)
                {
                    Apply(goalPos, goalZoom);
                    hasGoal = false;
                }
                return;
            }

            if (!dragging && velocity.sqrMagnitude > 1f)
            {
                Apply(content.anchoredPosition + velocity * Time.unscaledDeltaTime, Zoom);
                velocity *= Mathf.Pow(0.06f, Time.unscaledDeltaTime);
            }
        }
    }
}

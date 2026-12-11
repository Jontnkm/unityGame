using System;
using UnityEngine;
using UnityEngine.UI;

namespace Survive.UI
{
    /// <summary>
    /// 코드로 화면을 만들 때 쓰는 도우미 모음.
    /// 기준 해상도는 1080 x 1920 (세로).
    /// </summary>
    public static class UIKit
    {
        public static Font Regular;
        public static Font Bold;

        public static readonly Color Ink = Hex("1F1F1E");
        public static readonly Color Sub = Hex("44443F"); // 글씨가 흐려 보이지 않게 조금 진하게
        public static readonly Color Paper = Hex("FBFAF7");
        public static readonly Color Line = Hex("D6D6D2");
        public static readonly Color Accent = Hex("E8833A");
        public static readonly Color Dark = Hex("2B2B29");
        public static readonly Color Night = Hex("26215C");
        public static readonly Color NightSub = Hex("AFA9EC");
        public static readonly Color Cream = Hex("F1E3C4");
        public static readonly Color Dim = new Color(0f, 0f, 0f, 0.55f);

        public static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var c);
            return c;
        }

        // ───────── 기본 노드 ─────────

        public static RectTransform Node(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5; // UI
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        /// <summary>부모를 꽉 채우기 (여백: 왼, 아래, 오른, 위)</summary>
        public static RectTransform Stretch(RectTransform rt, float left = 0, float bottom = 0, float right = 0, float top = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
            return rt;
        }

        /// <summary>위에서부터 top만큼 내려온 곳에 높이 height인 가로 띠</summary>
        public static RectTransform Top(RectTransform rt, float top, float height, float side = 0)
        {
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.offsetMin = new Vector2(side, -top - height);
            rt.offsetMax = new Vector2(-side, -top);
            return rt;
        }

        /// <summary>아래에서부터 bottom만큼 올라간 곳에 높이 height인 가로 띠</summary>
        public static RectTransform Bottom(RectTransform rt, float bottom, float height, float side = 0)
        {
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(0.5f, 0);
            rt.offsetMin = new Vector2(side, bottom);
            rt.offsetMax = new Vector2(-side, bottom + height);
            return rt;
        }

        /// <summary>기준점(anchor) 하나에 고정된 상자</summary>
        public static RectTransform Box(RectTransform rt, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = position;
            rt.sizeDelta = size;
            return rt;
        }

        // ───────── 그래픽 ─────────

        public static Image Img(Transform parent, string name, Color color, Sprite sprite = null)
        {
            var rt = Node(parent, name);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            if (sprite != null)
            {
                img.sprite = sprite;
                img.preserveAspect = true;
            }
            img.raycastTarget = false;
            return img;
        }

        /// <summary>둥근 모서리 패널</summary>
        public static Image Panel(Transform parent, string name, Color color, float radiusScale = 1f)
        {
            var img = Img(parent, name, color);
            img.sprite = RoundSprite;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 1f / Mathf.Max(0.1f, radiusScale);
            return img;
        }

        public static Text Txt(Transform parent, string name, string text, int size, Color color,
            TextAnchor align = TextAnchor.MiddleLeft, bool bold = false)
        {
            var rt = Node(parent, name);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = bold && Bold != null ? Bold : Regular;
            // 굵은 글꼴 파일이 따로 없으면(고운돋움) 굵게 설정으로 두께를 준다
            if (bold && (Bold == null || Bold == Regular)) t.fontStyle = FontStyle.Bold;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.lineSpacing = 1.15f;
            t.supportRichText = true;
            t.raycastTarget = false;
            return t;
        }

        public static Button Btn(Transform parent, string name, string label, Action onClick,
            Color background, Color foreground, int fontSize = 40)
        {
            var img = Panel(parent, name, background, 1.4f);
            img.raycastTarget = true;
            var b = img.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            if (onClick != null) b.onClick.AddListener(() => onClick());
            var t = Txt(img.transform, "Label", label, fontSize, foreground, TextAnchor.MiddleCenter, true);
            Stretch(t.rectTransform, 16, 0, 16, 0);
            return b;
        }

        public static void SetLabel(Button b, string label)
        {
            var t = b.GetComponentInChildren<Text>();
            if (t != null) t.text = label;
        }

        /// <summary>플레이 중이면 Destroy, 편집 중(스냅샷 도구)이면 DestroyImmediate</summary>
        public static void Kill(GameObject go)
        {
            if (go == null) return;
            if (Application.isPlaying) UnityEngine.Object.Destroy(go);
            else UnityEngine.Object.DestroyImmediate(go);
        }

        public static void ClearChildren(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--)
            {
                var child = t.GetChild(i).gameObject;
                if (Application.isPlaying)
                {
                    child.SetActive(false);
                    UnityEngine.Object.Destroy(child);
                }
                else UnityEngine.Object.DestroyImmediate(child);
            }
        }

        // ───────── 둥근 모서리 스프라이트 (코드로 생성) ─────────

        static Sprite roundSprite;
        public static Sprite RoundSprite
        {
            get
            {
                if (roundSprite == null) roundSprite = MakeRound(96, 36);
                return roundSprite;
            }
        }

        static Sprite MakeRound(int size, int radius)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float cx = Mathf.Clamp(x + 0.5f, radius, size - radius);
                    float cy = Mathf.Clamp(y + 0.5f, radius, size - radius);
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                    float a = Mathf.Clamp01(radius - d + 0.5f);
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            }
            tex.SetPixels32(pixels);
            tex.Apply();
            tex.hideFlags = HideFlags.HideAndDontSave;
            var sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
            sprite.hideFlags = HideFlags.HideAndDontSave;
            return sprite;
        }
    }
}

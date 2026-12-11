using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Survive.UI
{
    /// <summary>
    /// 운수 리액션 캠: 상황 카드 오른쪽 끝에 크로마키한 듯 오려낸 운수 상반신이 나오고,
    /// 상황에 맞춰 표정이 바뀌며 말풍선으로 한마디씩 한다. 플레이 영역은 가리지 않는다.
    /// </summary>
    public partial class GameUI
    {
        Image camFace;
        RectTransform camRoot;
        RectTransform bubble;
        Text bubbleText;
        Coroutine bubbleRoutine;
        Coroutine faceRoutine;
        Mood baseMood = Mood.Neutral;
        float lastSayTime = -10f;

        const float CamSize = 180f;

        /// <summary>상황 카드(위에서 130~310)의 오른쪽 끝에 리액션 캠을 만든다</summary>
        void BuildReactionCam()
        {
            camRoot = UIKit.Node(screenLayer, "ReactionCam");
            // 오른쪽 위 기준, 카드 아래 끝(위에서 310)에 발을 딛고 카드 위로 살짝 솟게
            camRoot.anchorMin = camRoot.anchorMax = new Vector2(1, 1);
            // 위 띠 오른쪽 안에 쏙 들어간다 (장면을 가리지 않음)
            camRoot.pivot = new Vector2(1, 1);
            camRoot.sizeDelta = new Vector2(CamSize, CamSize);
            camRoot.anchoredPosition = new Vector2(-24, -(TopBand - CamSize) / 2f);

            camFace = UIKit.Img(camRoot, "Face", Color.white, content.Face(Mood.Neutral));
            camFace.preserveAspect = true;
            camFace.raycastTarget = true;
            UIKit.Stretch(camFace.rectTransform);
            var tap = camFace.gameObject.AddComponent<Button>();
            tap.transition = Selectable.Transition.None;
            tap.onClick.AddListener(OnCamTap);
            camRoot.gameObject.SetActive(content.Face(Mood.Neutral) != null);

            // 말풍선: 운수 왼쪽, 상황 카드 위에 잠깐 떴다 사라짐
            var b = UIKit.Panel(screenLayer, "Bubble", Color.white, 1.2f);
            b.raycastTarget = false;
            bubble = b.rectTransform;
            bubble.anchorMin = bubble.anchorMax = new Vector2(1, 1);
            // 말풍선: 운수 바로 아래(위 띠 밑)에 잠깐 떴다 사라짐. 터치는 통과한다.
            bubble.pivot = new Vector2(1, 1);
            bubble.anchoredPosition = new Vector2(-24, -(TopBand + 14));
            bubble.sizeDelta = new Vector2(660, 130);
            var shadow = b.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0, 0, 0, 0.25f);
            shadow.effectDistance = new Vector2(0, -4);

            var tail = UIKit.Img(bubble, "Tail", Color.white);
            tail.raycastTarget = false;
            UIKit.Box(tail.rectTransform, new Vector2(1, 1), new Vector2(-CamSize / 2f + 10, -2), new Vector2(34, 34));
            tail.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);

            bubbleText = UIKit.Txt(bubble, "Text", "", 34, UIKit.Ink, TextAnchor.MiddleLeft, true);
            bubbleText.raycastTarget = false;
            UIKit.Stretch(bubbleText.rectTransform, 30, 10, 30, 10);
            bubble.gameObject.SetActive(false);
        }

        /// <summary>표정만 바꾼다</summary>
        void SetMood(Mood mood)
        {
            if (camFace == null) return;
            var face = content.Face(mood);
            if (face != null) camFace.sprite = face;
            if (Application.isPlaying)
            {
                if (faceRoutine != null) StopCoroutine(faceRoutine);
                faceRoutine = StartCoroutine(FaceBounce());
            }
        }

        /// <summary>표정을 바꾸고 말풍선으로 한마디</summary>
        void Say(Mood mood, string line)
        {
            if (bubble == null || string.IsNullOrEmpty(line)) return;
            SetMood(mood);
            // 팝업이 떠 있으면 말풍선이 팝업 뒤로 비쳐 보이므로, 닫힐 때까지 미뤄 둔다
            if (popupShown && Application.isPlaying) { pendingSay = line; pendingMood = mood; return; }
            lastSayTime = Time.unscaledTime;
            bubbleText.text = line;
            // 글 길이에 맞춰 말풍선 높이 조절 (두 줄까지)
            float w = 660f;
            bubble.sizeDelta = new Vector2(w, line.Length > 17 ? 150f : 104f);
            // 상황 설명이 펼쳐져 있으면 그 아래에 띄운다
            bool detail = situationDetail != null && situationDetail.gameObject.activeSelf;
            bubble.anchoredPosition = new Vector2(-24, -(TopBand + 14 + (detail ? 170f : 0f)));
            bubble.gameObject.SetActive(true);
            if (!Application.isPlaying) return;
            if (bubbleRoutine != null) StopCoroutine(bubbleRoutine);
            bubbleRoutine = StartCoroutine(BubbleRoutine(Mathf.Clamp(1.6f + line.Length * 0.06f, 2.2f, 4.2f)));
        }

        string pendingSay;
        Mood pendingMood;

        /// <summary>말풍선을 바로 숨긴다 (팝업이 뜰 때)</summary>
        void HideBubble()
        {
            if (bubble == null) return;
            if (bubbleRoutine != null) { StopCoroutine(bubbleRoutine); bubbleRoutine = null; }
            bubble.gameObject.SetActive(false);
            bubble.localScale = Vector3.one;
        }

        /// <summary>팝업이 닫히면 미뤄 둔 한마디를 꺼낸다</summary>
        void FlushPendingSay()
        {
            if (pendingSay == null) return;
            var line = pendingSay; pendingSay = null;
            Say(pendingMood, line);
        }

        IEnumerator BubbleRoutine(float hold)
        {
            // 톡 튀어나오기
            for (float t = 0; t < 0.18f; t += Time.unscaledDeltaTime)
            {
                float k = t / 0.18f;
                bubble.localScale = Vector3.one * (k < 0.7f ? Mathf.Lerp(0.6f, 1.08f, k / 0.7f) : Mathf.Lerp(1.08f, 1f, (k - 0.7f) / 0.3f));
                yield return null;
            }
            bubble.localScale = Vector3.one;
            yield return new WaitForSecondsRealtime(hold);
            for (float t = 0; t < 0.15f; t += Time.unscaledDeltaTime)
            {
                bubble.localScale = Vector3.one * Mathf.Lerp(1f, 0.7f, t / 0.15f);
                yield return null;
            }
            bubble.gameObject.SetActive(false);
            bubble.localScale = Vector3.one;
            SetMood(baseMood);
        }

        IEnumerator FaceBounce()
        {
            var r = camFace.rectTransform;
            for (float t = 0; t < 0.25f; t += Time.unscaledDeltaTime)
            {
                float k = t / 0.25f;
                float s = 1f + 0.08f * Mathf.Sin(k * Mathf.PI) ;
                r.localScale = new Vector3(2f - s, s, 1f);
                yield return null;
            }
            r.localScale = Vector3.one;
        }

        void OnCamTap()
        {
            Sfx.Play("tap", 0.6f);
            if (Session == null) return;
            Say(Mood.Annoyed, Pick("왜 찔러요.", "지금 바빠요.", "생존 중입니다. 말 걸지 마세요.", "...배고프다."));
        }

        // ───────── 상황별 대사 ─────────

        static string Pick(params string[] lines) => lines[Random.Range(0, lines.Length)];

        /// <summary>받침에 따라 을/를, 이/가 등을 붙인다</summary>
        static string Josa(string word, string withBatchim, string withoutBatchim)
        {
            if (string.IsNullOrEmpty(word)) return word;
            char last = word[word.Length - 1];
            if (last < 0xAC00 || last > 0xD7A3) return word + withoutBatchim;
            bool batchim = (last - 0xAC00) % 28 != 0;
            return word + (batchim ? withBatchim : withoutBatchim);
        }

        void ReactFound(ItemData item)
        {
            string n = item.displayName;
            Say(Mood.Happy, Pick($"{Josa(n, "을", "를")} 찾았다!", $"오, {n}! 쓸만한데?", $"{n} 득템!", $"이게 왜 여기 있지? 아무튼 {n}!"));
        }

        void ReactProgress()
        {
            if (Time.unscaledTime - lastSayTime < 1.5f) { SetMood(Mood.Think); return; }
            Say(Mood.Think, Pick("조금만 더...", "뭔가 걸리는데?", "끙차...", "손톱 다 나가겠네."));
        }

        void ReactCrafted(ItemData item, bool firstTime)
        {
            if (item == null) return;
            string n = item.displayName;
            if (!item.isFailure)
            {
                Sfx.Play("craft_ok");
                Say(Mood.Proud, firstTime ? Pick($"오오, {n}! 이런 게 되네?", $"{n} 완성! 나 천재 아냐?") : $"{n} 완성!");
                return;
            }
            Sfx.Play("craft_fail");
            if (Session != null && item == Session.Stage.recipeBook.genericFailure)
            {
                Say(Mood.Think, Pick("이건... 뭐지?", "내가 뭘 만든 거지...", "정체를 알 수 없다."));
                return;
            }
            Say(Random.value < 0.5f ? Mood.Cry : Mood.Annoyed, $"{n}... {item.description}");
        }

        void ReactCleared() => Say(Mood.Happy, Pick("해냈다!!", "살았다...!", "역시 나야!"));
        void ReactStuck() => Say(Mood.Cry, Pick("재료가... 모자라...", "망했다...", "이게 아닌데..."));
        void ReactIdle() => Say(Mood.Think, Pick("어디부터 뒤져볼까...", "저기 뭔가 반짝인 것 같은데?", "가만히 있으면 아무 일도 안 일어나..."));
    }
}

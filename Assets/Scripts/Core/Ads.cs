using System;
using UnityEngine;

namespace Survive
{
    /// <summary>
    /// 광고 자리. 지금은 광고 없이 바로 보상을 준다.
    /// 나중에 AdMob을 붙일 때 이 클래스 안만 바꾸면 게임 코드는 그대로 둘 수 있다.
    /// </summary>
    public static class Ads
    {
        public static void ShowRewarded(string placement, Action onRewarded)
        {
            Debug.Log($"[광고 자리: {placement}] 보상형 광고를 다 본 것으로 처리합니다.");
            onRewarded?.Invoke();
        }
    }
}

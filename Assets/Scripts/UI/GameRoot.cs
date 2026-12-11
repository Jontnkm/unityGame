using UnityEngine;

namespace Survive.UI
{
    /// <summary>
    /// 게임 씬의 시작점. GameContent 하나만 연결하면 화면은 GameUI가 코드로 만든다.
    /// </summary>
    public class GameRoot : MonoBehaviour
    {
        public GameContent content;

        void Start()
        {
            Application.targetFrameRate = 60;
            if (content == null)
            {
                Debug.LogError("GameRoot에 GameContent가 연결되지 않았어요. 메뉴 Survive → 챕터 1 데이터 만들기를 실행하세요.");
                return;
            }
            var ui = gameObject.AddComponent<GameUI>();
            ui.Init(content);
            ui.ShowTitle();
        }
    }
}

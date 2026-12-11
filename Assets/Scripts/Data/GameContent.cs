using System.Collections.Generic;
using UnityEngine;

namespace Survive
{
    [System.Serializable]
    public class Cut
    {
        public Sprite image;
        [TextArea] public string text;

        public Cut() { }
        public Cut(Sprite image, string text) { this.image = image; this.text = text; }
    }

    /// <summary>운수 표정 (말풍선과 함께 바뀜)</summary>
    public enum Mood { Neutral, Happy, Proud, Shock, Cry, Annoyed, Think, Cold }

    [System.Serializable]
    public class NamedSound
    {
        public string name;
        public AudioClip clip;
    }

    /// <summary>
    /// 게임 전체 콘텐츠 묶음: 폰트, 스테이지 순서, 프롤로그와 엔딩 컷.
    /// 게임 씬의 GameRoot가 이 에셋 하나만 참조한다.
    /// </summary>
    [CreateAssetMenu(menuName = "Survive/Game Content", fileName = "GameContent")]
    public class GameContent : ScriptableObject
    {
        public string gameTitle = "생존일지";
        public Font regularFont;
        public Font boldFont;
        public List<StageData> stages = new List<StageData>();
        public List<Cut> prologue = new List<Cut>();
        public List<Cut> ending = new List<Cut>();
        [Tooltip("타이틀 화면 그림")]
        public Sprite titleArt;

        [Header("로딩 화면")]
        public Sprite loadingArt;
        public Sprite loadBarFrame;
        public Sprite loadBarFill;
        public Sprite loadBarStripes;

        [Header("운수 표정 (Mood 순서: 보통, 활짝, 뿌듯, 놀람, 울음, 짜증, 고민, 덜덜)")]
        public List<Sprite> unsuFaces = new List<Sprite>();

        [Header("UI 아이콘")]
        public Sprite ratingOn;
        public Sprite ratingOff;
        public Sprite lockClosed;
        public Sprite lockBroken;
        public Sprite iconMenu;
        public Sprite iconHome;
        public Sprite iconBook;
        public Sprite iconSound;
        public Sprite iconGold;
        public Sprite iconAd;
        public Sprite iconHint;
        public Sprite iconRetry;
        public Sprite heartFull;
        public Sprite iconBag;
        public Sprite heartEmpty;

        [Header("소리")]
        [Tooltip("섬(스테이지) 배경음")]
        public AudioClip music;
        [Tooltip("첫 로딩 화면 배경음")]
        public AudioClip musicTitle;
        [Tooltip("챕터·스테이지 선택 화면 배경음 (웅장·긴장)")]
        public AudioClip musicMap;
        public List<NamedSound> sounds = new List<NamedSound>();

        public Sprite Face(Mood m)
        {
            int i = (int)m;
            if (unsuFaces != null && i < unsuFaces.Count && unsuFaces[i] != null) return unsuFaces[i];
            return unsuFaces != null && unsuFaces.Count > 0 ? unsuFaces[0] : null;
        }
    }
}

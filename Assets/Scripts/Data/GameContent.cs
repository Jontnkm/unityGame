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

    /// <summary>챕터 하나: 이름, 포스터, 스테이지, 오프닝·엔딩 컷</summary>
    [System.Serializable]
    public class ChapterContent
    {
        public string name;
        public string tagline;
        public Sprite poster;
        [Tooltip("챕터 1 스테이지 (예전 코드·테스트 호환용. chapters[0].stages와 같다)")]
        public List<StageData> stages = new List<StageData>();
        [Tooltip("챕터 순서대로")]
        public List<ChapterContent> chapters = new List<ChapterContent>();
        [Tooltip("챕터에 처음 들어갈 때 보는 컷 (챕터 1은 프롤로그)")]
        public List<Cut> opening = new List<Cut>();
        public List<Cut> ending = new List<Cut>();
        [Tooltip("스테이지 배경음 (비우면 기본 배경음)")]
        public AudioClip music;
        [TextArea] public string credits;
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
        [Tooltip("챕터 1 스테이지 (예전 코드·테스트 호환용. chapters[0].stages와 같다)")]
        public List<StageData> stages = new List<StageData>();
        [Tooltip("챕터 순서대로")]
        public List<ChapterContent> chapters = new List<ChapterContent>();
        public List<Cut> prologue = new List<Cut>();
        public List<Cut> ending = new List<Cut>();
        [Tooltip("타이틀 화면 그림")]
        public Sprite titleArt;

        [Tooltip("챕터 선택 화면의 영화 포스터 (챕터 순서대로)")]
        public List<Sprite> chapterPosters = new List<Sprite>();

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

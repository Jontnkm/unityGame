using System.Collections.Generic;
using UnityEngine;

namespace Survive
{
    [System.Serializable]
    public class ItemStack
    {
        public ItemData item;
        public int count = 1;

        public ItemStack() { }
        public ItemStack(ItemData item, int count) { this.item = item; this.count = count; }
    }

    public enum SpotFx
    {
        Sand,    // 모래가 흩날림
        Leaves,  // 잎이 떨어짐
        Wood,    // 나무 부스러기
        Water,   // 물방울
        Stone    // 돌가루
    }

    public enum SpotAction
    {
        Search,   // 뒤지기: 탭 한 번에 하나씩 나온다
        Dig,      // 파기/쫓아내기: 여러 번 탭해야 하나가 나온다
        UseTool   // 도구 쓰기: 가방의 도구를 끌어다 놓아야 나온다
    }

    /// <summary>탐색 오브젝트에 물건을 가져가면 다른 물건으로 바뀜 (빈 병 → 바닷물 병, 야자잎 → 젖은 야자잎)</summary>
    [System.Serializable]
    public class ItemTransform
    {
        public ItemData input;
        public ItemData output;
        [Tooltip("바뀔 때 운수 한마디")]
        public string line;
        [Tooltip("되돌리기용 (병 비우기 등). 힌트 경로 계산에서는 빼고 생각한다")]
        public bool undo;

        // ── 코드에서만 쓰는 값 (경로 계산용, 저장 안 됨) ──
        /// <summary>도구 오브젝트용: 이 표식이 있어야 쓸 수 있고, 쓰면 표식이 사라진다 (한 번만)</summary>
        [System.NonSerialized] public ItemData token;
        /// <summary>도구 오브젝트용: 도구는 남고 이 물건들이 나온다</summary>
        [System.NonSerialized] public System.Collections.Generic.List<ItemData> outputs;
        public bool IsToolUse => token != null;
    }

    /// <summary>설치물(모닥불 등)이 만들어지면 탐색 장면에 놓이는 자리</summary>
    [System.Serializable]
    public class StructurePlace
    {
        public ItemData item;
        public Vector2 position = new Vector2(0.3f, 0.15f);
        public Vector2 size = new Vector2(0.15f, 0.22f);
        [Tooltip("이 개수 이상 가지고 있을 때 보인다 (S 두 개 중 두 번째 자리 = 2)")]
        public int minCount = 1;
    }

    /// <summary>
    /// 탐색 장소의 조사할 수 있는 오브젝트 하나 (덤불, 모래더미, 야자수, 난파 잔해 등).
    /// </summary>
    [System.Serializable]
    public class ExploreSpot
    {
        public string id;
        [Tooltip("화면에 보이는 이름 (예: 덤불)")]
        public string label;
        [Tooltip("배경 기준 중심 위치 (0~1, 왼쪽 아래가 0,0)")]
        public Vector2 position = new Vector2(0.5f, 0.3f);
        [Tooltip("배경 기준 크기 (0~1)")]
        public Vector2 size = new Vector2(0.18f, 0.22f);
        public SpotAction action = SpotAction.Search;
        [Tooltip("파기: 하나가 나올 때까지 필요한 탭 수")]
        public int tapsPerFind = 1;
        [Tooltip("도구 쓰기: 필요한 도구 (쓰고 나도 사라지지 않음)")]
        public ItemData requiredTool;
        [Tooltip("물건을 가져가면 바뀌는 것들 (몇 번이든 가능)")]
        public List<ItemTransform> transforms = new List<ItemTransform>();
        [Tooltip("누를 때 튀는 효과")]
        public SpotFx fx = SpotFx.Sand;
        [Tooltip("다 찾고 나면 그림에서 사라짐 (배경의 '지운 버전'을 그 자리에 덮음)")]
        public bool removeOnEmpty;
        [Tooltip("사라질 때 덮을 영역 (배경 기준 0~1: x=왼쪽, y=아래, z=오른쪽, w=위)")]
        public Vector4 removeRect;
        [Tooltip("꽝: 아무것도 안 나오고 운수 한마디(emptyMessage)만. 장면을 오밀조밀하게 만드는 미끼 오브젝트")]
        public bool decoy;
        [Tooltip("조사할 때마다 순서대로 나오는 물건")]
        public List<ItemData> finds = new List<ItemData>();
        [Tooltip("도구 없이 탭했을 때 나오는 단서")]
        [TextArea] public string lockedMessage;
        [Tooltip("파는 중에 나오는 문구")]
        public string progressMessage = "조금만 더...";
        [Tooltip("다 찾고 난 뒤 문구")]
        public string emptyMessage = "더 이상 아무것도 없네.";
    }

    /// <summary>
    /// 스테이지(상황) 하나의 데이터. 콘티의 "플레이 데이터" 표와 1:1로 대응.
    /// </summary>
    [CreateAssetMenu(menuName = "Survive/Stage", fileName = "Stage_")]
    public class StageData : ScriptableObject
    {
        [Header("상황")]
        public string stageId = "1-1";
        public string situationTitle;
        [TextArea] public string situationText;

        [Header("운수 첫마디")]
        public Mood introMood = Mood.Neutral;
        public string introLine;
        [Tooltip("시작 연출: 이 물건을 끼룩이가 낚아채 introStealSpot으로 날아간다 (비우면 연출 없음)")]
        public ItemData introStealItem;
        public string introStealSpot;

        [Header("단서와 마무리")]
        [Tooltip("생존수첩 낙서 (힌트)")]
        [TextArea] public string notebookHint;
        [Tooltip("해결 후 운수가 쓰는 일지 한 줄")]
        [TextArea] public string journalEntry;

        [Header("플레이 데이터")]
        public int bagCapacity = 10;
        [Tooltip("시작할 때 가방에 있는 물건 (설치물 포함)")]
        public List<ItemStack> startItems = new List<ItemStack>();
        [Tooltip("이 물건들이 다 모이면 목표 완성 (예: S 두 개 + O 하나 = SOS). 비우면 목표 물건을 직접 만들어야 함")]
        public List<ItemStack> goalParts = new List<ItemStack>();
        [Tooltip("탐색 장소의 조사할 수 있는 오브젝트")]
        public List<ExploreSpot> spots = new List<ExploreSpot>();
        [Tooltip("설치물이 놓이는 자리 (재료를 끌어다 놓아 조합)")]
        public List<StructurePlace> structurePlaces = new List<StructurePlace>();
        [Tooltip("이걸 만들면 상황 해결")]
        public ItemData goal;
        public RecipeBook recipeBook;

        [Header("보상")]
        public int goldReward = 50;

        [Header("그림")]
        [Tooltip("탐색 화면 배경")]
        public Sprite background;
        [Tooltip("잠긴 스테이지 카드에 보일 흐린 썸네일")]
        public Sprite lockedThumb;
        [Tooltip("가져가는 물건을 지운 배경 (다 찾은 자리에 덮어 씀)")]
        public Sprite cleanBackground;
        [Tooltip("해결 화면에 나오는 장면")]
        public Sprite solvedImage;
    }
}

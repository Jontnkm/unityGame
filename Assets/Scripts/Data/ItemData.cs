using UnityEngine;

namespace Survive
{
    /// <summary>
    /// 게임에 등장하는 물건 하나. (나뭇가지, 모닥불, 실패작 등)
    /// </summary>
    [CreateAssetMenu(menuName = "Survive/Item", fileName = "Item_")]
    public class ItemData : ScriptableObject
    {
        [Tooltip("코드에서 구분하는 영어 ID (예: branch)")]
        public string id;

        [Tooltip("화면에 보이는 이름 (예: 나뭇가지)")]
        public string displayName;

        [Tooltip("길게 눌렀을 때 나오는 설명. 레시피 단서 역할")]
        [TextArea] public string description;

        public Sprite icon;

        [Tooltip("설치물: 조합에 써도 사라지지 않고 가방 칸도 차지하지 않음 (모닥불, 오두막)")]
        public bool isStructure;

        [Tooltip("실패작: 생존수첩의 실패작 탭에 기록됨")]
        public bool isFailure;

        [Tooltip("도구: 탐색 오브젝트에 끌어다 놓아 쓰는 물건 (써도 사라지지 않음)")]
        public bool isTool;
    }
}

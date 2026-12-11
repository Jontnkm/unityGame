using UnityEngine;

namespace Survive
{
    /// <summary>
    /// 조합법 하나: 재료 A + 재료 B = 결과. 재료 순서는 상관없음.
    /// 결과가 실패작(isFailure)이면 "알려진 실패 조합"이 된다.
    /// </summary>
    [CreateAssetMenu(menuName = "Survive/Recipe", fileName = "Recipe_")]
    public class RecipeData : ScriptableObject
    {
        public ItemData a;
        public ItemData b;
        public ItemData result;

        public bool Matches(ItemData x, ItemData y)
        {
            return (a == x && b == y) || (a == y && b == x);
        }
    }
}

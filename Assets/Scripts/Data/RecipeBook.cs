using System.Collections.Generic;
using UnityEngine;

namespace Survive
{
    /// <summary>
    /// 챕터 전체의 조합표. 스테이지들이 이 하나를 같이 쓴다.
    /// </summary>
    [CreateAssetMenu(menuName = "Survive/Recipe Book", fileName = "RecipeBook_")]
    public class RecipeBook : ScriptableObject
    {
        public List<RecipeData> recipes = new List<RecipeData>();

        [Tooltip("조합표에 없는 조합을 했을 때 나오는 실패작. 비워두면 '아무 일도 일어나지 않음'(재료 안 사라짐)")]
        public ItemData genericFailure;

        public RecipeData Find(ItemData x, ItemData y)
        {
            foreach (var r in recipes)
            {
                if (r != null && r.Matches(x, y)) return r;
            }
            return null;
        }
    }
}

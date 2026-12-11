namespace Survive
{
    public enum CraftOutcome
    {
        Success,      // 조합 성공 → 결과 아이템 획득
        FailureItem,  // 실패작이 나옴 (재료는 사라짐)
        NoReaction,   // 아무 일도 없음 (재료 안 사라짐)
        MissingItem   // 재료가 부족함
    }

    public struct CraftResult
    {
        public CraftOutcome outcome;
        public ItemData result;
    }

    /// <summary>
    /// 조합 판정. 처음에 이야기했던 if / else 구조를 조합표 데이터로 바꾼 것.
    /// </summary>
    public static class Crafting
    {
        public static bool HasIngredients(Inventory inv, ItemData a, ItemData b)
        {
            if (a == null || b == null) return false;
            if (a == b)
            {
                // 같은 물건 두 개를 합칠 때: 설치물은 1개면 충분, 일반 물건은 2개 필요
                return inv.Count(a) >= (a.isStructure ? 1 : 2);
            }
            return inv.Count(a) >= 1 && inv.Count(b) >= 1;
        }

        public static CraftResult Craft(Inventory inv, RecipeBook book, ItemData a, ItemData b)
        {
            if (!HasIngredients(inv, a, b))
            {
                return new CraftResult { outcome = CraftOutcome.MissingItem };
            }

            var recipe = book.Find(a, b);
            // 같은 물건 두 개, 설치물끼리처럼 무의미한 조합은 재료를 쓰지 않고 아무 일도 없다
            if (recipe == null && (a == b || (a.isStructure && b.isStructure)))
                return new CraftResult { outcome = CraftOutcome.NoReaction };
            ItemData result = recipe != null ? recipe.result : book.genericFailure;

            if (result == null)
            {
                return new CraftResult { outcome = CraftOutcome.NoReaction };
            }

            Consume(inv, a);
            Consume(inv, b);
            inv.ForceAdd(result);

            return new CraftResult
            {
                outcome = result.isFailure ? CraftOutcome.FailureItem : CraftOutcome.Success,
                result = result
            };
        }

        static void Consume(Inventory inv, ItemData item)
        {
            if (!item.isStructure) inv.Remove(item);
        }
    }
}

using System.Collections.Generic;
using System.Linq;

namespace Survive
{
    /// <summary>정답 경로의 한 단계: 조합 하나, 또는 탐색 오브젝트에 물건 가져가기 하나</summary>
    public class PlanStep
    {
        public RecipeData recipe;     // 조합 단계
        public ItemTransform change;  // 가져가기 단계 (빈 병 → 웅덩이)
        public ExploreSpot spot;      // 가져갈 곳

        public bool IsCraft => recipe != null;
        public ItemData Result => recipe != null ? recipe.result : change?.output;
    }

    /// <summary>
    /// "아직 목표를 만들 수 있는가?"를 판단한다.
    /// 지금 가진 재료 + 아직 안 주운 물자로, 성공 레시피(+ 탐색 오브젝트에서 바꾸기)만 써서 목표에 도달할 수 있는지 탐색.
    /// 스테이지마다 실패 조건을 따로 적지 않아도 자동으로 판정된다.
    /// </summary>
    public static class GoalSolver
    {
        public static bool CanReach(Dictionary<ItemData, int> available, ItemData goal, RecipeBook book, int maxDepth = 8)
            => CanReach(available, goal, book, null, maxDepth);

        /// <summary>목표가 '부품 모으기'(SOS)일 때의 부품 목록. 계산하는 동안만 쓴다.</summary>
        static List<ItemStack> parts;

        static bool Done(Dictionary<ItemData, int> s, ItemData goal)
        {
            if (Get(s, goal) > 0) return true;
            if (parts == null || parts.Count == 0) return false;
            foreach (var p in parts) if (p.item == null || Get(s, p.item) < p.count) return false;
            return true;
        }

        public static bool CanReach(Dictionary<ItemData, int> available, ItemData goal, RecipeBook book,
                                    List<(ItemTransform change, ExploreSpot spot)> changes, int maxDepth = 9, List<ItemStack> goalParts = null)
        {
            parts = goalParts;
            var visited = new HashSet<string>();
            return Search(new Dictionary<ItemData, int>(available), goal, book, changes, maxDepth, visited);
        }

        static IEnumerable<PlanStep> Moves(Dictionary<ItemData, int> state, RecipeBook book, List<(ItemTransform change, ExploreSpot spot)> changes)
        {
            foreach (var r in book.recipes)
            {
                if (r == null || r.result == null || r.result.isFailure) continue;
                if (CanUse(state, r.a, r.b)) yield return new PlanStep { recipe = r };
            }
            if (changes == null) yield break;
            foreach (var c in changes)
            {
                if (c.change?.input == null || c.change.output == null) continue;
                // 되돌리기(바닷물 병 → 빈 병)는 목표를 향한 수가 아니므로 건너뛴다
                if (c.change.undo) continue;
                if (c.change.token != null && Get(state, c.change.token) <= 0) continue;
                if (Get(state, c.change.input) > 0) yield return new PlanStep { change = c.change, spot = c.spot };
            }
        }

        static Dictionary<ItemData, int> Apply(Dictionary<ItemData, int> state, PlanStep m)
        {
            var next = new Dictionary<ItemData, int>(state);
            if (m.IsCraft)
            {
                Use(next, m.recipe.a);
                Use(next, m.recipe.b);
                next[m.recipe.result] = Get(next, m.recipe.result) + 1;
            }
            else if (m.change.IsToolUse)
            {
                // 도구로 오브젝트 열기: 도구는 그대로, 표식은 사라지고, 안의 물건이 나온다
                next[m.change.token] = Get(next, m.change.token) - 1;
                foreach (var o in m.change.outputs) next[o] = Get(next, o) + 1;
            }
            else
            {
                next[m.change.input] = Get(next, m.change.input) - 1;
                next[m.change.output] = Get(next, m.change.output) + 1;
            }
            return next;
        }

        static bool Search(Dictionary<ItemData, int> state, ItemData goal, RecipeBook book,
                           List<(ItemTransform change, ExploreSpot spot)> changes, int depth, HashSet<string> visited)
        {
            if (Done(state, goal)) return true;
            if (depth <= 0) return false;
            if (!visited.Add(Key(state))) return false;
            foreach (var m in Moves(state, book, changes))
                if (Search(Apply(state, m), goal, book, changes, depth - 1, visited)) return true;
            return false;
        }

        /// <summary>
        /// 힌트용: 목표까지 가는 가장 짧은 단계 순서를 찾는다. 없으면 null.
        /// </summary>
        public static List<PlanStep> FindPlan(Dictionary<ItemData, int> available, ItemData goal, RecipeBook book,
                                              List<(ItemTransform change, ExploreSpot spot)> changes = null, int maxDepth = 9, List<ItemStack> goalParts = null)
        {
            parts = goalParts;
            if (Done(available, goal)) return new List<PlanStep>();
            for (int depth = 1; depth <= maxDepth; depth++)
            {
                var path = new List<PlanStep>();
                var visited = new Dictionary<string, int>();
                if (PlanSearch(new Dictionary<ItemData, int>(available), goal, book, changes, depth, path, visited)) return path;
            }
            return null;
        }

        static bool PlanSearch(Dictionary<ItemData, int> state, ItemData goal, RecipeBook book,
                               List<(ItemTransform change, ExploreSpot spot)> changes, int depth,
                               List<PlanStep> path, Dictionary<string, int> visited)
        {
            if (Done(state, goal)) return true;
            if (depth <= 0) return false;
            var key = Key(state);
            if (visited.TryGetValue(key, out var seenDepth) && seenDepth >= depth) return false;
            visited[key] = depth;

            foreach (var m in Moves(state, book, changes))
            {
                path.Add(m);
                if (PlanSearch(Apply(state, m), goal, book, changes, depth - 1, path, visited)) return true;
                path.RemoveAt(path.Count - 1);
            }
            return false;
        }

        static int Get(Dictionary<ItemData, int> s, ItemData item)
        {
            return item != null && s.TryGetValue(item, out var c) ? c : 0;
        }

        static bool CanUse(Dictionary<ItemData, int> s, ItemData a, ItemData b)
        {
            if (a == null || b == null) return false;
            if (a == b) return Get(s, a) >= (a.isStructure ? 1 : 2);
            return Get(s, a) >= 1 && Get(s, b) >= 1;
        }

        static void Use(Dictionary<ItemData, int> s, ItemData item)
        {
            if (item.isStructure) return;
            s[item] = Get(s, item) - 1;
        }

        static string Key(Dictionary<ItemData, int> s)
        {
            return string.Join("|", s.Where(kv => kv.Value > 0)
                                     .Select(kv => kv.Key.name + ":" + kv.Value)
                                     .OrderBy(x => x));
        }
    }
}

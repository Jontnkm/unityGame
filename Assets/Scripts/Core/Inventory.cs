using System;
using System.Collections.Generic;

namespace Survive
{
    /// <summary>
    /// 가방. 물건 종류마다 한 칸을 차지하고(같은 물건은 겹쳐짐), 설치물은 칸을 차지하지 않는다.
    /// </summary>
    public class Inventory
    {
        readonly Dictionary<ItemData, int> counts = new Dictionary<ItemData, int>();

        public int Capacity { get; private set; }
        public event Action Changed;

        public Inventory(int capacity)
        {
            Capacity = capacity;
        }

        public void SetCapacity(int capacity)
        {
            Capacity = capacity;
            Changed?.Invoke();
        }

        public int Count(ItemData item)
        {
            if (item == null) return 0;
            return counts.TryGetValue(item, out var c) ? c : 0;
        }

        public int UsedSlots
        {
            get
            {
                int n = 0;
                foreach (var kv in counts)
                {
                    if (!kv.Key.isStructure && kv.Value > 0) n++;
                }
                return n;
            }
        }

        public bool CanAdd(ItemData item)
        {
            return item.isStructure || Count(item) > 0 || UsedSlots < Capacity;
        }

        /// <summary>가방 칸 제한을 지키면서 넣기. 칸이 없으면 false.</summary>
        public bool Add(ItemData item, int amount = 1)
        {
            if (item == null || !CanAdd(item)) return false;
            counts[item] = Count(item) + amount;
            Changed?.Invoke();
            return true;
        }

        /// <summary>칸 제한을 무시하고 넣기 (조합 결과물, 시작 아이템용).</summary>
        public void ForceAdd(ItemData item, int amount = 1)
        {
            if (item == null) return;
            counts[item] = Count(item) + amount;
            Changed?.Invoke();
        }

        public bool Remove(ItemData item, int amount = 1)
        {
            if (Count(item) < amount) return false;
            counts[item] -= amount;
            if (counts[item] <= 0) counts.Remove(item);
            Changed?.Invoke();
            return true;
        }

        public IEnumerable<KeyValuePair<ItemData, int>> All => counts;

        public Dictionary<ItemData, int> Snapshot()
        {
            return new Dictionary<ItemData, int>(counts);
        }

        public void Restore(Dictionary<ItemData, int> snapshot)
        {
            counts.Clear();
            foreach (var kv in snapshot) counts[kv.Key] = kv.Value;
            Changed?.Invoke();
        }
    }
}

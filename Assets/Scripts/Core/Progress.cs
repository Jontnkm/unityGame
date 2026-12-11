using System.Collections.Generic;
using UnityEngine;

namespace Survive
{
    /// <summary>
    /// 저장되는 진행 정보: 골드, 생존수첩(도감)에 등록된 물건.
    /// 지금은 PlayerPrefs로 간단히 저장. 나중에 파일 저장으로 바꿔도 이 클래스만 고치면 된다.
    /// </summary>
    public static class Progress
    {
        const string GoldKey = "gold";
        const string DiscoverPrefix = "found_";

        /// <summary>자동 테스트용: true면 저장하지 않고 메모리에만 기록한다.</summary>
        public static bool InMemory;
        static int memGold;
        static readonly HashSet<string> memFound = new HashSet<string>();

        public static void ResetMemory()
        {
            memGold = 0;
            memStage = 0;
            memFound.Clear();
            memUnlocked = 0;
            memRating.Clear();
            memPendingUnlock = -1;
            memBagBonus = 0; memBagAds = 0;
        }

        // ───────── 스테이지 잠금과 평가 ─────────

        static int memUnlocked;
        static readonly Dictionary<string, int> memRating = new Dictionary<string, int>();
        static int memPendingUnlock = -1;

        /// <summary>열린 스테이지 중 가장 뒤 번호 (0부터). 처음엔 0 = 첫 스테이지만 열림</summary>
        public static int UnlockedStage
        {
            get => InMemory ? memUnlocked : PlayerPrefs.GetInt("unlocked", 0);
            set
            {
                if (InMemory) { memUnlocked = value; return; }
                PlayerPrefs.SetInt("unlocked", value);
                PlayerPrefs.Save();
            }
        }

        /// <summary>스테이지 선택 화면에서 자물쇠 깨지는 연출을 보여줄 스테이지 (-1이면 없음)</summary>
        public static int PendingUnlock
        {
            get => InMemory ? memPendingUnlock : PlayerPrefs.GetInt("pendingUnlock", -1);
            set
            {
                if (InMemory) { memPendingUnlock = value; return; }
                PlayerPrefs.SetInt("pendingUnlock", value);
                PlayerPrefs.Save();
            }
        }

        /// <summary>스테이지 최고 평가 (끼룩이 0~3)</summary>
        public static int GetRating(string stageId)
        {
            if (InMemory) return memRating.TryGetValue(stageId, out var r) ? r : 0;
            return PlayerPrefs.GetInt("rating_" + stageId, 0);
        }

        /// <summary>평가를 기록 (더 높을 때만). 새 기록이면 true</summary>
        public static bool SetRating(string stageId, int rating)
        {
            if (rating <= GetRating(stageId)) return false;
            if (InMemory) memRating[stageId] = rating;
            else { PlayerPrefs.SetInt("rating_" + stageId, rating); PlayerPrefs.Save(); }
            return true;
        }

        /// <summary>스테이지 클리어 처리: 다음 스테이지를 열고, 처음 여는 거면 자물쇠 연출 예약</summary>
        public static void MarkCleared(int stageIndex, int stageCount)
        {
            int next = stageIndex + 1;
            if (next < stageCount && next > UnlockedStage)
            {
                UnlockedStage = next;
                PendingUnlock = next;
            }
        }

        // ───────── 가방 확장 (모든 스테이지에 적용) ─────────

        public const int MaxBagBonus = 2;
        static int memBagBonus, memBagAds;

        public static int BagBonus
        {
            get => InMemory ? memBagBonus : PlayerPrefs.GetInt("bagBonus", 0);
            set { if (InMemory) { memBagBonus = value; return; } PlayerPrefs.SetInt("bagBonus", value); PlayerPrefs.Save(); }
        }

        /// <summary>다음 칸을 위해 본 광고 수 (2개면 한 칸)</summary>
        public static int BagAdsWatched
        {
            get => InMemory ? memBagAds : PlayerPrefs.GetInt("bagAds", 0);
            set { if (InMemory) { memBagAds = value; return; } PlayerPrefs.SetInt("bagAds", value); PlayerPrefs.Save(); }
        }

        /// <summary>다음 칸 가격: 1번째 150, 2번째 300</summary>
        public static int NextBagPrice => 150 * (BagBonus + 1);

        // ───────── 설정 ─────────

        public static bool SoundOn
        {
            get => InMemory || PlayerPrefs.GetInt("sound", 1) == 1;
            set { if (InMemory) return; PlayerPrefs.SetInt("sound", value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static bool SeenPrologue
        {
            get => !InMemory && PlayerPrefs.GetInt("seenPrologue", 0) == 1;
            set { if (InMemory) return; PlayerPrefs.SetInt("seenPrologue", value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static int Gold
        {
            get => InMemory ? memGold : PlayerPrefs.GetInt(GoldKey, 0);
            private set
            {
                if (InMemory) { memGold = value; return; }
                PlayerPrefs.SetInt(GoldKey, value);
                PlayerPrefs.Save();
            }
        }

        public static void AddGold(int amount) => Gold += amount;

        /// <summary>이어하기로 시작할 스테이지 번호 (0부터)</summary>
        public static int CurrentStage
        {
            get => InMemory ? memStage : PlayerPrefs.GetInt("stage", 0);
            set
            {
                if (InMemory) { memStage = value; return; }
                PlayerPrefs.SetInt("stage", value);
                PlayerPrefs.Save();
            }
        }
        static int memStage;

        public static bool SpendGold(int amount)
        {
            if (Gold < amount) return false;
            Gold -= amount;
            return true;
        }

        public static bool IsDiscovered(ItemData item)
        {
            if (InMemory) return memFound.Contains(item.id);
            return PlayerPrefs.GetInt(DiscoverPrefix + item.id, 0) == 1;
        }

        /// <summary>처음 만든 물건이면 등록하고 true를 돌려준다.</summary>
        public static bool Discover(ItemData item)
        {
            if (item == null || IsDiscovered(item)) return false;
            if (InMemory) { memFound.Add(item.id); return true; }
            PlayerPrefs.SetInt(DiscoverPrefix + item.id, 1);
            PlayerPrefs.Save();
            return true;
        }

        public static void ResetAll()
        {
            PlayerPrefs.DeleteAll();
        }
    }
}

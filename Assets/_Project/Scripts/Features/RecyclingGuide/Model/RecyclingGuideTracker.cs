using System;
using System.Collections.Generic;
using System.Linq;
using Recreo.Core;
using Recreo.Gameplay;

namespace Recreo.RecyclingGuide
{
    /// Unlocks an item's Recycling Guide card the first time it is sorted right on the first try (M2), in the
    /// levels or in Challenge mode. Listens to ItemSorted on the EventBus, so gameplay code never refers to it.
    /// The handler is public so tests can call it directly.
    public class RecyclingGuideTracker : IDisposable
    {
        readonly IRecyclingGuideStore store;
        readonly HashSet<string> cardIds;

        public RecyclingGuideTracker(IRecyclingGuideStore store, IEnumerable<string> cardIds)
        {
            this.store = store;
            this.cardIds = new HashSet<string>(cardIds);
        }

        public int TotalCount => cardIds.Count;
        public int UnlockedCount => cardIds.Count(store.IsUnlocked);

        public void Attach() => EventBus<ItemSorted>.Subscribe(OnItemSorted);
        public void Dispose() => EventBus<ItemSorted>.Unsubscribe(OnItemSorted);

        public void OnItemSorted(ItemSorted evt)
        {
            // The tutorial's practice sorts (D81) unlock no card.
            if (evt.Practice || !evt.FirstTryCorrect || evt.ItemId == null || !cardIds.Contains(evt.ItemId)) return;
            if (!store.Unlock(evt.ItemId)) return;

            EventBus<GuideCardUnlocked>.Publish(new GuideCardUnlocked(evt.ItemId, UnlockedCount, TotalCount));
        }
    }

    /// Published on the EventBus when a Recycling Guide card unlocks.
    public readonly struct GuideCardUnlocked
    {
        public readonly string ItemId;
        public readonly int UnlockedCount;
        public readonly int TotalCount;

        public GuideCardUnlocked(string itemId, int unlockedCount, int totalCount)
        {
            ItemId = itemId;
            UnlockedCount = unlockedCount;
            TotalCount = totalCount;
        }

        public bool IsComplete => TotalCount > 0 && UnlockedCount >= TotalCount;
    }
}

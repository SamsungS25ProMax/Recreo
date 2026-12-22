using System;
using System.Collections.Generic;
using Recreo.Data;

namespace Recreo.Gameplay
{
    /// The items currently on screen (D27). Spawns a new one when there is room (with a short gap between
    /// spawns), counts down each item's lifetime, and reports an item that runs out. Plain C#, ticked every
    /// frame, so every rule can be unit tested. It knows nothing about points: the level or Challenge model
    /// decides what a sort or a miss means.
    public class ItemField
    {
        readonly Func<WasteItemData> takeNext;
        readonly List<FieldItem> active = new();
        float spawnCooldown;
        int nextId;

        /// takeNext returns the next item to show, or null when there are no more.
        public ItemField(Func<WasteItemData> takeNext, int maxOnScreen, float lifetimeSeconds, float spawnDelaySeconds)
        {
            this.takeNext = takeNext;
            MaxOnScreen = maxOnScreen;
            LifetimeSeconds = lifetimeSeconds;
            SpawnDelaySeconds = spawnDelaySeconds;
        }

        public event Action<FieldItem> Spawned;
        /// Raised when an item's time runs out. It has already left the field.
        public event Action<FieldItem> Expired;

        /// These can change during play (Challenge mode gets harder); new items use the new values.
        public int MaxOnScreen { get; set; }
        public float LifetimeSeconds { get; set; }
        public float SpawnDelaySeconds { get; set; }

        public IReadOnlyList<FieldItem> Active => active;
        /// True once takeNext has run out of items.
        public bool SourceEmpty { get; private set; }
        public bool IsEmpty => SourceEmpty && active.Count == 0;
        public bool IsStopped { get; private set; }
        /// While true (the Freeze power-up, D53), no item's countdown moves; new items still appear.
        public bool Frozen { get; set; }
        /// True for the tutorial (D81): when takeNext returns null the field keeps asking (items come lesson by lesson)
        /// instead of treating the source as empty. False (the levels and Challenge): null means no more items.
        public bool WaitsForMore { get; set; }

        public void Tick(float deltaSeconds)
        {
            if (IsStopped || deltaSeconds <= 0f) return;

            for (var i = active.Count - 1; i >= 0; i--)
            {
                var item = active[i];
                if (item.Held || Frozen) continue;

                item.TimeLeft = Math.Max(0f, item.TimeLeft - deltaSeconds);
                if (item.TimeLeft > 0f) continue;

                active.RemoveAt(i);
                spawnCooldown = Math.Max(spawnCooldown, SpawnDelaySeconds);
                Expired?.Invoke(item);
                if (IsStopped) return; // a listener may stop the field (e.g. Challenge out of lives)
            }

            spawnCooldown = Math.Max(0f, spawnCooldown - deltaSeconds);
            if (SourceEmpty || active.Count >= MaxOnScreen || spawnCooldown > 0f) return;

            var data = takeNext();
            if (data == null)
            {
                // The tutorial (D81) hands out items lesson by lesson: "nothing yet" isn't "no more".
                if (!WaitsForMore) SourceEmpty = true;
                return;
            }

            var spawned = new FieldItem(nextId++, data, LifetimeSeconds);
            active.Add(spawned);
            spawnCooldown = SpawnDelaySeconds;
            Spawned?.Invoke(spawned);
        }

        /// Takes up to count of the next items out of the source without showing them (the tied bag, D117).
        public List<WasteItemData> Reserve(int count)
        {
            var items = new List<WasteItemData>();
            while (items.Count < count && takeNext() is { } data) items.Add(data);
            return items;
        }

        /// Shows items at once, past MaxOnScreen: the bag's. No new item appears until enough of them are gone.
        public List<FieldItem> Spill(IEnumerable<WasteItemData> items)
        {
            var spilled = new List<FieldItem>();
            foreach (var data in items) spilled.Add(new FieldItem(nextId++, data, LifetimeSeconds));
            foreach (var item in spilled)
            {
                active.Add(item);
                Spawned?.Invoke(item);
            }
            spawnCooldown = SpawnDelaySeconds;
            return spilled;
        }

        /// The item was sorted correctly and leaves the field.
        public void Remove(FieldItem item)
        {
            if (active.Remove(item)) spawnCooldown = Math.Max(spawnCooldown, SpawnDelaySeconds);
        }

        public void SetHeld(FieldItem item, bool held) => item.Held = held;

        /// A missed item that was rescued (D54) comes back with a new, short lifetime. It doesn't count as a new
        /// item (no Spawned), and it is marked Rescued, so a second miss is final.
        public void Return(FieldItem item, float lifetimeSeconds)
        {
            if (item == null || IsStopped || active.Contains(item)) return;

            item.Rescued = true;
            item.Held = false;
            item.LifetimeSeconds = lifetimeSeconds;
            item.TimeLeft = lifetimeSeconds;
            active.Add(item);
        }

        /// No more ticking, spawning or expiring (end of a level or a run).
        public void Stop() => IsStopped = true;
    }
}

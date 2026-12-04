using System;

namespace Recreo.Gameplay
{
    /// What a contaminated bin cost when it was cleaned (D89): the items in its batch and the points they had earned.
    public readonly struct BatchLoss
    {
        public readonly int Items;
        public readonly int Points;

        public BatchLoss(int items, int points)
        {
            Items = items;
            Points = points;
        }

        public bool IsEmpty => Items == 0 && Points == 0;
    }

    /// Batch contamination of one bin (D89, 3 Dec 2026; the supervisor's request, with the developer's rules). Every
    /// wrong sort dropped on this bin makes it one step dirtier; at Limit wrong sorts it is contaminated: it refuses drops
    /// until the player cleans it (a hold and one skill check round, BinFillController). Cleaning sends its batch to
    /// landfill: the items sorted into it since it was last emptied, and the points they earned, are lost. Emptying a full
    /// bin (D64) sends the batch to recycling instead, so its points are safe, but the dirt stays: only cleaning removes
    /// it (or a new level). Limit 0 switches it off (Level 1, Challenge). Plain C#, so it is unit tested.
    /// Not the v1.4 contamination meter (D39, removed in D47), which was a share of wrong drops shown as a bar: this one
    /// counts steps of dirt and has a lasting consequence.
    public class BinContaminationState
    {
        public BinContaminationState(int limit) => Limit = Math.Max(0, limit);

        /// Wrong sorts that make the bin contaminated; 0 = never.
        public int Limit { get; private set; }
        /// Wrong sorts on this bin since it was last cleaned (the steps of dirt).
        public int WrongSorts { get; private set; }
        public bool IsContaminated => Limit > 0 && WrongSorts >= Limit;
        /// How dirty the bin looks, 0 to 1 (1 = contaminated; 0 when it is off).
        public float Dirt => Limit > 0 ? Math.Min(1f, (float)WrongSorts / Limit) : 0f;
        /// Items sorted into the bin since it was last emptied or cleaned (its batch).
        public int BatchItems { get; private set; }
        /// The points those items earned.
        public int BatchPoints { get; private set; }

        /// A wrong sort was dropped on this bin. Returns true when it made the bin contaminated. Nothing when it is off or
        /// already contaminated (a contaminated bin refuses drops anyway).
        public bool AddWrong()
        {
            if (Limit <= 0 || IsContaminated) return false;
            WrongSorts++;
            return IsContaminated;
        }

        /// A correct sort put an item into this bin, earning points (counted even when contamination is off, so the
        /// batch is right if a lesson switches it on).
        public void AddToBatch(int points)
        {
            BatchItems++;
            BatchPoints += Math.Max(0, points);
        }

        /// The full bin was emptied (D64): its batch went to recycling, so its points are safe. The dirt stays.
        public void BankBatch()
        {
            BatchItems = 0;
            BatchPoints = 0;
        }

        /// The contaminated bin was cleaned: its batch went to landfill. Returns what was lost; the bin is clean and empty.
        public BatchLoss Clean()
        {
            var loss = new BatchLoss(BatchItems, BatchPoints);
            WrongSorts = 0;
            BatchItems = 0;
            BatchPoints = 0;
            return loss;
        }

        /// Sets the dirt directly (the tutorial's dirty-bin lesson): steps wrong sorts out of limit.
        public void Soil(int steps, int limit)
        {
            Limit = Math.Max(0, limit);
            WrongSorts = Math.Clamp(steps, 0, Limit);
        }

        /// A new level or run: clean and empty, with a new limit.
        public void Reset(int limit)
        {
            Limit = Math.Max(0, limit);
            WrongSorts = 0;
            BatchItems = 0;
            BatchPoints = 0;
        }
    }
}

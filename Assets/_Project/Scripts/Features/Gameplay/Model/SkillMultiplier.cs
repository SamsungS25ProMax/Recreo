using System;
using System.Collections.Generic;

namespace Recreo.Gameplay
{
    /// The skill check's reward (D56): a points multiplier for the next few sorts that earn points. The number of hits
    /// picks the multiplier from a table (one value per number of hits, e.g. 1, 1.2 … 2). A new reward replaces the
    /// old one. Used by LevelModel and ChallengeModel; plain C#, so it is tested.
    public class SkillMultiplier
    {
        /// The multiplier for the current reward; 1 when there is none.
        public float Value { get; private set; } = 1f;
        public int SortsLeft { get; private set; }
        public bool Active => SortsLeft > 0;

        /// The table's value for hits (missing entries use the last one; an empty table gives 1).
        public static float For(IReadOnlyList<float> table, int hits)
        {
            if (table == null || table.Count == 0 || hits <= 0) return 1f;
            return Math.Max(1f, table[Math.Min(hits, table.Count - 1)]);
        }

        /// A new reward. A value of 1 or less, or no sorts, clears it.
        public void Set(float value, int sorts)
        {
            if (value <= 1f || sorts <= 0)
            {
                Clear();
                return;
            }
            Value = value;
            SortsLeft = sorts;
        }

        public void Clear()
        {
            Value = 1f;
            SortsLeft = 0;
        }

        /// A sort's points, multiplied (rounded) while the reward lasts. Only a sort that earns points uses one of the
        /// sorts. used is the multiplier that was applied (1 when none).
        public int Apply(int points, out float used)
        {
            used = 1f;
            if (!Active || points <= 0) return points;

            used = Value;
            SortsLeft--;
            var result = (int)Math.Round(points * Value, MidpointRounding.AwayFromZero);
            if (SortsLeft == 0) Value = 1f;
            return result;
        }
    }
}

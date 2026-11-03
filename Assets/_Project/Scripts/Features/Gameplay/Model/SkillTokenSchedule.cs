using System;
using System.Collections.Generic;

namespace Recreo.Gameplay
{
    /// When a skill check token appears (D56). Plain C#, so the timing is tested.
    /// - A level (ForLevel): its token count (set per level in LevelData) is spread over a window of the level, for
    ///   example from 30 % to 70 % of its items sorted or missed. The window is cut into equal parts and each token
    ///   gets a random moment in its own part, so they never bunch up. A count of 0 means none.
    /// - Challenge (ForChallenge): after a number of sorts, each correct sort has a chance, with a cooldown between
    ///   tokens and an optional limit per run.
    /// The controller asks IsDue after each sort (or miss) and calls MarkOffered when a token really appeared; if one
    /// is still on screen it simply asks again later.
    public class SkillTokenSchedule
    {
        readonly List<int> targets = new();
        readonly bool challenge;
        readonly int afterSorts;
        readonly int oneIn;
        readonly float cooldownSeconds;
        readonly int maxPerRun;
        float sinceLast;

        SkillTokenSchedule(bool challenge, int afterSorts, int oneIn, float cooldownSeconds, int maxPerRun)
        {
            this.challenge = challenge;
            this.afterSorts = afterSorts;
            this.oneIn = oneIn;
            this.cooldownSeconds = cooldownSeconds;
            this.maxPerRun = maxPerRun;
            // The first Challenge token doesn't wait for a cooldown.
            sinceLast = cooldownSeconds;
        }

        /// How many tokens have been offered so far.
        public int OfferedCount { get; private set; }
        /// A level's moments, as numbers of items sorted or missed (empty in Challenge).
        public IReadOnlyList<int> Targets => targets;

        /// A level: count tokens between from and to (shares of itemCount, 0 to 1). roll gives a number from 0 to 1.
        /// A level can't have more tokens than it has items minus one (the last item ends the level).
        public static SkillTokenSchedule ForLevel(int itemCount, int count, float from, float to, Func<float> roll)
        {
            var schedule = new SkillTokenSchedule(false, 0, 0, 0f, 0);
            if (count <= 0 || itemCount < 2) return schedule;

            var low = Math.Clamp(Math.Min(from, to), 0f, 1f);
            var high = Math.Clamp(Math.Max(from, to), 0f, 1f);
            var last = 0;
            for (var i = 0; i < count; i++)
            {
                var partFrom = low + (high - low) * i / count;
                var partTo = low + (high - low) * (i + 1) / count;
                var share = partFrom + (partTo - partFrom) * Math.Clamp(roll(), 0f, 1f);
                var target = Math.Max((int)Math.Round(share * itemCount, MidpointRounding.AwayFromZero), last + 1);
                if (target > itemCount - 1) break;
                schedule.targets.Add(target);
                last = target;
            }
            return schedule;
        }

        /// Challenge: tokens after afterSorts sorts, a 1-in-oneIn chance on each correct sort (0 = never), at least
        /// cooldownSeconds apart (game time), at most maxPerRun in a run (0 = no limit).
        public static SkillTokenSchedule ForChallenge(int afterSorts, int oneIn, float cooldownSeconds, int maxPerRun) =>
            new(true, Math.Max(0, afterSorts), oneIn, Math.Max(0f, cooldownSeconds), Math.Max(0, maxPerRun));

        /// A level: is a token due now that done items have been sorted or missed?
        public bool IsDue(int done) =>
            !challenge && OfferedCount < targets.Count && done >= targets[OfferedCount];

        /// Challenge: is a token due after this correct sort? roll is a number from 0 to 1.
        public bool IsDue(int sortedCount, double roll)
        {
            if (!challenge || oneIn <= 0) return false;
            if (sortedCount < afterSorts || sinceLast < cooldownSeconds) return false;
            if (maxPerRun > 0 && OfferedCount >= maxPerRun) return false;
            return roll < 1.0 / oneIn;
        }

        /// Challenge: the cooldown runs on game time.
        public void Tick(float seconds) => sinceLast += Math.Max(0f, seconds);

        public void MarkOffered()
        {
            OfferedCount++;
            sinceLast = 0f;
        }
    }
}

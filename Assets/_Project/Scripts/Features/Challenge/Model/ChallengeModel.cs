using System;
using System.Collections.Generic;
using Recreo.Data;
using Recreo.Gameplay;

namespace Recreo.Challenge
{
    /// Rules for one Challenge run (M3, D29): items from the whole pool in shuffled rounds, all four bins,
    /// points and extra time for first-try sorts, a life lost for every wrong drop or missed item, and more
    /// items on screen with shorter lifetimes as the run goes on. Since v1.4 (D40): a combo bonus after enough
    /// first-try sorts in a row, and golden items worth double.
    public class ChallengeModel
    {
        readonly ShuffleBag<WasteItemData> bag;
        readonly ChallengeConfig config;
        readonly ScoreModel score;
        readonly Func<double> goldenRoll;
        FieldItem goldenOnScreen;
        FieldItem mysteryOnScreen;

        /// goldenRoll returns a number from 0 to 1 for the golden chance; leave it null to use random. Tests pass a
        /// fixed value to force a golden item (or none).
        public ChallengeModel(IReadOnlyList<WasteItemData> pool, ChallengeConfig config, ScoreModel score, Random random,
            Func<double> goldenRoll = null)
        {
            this.config = config;
            this.score = score;
            this.goldenRoll = goldenRoll ?? random.NextDouble;

            bag = new ShuffleBag<WasteItemData>(pool, random);
            LivesLeft = config.Lives;
            score.Reset();
        }

        readonly SkillMultiplier multiplier = new();

        public int LivesLeft { get; private set; }
        /// The skill check's reward (D56): its multiplier and the sorts it has left.
        public SkillMultiplier Multiplier => multiplier;
        public bool IsOutOfLives => LivesLeft <= 0;
        public int Score => score.Value;
        /// Items sorted right on the first try.
        public int FirstTryCount { get; private set; }
        /// Items sorted, whatever the attempt.
        public int SortedCount { get; private set; }
        public int MissedCount { get; private set; }

        /// First-try sorts in a row; a wrong drop, a miss or a sort after a mistake starts it again (D40).
        public int FirstTryRun { get; private set; }
        /// The combo is on: the next first-try sort scores ComboPoints instead of PointsPerFirstTry.
        public bool ComboActive => FirstTryRun >= config.ComboAfterFirstTries;
        /// Golden items that appeared in this run, and those sorted right on the first try (D40).
        public int GoldenAppeared { get; private set; }
        public int GoldenSortedFirstTry { get; private set; }

        /// How many items may be on screen: one more every ItemsPerStep sorts, up to the cap.
        public int MaxOnScreen => Math.Min(config.MaxOnScreenCap, config.StartMaxOnScreen + Steps);
        /// How long a new item stays: a little shorter every ItemsPerStep sorts, down to the minimum.
        public float LifetimeSeconds =>
            Math.Max(config.MinLifetimeSeconds, config.StartLifetimeSeconds - Steps * config.LifetimeStepSeconds);

        /// Seconds without an obstacle before the next one comes (D120): shorter at each step, down to the minimum.
        public float ObstacleGapSeconds =>
            Math.Max(config.ObstacleMinGapSeconds, config.ObstacleGapSeconds - Steps * config.ObstacleGapStepSeconds);

        int Steps => config.ItemsPerStep > 0 ? SortedCount / config.ItemsPerStep : 0;

        /// The next item to show. The bag never runs out.
        public WasteItemData TakeNext() => bag.Next();

        /// Called for each item that appears: after the first GoldenAfterSorts sorts, it has a 1-in-GoldenOneIn chance
        /// of being golden, but never while another golden item is on screen. Returns true when it is golden.
        public bool TryMakeGolden(FieldItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (SortedCount < config.GoldenAfterSorts || goldenOnScreen != null) return false;
            if (goldenRoll() >= 1.0 / Math.Max(1, config.GoldenOneIn)) return false;

            item.IsGolden = true;
            // Rare, so it doesn't stay long: its whole lifetime (and so its timer outline) is shorter (29 Oct).
            item.LifetimeSeconds *= config.GoldenLifetimeFactor;
            item.TimeLeft *= config.GoldenLifetimeFactor;
            goldenOnScreen = item;
            GoldenAppeared++;
            return true;
        }

        public ChallengeSortResult Sort(FieldItem item, WasteCategory chosen)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (IsOutOfLives) throw new InvalidOperationException("The run is over.");

            var attempt = item.WrongAttempts + 1;
            if (chosen == item.Data.Category)
            {
                // A rescued item (D54) never counts as a first try.
                var firstTry = attempt == 1 && !item.Rescued;
                var combo = false;
                var golden = false;
                var mystery = false;
                var points = 0;
                var seconds = 0f;
                if (firstTry)
                {
                    FirstTryRun++;
                    combo = FirstTryRun > config.ComboAfterFirstTries;
                    golden = item.IsGolden;
                    points = (combo ? config.ComboPoints : config.PointsPerFirstTry) *
                             (golden ? config.GoldenPointsMultiplier : 1);
                    seconds = golden ? config.GoldenSeconds : config.SecondsPerFirstTry;
                    FirstTryCount++;
                    if (golden) GoldenSortedFirstTry++;
                    // A mystery item sorted right first time (D52) adds a little time.
                    mystery = item.IsMystery;
                    if (mystery) seconds += config.MysteryBonusSeconds;
                }
                else
                {
                    // Right, but only after a mistake: no points, and the combo ends. A rescued item sorted right
                    // without a mistake earns part of the first-try points (D54).
                    FirstTryRun = 0;
                    if (item.Rescued && attempt == 1)
                        points = (int)Math.Round(config.PointsPerFirstTry * config.RescuePointsFactor,
                            MidpointRounding.AwayFromZero);
                }
                // A skill check reward (D56) multiplies the points of the next few sorts that earn any.
                points = multiplier.Apply(points, out var used);

                SortedCount++;
                LeaveScreen(item);
                score.Add(points);
                return new ChallengeSortResult(
                    SortResult.ForCorrect(item.Data, item.Rescued ? Math.Max(2, attempt) : attempt, points, mystery,
                        used), seconds, LivesLeft, combo, golden);
            }

            item.WrongAttempts++;
            LivesLeft--;
            FirstTryRun = 0;
            // The mistake has already cost a life, so the guide shows the right bin straight away.
            return new ChallengeSortResult(SortResult.ForWrong(item.Data, attempt, true), 0f, LivesLeft);
        }

        /// The item disappeared before it was sorted: a life is lost and the combo ends. Returns the lives left.
        public int Miss(FieldItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (IsOutOfLives) throw new InvalidOperationException("The run is over.");

            MissedCount++;
            LivesLeft--;
            FirstTryRun = 0;
            LeaveScreen(item);
            return LivesLeft;
        }

        /// The skill check's reward (D56): hits picks the multiplier from ChallengeConfig, for its number of sorts (a new
        /// reward replaces the old one; 0 hits gives none). Returns the seconds to add to the clock.
        public float ApplySkillReward(int hits)
        {
            multiplier.Set(SkillMultiplier.For(config.SkillMultipliers, hits), config.SkillMultiplierSorts);
            return Math.Max(0, hits) * config.SkillSecondsPerHit;
        }

        /// A new item that isn't golden may be a mystery item (D52): only after MysteryAfterSorts sorts, never two at
        /// once, and only when roll (0 to 1) is under 1 in MysteryOneIn. Returns true when it became one.
        public bool TryMakeMystery(FieldItem item, double roll)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (IsOutOfLives || item.IsGolden || item.IsMystery || mysteryOnScreen != null) return false;
            if (SortedCount < config.MysteryAfterSorts || config.MysteryOneIn <= 0) return false;
            if (roll >= 1.0 / config.MysteryOneIn) return false;

            item.IsMystery = true;
            mysteryOnScreen = item;
            return true;
        }

        void LeaveScreen(FieldItem item)
        {
            if (goldenOnScreen == item) goldenOnScreen = null;
            if (mysteryOnScreen == item) mysteryOnScreen = null;
        }
    }

    public readonly struct ChallengeSortResult
    {
        public readonly SortResult Sort;
        public readonly float SecondsAdded;
        public readonly int LivesLeft;
        /// The points came from the combo (D40).
        public readonly bool Combo;
        /// A golden item sorted right on the first try: double points and more time (D40).
        public readonly bool Golden;

        public ChallengeSortResult(SortResult sort, float secondsAdded, int livesLeft, bool combo = false,
            bool golden = false)
        {
            Sort = sort;
            SecondsAdded = secondsAdded;
            LivesLeft = livesLeft;
            Combo = combo;
            Golden = golden;
        }

        public bool OutOfLives => LivesLeft <= 0;
    }
}

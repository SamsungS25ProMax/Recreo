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

        public int LivesLeft { get; private set; }
        public bool IsOutOfLives => LivesLeft <= 0;
        public int Score => score.Value;
        /// Items sorted right on the first try.
        public int FirstTryCount { get; private set; }
        /// Items sorted, whatever the attempt.
        public int SortedCount { get; private set; }
        public int WrongDropCount { get; private set; }
        public int MissedCount { get; private set; }
        public int DropCount => SortedCount + WrongDropCount;
        /// Each bin's own contamination rate, for the meters on the bins (D39).
        public BinContamination PerBin { get; } = new();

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
                var firstTry = attempt == 1;
                var combo = false;
                var golden = false;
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
                }
                else FirstTryRun = 0; // right, but only after a mistake: no points, and the combo ends

                SortedCount++;
                PerBin.Record(chosen, false);
                LeaveScreen(item);
                score.Add(points);
                return new ChallengeSortResult(SortResult.ForCorrect(item.Data, attempt, points), seconds, LivesLeft,
                    combo, golden);
            }

            item.WrongAttempts++;
            WrongDropCount++;
            PerBin.Record(chosen, true);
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

        void LeaveScreen(FieldItem item)
        {
            if (goldenOnScreen == item) goldenOnScreen = null;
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

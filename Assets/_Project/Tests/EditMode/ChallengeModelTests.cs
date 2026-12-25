using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Recreo.Challenge;
using Recreo.Data;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    public class ChallengeModelTests
    {
        TestData data;
        ScoreModel score;
        int nextId;

        [SetUp]
        public void SetUp()
        {
            data = new TestData();
            score = new ScoreModel();
            nextId = 0;
        }

        [TearDown]
        public void TearDown() => data.DestroyAll();

        /// Uses the config's defaults: 60 s, +2 s and 10 points per first-try sort, 3 lives; 2 items on screen
        /// and 9 s lifetimes to start, +1 item and -0.5 s every 5 sorts, up to 5 items and down to 4 s.
        ChallengeModel NewRun(int itemCount = 8, int seed = 1)
        {
            var pool = Enumerable.Range(0, itemCount)
                .Select(i => data.Item($"item_{i}", (WasteCategory)(i % 4)))
                .ToList();
            return new ChallengeModel(pool, data.Challenge(), score, new Random(seed));
        }

        FieldItem Next(ChallengeModel run) => new(nextId++, run.TakeNext(), run.LifetimeSeconds);
        static WasteCategory Wrong(FieldItem item) => (WasteCategory)(((int)item.Data.Category + 1) % 4);

        /// Marks an item as rescued the way the game does (D54): a missed item put back on a field.
        static FieldItem Rescued(FieldItem item)
        {
            new ItemField(() => null, 1, 10f, 1f).Return(item, 3f);
            return item;
        }

        // D120: obstacles come more often as the run speeds up.
        [Test]
        public void TheGapBetweenObstacles_GetsShorter_DownToTheMinimum()
        {
            var run = NewRun();
            Assert.AreEqual(15f, run.ObstacleGapSeconds);
            for (var i = 0; i < 5; i++) { var item = Next(run); run.Sort(item, item.Data.Category); }
            Assert.AreEqual(13.5f, run.ObstacleGapSeconds, 0.0001f);
            for (var i = 0; i < 45; i++) { var item = Next(run); run.Sort(item, item.Data.Category); }
            Assert.AreEqual(6f, run.ObstacleGapSeconds, 0.0001f);
        }

        [Test]
        public void NewRun_StartsWithFullLivesAndNoScore()
        {
            score.Add(40);

            var run = NewRun();

            Assert.AreEqual(3, run.LivesLeft);
            Assert.AreEqual(0, run.Score);
            Assert.AreEqual(2, run.MaxOnScreen);
            Assert.AreEqual(11f, run.LifetimeSeconds, "The first items last 11 s since D94 (was 9 s).");
            Assert.IsFalse(run.IsOutOfLives);
        }

        [Test]
        public void FirstTryCorrect_Gives10PointsAnd2Seconds()
        {
            var run = NewRun();
            var item = Next(run);

            var result = run.Sort(item, item.Data.Category);

            Assert.IsTrue(result.Sort.Correct);
            Assert.AreEqual(10, result.Sort.Points);
            Assert.AreEqual(2f, result.SecondsAdded);
            Assert.AreEqual(10, run.Score);
            Assert.AreEqual(1, run.FirstTryCount);
        }

        [Test]
        public void WrongDrop_CostsALife_AndShowsTheGuideAtOnce()
        {
            var run = NewRun();
            var item = Next(run);

            var result = run.Sort(item, Wrong(item));

            Assert.IsFalse(result.Sort.Correct);
            Assert.IsTrue(result.Sort.ShowGuide);
            Assert.AreEqual(2, result.LivesLeft);
            Assert.AreEqual(1, item.WrongAttempts);
            Assert.AreEqual(0f, result.SecondsAdded);
        }

        [Test]
        public void CorrectAfterAMistake_GivesNoPointsAndNoTime()
        {
            var run = NewRun();
            var item = Next(run);
            run.Sort(item, Wrong(item));

            var result = run.Sort(item, item.Data.Category);

            Assert.IsTrue(result.Sort.Correct);
            Assert.AreEqual(2, result.Sort.Attempt);
            Assert.AreEqual(0, result.Sort.Points);
            Assert.AreEqual(0f, result.SecondsAdded);
            Assert.AreEqual(0, run.FirstTryCount);
        }

        [Test]
        public void AMissedItem_CostsALife()
        {
            var run = NewRun();

            var livesLeft = run.Miss(Next(run));

            Assert.AreEqual(2, livesLeft);
            Assert.AreEqual(1, run.MissedCount);
        }

        [Test]
        public void ThreeMistakesOrMisses_EndTheRun()
        {
            var run = NewRun();
            var a = Next(run);

            run.Sort(a, Wrong(a));
            run.Miss(Next(run));
            var last = run.Sort(a, Wrong(a));

            Assert.IsTrue(last.OutOfLives);
            Assert.IsTrue(run.IsOutOfLives);
            Assert.Throws<InvalidOperationException>(() => run.Sort(a, a.Data.Category));
            Assert.Throws<InvalidOperationException>(() => run.Miss(a));
        }

        [Test]
        public void TheRun_GetsHarder_EveryFiveSorts_UpToTheLimits()
        {
            var run = NewRun(itemCount: 40);

            for (var i = 0; i < 5; i++) { var item = Next(run); run.Sort(item, item.Data.Category); }
            Assert.AreEqual(3, run.MaxOnScreen);
            Assert.AreEqual(10.5f, run.LifetimeSeconds, 0.0001f); // 11 s since D94, minus one 0.5 s step

            for (var i = 0; i < 30; i++) { var item = Next(run); run.Sort(item, item.Data.Category); }
            Assert.AreEqual(5, run.MaxOnScreen, "Capped at 5 items.");
            Assert.AreEqual(7.5f, run.LifetimeSeconds, 0.0001f); // seven steps of 0.5 s from 11 s
        }

        [Test]
        public void Items_DoNotRepeatUntilTheWholePoolHasBeenSeen()
        {
            var run = NewRun(itemCount: 6);
            var seen = new List<WasteItemData>();

            for (var i = 0; i < 6; i++) seen.Add(run.TakeNext());

            Assert.AreEqual(6, seen.Distinct().Count());
        }

        // Skill check reward (D56): a second per hit, and the multiplier on the next sorts that earn points.
        [Test]
        public void SkillReward_AddsASecondPerHit_AndMultipliesPoints()
        {
            var run = NewRun();

            var seconds = run.ApplySkillReward(3);
            var item = Next(run);
            var result = run.Sort(item, item.Data.Category);

            Assert.AreEqual(3f, seconds, 1e-4f);
            Assert.AreEqual(16, result.Sort.Points, "10 × 1.6");
            Assert.AreEqual(2f, result.SecondsAdded, 1e-4f, "the first-try time isn't multiplied");
            Assert.AreEqual(4, run.Multiplier.SortsLeft);
        }

        [Test]
        public void SkillReward_ASortWorthNoPoints_DoesNotUseASort()
        {
            var run = NewRun();
            run.ApplySkillReward(2);
            var item = Next(run);

            run.Sort(item, Wrong(item));
            var result = run.Sort(item, item.Data.Category);

            Assert.AreEqual(0, result.Sort.Points);
            Assert.AreEqual(5, run.Multiplier.SortsLeft);
        }

        [Test]
        public void SkillReward_ZeroHits_GivesNothing()
        {
            var run = NewRun();

            var seconds = run.ApplySkillReward(0);

            Assert.AreEqual(0f, seconds);
            Assert.IsFalse(run.Multiplier.Active);
        }

        // Mystery item (D52): after 5 sorts, 1 in 8, one at a time; +1 s on a first-try sort.

        [Test]
        public void Mystery_OnlyAfterFiveSorts()
        {
            var run = NewRun();
            Assert.IsFalse(run.TryMakeMystery(Next(run), 0.0));

            for (var i = 0; i < 5; i++)
            {
                var item = Next(run);
                run.Sort(item, item.Data.Category);
            }

            Assert.IsFalse(run.TryMakeMystery(Next(run), 0.2), "roll over 1 in 8");
            Assert.IsTrue(run.TryMakeMystery(Next(run), 0.1));
        }

        [Test]
        public void MysteryFirstTry_AddsASecond()
        {
            var run = NewRun();
            for (var i = 0; i < 5; i++)
            {
                var sorted = Next(run);
                run.Sort(sorted, sorted.Data.Category);
            }
            var item = Next(run);
            run.TryMakeMystery(item, 0.0);

            var result = run.Sort(item, item.Data.Category);

            Assert.IsTrue(result.Sort.MysteryBonus);
            Assert.AreEqual(3f, result.SecondsAdded, 1e-4f, "2 s for the first try + 1 s for the mystery");
        }

        // Rescue (D54): half the first-try points, no time, the combo ends, and no life is lost.

        [Test]
        public void RescuedItem_EarnsHalfThePoints_NoTime_AndEndsTheRun()
        {
            var run = NewRun();
            for (var i = 0; i < 3; i++)
            {
                var sorted = Next(run);
                run.Sort(sorted, sorted.Data.Category);
            }
            var item = Rescued(Next(run));

            var result = run.Sort(item, item.Data.Category);

            Assert.AreEqual(5, result.Sort.Points);
            Assert.AreEqual(0f, result.SecondsAdded);
            Assert.AreEqual(2, result.Sort.Attempt);
            Assert.AreEqual(0, run.FirstTryRun);
            Assert.AreEqual(3, run.LivesLeft);
            Assert.AreEqual(3, run.FirstTryCount);
        }
    }
}

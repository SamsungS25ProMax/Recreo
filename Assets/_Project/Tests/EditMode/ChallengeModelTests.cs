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

        [Test]
        public void NewRun_StartsWithFullLivesAndNoScore()
        {
            score.Add(40);

            var run = NewRun();

            Assert.AreEqual(3, run.LivesLeft);
            Assert.AreEqual(0, run.Score);
            Assert.AreEqual(2, run.MaxOnScreen);
            Assert.AreEqual(9f, run.LifetimeSeconds);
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
            Assert.AreEqual(8.5f, run.LifetimeSeconds, 0.0001f);

            for (var i = 0; i < 30; i++) { var item = Next(run); run.Sort(item, item.Data.Category); }
            Assert.AreEqual(5, run.MaxOnScreen, "Capped at 5 items.");
            Assert.AreEqual(5.5f, run.LifetimeSeconds, 0.0001f);
        }

        [Test]
        public void Drops_AreCountedForTheContaminationRate()
        {
            var run = NewRun();
            var a = Next(run); run.Sort(a, a.Data.Category);
            var b = Next(run); run.Sort(b, Wrong(b));
            run.Sort(b, b.Data.Category);

            Assert.AreEqual(1, run.WrongDropCount);
            Assert.AreEqual(3, run.DropCount);
            Assert.AreEqual(33, Contamination.Percent(run.WrongDropCount, run.DropCount));
        }

        [Test]
        public void Items_DoNotRepeatUntilTheWholePoolHasBeenSeen()
        {
            var run = NewRun(itemCount: 6);
            var seen = new List<WasteItemData>();

            for (var i = 0; i < 6; i++) seen.Add(run.TakeNext());

            Assert.AreEqual(6, seen.Distinct().Count());
        }
    }
}

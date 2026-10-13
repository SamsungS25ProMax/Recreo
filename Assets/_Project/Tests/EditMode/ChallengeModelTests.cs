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

        [SetUp]
        public void SetUp()
        {
            data = new TestData();
            score = new ScoreModel();
        }

        [TearDown]
        public void TearDown() => data.DestroyAll();

        /// Uses the config's defaults: 60 s, +2 s and 10 points per first-try sort, 3 lives.
        ChallengeModel NewRun(int itemCount = 8, int seed = 1)
        {
            var pool = Enumerable.Range(0, itemCount)
                .Select(i => data.Item($"item_{i}", (WasteCategory)(i % 4)))
                .ToList();
            return new ChallengeModel(pool, data.Challenge(), score, new Random(seed));
        }

        static WasteCategory Wrong(ChallengeModel run) => (WasteCategory)(((int)run.CurrentItem.Category + 1) % 4);
        static WasteCategory Right(ChallengeModel run) => run.CurrentItem.Category;

        [Test]
        public void NewRun_StartsWithFullLivesNoScoreAndAnItem()
        {
            score.Add(40);

            var run = NewRun();

            Assert.AreEqual(3, run.LivesLeft);
            Assert.AreEqual(0, run.Score);
            Assert.IsNotNull(run.CurrentItem);
            Assert.IsFalse(run.IsOutOfLives);
        }

        [Test]
        public void FirstTryCorrect_Gives10PointsAnd2Seconds_AndMovesOn()
        {
            var run = NewRun();
            var first = run.CurrentItem;

            var result = run.Sort(Right(run));

            Assert.IsTrue(result.Sort.Correct);
            Assert.AreEqual(10, result.Sort.Points);
            Assert.AreEqual(2f, result.SecondsAdded);
            Assert.AreEqual(10, run.Score);
            Assert.AreEqual(1, run.FirstTryCount);
            Assert.AreNotSame(first, run.CurrentItem);
        }

        [Test]
        public void WrongDrop_CostsALife_KeepsTheItem_AndShowsTheGuideAtOnce()
        {
            var run = NewRun();
            var first = run.CurrentItem;

            var result = run.Sort(Wrong(run));

            Assert.IsFalse(result.Sort.Correct);
            Assert.IsTrue(result.Sort.ShowGuide);
            Assert.AreEqual(2, result.LivesLeft);
            Assert.AreEqual(2, run.LivesLeft);
            Assert.AreSame(first, run.CurrentItem);
            Assert.AreEqual(0f, result.SecondsAdded);
        }

        [Test]
        public void CorrectAfterAMistake_GivesNoPointsAndNoTime()
        {
            var run = NewRun();
            run.Sort(Wrong(run));

            var result = run.Sort(Right(run));

            Assert.IsTrue(result.Sort.Correct);
            Assert.AreEqual(2, result.Sort.Attempt);
            Assert.AreEqual(0, result.Sort.Points);
            Assert.AreEqual(0f, result.SecondsAdded);
            Assert.AreEqual(0, run.FirstTryCount);
            Assert.AreEqual(1, run.SortedCount);
        }

        [Test]
        public void ThreeWrongDrops_EndTheRun()
        {
            var run = NewRun();

            run.Sort(Wrong(run));
            run.Sort(Wrong(run));
            var last = run.Sort(Wrong(run));

            Assert.IsTrue(last.OutOfLives);
            Assert.IsTrue(run.IsOutOfLives);
            Assert.Throws<InvalidOperationException>(() => run.Sort(Right(run)));
        }

        [Test]
        public void Drops_AreCountedForTheContaminationRate()
        {
            var run = NewRun();

            run.Sort(Right(run));
            run.Sort(Wrong(run));
            run.Sort(Right(run));

            Assert.AreEqual(1, run.WrongDropCount);
            Assert.AreEqual(3, run.DropCount);
            Assert.AreEqual(33, Contamination.Percent(run.WrongDropCount, run.DropCount));
        }

        [Test]
        public void Items_DoNotRepeatUntilTheWholePoolHasBeenSeen()
        {
            var run = NewRun(itemCount: 6);
            var seen = new List<WasteItemData>();

            for (var i = 0; i < 6; i++)
            {
                seen.Add(run.CurrentItem);
                run.Sort(Right(run));
            }

            Assert.AreEqual(6, seen.Distinct().Count());
        }
    }
}

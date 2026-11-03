using System;
using System.Linq;
using NUnit.Framework;
using Recreo.Challenge;
using Recreo.Data;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    /// The combo bonus and golden items in Challenge mode (D40). Uses the config's defaults: combo after 5 first-try
    /// sorts in a row (+15), golden items after 5 sorts with a 1-in-12 chance, double points and +3 s.
    public class ChallengeComboGoldenTests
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

        /// roll: the golden chance roll (0 = always under the chance, 0.99 = never).
        ChallengeModel NewRun(double roll = 0.99)
        {
            var pool = Enumerable.Range(0, 8).Select(i => data.Item($"item_{i}", (WasteCategory)(i % 4))).ToList();
            return new ChallengeModel(pool, data.Challenge(), score, new Random(1), () => roll);
        }

        FieldItem Next(ChallengeModel run) => new(nextId++, run.TakeNext(), run.LifetimeSeconds);
        static WasteCategory Wrong(FieldItem item) => (WasteCategory)(((int)item.Data.Category + 1) % 4);

        ChallengeSortResult SortFirstTry(ChallengeModel run)
        {
            var item = Next(run);
            return run.Sort(item, item.Data.Category);
        }

        [Test]
        public void TheComboStarts_OnTheSixthFirstTrySortInARow()
        {
            var run = NewRun();
            var points = Enumerable.Range(0, 7).Select(_ => SortFirstTry(run).Sort.Points).ToArray();

            CollectionAssert.AreEqual(new[] { 10, 10, 10, 10, 10, 15, 15 }, points);
            Assert.AreEqual(80, run.Score); // 5 × 10 + 2 × 15
        }

        [Test]
        public void TheComboIsActive_AfterFiveInARow_AndTheTimeBonusStaysTheSame()
        {
            var run = NewRun();
            for (var i = 0; i < 4; i++) SortFirstTry(run);
            Assert.IsFalse(run.ComboActive);

            SortFirstTry(run);
            Assert.IsTrue(run.ComboActive);

            var sixth = SortFirstTry(run);
            Assert.IsTrue(sixth.Combo);
            Assert.AreEqual(2f, sixth.SecondsAdded);
        }

        [Test]
        public void AWrongDrop_EndsTheCombo()
        {
            var run = NewRun();
            for (var i = 0; i < 5; i++) SortFirstTry(run);
            var item = Next(run);

            run.Sort(item, Wrong(item));

            Assert.IsFalse(run.ComboActive);
            Assert.AreEqual(10, SortFirstTry(run).Sort.Points);
        }

        [Test]
        public void AMissedItem_EndsTheCombo()
        {
            var run = NewRun();
            for (var i = 0; i < 5; i++) SortFirstTry(run);

            run.Miss(Next(run));

            Assert.IsFalse(run.ComboActive);
            Assert.AreEqual(10, SortFirstTry(run).Sort.Points);
        }

        [Test]
        public void ASortAfterAMistake_ScoresNothing_AndEndsTheCombo()
        {
            var run = NewRun();
            for (var i = 0; i < 5; i++) SortFirstTry(run);
            var item = Next(run);
            run.Sort(item, Wrong(item));

            var late = run.Sort(item, item.Data.Category);

            Assert.AreEqual(0, late.Sort.Points);
            Assert.IsFalse(late.Combo);
            Assert.AreEqual(0, run.FirstTryRun);
        }

        [Test]
        public void NoGoldenItem_BeforeFiveSorts()
        {
            var run = NewRun(roll: 0);
            for (var i = 0; i < 4; i++) SortFirstTry(run);

            Assert.IsFalse(run.TryMakeGolden(Next(run)));
            Assert.AreEqual(0, run.GoldenAppeared);
        }

        [Test]
        public void AfterFiveSorts_TheChanceDecides()
        {
            var lucky = NewRun(roll: 0.05);   // under 1/12 ≈ 0.083
            var unlucky = NewRun(roll: 0.5);
            for (var i = 0; i < 5; i++) { SortFirstTry(lucky); SortFirstTry(unlucky); }

            var item = Next(lucky);
            Assert.IsTrue(lucky.TryMakeGolden(item));
            Assert.IsTrue(item.IsGolden);
            Assert.IsFalse(unlucky.TryMakeGolden(Next(unlucky)));
        }

        [Test]
        public void AGoldenItem_LastsSixtyPercentOfANormalItem()
        {
            var run = NewRun(roll: 0.05);
            for (var i = 0; i < 5; i++) SortFirstTry(run);

            var normal = run.LifetimeSeconds;
            var item = Next(run);
            Assert.IsTrue(run.TryMakeGolden(item));

            Assert.AreEqual(normal * 0.6f, item.LifetimeSeconds, 0.0001f);
            Assert.AreEqual(normal * 0.6f, item.TimeLeft, 0.0001f);
        }

        [Test]
        public void ANormalItem_KeepsItsFullLifetime()
        {
            var run = NewRun(roll: 0.99);
            for (var i = 0; i < 5; i++) SortFirstTry(run);

            var item = Next(run);
            Assert.IsFalse(run.TryMakeGolden(item));
            Assert.AreEqual(run.LifetimeSeconds, item.LifetimeSeconds, 0.0001f);
        }

        [Test]
        public void NeverTwoGoldenItems_OnScreenAtOnce()
        {
            var run = NewRun(roll: 0);
            for (var i = 0; i < 5; i++) SortFirstTry(run);
            var first = Next(run);
            var second = Next(run);

            Assert.IsTrue(run.TryMakeGolden(first));
            Assert.IsFalse(run.TryMakeGolden(second), "another golden item is still on screen");

            run.Sort(first, first.Data.Category);
            Assert.IsTrue(run.TryMakeGolden(Next(run)), "the first golden item has left the screen");
            Assert.AreEqual(2, run.GoldenAppeared);
        }

        [Test]
        public void AGoldenItem_StaysOnScreenAfterAWrongDrop_AndLeavesWhenMissed()
        {
            var run = NewRun(roll: 0);
            for (var i = 0; i < 5; i++) SortFirstTry(run);
            var golden = Next(run);
            run.TryMakeGolden(golden);

            run.Sort(golden, Wrong(golden));
            Assert.IsFalse(run.TryMakeGolden(Next(run)), "still on screen after a wrong drop");

            run.Miss(golden);
            Assert.IsTrue(run.TryMakeGolden(Next(run)), "gone after the miss");
        }

        [Test]
        public void GoldenFirstTry_GivesDoublePointsAndThreeSeconds()
        {
            var run = NewRun(roll: 0);
            for (var i = 0; i < 4; i++) SortFirstTry(run);
            var mistake = Next(run);
            run.Sort(mistake, Wrong(mistake)); // a wrong drop: the run of 4 ends, so no combo
            var filler = Next(run);
            run.Sort(filler, filler.Data.Category); // 5 sorts now, first-try run back to 1
            var golden = Next(run);
            run.TryMakeGolden(golden);

            var result = run.Sort(golden, golden.Data.Category);

            Assert.IsTrue(result.Golden);
            Assert.IsFalse(result.Combo);
            Assert.AreEqual(20, result.Sort.Points);
            Assert.AreEqual(3f, result.SecondsAdded);
            Assert.AreEqual(1, run.GoldenSortedFirstTry);
        }

        [Test]
        public void GoldenFirstTry_DuringACombo_GivesThirtyPoints()
        {
            var run = NewRun(roll: 0);
            for (var i = 0; i < 5; i++) SortFirstTry(run);
            var golden = Next(run);
            run.TryMakeGolden(golden);

            var result = run.Sort(golden, golden.Data.Category);

            Assert.IsTrue(result.Golden && result.Combo);
            Assert.AreEqual(30, result.Sort.Points);
            Assert.AreEqual(3f, result.SecondsAdded);
        }

        [Test]
        public void AGoldenItemsMistakes_CostOneLife_LikeAnyItem_AndEarnNothingLater()
        {
            var run = NewRun(roll: 0);
            for (var i = 0; i < 5; i++) SortFirstTry(run);
            var golden = Next(run);
            run.TryMakeGolden(golden);

            var wrong = run.Sort(golden, Wrong(golden));
            var late = run.Sort(golden, golden.Data.Category);

            Assert.AreEqual(2, wrong.LivesLeft);
            Assert.AreEqual(0, late.Sort.Points);
            Assert.AreEqual(0f, late.SecondsAdded);
            Assert.IsFalse(late.Golden);
            Assert.AreEqual(0, run.GoldenSortedFirstTry);
            Assert.AreEqual(1, run.GoldenAppeared);
        }

        [Test]
        public void AGoldenItem_IsNeverAMysteryItem()
        {
            var run = NewRun(roll: 0);
            for (var i = 0; i < 5; i++) SortFirstTry(run);
            var item = Next(run);
            Assert.IsTrue(run.TryMakeGolden(item));

            Assert.IsFalse(run.TryMakeMystery(item, 0.0));
            Assert.IsFalse(item.IsMystery);
        }
    }
}

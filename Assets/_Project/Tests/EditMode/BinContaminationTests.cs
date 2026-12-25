using System;
using NUnit.Framework;
using Recreo.Data;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    /// Batch contamination (D89): dirt from wrong sorts, the limit, the batch and what cleaning costs; and the level's side
    /// of it (the points taken off, the results' numbers and the mistakes list).
    public class BinContaminationTests
    {
        [Test]
        public void EachWrongSort_MakesTheBinDirtier_UntilTheLimitContaminatesIt()
        {
            var bin = new BinContaminationState(3);
            Assert.IsFalse(bin.AddWrong());
            Assert.AreEqual(1f / 3f, bin.Dirt, 1e-5f);
            Assert.IsFalse(bin.AddWrong());
            Assert.AreEqual(2f / 3f, bin.Dirt, 1e-5f);
            Assert.IsFalse(bin.IsContaminated, "two steps of dirt, not yet contaminated");
            Assert.IsTrue(bin.AddWrong(), "the third wrong sort contaminates it");
            Assert.IsTrue(bin.IsContaminated);
            Assert.AreEqual(1f, bin.Dirt, 1e-5f);
            Assert.IsFalse(bin.AddWrong(), "already contaminated: not 'made contaminated' again");
            Assert.AreEqual(3, bin.WrongSorts);
        }

        [Test]
        public void LimitZero_IsOff()
        {
            var bin = new BinContaminationState(0);
            for (var i = 0; i < 10; i++) Assert.IsFalse(bin.AddWrong());
            Assert.IsFalse(bin.IsContaminated);
            Assert.AreEqual(0f, bin.Dirt);
        }

        [Test]
        public void Cleaning_LosesTheBatch_AndLeavesTheBinCleanAndEmpty()
        {
            var bin = new BinContaminationState(2);
            bin.AddToBatch(10);
            bin.AddToBatch(5);
            bin.AddWrong();
            bin.AddWrong();

            var loss = bin.Clean();

            Assert.AreEqual(2, loss.Items);
            Assert.AreEqual(15, loss.Points);
            Assert.IsFalse(bin.IsContaminated);
            Assert.AreEqual(0f, bin.Dirt);
            Assert.AreEqual(0, bin.BatchItems);
            Assert.AreEqual(0, bin.BatchPoints);
        }

        [Test]
        public void EmptyingAFullBin_KeepsItsPoints_ButTheDirtStays()
        {
            var bin = new BinContaminationState(3);
            bin.AddToBatch(10);
            bin.AddWrong();

            bin.BankBatch();

            Assert.AreEqual(0, bin.BatchItems);
            Assert.AreEqual(0, bin.BatchPoints);
            Assert.AreEqual(1, bin.WrongSorts, "only cleaning removes the dirt");
            bin.AddToBatch(5);
            bin.AddWrong();
            bin.AddWrong();
            Assert.AreEqual(5, bin.Clean().Points, "only the batch since the bin was emptied is lost");
        }

        [Test]
        public void Soil_SetsTheDirt_ForTheTutorial()
        {
            var bin = new BinContaminationState(0);
            bin.Soil(2, 3);
            Assert.AreEqual(3, bin.Limit);
            Assert.IsFalse(bin.IsContaminated);
            Assert.IsTrue(bin.AddWrong(), "one more wrong sort contaminates it");
        }

        [Test]
        public void Reset_CleansAndEmpties_WithANewLimit()
        {
            var bin = new BinContaminationState(1);
            bin.AddToBatch(10);
            bin.AddWrong();
            bin.Reset(4);
            Assert.AreEqual(4, bin.Limit);
            Assert.IsFalse(bin.IsContaminated);
            Assert.AreEqual(0, bin.BatchPoints);
        }

        // The level's side (LevelModel, LevelResult).

        static readonly WasteCategory[] TwoBins = { WasteCategory.Paper, WasteCategory.PlasticMetal };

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

        LevelModel NewLevel(params WasteItemData[] items) =>
            new(data.Level(2, TwoBins, items), data.Scoring(), score, new Random(5));

        [Test]
        public void ForfeitBatch_TakesThePointsOff_AndCountsTheLoss()
        {
            var paper = data.Item("paper", WasteCategory.Paper);
            var can = data.Item("can", WasteCategory.PlasticMetal);
            var level = NewLevel(paper, can);
            level.Sort(new FieldItem(1, paper, 10f), WasteCategory.Paper);
            level.Sort(new FieldItem(2, can, 10f), WasteCategory.PlasticMetal);
            Assert.AreEqual(20, score.Value);

            var taken = level.ForfeitBatch(new BatchLoss(1, 10));

            Assert.AreEqual(10, taken);
            Assert.AreEqual(10, score.Value);
            Assert.AreEqual(1, level.ContaminatedBins);
            Assert.AreEqual(1, level.ItemsLost);
            Assert.AreEqual(10, level.PointsLost);
        }

        [Test]
        public void ForfeitBatch_NeverTakesTheScoreBelowZero()
        {
            var paper = data.Item("paper", WasteCategory.Paper);
            var level = NewLevel(paper);
            Assert.AreEqual(0, level.ForfeitBatch(new BatchLoss(2, 30)));
            Assert.AreEqual(0, score.Value);
            Assert.AreEqual(1, level.ContaminatedBins, "an empty or unpaid batch still counts as a contaminated bin");
        }

        [Test]
        public void Mistakes_ListsWrongDropsAndMisses_EachOnce_InOrder()
        {
            var paper = data.Item("paper", WasteCategory.Paper);
            var can = data.Item("can", WasteCategory.PlasticMetal);
            var box = data.Item("box", WasteCategory.Paper);
            var level = NewLevel(paper, can, box);
            var canOnField = new FieldItem(2, can, 10f);
            level.Sort(canOnField, WasteCategory.Paper);
            level.Sort(canOnField, WasteCategory.Paper);
            level.Miss(new FieldItem(1, paper, 10f));
            level.Sort(new FieldItem(3, box, 10f), WasteCategory.Paper);

            CollectionAssert.AreEqual(new[] { can, paper }, level.Mistakes);
        }

        [Test]
        public void TheResult_CarriesTheContaminationNumbers_AndWhetherItWasOn()
        {
            var paper = data.Item("paper", WasteCategory.Paper);
            var level = NewLevel(paper);
            level.Sort(new FieldItem(1, paper, 10f), WasteCategory.Paper);
            level.ForfeitBatch(new BatchLoss(1, 10));

            var result = LevelResult.Create(level, score.Value, new LevelTimer(60f), data.Scoring());

            Assert.IsFalse(result.ContaminationOn, "the test level's Contaminate After is 0");
            Assert.AreEqual(1, result.ContaminatedBins);
            Assert.AreEqual(1, result.ItemsLost);
            Assert.AreEqual(10, result.PointsLost);
            Assert.AreEqual(0, result.ItemsScore);
        }
    }
}

using System;
using System.Linq;
using NUnit.Framework;
using Recreo.Challenge;
using Recreo.Data;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    public class BinContaminationTests
    {
        static readonly WasteCategory[] TwoBins = { WasteCategory.Paper, WasteCategory.PlasticMetal };

        TestData data;

        [SetUp]
        public void SetUp() => data = new TestData();

        [TearDown]
        public void TearDown() => data.DestroyAll();

        [Test]
        public void ABinWithNoDrops_IsAtZero_AndHasNoDrops()
        {
            var bins = new BinContamination();

            Assert.IsFalse(bins.HasDrops(WasteCategory.Glass));
            Assert.AreEqual(0f, bins.Rate(WasteCategory.Glass));
            Assert.AreEqual(0, bins.Percent(WasteCategory.Glass));
        }

        [Test]
        public void EachBin_CountsOnlyItsOwnDrops()
        {
            var bins = new BinContamination();
            bins.Record(WasteCategory.Paper, false);
            bins.Record(WasteCategory.Paper, true);
            bins.Record(WasteCategory.Paper, false);
            bins.Record(WasteCategory.Glass, true);

            Assert.AreEqual(3, bins.Drops(WasteCategory.Paper));
            Assert.AreEqual(1, bins.WrongDrops(WasteCategory.Paper));
            Assert.AreEqual(33, bins.Percent(WasteCategory.Paper));
            Assert.AreEqual(100, bins.Percent(WasteCategory.Glass));
            Assert.IsFalse(bins.HasDrops(WasteCategory.PlasticMetal));
        }

        [Test]
        public void Level_AWrongDrop_CountsAgainstTheBinItWentInto()
        {
            var paperItem = data.Item("paper", WasteCategory.Paper);
            var level = new LevelModel(data.Level(1, TwoBins, paperItem), data.Scoring(), new ScoreModel(), new Random(1));
            var item = new FieldItem(0, level.TakeNext(), 10f);

            level.Sort(item, WasteCategory.PlasticMetal); // wrong: into Plastic & Metal
            level.Sort(item, WasteCategory.Paper);        // right

            Assert.AreEqual(100, level.PerBin.Percent(WasteCategory.PlasticMetal));
            Assert.AreEqual(1, level.PerBin.Drops(WasteCategory.Paper));
            Assert.AreEqual(0, level.PerBin.Percent(WasteCategory.Paper));
        }

        [Test]
        public void Level_AMissedItem_IsNotADrop()
        {
            var item1 = data.Item("a", WasteCategory.Paper);
            var level = new LevelModel(data.Level(1, TwoBins, item1), data.Scoring(), new ScoreModel(), new Random(1));

            level.Miss(new FieldItem(0, level.TakeNext(), 10f));

            Assert.IsFalse(level.PerBin.HasDrops(WasteCategory.Paper));
            Assert.IsFalse(level.PerBin.HasDrops(WasteCategory.PlasticMetal));
        }

        [Test]
        public void Challenge_RecordsEveryDropPerBin()
        {
            var pool = new[] { data.Item("glass", WasteCategory.Glass) };
            var model = new ChallengeModel(pool, data.Challenge(), new ScoreModel(), new Random(1));
            var item = new FieldItem(0, model.TakeNext(), 9f);

            model.Sort(item, WasteCategory.General); // wrong
            model.Sort(item, WasteCategory.Glass);   // right

            Assert.AreEqual(100, model.PerBin.Percent(WasteCategory.General));
            Assert.AreEqual(0, model.PerBin.Percent(WasteCategory.Glass));
            Assert.AreEqual(new[] { 1, 1 }, new[] { WasteCategory.General, WasteCategory.Glass }.Select(model.PerBin.Drops).ToArray());
        }

        [Test]
        public void ANewLevel_StartsWithCleanBins()
        {
            var item1 = data.Item("a", WasteCategory.Paper);
            var levelData = data.Level(1, TwoBins, item1);
            var first = new LevelModel(levelData, data.Scoring(), new ScoreModel(), new Random(1));
            first.Sort(new FieldItem(0, first.TakeNext(), 10f), WasteCategory.PlasticMetal);

            var retry = new LevelModel(levelData, data.Scoring(), new ScoreModel(), new Random(1));

            Assert.IsFalse(retry.PerBin.HasDrops(WasteCategory.PlasticMetal));
        }
    }
}

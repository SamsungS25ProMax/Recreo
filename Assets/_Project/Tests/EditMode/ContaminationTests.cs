using System;
using System.Linq;
using NUnit.Framework;
using Recreo.Data;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    public class ContaminationTests
    {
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

        LevelModel NewLevel(int items) => new(
            data.Level(1, TwoBins, Enumerable.Range(0, items).Select(i => data.Item($"i{i}", TwoBins[i % 2])).ToArray()),
            data.Scoring(), score, new Random(2));

        static WasteCategory Wrong(FieldItem item) =>
            item.Data.Category == WasteCategory.Paper ? WasteCategory.PlasticMetal : WasteCategory.Paper;

        /// One wrong drop on the first item, then every item sorted correctly.
        static void PlayWithOneMistake(LevelModel level)
        {
            var first = new FieldItem(0, level.TakeNext(), 10f);
            level.Sort(first, Wrong(first));
            level.Sort(first, first.Data.Category);
            for (var next = level.TakeNext(); next != null; next = level.TakeNext())
                level.Sort(new FieldItem(level.SpawnedCount, next, 10f), next.Category);
        }

        [TestCase(0, 0, 0)]
        [TestCase(0, 8, 0)]
        [TestCase(1, 5, 20)]
        [TestCase(1, 3, 33)]
        [TestCase(2, 3, 67)]
        [TestCase(1, 8, 13)]
        [TestCase(4, 4, 100)]
        public void Percent_IsWrongDropsOverAllDrops_Rounded(int wrong, int total, int expected)
        {
            Assert.AreEqual(expected, Contamination.Percent(wrong, total));
        }

        [Test]
        public void Level_StartsWithNoDrops()
        {
            var level = NewLevel(4);

            Assert.AreEqual(0, level.DropCount);
            Assert.AreEqual(0f, level.ContaminationRate);
        }

        [Test]
        public void Level_CountsEveryWrongDrop_AndEveryDrop()
        {
            var level = NewLevel(4);

            PlayWithOneMistake(level);

            Assert.AreEqual(1, level.WrongDropCount);
            Assert.AreEqual(5, level.DropCount);
            Assert.AreEqual(0.2f, level.ContaminationRate, 0.0001f);
        }

        [Test]
        public void LevelResult_CarriesTheContaminationRate()
        {
            var level = NewLevel(8);
            PlayWithOneMistake(level);

            var result = LevelResult.Create(level, score.Value, new LevelTimer(60f), data.Scoring());

            Assert.AreEqual(1, result.WrongDrops);
            Assert.AreEqual(9, result.TotalDrops);
            Assert.AreEqual(11, result.ContaminationPercent);
        }
    }
}

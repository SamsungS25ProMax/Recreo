using NUnit.Framework;
using Recreo.Data;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    public class ScoringTests
    {
        TestData data;
        ScoringConfig scoring;

        [SetUp]
        public void SetUp()
        {
            data = new TestData();
            scoring = data.Scoring();
        }

        [TearDown]
        public void TearDown() => data.DestroyAll();

        [TestCase(1, 10)]
        [TestCase(2, 5)]
        [TestCase(3, 2)]
        [TestCase(7, 2)]
        public void PointsForAttempt_FollowsTheDecidedTable(int attempt, int expected)
        {
            Assert.AreEqual(expected, scoring.PointsForAttempt(attempt));
        }

        [Test]
        public void TimeBonus_DefaultsToOnePointPerSecond()
        {
            Assert.AreEqual(1, scoring.TimeBonusPerSecond);
        }

        [TestCase(1f, 3)]
        [TestCase(0.9f, 3)]
        [TestCase(0.89f, 2)]
        [TestCase(0.7f, 2)]
        [TestCase(0.69f, 1)]
        [TestCase(0.5f, 1)]
        [TestCase(0.49f, 0)]
        [TestCase(0f, 0)]
        public void StarRating_UsesTable32Thresholds(float accuracy, int expectedStars)
        {
            Assert.AreEqual(expectedStars, StarRating.Calculate(accuracy, scoring));
        }

        [Test]
        public void StarRating_ExactFractionsHitTheirThreshold()
        {
            Assert.AreEqual(3, StarRating.Calculate(9f / 10f, scoring));
            Assert.AreEqual(2, StarRating.Calculate(7f / 10f, scoring));
            Assert.AreEqual(1, StarRating.Calculate(4f / 8f, scoring));
        }

        [Test]
        public void ScoreModel_AddRaisesChangedWithNewTotal()
        {
            var score = new ScoreModel();
            var reported = -1;
            score.Changed += value => reported = value;

            score.Add(10);
            score.Add(5);

            Assert.AreEqual(15, reported);
        }

        [Test]
        public void ScoreModel_ResetReturnsToZero()
        {
            var score = new ScoreModel();
            score.Add(10);

            score.Reset();

            Assert.AreEqual(0, score.Value);
        }
    }
}

using NUnit.Framework;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    /// The skill check's reward (D56): the multiplier table and how the multiplied sorts are used up.
    public class SkillMultiplierTests
    {
        static readonly float[] Table = { 1f, 1.2f, 1.4f, 1.6f, 1.8f, 2f };

        [TestCase(0, 1f)]
        [TestCase(1, 1.2f)]
        [TestCase(3, 1.6f)]
        [TestCase(5, 2f)]
        [TestCase(9, 2f)]
        public void For_PicksTheValueForTheHits(int hits, float expected)
        {
            Assert.AreEqual(expected, SkillMultiplier.For(Table, hits), 1e-4f);
        }

        [Test]
        public void For_AnEmptyTable_GivesNoMultiplier()
        {
            Assert.AreEqual(1f, SkillMultiplier.For(new float[0], 3));
        }

        [Test]
        public void Apply_UsesASortOnlyWhenPointsAreEarned()
        {
            var multiplier = new SkillMultiplier();
            multiplier.Set(2f, 2);

            Assert.AreEqual(0, multiplier.Apply(0, out _));
            Assert.AreEqual(2, multiplier.SortsLeft);

            Assert.AreEqual(20, multiplier.Apply(10, out var used));
            Assert.AreEqual(2f, used);
            Assert.AreEqual(10, multiplier.Apply(5, out _));
            Assert.IsFalse(multiplier.Active);

            Assert.AreEqual(10, multiplier.Apply(10, out used));
            Assert.AreEqual(1f, used);
        }

        [Test]
        public void Apply_RoundsToWholePoints()
        {
            var multiplier = new SkillMultiplier();
            multiplier.Set(1.4f, 1);

            Assert.AreEqual(3, multiplier.Apply(2, out _), "2 × 1.4 = 2.8");
        }

        [Test]
        public void Set_OneOrNoSorts_ClearsIt()
        {
            var multiplier = new SkillMultiplier();
            multiplier.Set(1.8f, 5);

            multiplier.Set(1f, 5);
            Assert.IsFalse(multiplier.Active);

            multiplier.Set(1.8f, 0);
            Assert.IsFalse(multiplier.Active);
            Assert.AreEqual(1f, multiplier.Value);
        }
    }
}

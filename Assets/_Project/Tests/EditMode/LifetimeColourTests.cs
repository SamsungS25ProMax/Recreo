using NUnit.Framework;
using Recreo.Data;
using Recreo.Gameplay;
using UnityEngine;

namespace Recreo.Tests
{
    /// The timer outline's colour for the time an item has left (D48): white for the first half, then yellow, orange
    /// and red as it is about to disappear. The shares and colours are PlayFieldConfig's defaults (the developer's
    /// choice); the real asset's values are checked in ContentTests.
    public class LifetimeColourTests
    {
        PlayFieldConfig look;

        [SetUp]
        public void SetUp() => look = ScriptableObject.CreateInstance<PlayFieldConfig>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(look);

        static void AssertColour(Color expected, Color actual) =>
            Assert.IsTrue(Vector4.Distance(expected, actual) < 0.001f, $"expected {expected}, got {actual}");

        [Test]
        public void TheDefaults_AreTheDevelopersStops()
        {
            Assert.AreEqual(0.55f, look.WhiteUntil, 1e-5f);
            Assert.AreEqual(0.5f, look.YellowAt, 1e-5f);
            Assert.AreEqual(0.3f, look.OrangeAt, 1e-5f);
            Assert.AreEqual(0.15f, look.RedAt, 1e-5f);
        }

        [TestCase(1f)]
        [TestCase(0.8f)]
        [TestCase(0.55f)]
        public void WhileMoreThanHalfIsLeft_ItIsWhite(float left) => AssertColour(Color.white, LifetimeColour.For(left, look));

        [Test]
        public void AtTheStops_ItIsYellowOrangeAndRed()
        {
            AssertColour(look.YellowColor, LifetimeColour.For(0.5f, look));
            AssertColour(look.OrangeColor, LifetimeColour.For(0.3f, look));
            AssertColour(look.RedColor, LifetimeColour.For(0.15f, look));
        }

        [TestCase(0.1f)]
        [TestCase(0f)]
        public void NearTheEnd_ItStaysRed(float left) => AssertColour(look.RedColor, LifetimeColour.For(left, look));

        [Test]
        public void BetweenStops_ItBlends()
        {
            var between = LifetimeColour.For(0.4f, look);
            AssertColour(Color.Lerp(look.OrangeColor, look.YellowColor, 0.5f), between);
        }

        [Test]
        public void OutOfRangeValues_AreClamped()
        {
            AssertColour(Color.white, LifetimeColour.For(2f, look));
            AssertColour(look.RedColor, LifetimeColour.For(-1f, look));
        }
    }
}

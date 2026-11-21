using NUnit.Framework;
using Recreo.Common;
using Recreo.Data;

namespace Recreo.Tests
{
    /// D69: the timing of a menu screen's entrance after a camera move.
    public class MenuEntranceTests
    {
        [Test]
        public void EachElement_StartsOneStaggerAfterTheOneAbove_AndTakesTheSameTime()
        {
            const float seconds = 0.5f, stagger = 0.1f;
            Assert.AreEqual(0f, MenuEntrance.Progress(0f, 0, seconds, stagger));
            Assert.AreEqual(0f, MenuEntrance.Progress(0.2f, 2, seconds, stagger), "the third element starts at 0.2 s");
            Assert.AreEqual(0.5f, MenuEntrance.Progress(0.45f, 2, seconds, stagger), 1e-5f);
            Assert.AreEqual(1f, MenuEntrance.Progress(0.7f, 2, seconds, stagger), "and is in place at 0.7 s");
            Assert.AreEqual(0.7f, MenuEntrance.Total(3, seconds, stagger), 1e-5f);
            Assert.AreEqual(seconds, MenuEntrance.Total(1, seconds, stagger), 1e-5f);
        }

        [TestCase(MenuAppearEase.Smooth)]
        [TestCase(MenuAppearEase.Gentle)]
        [TestCase(MenuAppearEase.Springy)]
        public void EveryCurve_StartsAtZero_AndEndsInPlace(MenuAppearEase ease)
        {
            Assert.AreEqual(0f, MenuEntrance.Curve(ease, 0f), 1e-4f);
            Assert.AreEqual(1f, MenuEntrance.Curve(ease, 1f), 1e-4f);
        }

        [Test]
        public void ASlowFrame_CannotSkipTheEntrance()
        {
            Assert.LessOrEqual(MenuEntrance.MaxStep, 0.05f,
                "one frame may move the entrance on by at most a few hundredths of a second");
        }
    }
}

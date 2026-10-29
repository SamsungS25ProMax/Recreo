using NUnit.Framework;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    public class StreakCounterTests
    {
        [Test]
        public void FirstTrySorts_GrowTheStreak()
        {
            var streak = new StreakCounter();

            streak.Hit(true);
            streak.Hit(true);

            Assert.AreEqual(3, streak.Hit(true));
        }

        [Test]
        public void ARetriedSort_OrAMistake_RestartsIt()
        {
            var streak = new StreakCounter();
            streak.Hit(true);
            streak.Hit(true);

            Assert.AreEqual(0, streak.Hit(false));

            streak.Hit(true);
            streak.Reset();
            Assert.AreEqual(0, streak.Count);
        }
    }
}

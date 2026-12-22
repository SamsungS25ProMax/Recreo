using NUnit.Framework;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    /// The careless passer-by's walk (D120): in at one side, out at the other, every throw on screen.
    public class PasserByTests
    {
        [TestCase(1, 2)]
        [TestCase(-1, 2)]
        [TestCase(1, 1)]
        public void Walk_CrossesTheScreen_AndThrowsEveryItemOnIt(int direction, int items)
        {
            var walk = new PasserByWalk();
            walk.Start(direction, 1400f, 960f, items);
            Assert.AreEqual(-direction * 1400f, walk.X, 0.01f);

            var thrown = 0;
            for (var i = 0; i < 1000 && walk.Walking; i++)
            {
                if (!walk.Tick(0.02f, 600f)) continue;
                thrown++;
                Assert.Less(System.Math.Abs(walk.X), 960f, "thrown off the screen");
            }
            Assert.AreEqual(items, thrown);
            Assert.IsFalse(walk.Walking);
            Assert.GreaterOrEqual(direction * walk.X, 1400f);
        }

        [Test]
        public void Walk_AfterALongFrame_StillThrowsEverythingBeforeLeaving()
        {
            var walk = new PasserByWalk();
            walk.Start(1, 1400f, 960f, 2);
            var thrown = 0;
            for (var i = 0; i < 10 && walk.Walking; i++) if (walk.Tick(10f, 600f)) thrown++;
            Assert.AreEqual(2, thrown);
            Assert.IsFalse(walk.Walking);
        }
    }
}

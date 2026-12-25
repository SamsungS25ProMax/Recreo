using System.Collections.Generic;
using NUnit.Framework;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    /// The stray cat's visit (D116).
    public class CatRunTests
    {
        const float Edge = 1200f, Reach = 100f;

        static CatRun Started(float itemX)
        {
            var run = new CatRun();
            run.Start(itemX, Edge, Reach);
            return run;
        }

        [Test]
        public void ComesFromTheNearSide_GrabsWithHisMouth_AndEscapesOnTheFarSide()
        {
            var run = Started(-500f);
            Assert.AreEqual(-Edge, run.X);
            Assert.AreEqual(1, run.Direction);
            Assert.AreEqual(CatStep.None, run.Tick(1f, 500f, true));
            Assert.AreEqual(CatStep.Grabbed, run.Tick(1f, 500f, true));
            Assert.AreEqual(-600f, run.X);
            Assert.AreEqual(CatStep.None, run.Tick(3f, 500f, false), "The item is held by him, so it no longer counts as there.");
            Assert.AreEqual(CatStep.Escaped, run.Tick(1f, 500f, false));
            Assert.AreEqual(CatState.Away, run.State);
        }

        [Test]
        public void MirroredFromTheRight()
        {
            var run = Started(500f);
            Assert.AreEqual(-1, run.Direction);
            Assert.AreEqual(CatStep.Grabbed, run.Tick(5f, 500f, true));
            Assert.AreEqual(600f, run.X);
        }

        [Test]
        public void Tapped_HeLeavesWithNothing_AndOnlyOnce()
        {
            var run = Started(0f);
            run.Tick(10f, 500f, true);
            Assert.IsTrue(run.Shoo());
            Assert.IsFalse(run.Shoo());
            Assert.AreEqual(CatStep.Gone, run.Tick(10f, 500f, true));
            Assert.IsFalse(run.Shoo());
        }

        [Test]
        public void ItemTakenBeforeHeArrives_HeLeavesWithNothing()
        {
            var run = Started(0f);
            Assert.AreEqual(CatStep.None, run.Tick(0.1f, 500f, false));
            Assert.AreEqual(CatState.Leaving, run.State);
            Assert.AreEqual(CatStep.Gone, run.Tick(10f, 500f, false));
        }

        [Test]
        public void DropsFromAbove_GrabsWhereHeLands_AndRunsOff()
        {
            var run = new CatRun();
            run.Start(-500f, Edge, Reach, 1000f);
            Assert.AreEqual(-600f, run.X, "his mouth is over the item from the start");
            Assert.AreEqual(CatStep.None, run.Tick(1f, 600f, true));
            Assert.AreEqual(400f, run.Height);
            Assert.AreEqual(CatStep.Grabbed, run.Tick(1f, 600f, true));
            Assert.AreEqual(0f, run.Height);
            Assert.AreEqual(CatStep.Escaped, run.Tick(10f, 600f, false));
        }

        [TestCase(true, true)]   // tapped in the air
        [TestCase(false, false)] // the item was taken while he fell
        public void DropsFromAbove_LeavesWithNothing(bool tapped, bool itemThere)
        {
            var run = new CatRun();
            run.Start(0f, Edge, Reach, 1000f);
            if (tapped)
            {
                Assert.IsTrue(run.Shoo());
                Assert.IsFalse(run.Shoo());
            }
            Assert.AreEqual(CatStep.None, run.Tick(5f, 600f, itemThere));
            Assert.AreEqual(CatState.Leaving, run.State);
            Assert.AreEqual(CatStep.Gone, run.Tick(10f, 600f, itemThere));
        }

        [Test]
        public void Pick_SkipsHeldItems_AndItemsThatRunOutBeforeHeArrives()
        {
            var held = new FieldItem(0, null, 10f);
            new ItemField(() => null, 1, 1f, 1f).SetHeld(held, true);
            var dying = new FieldItem(1, null, 2f);
            var good = new FieldItem(2, null, 10f);
            var random = new System.Random(1);
            Assert.AreSame(good, CatRun.Pick(new List<FieldItem> { held, dying, good }, _ => 2f, random));
            Assert.IsNull(CatRun.Pick(new List<FieldItem> { held, dying }, _ => 2f, random));
        }
    }
}

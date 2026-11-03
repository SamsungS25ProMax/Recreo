using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Recreo.Data;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    public class ItemFieldTests
    {
        TestData data;
        Queue<WasteItemData> source;
        List<FieldItem> spawned;
        List<FieldItem> expired;

        [SetUp]
        public void SetUp()
        {
            data = new TestData();
            spawned = new List<FieldItem>();
            expired = new List<FieldItem>();
        }

        [TearDown]
        public void TearDown() => data.DestroyAll();

        ItemField NewField(int items, int maxOnScreen = 2, float lifetime = 10f, float delay = 1f)
        {
            source = new Queue<WasteItemData>(Enumerable.Range(0, items).Select(i => data.Item($"i{i}", WasteCategory.Paper)));
            var field = new ItemField(() => source.Count > 0 ? source.Dequeue() : null, maxOnScreen, lifetime, delay);
            field.Spawned += spawned.Add;
            field.Expired += expired.Add;
            return field;
        }

        [Test]
        public void FirstItem_AppearsOnTheFirstTick()
        {
            var field = NewField(5);

            field.Tick(0.01f);

            Assert.AreEqual(1, spawned.Count);
            Assert.AreEqual(1, field.Active.Count);
        }

        [Test]
        public void Items_AppearOneDelayApart_UpToTheMaximum()
        {
            var field = NewField(5, maxOnScreen: 2, delay: 1f);

            field.Tick(0.01f);
            field.Tick(0.5f);
            Assert.AreEqual(1, field.Active.Count, "Still inside the gap between items.");

            field.Tick(0.6f);
            Assert.AreEqual(2, field.Active.Count);

            field.Tick(5f);
            Assert.AreEqual(2, field.Active.Count, "Never more than the maximum on screen.");
        }

        [Test]
        public void AnItem_ExpiresWhenItsTimeRunsOut()
        {
            var field = NewField(1, lifetime: 3f);
            field.Tick(0.01f);
            var item = field.Active[0];

            field.Tick(2f);
            Assert.IsEmpty(expired);
            field.Tick(1.5f);

            CollectionAssert.AreEqual(new[] { item }, expired);
            Assert.IsEmpty(field.Active);
        }

        [Test]
        public void AHeldItem_DoesNotExpire()
        {
            var field = NewField(1, lifetime: 3f);
            field.Tick(0.01f);
            var item = field.Active[0];

            field.SetHeld(item, true);
            field.Tick(10f);
            Assert.IsEmpty(expired, "The player is dragging it.");

            field.SetHeld(item, false);
            field.Tick(4f);
            Assert.AreEqual(1, expired.Count);
        }

        [Test]
        public void Removing_AnItem_FreesItsPlace_AfterTheGap()
        {
            var field = NewField(5, maxOnScreen: 1, delay: 1f);
            field.Tick(0.01f);
            field.Tick(2f); // the gap has long passed; the screen is full

            field.Remove(field.Active[0]);
            field.Tick(0.5f);
            Assert.IsEmpty(field.Active, "A new item waits for the gap after one leaves.");

            field.Tick(0.6f);
            Assert.AreEqual(1, field.Active.Count);
            Assert.AreEqual(2, spawned.Count);
        }

        [Test]
        public void IsEmpty_OnceEveryItemHasAppearedAndLeft()
        {
            var field = NewField(2, maxOnScreen: 2, delay: 0.1f);
            for (var i = 0; i < 5; i++) field.Tick(0.2f);
            Assert.AreEqual(2, field.Active.Count);
            Assert.IsFalse(field.IsEmpty);

            foreach (var item in field.Active.ToList()) field.Remove(item);
            field.Tick(0.2f);

            Assert.IsTrue(field.SourceEmpty);
            Assert.IsTrue(field.IsEmpty);
        }

        [Test]
        public void NewSettings_ApplyToItemsThatAppearAfterwards()
        {
            var field = NewField(5, maxOnScreen: 1, lifetime: 10f, delay: 0.1f);
            field.Tick(0.01f);
            var first = field.Active[0];

            field.LifetimeSeconds = 4f;
            field.MaxOnScreen = 2;
            field.Tick(0.2f);

            Assert.AreEqual(10f, first.LifetimeSeconds);
            Assert.AreEqual(2, field.Active.Count);
            Assert.AreEqual(4f, field.Active[1].LifetimeSeconds);
        }

        [Test]
        public void Stop_FreezesTheField()
        {
            var field = NewField(5, lifetime: 2f);
            field.Tick(0.01f);

            field.Stop();
            field.Tick(10f);

            Assert.AreEqual(1, field.Active.Count);
            Assert.IsEmpty(expired);
        }

        // Freeze (D53): no countdown moves, but new items still appear.
        [Test]
        public void Frozen_HoldsEveryCountdown_ButItemsStillAppear()
        {
            var field = NewField(5, maxOnScreen: 2, lifetime: 2f, delay: 1f);
            field.Tick(0.01f);
            var first = field.Active[0];

            field.Frozen = true;
            field.Tick(1.5f);
            field.Tick(5f);

            Assert.AreEqual(2f, first.TimeLeft, 1e-4f, "it appeared at the end of the first tick, so it had lost no time");
            Assert.AreEqual(2, field.Active.Count);
            Assert.IsEmpty(expired);

            field.Frozen = false;
            field.Tick(2.1f);
            Assert.AreEqual(2, expired.Count);
        }

        // Rescue (D54): a missed item comes back with a new lifetime, without counting as a new item.
        [Test]
        public void Return_BringsAMissedItemBack_WithANewLifetime()
        {
            var field = NewField(1, lifetime: 2f);
            field.Tick(0.01f);
            field.Tick(2f);
            var item = expired[0];

            field.Return(item, 3f);

            Assert.Contains(item, field.Active.ToList());
            Assert.IsTrue(item.Rescued);
            Assert.AreEqual(3f, item.TimeLeft);
            Assert.AreEqual(3f, item.LifetimeSeconds);
            Assert.AreEqual(1, spawned.Count);
        }

        [Test]
        public void Return_DoesNothing_OnceTheFieldIsStopped()
        {
            var field = NewField(1, lifetime: 2f);
            field.Tick(0.01f);
            field.Tick(2f);
            var item = expired[0];

            field.Stop();
            field.Return(item, 3f);

            Assert.IsEmpty(field.Active);
            Assert.IsFalse(item.Rescued);
        }
    }
}

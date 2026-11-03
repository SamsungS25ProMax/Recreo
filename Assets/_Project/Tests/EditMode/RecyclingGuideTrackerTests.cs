using System.Collections.Generic;
using NUnit.Framework;
using Recreo.Core;
using Recreo.Gameplay;
using Recreo.RecyclingGuide;

namespace Recreo.Tests
{
    public class RecyclingGuideTrackerTests
    {
        InMemoryRecyclingGuideStore store;
        RecyclingGuideTracker tracker;
        List<GuideCardUnlocked> published;

        [SetUp]
        public void SetUp()
        {
            store = new InMemoryRecyclingGuideStore();
            tracker = new RecyclingGuideTracker(store, new[] { "newspaper", "jam_jar", "used_paper_towel" });
            published = new List<GuideCardUnlocked>();
            EventBus<GuideCardUnlocked>.Subscribe(published.Add);
        }

        [TearDown]
        public void TearDown() => EventBus<GuideCardUnlocked>.Unsubscribe(published.Add);

        static ItemSorted FirstTry(string id) => new(true, 1, false, false, id);

        [Test]
        public void FirstTryCorrect_UnlocksTheCard_AndPublishesTheCount()
        {
            tracker.OnItemSorted(FirstTry("jam_jar"));

            Assert.IsTrue(store.IsUnlocked("jam_jar"));
            Assert.AreEqual(1, published.Count);
            Assert.AreEqual("jam_jar", published[0].ItemId);
            Assert.AreEqual(1, published[0].UnlockedCount);
            Assert.AreEqual(3, published[0].TotalCount);
            Assert.IsFalse(published[0].IsComplete);
        }

        [Test]
        public void CorrectAfterAMistake_DoesNotUnlock()
        {
            tracker.OnItemSorted(new ItemSorted(true, 2, false, false, "jam_jar"));

            Assert.IsFalse(store.IsUnlocked("jam_jar"));
            Assert.IsEmpty(published);
        }

        [Test]
        public void WrongDrop_DoesNotUnlock()
        {
            tracker.OnItemSorted(new ItemSorted(false, 1, false, false, "jam_jar"));

            Assert.IsFalse(store.IsUnlocked("jam_jar"));
            Assert.IsEmpty(published);
        }

        [Test]
        public void UnknownOrMissingId_IsIgnored()
        {
            tracker.OnItemSorted(FirstTry("not_an_item"));
            tracker.OnItemSorted(FirstTry(null));

            Assert.AreEqual(0, tracker.UnlockedCount);
            Assert.IsEmpty(published);
        }

        [Test]
        public void AnUnlockedCard_IsNotAnnouncedAgain()
        {
            tracker.OnItemSorted(FirstTry("used_paper_towel"));
            tracker.OnItemSorted(FirstTry("used_paper_towel"));

            Assert.AreEqual(1, published.Count);
            Assert.AreEqual(1, tracker.UnlockedCount);
        }

        [Test]
        public void TheLastCard_CompletesTheGuide()
        {
            tracker.OnItemSorted(FirstTry("newspaper"));
            tracker.OnItemSorted(FirstTry("jam_jar"));
            tracker.OnItemSorted(FirstTry("used_paper_towel"));

            Assert.AreEqual(3, published.Count);
            Assert.IsTrue(published[2].IsComplete);
        }
    }
}

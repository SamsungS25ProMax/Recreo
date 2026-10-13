using NUnit.Framework;
using Recreo.Core;

namespace Recreo.Tests
{
    public class EventBusTests
    {
        readonly struct TestEvent
        {
            public readonly int Value;
            public TestEvent(int value) => Value = value;
        }

        int received;

        void OnTestEvent(TestEvent evt) => received = evt.Value;

        [SetUp]
        public void SetUp() => received = 0;

        [TearDown]
        public void TearDown() => EventBus<TestEvent>.Unsubscribe(OnTestEvent);

        [Test]
        public void Publish_ReachesSubscriber()
        {
            EventBus<TestEvent>.Subscribe(OnTestEvent);

            EventBus<TestEvent>.Publish(new TestEvent(7));

            Assert.AreEqual(7, received);
        }

        [Test]
        public void Unsubscribe_StopsDelivery()
        {
            EventBus<TestEvent>.Subscribe(OnTestEvent);
            EventBus<TestEvent>.Unsubscribe(OnTestEvent);

            EventBus<TestEvent>.Publish(new TestEvent(7));

            Assert.AreEqual(0, received);
        }
    }
}

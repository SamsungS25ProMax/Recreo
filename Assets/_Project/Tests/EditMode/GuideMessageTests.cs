using System.Collections.Generic;
using NUnit.Framework;
using Recreo.Data;
using Recreo.Gameplay;

namespace Recreo.Tests
{
    public class GuideMessageTests
    {
        TestData data;
        FakeText text;

        [SetUp]
        public void SetUp()
        {
            data = new TestData();
            text = new FakeText(new Dictionary<string, string>
            {
                { "category.glass.reason", "Botol dan balang kaca boleh dikitar semula." },
                { "item.coffee_jar.hint", "Kosongkan dan bilas dahulu." }
            });
        }

        [TearDown]
        public void TearDown() => data.DestroyAll();

        [Test]
        public void Reason_IsTheItemsOwn_OrItsBins()
        {
            Assert.AreEqual("Kosongkan dan bilas dahulu.",
                GuideMessage.Reason(data.Item("coffee_jar", WasteCategory.Glass), text));
            Assert.AreEqual("Botol dan balang kaca boleh dikitar semula.",
                GuideMessage.Reason(data.Item("jam_jar", WasteCategory.Glass), text));
        }
    }
}

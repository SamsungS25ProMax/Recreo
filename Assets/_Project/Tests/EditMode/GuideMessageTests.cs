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
                { TextKeys.GuideGoesIn, "Item ini dimasukkan ke tong <b>{0}</b>." },
                { "category.glass", "Kaca" },
                { "category.glass.reason", "Botol dan balang kaca boleh dikitar semula." },
                { "item.coffee_jar.hint", "Kosongkan dan bilas dahulu." }
            });
        }

        [TearDown]
        public void TearDown() => data.DestroyAll();

        [Test]
        public void Build_NamesTheCorrectBinAndGivesTheReason()
        {
            var item = data.Item("jam_jar", WasteCategory.Glass);

            var message = GuideMessage.Build(item, text);

            StringAssert.Contains("<b>Kaca</b>", message);
            StringAssert.Contains("Botol dan balang kaca boleh dikitar semula.", message);
        }

        [Test]
        public void Build_AppendsTheItemHintWhenPresent()
        {
            var item = data.Item("coffee_jar", WasteCategory.Glass);

            var message = GuideMessage.Build(item, text);

            StringAssert.EndsWith("Kosongkan dan bilas dahulu.", message);
        }

        [Test]
        public void Build_OmitsTheHintLineWhenThereIsNone()
        {
            var item = data.Item("jam_jar", WasteCategory.Glass);

            var message = GuideMessage.Build(item, text);

            StringAssert.EndsWith("Botol dan balang kaca boleh dikitar semula.", message);
        }

        [Test]
        public void WithReason_AppendsItemHintWhenRequestedAndPresent()
        {
            var item = data.Item("coffee_jar", WasteCategory.Glass);

            var withReason = GuideMessage.WithReason("+10", item, text, true);
            var skipped = GuideMessage.WithReason("+10", item, text, false);

            Assert.AreEqual("+10\n<color=#F6F2E9><size=64%>Kosongkan dan bilas dahulu.</size></color>", withReason);
            Assert.AreEqual("+10", skipped);
        }

        [Test]
        public void WithReason_ReturnsHeadlineUnchangedWhenItemHasNoHint()
        {
            var item = data.Item("jam_jar", WasteCategory.Glass);

            Assert.AreEqual("Wrong!", GuideMessage.WithReason("Wrong!", item, text, true));
        }
    }
}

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
                { "item.broken_mirror.hint", "Cermin bukan kaca botol." }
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
            var item = data.Item("broken_mirror", WasteCategory.Glass);

            var message = GuideMessage.Build(item, text);

            StringAssert.EndsWith("Cermin bukan kaca botol.", message);
        }

        [Test]
        public void Build_OmitsTheHintLineWhenThereIsNone()
        {
            var item = data.Item("jam_jar", WasteCategory.Glass);

            var message = GuideMessage.Build(item, text);

            StringAssert.EndsWith("Botol dan balang kaca boleh dikitar semula.", message);
        }
    }
}

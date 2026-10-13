using System.Collections.Generic;
using NUnit.Framework;
using Recreo.Core;

namespace Recreo.Tests
{
    public class LocalizerTests
    {
        Localizer localizer;

        [SetUp]
        public void SetUp()
        {
            localizer = new Localizer(new Dictionary<string, IReadOnlyDictionary<string, string>>
            {
                { "ms", new Dictionary<string, string> { { "menu.play", "Main" }, { "hud.score", "Skor: {0}" }, { "blank", "" } } },
                { "en", new Dictionary<string, string> { { "menu.play", "Play" }, { "hud.score", "Score: {0}" },
                    { "only.en", "English only" }, { "blank", "Filled in English" } } }
            }, "ms", "en");
        }

        [Test]
        public void Get_ReturnsTheCurrentLanguage()
        {
            Assert.AreEqual("Main", localizer.Get("menu.play"));
        }

        [Test]
        public void SetLanguage_SwitchesAndRaisesLanguageChanged()
        {
            var raised = 0;
            localizer.LanguageChanged += () => raised++;

            localizer.SetLanguage("en");

            Assert.AreEqual("Play", localizer.Get("menu.play"));
            Assert.AreEqual(1, raised);
        }

        [Test]
        public void SetLanguage_IgnoresUnknownLanguages()
        {
            localizer.SetLanguage("fr");

            Assert.AreEqual("ms", localizer.Language);
        }

        [Test]
        public void MissingKey_FallsBackToTheFallbackLanguage()
        {
            Assert.AreEqual("English only", localizer.Get("only.en"));
        }

        [Test]
        public void EmptyValue_FallsBackToTheFallbackLanguage()
        {
            Assert.AreEqual("Filled in English", localizer.Get("blank"));
        }

        [Test]
        public void KeyMissingEverywhere_ReturnsTheKeyAndReportsItOnce()
        {
            var reported = new List<string>();
            localizer.MissingKey += reported.Add;

            var first = localizer.Get("no.such.key");
            localizer.Get("no.such.key");

            Assert.AreEqual("no.such.key", first);
            CollectionAssert.AreEqual(new[] { "no.such.key" }, reported);
        }

        [Test]
        public void TryGet_IsFalseForAMissingKey()
        {
            Assert.IsFalse(localizer.TryGet("no.such.key", out _));
            Assert.IsTrue(localizer.TryGet("menu.play", out var value));
            Assert.AreEqual("Main", value);
        }

        [Test]
        public void Format_FillsInTheValues()
        {
            Assert.AreEqual("Skor: 120", localizer.Format("hud.score", 120));
        }

        [Test]
        public void UnknownStartingLanguage_UsesTheFallback()
        {
            var other = new Localizer(new Dictionary<string, IReadOnlyDictionary<string, string>>
            {
                { "en", new Dictionary<string, string> { { "menu.play", "Play" } } }
            }, "xx", "en");

            Assert.AreEqual("en", other.Language);
        }
    }
}

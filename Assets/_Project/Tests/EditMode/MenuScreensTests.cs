using NUnit.Framework;
using Recreo.Common;
using Recreo.Data;
using UnityEngine;

namespace Recreo.Tests
{
    /// D69/D70: the menu scene's screens: which keep the town sharp, when a switch flies the camera, the default times.
    public class MenuScreensTests
    {
        [Test]
        public void OnlyTheMainMenu_KeepsTheTownSharp()
        {
            Assert.IsFalse(MenuScreens.IsCalm(MenuScreen.MainMenu));
            foreach (var screen in new[] { MenuScreen.RecyclingGuide, MenuScreen.Achievements, MenuScreen.Leaderboard, MenuScreen.Settings, MenuScreen.HowToPlay })
                Assert.IsTrue(MenuScreens.IsCalm(screen), $"{screen}'s text needs the blurred, washed town behind it");
        }

        [Test]
        public void ASwitch_Flies_OnlyWithMovesAndDioramasOn_AndReduceAnimationsOff()
        {
            var config = ScriptableObject.CreateInstance<DioramaConfig>();
            try
            {
                Assert.IsTrue(MenuScreens.Animates(config, false));
                Assert.IsFalse(MenuScreens.Animates(config, true), "Reduce animations: the switch is instant");
                Assert.IsFalse(MenuScreens.Animates(null, false));
            }
            finally { Object.DestroyImmediate(config); }
        }

        [Test]
        public void CameraMoves_AreOnByDefault_WithSaneTimes()
        {
            var config = ScriptableObject.CreateInstance<DioramaConfig>();
            try
            {
                Assert.IsTrue(config.MenuCameraMoves);
                Assert.That(config.MoveSeconds, Is.InRange(0.3f, 3f));
                Assert.That(config.UiFadeOutSeconds, Is.InRange(0f, 1f));
                Assert.AreEqual(MenuAppearStyle.FadeAndRise, config.AppearStyle, "the recommended entrance (14 Nov 2026)");
                Assert.That(config.AppearSeconds, Is.GreaterThan(config.UiFadeOutSeconds), "the entrance is gentler than the fade-out");
            }
            finally { Object.DestroyImmediate(config); }
        }
    }
}

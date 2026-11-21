using System;
using System.Collections.Generic;
using NUnit.Framework;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using UnityEngine;

namespace Recreo.Tests
{
    /// D69 (v1.8): the menu screens open each other with a camera move through the town when one is possible, and with
    /// the usual fade to black otherwise.
    public class MenuNavigationTests
    {
        class FakeScenes : ISceneLoader
        {
            public readonly List<string> Faded = new();
            public readonly List<string> WithoutFade = new();
            public Func<bool> Ready;
            public void Load(string sceneName) => Faded.Add(sceneName);
            public void LoadWithoutFade(string sceneName, Func<bool> ready) { WithoutFade.Add(sceneName); Ready = ready; }
        }

        class FakeMoves : IMenuMoves
        {
            public bool Possible;
            public string MovedTo;
            public Action Arrived;
            public bool CanMoveTo(string sceneName) => Possible;
            public void MoveTo(string sceneName, Action arrived) { MovedTo = sceneName; Arrived = arrived; }
        }

        [Test]
        public void WithoutCameraMoves_TheScreenFades()
        {
            var scenes = new FakeScenes();
            MenuNavigation.Go(SceneNames.Achievements, scenes, null);
            CollectionAssert.AreEqual(new[] { SceneNames.Achievements }, scenes.Faded);
            Assert.IsEmpty(scenes.WithoutFade);
        }

        [Test]
        public void WhenNoMoveIsPossible_TheScreenFades()
        {
            var scenes = new FakeScenes();
            var moves = new FakeMoves { Possible = false };
            MenuNavigation.Go(SceneNames.Settings, scenes, moves);
            CollectionAssert.AreEqual(new[] { SceneNames.Settings }, scenes.Faded);
            Assert.IsNull(moves.MovedTo, "no move was asked for");
        }

        [Test]
        public void AMove_LoadsTheNextScreenDuringTheFlight_AndOpensItOnlyOnceTheCameraIsThere()
        {
            var scenes = new FakeScenes();
            var moves = new FakeMoves { Possible = true };
            MenuNavigation.Go(SceneNames.Leaderboard, scenes, moves);
            Assert.AreEqual(SceneNames.Leaderboard, moves.MovedTo);
            CollectionAssert.AreEqual(new[] { SceneNames.Leaderboard }, scenes.WithoutFade, "loading starts with the flight");
            Assert.IsEmpty(scenes.Faded, "no fade to black for a move");
            Assert.IsFalse(scenes.Ready(), "the scene must not open while the camera is still flying");

            moves.Arrived();
            Assert.IsTrue(scenes.Ready(), "the scene opens once the camera is there");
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
            finally { UnityEngine.Object.DestroyImmediate(config); }
        }
    }
}

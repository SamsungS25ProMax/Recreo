using System;
using System.Collections.Generic;
using Recreo.Common;
using Recreo.Core;
using UnityEngine;

namespace Recreo.Leaderboard
{
    /// Composition root of the Leaderboard screen (D41; since D70 a panel of the menu scene).
    public class LeaderboardInstaller : MonoBehaviour
    {
        [SerializeField] LeaderboardView view;
        [Tooltip("The menu scene's screens (D70): Back shows the main menu screen.")]
        [SerializeField] MenuScreens screens;

        readonly List<IDisposable> disposables = new();

        // D70: the screen is a panel of the menu scene, switched on when shown and off when hidden. Its controller is
        // built each time it is shown, so it always shows the saved progress as it is now (as when it was a scene).
        void OnEnable()
        {
            if (!References.AllAssigned(this, (nameof(view), view), (nameof(screens), screens))) return;

            disposables.Add(new LeaderboardController(view, Services.Get<ILeaderboardStore>(),
                Services.Get<IPlayerProfileStore>(), screens));
        }

        void OnDisable()
        {
            foreach (var disposable in disposables) disposable.Dispose();
            disposables.Clear();
        }
    }
}

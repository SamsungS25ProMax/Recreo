using System;
using System.Collections.Generic;
using Recreo.Core;
using UnityEngine;

namespace Recreo.Leaderboard
{
    /// Composition root of the Leaderboard scene (D41).
    public class LeaderboardInstaller : MonoBehaviour
    {
        [SerializeField] LeaderboardView view;

        readonly List<IDisposable> disposables = new();

        void Start()
        {
            if (!References.AllAssigned(this, (nameof(view), view))) return;

            disposables.Add(new LeaderboardController(view, Services.Get<ILeaderboardStore>(),
                Services.Get<IPlayerProfileStore>(), Services.Get<ISceneLoader>()));
        }

        void OnDestroy()
        {
            foreach (var disposable in disposables) disposable.Dispose();
            disposables.Clear();
        }
    }
}

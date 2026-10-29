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
        [SerializeField] NicknamePanelView nicknamePanel;

        readonly List<IDisposable> disposables = new();

        void Start()
        {
            if (!References.AllAssigned(this, (nameof(view), view), (nameof(nicknamePanel), nicknamePanel))) return;

            var profile = Services.Get<IPlayerProfileStore>();
            var prompt = new NicknamePrompt(nicknamePanel, profile, Services.Get<ILocalizationService>());
            disposables.Add(prompt);
            disposables.Add(new LeaderboardController(view, Services.Get<ILeaderboardStore>(), profile, prompt,
                Services.Get<ISceneLoader>()));
        }

        void OnDestroy()
        {
            foreach (var disposable in disposables) disposable.Dispose();
            disposables.Clear();
        }
    }
}

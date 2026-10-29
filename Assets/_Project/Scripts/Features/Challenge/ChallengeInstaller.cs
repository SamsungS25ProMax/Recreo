using System;
using System.Collections.Generic;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Recreo.Gameplay;
using Recreo.Leaderboard;
using UnityEngine;

namespace Recreo.Challenge
{
    /// Composition root of the Challenge scene (M3). The scene reuses the Gameplay views.
    public class ChallengeInstaller : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] WasteItemCatalog items;
        [SerializeField] ChallengeConfig config;
        [SerializeField] CategoryCatalog categories;

        [Header("Views")]
        [SerializeField] HudView hud;
        [SerializeField] ItemLayerView itemLayer;
        [SerializeField] BinView[] bins;
        [SerializeField] HintView hint;
        [SerializeField] StreakView streak;
        [SerializeField] CountdownView countdown;
        [SerializeField] ResultsView results;
        [SerializeField] PauseView pause;
        [Tooltip("The volume sliders on the pause menu's settings card.")]
        [SerializeField] AudioSettingsView pauseAudioSettings;

        readonly List<IDisposable> disposables = new();
        ChallengeController challenge;

        void Start()
        {
            var assigned = References.AllAssigned(this,
                (nameof(items), items), (nameof(config), config), (nameof(categories), categories),
                (nameof(hud), hud), (nameof(itemLayer), itemLayer), (nameof(hint), hint), (nameof(streak), streak),
                (nameof(countdown), countdown), (nameof(results), results), (nameof(pause), pause),
                (nameof(pauseAudioSettings), pauseAudioSettings));
            assigned &= References.AllAssigned(this, nameof(bins), bins);
            if (!assigned) return;

            var scenes = Services.Get<ISceneLoader>();
            var text = Services.Get<ILocalizationService>();
            var random = new System.Random();
            var score = new ScoreModel();
            var timers = new TimerController(hud, text, showTimeUpMessage: false);
            var presenter = new ItemFieldPresenter(itemLayer, bins, hint, text, random);
            challenge = new ChallengeController(items.Items, config, score, presenter, bins, categories, hud, timers,
                streak, countdown, results, Services.Get<IChallengeBestStore>(), Services.Get<ILeaderboardStore>(),
                Services.Get<IPlayerProfileStore>(), text, scenes, random);
            var pauseController = new PauseController(hud, pause, scenes);
            pauseController.PausedChanged += timers.SetPaused;
            pauseController.RestartRequested += challenge.Begin; // a fresh run, like Play Again

            disposables.Add(new ScoreController(score, hud, text));
            disposables.Add(timers);
            disposables.Add(presenter);
            disposables.Add(challenge);
            disposables.Add(pauseController);
            disposables.Add(new AudioSettingsController(pauseAudioSettings, Services.Get<IAudioService>(), text));

            challenge.Begin();
        }

        // The only per-frame work in the scene: the run's clock and the items on screen.
        void Update() => challenge?.Tick(Time.deltaTime);

        void OnDestroy()
        {
            foreach (var disposable in disposables) disposable.Dispose();
            disposables.Clear();
        }
    }
}

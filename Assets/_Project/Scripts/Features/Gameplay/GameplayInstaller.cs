using System;
using System.Collections.Generic;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Recreo.Leaderboard;
using Recreo.Progress;
using UnityEngine;

namespace Recreo.Gameplay
{
    /// Composition root of the Gameplay scene: the only script that knows how it fits together.
    public class GameplayInstaller : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] LevelData[] levels;
        [SerializeField] ScoringConfig scoring;
        [SerializeField] CategoryCatalog categories;
        [SerializeField] RankConfig ranks;

        [Header("Views")]
        [SerializeField] HudView hud;
        [SerializeField] SceneryView scenery;
        [SerializeField] ItemLayerView itemLayer;
        [SerializeField] BinView[] bins;
        [SerializeField] HintView hint;
        [SerializeField] StreakView streak;
        [SerializeField] CountdownView countdown;
        [SerializeField] ResultsView results;
        [SerializeField] PauseView pause;
        [Tooltip("The volume sliders on the pause menu's settings card.")]
        [SerializeField] AudioSettingsView pauseAudioSettings;
        [Tooltip("Opens on Finish after Level 3 (D41).")]
        [SerializeField] NicknamePanelView nicknamePanel;

        readonly List<IDisposable> disposables = new();
        LevelFlowController flow;

        void Start()
        {
            var assigned = References.AllAssigned(this,
                (nameof(scoring), scoring), (nameof(categories), categories), (nameof(ranks), ranks), (nameof(hud), hud),
                (nameof(scenery), scenery), (nameof(itemLayer), itemLayer), (nameof(hint), hint),
                (nameof(streak), streak), (nameof(countdown), countdown), (nameof(results), results),
                (nameof(pause), pause), (nameof(pauseAudioSettings), pauseAudioSettings),
                (nameof(nicknamePanel), nicknamePanel));
            assigned &= References.AllAssigned(this, nameof(levels), levels);
            assigned &= References.AllAssigned(this, nameof(bins), bins);
            if (!assigned) return;

            var scenes = Services.Get<ISceneLoader>();
            var text = Services.Get<ILocalizationService>();
            var random = new System.Random();
            var score = new ScoreModel();
            var timers = new TimerController(hud, text);
            var presenter = new ItemFieldPresenter(itemLayer, bins, hint, text, random);
            var sorting = new SortingController(presenter, streak, text);
            var profile = Services.Get<IPlayerProfileStore>();
            var nickname = new NicknamePrompt(nicknamePanel, profile, text);
            flow = new LevelFlowController(levels, scoring, score, sorting, timers, hud, scenery, countdown, bins,
                categories, results, text, scenes, new PersonalBests(Services.Get<IPersonalBestStore>()), ranks, profile,
                nickname, random);
            var pauseController = new PauseController(hud, pause, scenes);
            pauseController.PausedChanged += timers.SetPaused;
            pauseController.RestartRequested += flow.Restart;

            disposables.Add(new ScoreController(score, hud, text));
            disposables.Add(timers);
            disposables.Add(presenter);
            disposables.Add(sorting);
            disposables.Add(nickname);
            disposables.Add(flow);
            disposables.Add(pauseController);
            disposables.Add(new AudioSettingsController(pauseAudioSettings, Services.Get<IAudioService>(), text));

            flow.Begin();
        }

        // The only per-frame work in the scene: the clock and the items on screen.
        void Update() => flow?.Tick(Time.deltaTime);

        void OnDestroy()
        {
            foreach (var disposable in disposables) disposable.Dispose();
            disposables.Clear();
        }
    }
}

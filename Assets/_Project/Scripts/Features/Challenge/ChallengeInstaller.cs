using System;
using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;
using Recreo.Gameplay;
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
        [SerializeField] DraggableItemView item;
        [SerializeField] BinView[] bins;
        [SerializeField] FeedbackView feedback;
        [SerializeField] HintView hint;
        [SerializeField] ResultsView results;
        [SerializeField] PauseView pause;

        readonly List<IDisposable> disposables = new();
        TimerController timers;

        void Start()
        {
            var assigned = References.AllAssigned(this,
                (nameof(items), items), (nameof(config), config), (nameof(categories), categories),
                (nameof(hud), hud), (nameof(item), item), (nameof(feedback), feedback), (nameof(hint), hint),
                (nameof(results), results), (nameof(pause), pause));
            assigned &= References.AllAssigned(this, nameof(bins), bins);
            if (!assigned) return;

            var scenes = Services.Get<ISceneLoader>();
            var text = Services.Get<ILocalizationService>();
            var score = new ScoreModel();
            timers = new TimerController(hud, text, showTimeUpMessage: false);
            var challenge = new ChallengeController(items.Items, config, score, item, bins, categories, feedback, hint,
                hud, timers, results, Services.Get<IChallengeBestStore>(), text, scenes, new System.Random());
            var pauseController = new PauseController(hud, pause, scenes);
            pauseController.PausedChanged += timers.SetPaused;

            disposables.Add(new ScoreController(score, hud, text));
            disposables.Add(timers);
            disposables.Add(challenge);
            disposables.Add(pauseController);

            challenge.Begin();
        }

        // The only per-frame work in the scene: the run's countdown.
        void Update() => timers?.Tick(Time.deltaTime);

        void OnDestroy()
        {
            foreach (var disposable in disposables) disposable.Dispose();
            disposables.Clear();
        }
    }
}

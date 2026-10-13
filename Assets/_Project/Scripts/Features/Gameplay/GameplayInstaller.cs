using System;
using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;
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

        [Header("Views")]
        [SerializeField] HudView hud;
        [SerializeField] SceneryView scenery;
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
                (nameof(scoring), scoring), (nameof(categories), categories), (nameof(hud), hud),
                (nameof(scenery), scenery),
                (nameof(item), item), (nameof(feedback), feedback), (nameof(hint), hint),
                (nameof(results), results), (nameof(pause), pause));
            assigned &= References.AllAssigned(this, nameof(levels), levels);
            assigned &= References.AllAssigned(this, nameof(bins), bins);
            if (!assigned) return;

            var scenes = Services.Get<ISceneLoader>();
            var text = Services.Get<ILocalizationService>();
            var score = new ScoreModel();
            timers = new TimerController(hud, text);
            var sorting = new SortingController(item, bins, feedback, hint, text);
            var flow = new LevelFlowController(levels, scoring, score, sorting, timers, hud, scenery, bins,
                categories, results, text, scenes, new System.Random());
            var pauseController = new PauseController(hud, pause, scenes);
            pauseController.PausedChanged += timers.SetPaused;

            disposables.Add(new ScoreController(score, hud, text));
            disposables.Add(timers);
            disposables.Add(sorting);
            disposables.Add(flow);
            disposables.Add(pauseController);

            flow.Begin();
        }

        // The only per-frame work in the scene: the level countdown.
        void Update() => timers?.Tick(Time.deltaTime);

        void OnDestroy()
        {
            foreach (var disposable in disposables) disposable.Dispose();
            disposables.Clear();
        }
    }
}

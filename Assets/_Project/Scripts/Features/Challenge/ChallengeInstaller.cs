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
        [Tooltip("The play field's look and feel: item size, spacing, timer outline, clock and results timing (Recreo → Configuration).")]
        [SerializeField] PlayFieldConfig playField;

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
        [Tooltip("Asks for a nickname on the end card when Journey is finished but none is saved yet (D50).")]
        [SerializeField] NicknamePanelView nicknamePanel;
        [Tooltip("Pre-run Challenge rules pop-up shown once before the first 3-2-1 countdown. Optional.")]
        [SerializeField] ChallengeRulesView rulesCard;
        [Header("Skill check (D56)")]
        [Tooltip("The token on the field (under the item layer, switched off).")]
        [SerializeField] SkillTokenView skillToken;
        [Tooltip("The skill check overlay (switched off).")]
        [SerializeField] SkillCheckPanelView skillPanel;
        [Header("Obstacles (D120)")]
        [Tooltip("The stray cat on the field (under the item layer, switched off).")]
        [SerializeField] CatView cat;
        [Tooltip("The tied rubbish bag on the field (under the item layer, switched off).")]
        [SerializeField] BagView bag;
        [Tooltip("The careless passer-by behind the bins (first under PlayArea, switched off).")]
        [SerializeField] PasserByView passerBy;

        readonly List<IDisposable> disposables = new();
        ChallengeController challenge;
        SkillCheckController skill;
        BinFillController binFill;

        void Start()
        {
            var assigned = References.AllAssigned(this,
                (nameof(items), items), (nameof(config), config), (nameof(categories), categories),
                (nameof(playField), playField),
                (nameof(hud), hud), (nameof(itemLayer), itemLayer), (nameof(hint), hint), (nameof(streak), streak),
                (nameof(countdown), countdown), (nameof(results), results), (nameof(pause), pause),
                (nameof(pauseAudioSettings), pauseAudioSettings), (nameof(nicknamePanel), nicknamePanel),
                (nameof(skillToken), skillToken), (nameof(skillPanel), skillPanel),
                (nameof(cat), cat), (nameof(bag), bag), (nameof(passerBy), passerBy));
            assigned &= References.AllAssigned(this, nameof(bins), bins);
            if (!assigned) return;

            var scenes = Services.Get<ISceneLoader>();
            var text = Services.Get<ILocalizationService>();
            var random = new System.Random();
            var score = new ScoreModel();
            var timers = new TimerController(hud, text, playField, showTimeUpMessage: false);
            var presenter = new ItemFieldPresenter(playField, itemLayer, bins, hint, text, random);
            var profile = Services.Get<IPlayerProfileStore>();
            var nickname = new NicknamePrompt(nicknamePanel, profile, text);
            var freeze = new FreezeController(playField, hud, presenter);
            skill = new SkillCheckController(playField, skillToken, skillPanel, hud, presenter, text, random) { Multipliers = config.SkillMultipliers };
            binFill = new BinFillController(playField, bins, skillPanel, skill, hud, text, random);
            var catRun = new CatController(playField, cat, presenter, random);
            var bagDrop = new BagController(playField, bag, presenter);
            var passer = new PasserByController(playField, passerBy, presenter, random);
            challenge = new ChallengeController(items.Items, config, score, presenter, bins, categories, hud, timers,
                streak, countdown, results, Services.Get<IChallengeBestStore>(), Services.Get<ILeaderboardStore>(),
                profile, nickname, freeze, skill, binFill, catRun, bagDrop, passer, text, scenes, random,
                Services.TryGet<Recreo.Town.JourneyRoute>(out var route) ? route : null);
            var pauseController = new PauseController(hud, pause);
            pauseController.PausedChanged += timers.SetPaused;
            pauseController.RestartRequested += challenge.Begin; // a fresh run, like Play Again
            pauseController.EndRequested += challenge.EndNow; // like the clock running out (D49)

            disposables.Add(new ScoreController(score, hud, text));
            disposables.Add(timers);
            disposables.Add(presenter);
            disposables.Add(nickname);
            disposables.Add(freeze);
            disposables.Add(skill);
            disposables.Add(binFill);
            disposables.Add(challenge);
            disposables.Add(catRun);
            disposables.Add(bagDrop);
            disposables.Add(pauseController);
            disposables.Add(new AudioSettingsController(pauseAudioSettings, Services.Get<IAudioService>(), text));

            // D95: the run's rules card (then 3-2-1) opens after the loading card's tap, as the screen clears
            scenes.WhenRevealed(() =>
            {
                if (rulesCard != null) rulesCard.Show(text, challenge.Begin);
                else challenge.Begin();
            });
        }

        // The only per-frame work in the scene: the run's clock and the items on screen.
        void Update()
        {
            challenge?.Tick(Time.deltaTime);
            skill?.TickUnscaled(Time.unscaledDeltaTime);
            binFill?.TickUnscaled(Time.unscaledDeltaTime);
        }

        void OnDestroy()
        {
            foreach (var disposable in disposables) disposable.Dispose();
            disposables.Clear();
        }
    }
}

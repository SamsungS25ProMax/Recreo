using System;
using System.Collections.Generic;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Recreo.Leaderboard;
using Recreo.Progress;
using Recreo.Town;
using Recreo.Tutorial;
using UnityEngine;

namespace Recreo.Gameplay
{
    /// Composition root of the Gameplay scene: the only script that knows how it fits together. It runs the Journey
    /// levels (LevelFlowController + SortingController), or the tutorial (TutorialController, D81) when the route asks
    /// for it; both share the HUD, bins, items, Freeze, skill check, full bins and pause menu.
    public class GameplayInstaller : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] LevelData[] levels;
        [SerializeField] ScoringConfig scoring;
        [SerializeField] CategoryCatalog categories;
        [SerializeField] RankConfig ranks;
        [Tooltip("The play field's look and feel: item size, spacing, timer outline, clock and results timing (Recreo → Configuration).")]
        [SerializeField] PlayFieldConfig playField;

        [Header("Views")]
        [SerializeField] HudView hud;
        [SerializeField] SceneryView scenery;
        [SerializeField] ItemLayerView itemLayer;
        [SerializeField] BinView[] bins;
        [Tooltip("The hint card (GameplayCanvas/HintPanel, saved switched off): it stops the game while it is read (D128).")]
        [SerializeField] HintView hint;
        [SerializeField] StreakView streak;
        [Tooltip("The final rush's message, in the middle under the clock (D119).")]
        [SerializeField] StreakView rushBanner;
        [SerializeField] CountdownView countdown;
        [SerializeField] ResultsView results;
        [SerializeField] PauseView pause;
        [Tooltip("The volume sliders on the pause menu's settings card.")]
        [SerializeField] AudioSettingsView pauseAudioSettings;
        [Tooltip("Opens on Finish after Level 3 (D41).")]
        [SerializeField] NicknamePanelView nicknamePanel;
        [Tooltip("The ending card after the last level's results (D124).")]
        [SerializeField] JourneyEndView journeyEnd;
        [Header("Skill check (D56)")]
        [Tooltip("The token on the field (under the item layer, switched off).")]
        [SerializeField] SkillTokenView skillToken;
        [Tooltip("The skill check overlay (switched off).")]
        [SerializeField] SkillCheckPanelView skillPanel;

        [Header("Obstacles (D116, D117)")]
        [Tooltip("The stray cat on the field (under the item layer, switched off).")]
        [SerializeField] CatView cat;
        [Tooltip("The tied rubbish bag on the field (under the item layer, switched off).")]
        [SerializeField] BagView bag;
        [Tooltip("The careless passer-by behind the bins (first under PlayArea, switched off).")]
        [SerializeField] PasserByView passerBy;

        [Header("Tutorial (D81)")]
        [Tooltip("The tutorial's lessons and feel (Data/Tutorial/TutorialConfig).")]
        [SerializeField] TutorialConfig tutorial;
        [Tooltip("The tutorial's bubble, hand, Skip and door button (GameplayCanvas/Tutorial, saved switched off).")]
        [SerializeField] TutorialOverlayView tutorialOverlay;
        [Tooltip("The practice room's door (on Dioramas/Diorama_Practice).")]
        [SerializeField] PracticeRoomView practiceRoom;
        [Tooltip("The bins' row (PlayArea/Bins): bins arriving one by one in the tutorial.")]
        [SerializeField] BinRowMotion binRow;

        readonly List<IDisposable> disposables = new();
        LevelFlowController flow;
        TutorialController tutorialRun;
        SkillCheckController skill;
        BinFillController binFill;

        void Start()
        {
            var assigned = References.AllAssigned(this,
                (nameof(scoring), scoring), (nameof(categories), categories), (nameof(ranks), ranks),
                (nameof(playField), playField), (nameof(hud), hud),
                (nameof(scenery), scenery), (nameof(itemLayer), itemLayer), (nameof(hint), hint),
                (nameof(streak), streak), (nameof(rushBanner), rushBanner), (nameof(countdown), countdown), (nameof(results), results),
                (nameof(pause), pause), (nameof(pauseAudioSettings), pauseAudioSettings),
                (nameof(nicknamePanel), nicknamePanel), (nameof(journeyEnd), journeyEnd), (nameof(skillToken), skillToken),
                (nameof(skillPanel), skillPanel), (nameof(cat), cat), (nameof(bag), bag), (nameof(passerBy), passerBy));
            assigned &= References.AllAssigned(this, nameof(levels), levels);
            assigned &= References.AllAssigned(this, nameof(bins), bins);
            if (!assigned) return;

            var scenes = Services.Get<ISceneLoader>();
            Services.TryGet<JourneyRoute>(out var route);
            // D81: the tutorial runs in this scene instead of the levels when the route asks for it.
            var playTutorial = route != null && route.InTutorial && tutorial != null && tutorialOverlay != null &&
                               binRow != null;
            if (tutorialOverlay != null && !playTutorial) tutorialOverlay.SetVisible(false);
            var text = Services.Get<ILocalizationService>();
            var random = new System.Random();
            var score = new ScoreModel();
            var timers = new TimerController(hud, text, playField);
            var hintCard = new HintController(hint, hud, categories, text);
            var presenter = new ItemFieldPresenter(playField, itemLayer, bins, hintCard, text, random);
            var freeze = new FreezeController(playField, hud, presenter);
            skill = new SkillCheckController(playField, skillToken, skillPanel, hud, presenter, text, random) { Multipliers = scoring.SkillMultipliers };
            binFill = new BinFillController(playField, bins, skillPanel, skill, hud, text, random);
            var catRun = new CatController(playField, cat, presenter, random);
            var bagDrop = new BagController(playField, bag, presenter);
            var passer = new PasserByController(playField, passerBy, presenter, random);
            var pauseController = new PauseController(hud, pause);
            pauseController.PausedChanged += timers.SetPaused;

            disposables.Add(new ScoreController(score, hud, text));
            disposables.Add(timers);
            disposables.Add(presenter);
            disposables.Add(hintCard);
            disposables.Add(freeze);
            disposables.Add(skill);
            disposables.Add(binFill);
            disposables.Add(catRun);
            disposables.Add(bagDrop);
            disposables.Add(pauseController);
            disposables.Add(new AudioSettingsController(pauseAudioSettings, Services.Get<IAudioService>(), text));

            if (playTutorial)
            {
                Services.TryGet<ITutorialProgressStore>(out var tutorialStore);
                tutorialRun = new TutorialController(tutorial, scoring, score, hud, scenery, countdown, bins, binRow,
                    categories, presenter, itemLayer, freeze, skill, binFill, catRun, bagDrop, passer, skillToken, tutorialOverlay, practiceRoom,
                    text, scenes, route, tutorialStore ?? new PlayerPrefsTutorialProgressStore("tutorial.seen", "tutorial.finished"));
                pauseController.RestartRequested += tutorialRun.Restart;
                pauseController.EndRequested += tutorialRun.End;
                disposables.Add(tutorialRun);
                // D95: after the loading card's tap (at once when the scene was loaded without one)
                scenes.WhenRevealed(tutorialRun.Begin);
                return;
            }

            var sorting = new SortingController(presenter, streak, rushBanner, text, freeze, skill, binFill, catRun, bagDrop, passer, random);
            var profile = Services.Get<IPlayerProfileStore>();
            var nickname = new NicknamePrompt(nicknamePanel, profile, text);
            flow = new LevelFlowController(levels, scoring, score, sorting, timers, hud, scenery, countdown, bins,
                categories, results, text, scenes, new PersonalBests(Services.Get<IPersonalBestStore>()), ranks, profile,
                nickname, random, route, journeyEnd);
            pauseController.RestartRequested += flow.Restart;
            pauseController.EndRequested += flow.EndLevel;
            disposables.Add(sorting);
            disposables.Add(nickname);
            disposables.Add(flow);

            // D95: the level's 3-2-1 starts after the loading card's tap, as the screen clears (at once without a card)
            scenes.WhenRevealed(flow.Begin);
        }

        // The only per-frame work in the scene: the clock and the items on screen (game time), and the skill check,
        // which runs on real time while it has paused the game (D56).
        void Update()
        {
            flow?.Tick(Time.deltaTime);
            tutorialRun?.Tick(Time.deltaTime);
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

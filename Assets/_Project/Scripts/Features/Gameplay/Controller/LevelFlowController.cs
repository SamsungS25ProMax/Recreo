using System;
using System.Collections.Generic;
using System.Linq;
using Recreo.Core;
using Recreo.Data;

namespace Recreo.Gameplay
{
    /// Level progression: sets up each level (bins, setting, HUD, timer), shows results, and moves on or back to the menu.
    public class LevelFlowController : IDisposable
    {
        readonly IReadOnlyList<LevelData> levels;
        readonly ScoringConfig scoring;
        readonly ScoreModel score;
        readonly SortingController sorting;
        readonly TimerController timers;
        readonly HudView hud;
        readonly SceneryView scenery;
        readonly IReadOnlyList<BinView> bins;
        readonly ResultsView results;
        readonly ILocalizationService text;
        readonly ISceneLoader scenes;
        readonly Random random;
        int levelIndex;

        public LevelFlowController(IReadOnlyList<LevelData> levels, ScoringConfig scoring, ScoreModel score,
            SortingController sorting, TimerController timers, HudView hud, SceneryView scenery,
            IReadOnlyList<BinView> bins, CategoryCatalog catalog, ResultsView results, ILocalizationService text, ISceneLoader scenes, Random random)
        {
            this.levels = levels;
            this.scoring = scoring;
            this.score = score;
            this.sorting = sorting;
            this.timers = timers;
            this.hud = hud;
            this.scenery = scenery;
            this.bins = bins;
            this.results = results;
            this.text = text;
            this.scenes = scenes;
            this.random = random;

            Bins.Setup(bins, catalog, text);

            sorting.AllItemsSorted += timers.Stop;
            sorting.LevelFinished += OnLevelFinished;
            results.NextClicked += OnNextClicked;
            results.MenuClicked += OnMenuClicked;
        }

        bool IsFinalLevel => levelIndex >= levels.Count - 1;

        public void Begin()
        {
            EventBus<PlayStarted>.Publish(new PlayStarted());
            StartLevel(0);
        }

        void StartLevel(int index)
        {
            levelIndex = index;
            var data = levels[index];

            results.Hide();
            foreach (var bin in bins) bin.SetVisible(data.Categories.Contains(bin.Category));
            hud.ShowLevel(text.Format(TextKeys.HudLevel, data.LevelNumber));
            hud.ShowSetting(string.IsNullOrEmpty(data.SettingKey) ? null : text.Get(data.SettingKey));
            scenery.Show(data.Background);
            timers.Begin(new LevelTimer(data.TimeLimitSeconds));
            sorting.Begin(new LevelModel(data, scoring, score, random));
        }

        void OnLevelFinished(LevelModel level)
        {
            var result = LevelResult.Create(level, score.Value, timers.Current, scoring);
            EventBus<LevelCompleted>.Publish(new LevelCompleted(result, levels.Count, IsFinalLevel));

            results.Show(new ResultsDisplay
            {
                Title = text.Get(IsFinalLevel ? TextKeys.ResultsAllComplete : TextKeys.ResultsLevelComplete),
                ItemsScore = text.Format(TextKeys.ResultsItemsScore, result.ItemsScore),
                TimeBonus = text.Format(TextKeys.ResultsTimeBonus, result.TimeBonus),
                Total = text.Format(TextKeys.ResultsTotal, result.Total),
                Contamination = text.Format(TextKeys.ResultsContamination, result.ContaminationPercent,
                    result.WrongDrops, result.TotalDrops),
                Stars = result.Stars,
                Fact = text.Get(level.Data.FactKey),
                NextLabel = text.Get(IsFinalLevel ? TextKeys.ResultsFinish : TextKeys.ResultsNext),
                ShowMenuButton = !IsFinalLevel
            });
        }

        void OnNextClicked()
        {
            if (IsFinalLevel) scenes.Load(SceneNames.MainMenu);
            else StartLevel(levelIndex + 1);
        }

        void OnMenuClicked() => scenes.Load(SceneNames.MainMenu);

        public void Dispose()
        {
            sorting.AllItemsSorted -= timers.Stop;
            sorting.LevelFinished -= OnLevelFinished;
            results.NextClicked -= OnNextClicked;
            results.MenuClicked -= OnMenuClicked;
        }
    }
}

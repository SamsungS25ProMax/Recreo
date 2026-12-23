using System;
using System.Collections.Generic;
using System.Linq;
using Recreo.Core;
using Recreo.Data;
using Recreo.Leaderboard;
using Recreo.Progress;
using Recreo.Town;

namespace Recreo.Gameplay
{
    /// Level progression: sets up each level (bins, setting, HUD, timer), plays the 3-2-1, runs the level,
    /// shows the results (with the level's personal best and any rank-up, D38), and moves on, plays the level again,
    /// or goes back to the menu. Restart (from the pause menu) starts the current level again at once. Finishing the
    /// final level marks Journey as finished on this device, and its results lead to the ending card (D124).
    /// "End the game" on the pause menu ends the level at once and shows its results, without counting as a finish
    /// (D49).
    public class LevelFlowController : IDisposable
    {
        readonly IReadOnlyList<LevelData> levels;
        readonly ScoringConfig scoring;
        readonly ScoreModel score;
        readonly SortingController sorting;
        readonly TimerController timers;
        readonly HudView hud;
        readonly SceneryView scenery;
        readonly CountdownView countdown;
        readonly IReadOnlyList<BinView> bins;
        readonly ResultsView results;
        readonly JourneyEndView journeyEnd; // D124: after the last level's results
        readonly ILocalizationService text;
        readonly ISceneLoader scenes;
        readonly PersonalBests bests;
        readonly RankConfig ranks;
        readonly IPlayerProfileStore profile;
        readonly NicknamePrompt nickname;
        readonly Random random;
        readonly JourneyRoute route; // 28 Nov 2026: a level entered from a town spot goes back to the town
        int levelIndex;
        int resultsShownCount;
        bool playing;
        bool levelDone;
        bool lastEndedEarly;

        public LevelFlowController(IReadOnlyList<LevelData> levels, ScoringConfig scoring, ScoreModel score,
            SortingController sorting, TimerController timers, HudView hud, SceneryView scenery,
            CountdownView countdown, IReadOnlyList<BinView> bins, CategoryCatalog catalog, ResultsView results,
            ILocalizationService text, ISceneLoader scenes, PersonalBests bests, RankConfig ranks,
            IPlayerProfileStore profile, NicknamePrompt nickname, Random random, JourneyRoute route = null, JourneyEndView journeyEnd = null)
        {
            this.journeyEnd = journeyEnd;
            this.route = route;
            this.levels = levels;
            this.scoring = scoring;
            this.score = score;
            this.sorting = sorting;
            this.timers = timers;
            this.hud = hud;
            this.scenery = scenery;
            this.countdown = countdown;
            this.bins = bins;
            this.results = results;
            this.text = text;
            this.scenes = scenes;
            this.bests = bests;
            this.ranks = ranks;
            this.profile = profile;
            this.nickname = nickname;
            this.random = random;

            Bins.Setup(bins, catalog, text);

            sorting.AllItemsDone += timers.Stop;
            sorting.LevelFinished += OnLevelFinished;
            if (journeyEnd != null)
            {
                journeyEnd.ChallengeClicked += OnChallengeClicked;
                journeyEnd.TownClicked += Leave;
            }
            countdown.Stepped += OnCountdownStepped;
            results.NextClicked += OnNextClicked;
            results.RetryClicked += OnRetryClicked;
            results.MenuClicked += OnMenuClicked;
            results.StarShown += OnStarShown;
            results.NewBestShown += OnNewBestShown;
            results.RankUpShown += OnRankUpShown;
        }

        bool IsFinalLevel => levelIndex >= levels.Count - 1;

        /// True when this level was entered from a spot in the walkable town (its results lead back there).
        bool FromTown => route != null && route.FromTown;

        public void Begin()
        {
            var first = FromTown ? Math.Clamp(route.StartLevelIndex, 0, levels.Count - 1) : 0;
            // A play starts at Level 1. Each town spot loads this scene again, so Levels 2 and 3 carry the play on
            // (otherwise "3 stars on all three levels in one play" could never unlock).
            if (first == 0) EventBus<PlayStarted>.Publish(new PlayStarted());
            StartLevel(first);
        }

        /// Every frame: the clock and the items move only while a level is being played (not during the 3-2-1).
        public void Tick(float deltaSeconds)
        {
            if (!playing) return;

            timers.Tick(deltaSeconds);
            sorting.Tick(deltaSeconds);
        }

        /// Starts the current level again from the beginning (pause menu → Restart). Like Retry Level, it is not a
        /// new play, so "in one play" achievements carry on.
        public void Restart()
        {
            sorting.Abort();
            StartLevel(levelIndex);
        }

        /// "End the game" from the pause menu (D49): the level ends now and its results show. Items not yet sorted
        /// count as missed and there is no time bonus; it isn't a finish, so no personal best, no finish achievements
        /// and no Journey mark. Works during the 3-2-1 too (every item then counts as missed).
        public void EndLevel()
        {
            if (levelDone) return;

            countdown.Stop();
            var level = sorting.EndEarly();
            if (level == null)
            {
                level = new LevelModel(levels[levelIndex], scoring, score, random);
                level.EndEarly();
            }
            timers.Stop();
            OnLevelFinished(level);
        }

        void StartLevel(int index)
        {
            levelIndex = index;
            playing = false;
            levelDone = false;
            var data = levels[index];
            EventBus<LevelStarted>.Publish(new LevelStarted(data.LevelNumber));

            results.Hide();
            hud.SetVisible(true);
            foreach (var bin in bins) bin.SetVisible(data.Categories.Contains(bin.Category));
            hud.ShowLevel(text.Format(TextKeys.HudLevel, data.LevelNumber));
            hud.ShowSetting(string.IsNullOrEmpty(data.SettingKey) ? null : text.Get(data.SettingKey));
            scenery.Show(data.LevelNumber, data.Background);
            score.Reset();
            timers.Begin(new LevelTimer(data.TimeLimitSeconds));

            countdown.Play(new[] { "3", "2", "1", text.Get(TextKeys.CountdownGo) }, () =>
            {
                sorting.Begin(new LevelModel(data, scoring, score, random));
                playing = true;
            });
        }

        void OnCountdownStepped(int index, bool isGo) => EventBus<CountdownTicked>.Publish(new CountdownTicked(isGo));

        // D89: the collection report beside the results card: the verdict on the bins (only where contamination is on) and
        // the mistakes, each "item → its bin" with the bin's name in the bin's colour (darkened to read on paper).
        void AddReport(ref ResultsDisplay display, LevelResult result, LevelModel level)
        {
            display.ShowReport = true;
            if (result.ContaminationOn)
                display.Verdict = result.ContaminatedBins == 0 ? text.Get(TextKeys.ResultsVerdictClean)
                    // contaminated while empty: nothing went to landfill ("0 (−0 points)" read as a bug)
                    : result.ItemsLost == 0 ? text.Format(TextKeys.ResultsVerdictNoLoss, result.ContaminatedBins)
                    : result.ContaminatedBins == 1 ? text.Format(TextKeys.ResultsVerdictOne, result.ItemsLost, result.PointsLost)
                    : text.Format(TextKeys.ResultsVerdictMany, result.ContaminatedBins, result.ItemsLost, result.PointsLost);

            var rows = results.MistakeRowCount;
            var mistakes = level.Mistakes;
            var shown = Math.Min(rows, mistakes.Count);
            // With more mistakes than rows, the last row says "+N more" instead (MoreMistakes), so one row fewer is used.
            if (mistakes.Count > rows && rows > 0) shown = rows - 1;
            display.Mistakes = new string[shown];
            for (var i = 0; i < shown; i++)
            {
                var item = mistakes[i];
                var bin = bins.FirstOrDefault(b => b.Category == item.Category);
                var colour = UnityEngine.ColorUtility.ToHtmlStringRGB(UnityEngine.Color.Lerp(bin != null ? bin.Color : UnityEngine.Color.black,
                    UnityEngine.Color.black, 0.3f));
                display.Mistakes[i] = text.Format(TextKeys.ResultsMistakeRow, text.Get(TextKeys.ItemName(item)),
                    $"<color=#{colour}>{text.Get(TextKeys.CategoryName(item.Category))}</color>");
            }
            if (mistakes.Count > shown) display.MoreMistakes = text.Format(TextKeys.ResultsMistakesMore, mistakes.Count - shown);
            display.NoMistakes = text.Get(TextKeys.ResultsNoMistakes);
        }

        void OnLevelFinished(LevelModel level)
        {
            playing = false;
            levelDone = true;
            lastEndedEarly = level.EndedEarly;
            var result = LevelResult.Create(level, score.Value, timers.Current, scoring);
            EventBus<LevelCompleted>.Publish(new LevelCompleted(result, levels.Count, IsFinalLevel));

            // Personal best and rank title (D38): every finished result counts, retries too. An ended level (D49)
            // only shows the best it already had.
            string bestText = null;
            var isNewBest = false;
            string rankUp = null;
            if (result.EndedEarly)
            {
                var before = bests.For(result.LevelNumber);
                if (before.Total > 0) bestText = text.Format(TextKeys.ResultsBest, before.Total);
            }
            else
            {
                var best = bests.Submit(result.LevelNumber, result.Total, result.Stars);
                bestText = text.Format(TextKeys.ResultsBest, best.BestTotal);
                isNewBest = best.IsNewBest;
                if (RankTitle.Index(best.StarsAfter, ranks) > RankTitle.Index(best.StarsBefore, ranks))
                    rankUp = text.Format(TextKeys.ResultsRankUp, text.Get(RankTitle.Key(best.StarsAfter, ranks)));
                // Finishing the last level lets this device's player join the Challenge leaderboard (D41).
                if (IsFinalLevel) profile.MarkJourneyFinished();
            }

            var display = new ResultsDisplay
            {
                Title = text.Get(result.EndedEarly ? TextKeys.ResultsLevelEnded
                    : IsFinalLevel ? TextKeys.ResultsAllComplete : TextKeys.ResultsLevelComplete),
                ItemsScore = text.Format(TextKeys.ResultsItemsScore, result.ItemsScore),
                TimeBonus = text.Format(TextKeys.ResultsTimeBonus, result.TimeBonus),
                Total = text.Format(TextKeys.ResultsTotal, result.Total),
                TotalValue = result.Total,
                TotalFormat = text.Get(TextKeys.ResultsTotal),
                Best = bestText,
                IsNewBest = isNewBest,
                RankUp = rankUp,
                Missed = text.Format(TextKeys.ResultsMissed, result.Missed),
                Stars = result.Stars,
                Fact = PickFact(level.Data),
                NextLabel = text.Get(FromTown ? TextKeys.ResultsBackToTown
                    : IsFinalLevel ? TextKeys.ResultsFinish : TextKeys.ResultsNext),
                NextIcon = FromTown ? ResultsNextIcon.Town : IsFinalLevel ? ResultsNextIcon.Finish : ResultsNextIcon.Next,
                // From the town the way out is "To Town" (the town has its own Back to the main menu), so a tester
                // can't land on the main menu by mistake (the developer's test, 28 Nov 2026)
                ShowMenuButton = !IsFinalLevel && !FromTown,
                ShowRetryButton = true
            };
            AddReport(ref display, result, level);
            hud.SetVisible(false);
            results.Show(display);
        }

        // First finish of a level shows its own fact; replays cycle through all levels' facts so the card stays fresh.
        string PickFact(LevelData current)
        {
            var play = resultsShownCount++;
            if (play == 0 || levels.Count <= 1) return text.Get(current.FactKey);
            var start = Math.Max(0, levels.ToList().IndexOf(current));
            var picked = levels[(start + play) % levels.Count];
            return text.Get(string.IsNullOrEmpty(picked.FactKey) ? current.FactKey : picked.FactKey);
        }

        void OnNextClicked()
        {
            // D124: the game's ending. Finishing the last level says so and points to Challenge before leaving.
            if (IsFinalLevel && !lastEndedEarly && journeyEnd != null)
            {
                results.Hide();
                journeyEnd.Show();
            }
            else Leave();
        }

        void OnChallengeClicked()
        {
            route?.EnterChallenge();
            scenes.Load(SceneNames.Challenge, LoadingCards.Challenge(text));
        }

        void Leave()
        {
            // From the town: back to the town, where this level's spot may now be clean. Nickname is asked only at the
            // end of a Challenge run so different players on one device can each enter their own name.
            if (FromTown)
            {
                route.ReturnToTown(levels[levelIndex].LevelNumber);
                scenes.Load(SceneNames.MainMenu, LoadingCards.Town(text)); // D95
                return;
            }

            if (!IsFinalLevel) StartLevel(levelIndex + 1);
            else scenes.Load(SceneNames.MainMenu);
        }

        // Play the same level again (D34). Not a new play: "in one play" achievement counts carry on.
        // Through Restart, so End Game during the 3-2-1 can't finish the level that was just played again.
        void OnRetryClicked() => Restart();

        void OnMenuClicked()
        {
            route?.Clear();
            scenes.Load(SceneNames.MainMenu);
        }

        // The results card reveals its stars and badges one by one (D37); each lit star and badge has a sound.
        void OnStarShown(bool lit)
        {
            if (lit) EventBus<ResultStarShown>.Publish(new ResultStarShown());
        }

        void OnNewBestShown() => EventBus<PersonalBestShown>.Publish(new PersonalBestShown());
        void OnRankUpShown() => EventBus<RankUpShown>.Publish(new RankUpShown());

        public void Dispose()
        {
            sorting.AllItemsDone -= timers.Stop;
            sorting.LevelFinished -= OnLevelFinished;
            countdown.Stepped -= OnCountdownStepped;
            if (journeyEnd != null)
            {
                journeyEnd.ChallengeClicked -= OnChallengeClicked;
                journeyEnd.TownClicked -= Leave;
            }
            results.NextClicked -= OnNextClicked;
            results.RetryClicked -= OnRetryClicked;
            results.MenuClicked -= OnMenuClicked;
            results.StarShown -= OnStarShown;
            results.NewBestShown -= OnNewBestShown;
            results.RankUpShown -= OnRankUpShown;
        }
    }
}

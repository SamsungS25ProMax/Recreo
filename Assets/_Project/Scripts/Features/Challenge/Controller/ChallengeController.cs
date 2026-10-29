using System;
using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;
using Recreo.Gameplay;
using Recreo.Leaderboard;
using Random = System.Random;

namespace Recreo.Challenge
{
    /// One Challenge run (M3, D29): the 3-2-1, then items appear around the screen faster and faster. A drop →
    /// ChallengeModel.Sort → points and extra time, or a lost life and the guide; an item that runs out of time
    /// also costs a life. The run ends when the lives or the clock run out; then the end-of-run screen with the
    /// score and best score. Reuses the gameplay views and the ItemFieldPresenter. Since v1.4 (D40): new items can be
    /// golden, and a combo bonus starts after enough first-try sorts in a row; the score goes on the device's
    /// leaderboard once Journey is finished and a nickname is chosen (D41).
    public class ChallengeController : IDisposable
    {
        const float FinishDelaySeconds = 1.3f;

        readonly IReadOnlyList<WasteItemData> pool;
        readonly ChallengeConfig config;
        readonly ScoreModel score;
        readonly ItemFieldPresenter presenter;
        readonly IReadOnlyList<BinView> bins;
        readonly HudView hud;
        readonly TimerController timers;
        readonly StreakView streakView;
        readonly CountdownView countdown;
        readonly ResultsView results;
        readonly IChallengeBestStore best;
        readonly ILeaderboardStore leaderboard;
        readonly IPlayerProfileStore profile;
        readonly ILocalizationService text;
        readonly ISceneLoader scenes;
        readonly Random random;
        readonly StreakCounter streak = new();

        ChallengeModel model;
        ItemField field;
        LevelTimer timer;
        bool playing;
        bool runOver;
        float finishDelay = -1f;

        public ChallengeController(IReadOnlyList<WasteItemData> pool, ChallengeConfig config, ScoreModel score,
            ItemFieldPresenter presenter, IReadOnlyList<BinView> bins, CategoryCatalog catalog, HudView hud,
            TimerController timers, StreakView streakView, CountdownView countdown, ResultsView results,
            IChallengeBestStore best, ILeaderboardStore leaderboard, IPlayerProfileStore profile,
            ILocalizationService text, ISceneLoader scenes, Random random)
        {
            this.pool = pool;
            this.config = config;
            this.score = score;
            this.presenter = presenter;
            this.bins = bins;
            this.hud = hud;
            this.timers = timers;
            this.streakView = streakView;
            this.countdown = countdown;
            this.results = results;
            this.best = best;
            this.leaderboard = leaderboard;
            this.profile = profile;
            this.text = text;
            this.scenes = scenes;
            this.random = random;

            Bins.Setup(bins, catalog, text);
            presenter.Dropped += OnDropped;
            presenter.Missed += OnMissed;
            countdown.Stepped += OnCountdownStepped;
            results.NextClicked += Begin; // Play again
            results.MenuClicked += OnMenuClicked;
        }

        public void Begin()
        {
            EventBus<PlayStarted>.Publish(new PlayStarted());

            results.Hide();
            presenter.ClearAll();
            streakView.Hide();
            foreach (var bin in bins)
            {
                bin.SetVisible(true);
                bin.HideMeter(); // each run starts clean (D39)
            }
            hud.ShowSetting(null);

            playing = false;
            runOver = false;
            finishDelay = -1f;
            streak.Reset();
            if (field != null) field.Spawned -= OnItemSpawned;
            model = new ChallengeModel(pool, config, score, random);

            if (timer != null) timer.TimeRanOut -= OnTimeRanOut;
            timer = new LevelTimer(config.StartSeconds);
            timer.TimeRanOut += OnTimeRanOut;
            timers.Begin(timer);
            ShowLives();

            countdown.Play(new[] { "3", "2", "1", text.Get(TextKeys.CountdownGo) }, () =>
            {
                field = new ItemField(model.TakeNext, model.MaxOnScreen, model.LifetimeSeconds, config.SpawnDelaySeconds);
                presenter.Bind(field);
                // Subscribed after the presenter, so the item's card already exists when it may turn golden.
                field.Spawned += OnItemSpawned;
                playing = true;
            });
        }

        /// Every frame.
        public void Tick(float deltaSeconds)
        {
            if (playing)
            {
                timers.Tick(deltaSeconds);
                field?.Tick(deltaSeconds);
            }
            presenter.Tick();

            if (finishDelay < 0f) return;
            finishDelay -= deltaSeconds;
            if (finishDelay <= 0f)
            {
                finishDelay = -1f;
                Finish();
            }
        }

        void OnDropped(FieldItem item, BinView bin)
        {
            if (!playing || runOver)
            {
                presenter.ReturnHome(item);
                return;
            }

            var comboBefore = model.ComboActive;
            var result = model.Sort(item, bin.Category);
            var sort = result.Sort;
            EventBus<ItemSorted>.Publish(new ItemSorted(sort.Correct, sort.Attempt, sort.ShowGuide, item.Data.IsTricky,
                item.Data.Id));
            // The bin's own meter moves in the same frame as its bounce or shake (D39).
            bin.ShowContamination(model.PerBin.Rate(bin.Category),
                text.Format(TextKeys.BinContamination, model.PerBin.Percent(bin.Category)));

            if (sort.Correct)
            {
                field.Remove(item);
                // Golden points are gold and bigger; combo points are bigger (D40).
                var kind = result.Golden ? BinFeedback.Golden : result.Combo ? BinFeedback.Bonus : BinFeedback.Correct;
                presenter.Accept(item, bin, $"+{sort.Points}", kind);
                timer.AddSeconds(result.SecondsAdded);
                if (streak.Hit(sort.Attempt == 1) >= 2)
                {
                    streakView.Show(text.Format(TextKeys.StreakLabel, streak.Count), model.ComboActive);
                    EventBus<StreakReached>.Publish(new StreakReached(streak.Count));
                }
                if (!comboBefore && model.ComboActive) EventBus<ComboStarted>.Publish(new ComboStarted());
                // Harder as the run goes on: more items at once, shorter lifetimes.
                field.MaxOnScreen = model.MaxOnScreen;
                field.LifetimeSeconds = model.LifetimeSeconds;
                return;
            }

            streak.Reset();
            presenter.Reject(item, bin, text.Format(TextKeys.ChallengeLivesLeft, result.LivesLeft),
                GuideMessage.Build(item.Data, text));
            ShowLives();
            hud.ShowLifeLost();
            if (result.OutOfLives) EndRun();
        }

        void OnMissed(FieldItem item)
        {
            if (runOver) return;

            var livesLeft = model.Miss(item);
            streak.Reset();
            EventBus<ItemMissed>.Publish(new ItemMissed(item.Data.Id, item.Data.IsTricky));
            var bin = text.Get(TextKeys.CategoryName(item.Data.Category));
            // The bin's "Missed!" appears when the item lands about a second later, so it doesn't repeat the
            // lives count: another miss may have changed it by then. The HUD shows the lives at once.
            presenter.ShowMissed(item, text.Format(TextKeys.GuideMissedNote, bin), text.Get(TextKeys.FeedbackMissed));
            ShowLives();
            hud.ShowLifeLost();
            if (livesLeft <= 0) EndRun();
        }

        // A new item may be golden (D40): the model decides, the presenter shows it.
        void OnItemSpawned(FieldItem item)
        {
            if (runOver || !model.TryMakeGolden(item)) return;

            presenter.MarkGolden(item);
            EventBus<GoldenItemAppeared>.Publish(new GoldenItemAppeared());
        }

        void OnTimeRanOut() => EndRun();

        // No more items or drops; the end screen opens once the last animation has played.
        void EndRun()
        {
            if (runOver) return;

            runOver = true;
            playing = false;
            field?.Stop();
            timer.Stop();
            finishDelay = FinishDelaySeconds;
        }

        void Finish()
        {
            presenter.ClearAll();
            streakView.Hide();

            var isNewBest = best.Submit(model.Score);
            EventBus<ChallengeFinished>.Publish(new ChallengeFinished(model.Score, isNewBest));
            var entry = LeaderboardSubmission.Enter(profile, leaderboard, model.Score, DateTime.Now);

            var facts = config.FactKeys;
            results.Show(new ResultsDisplay
            {
                Title = text.Get(isNewBest ? TextKeys.ChallengeNewBest : TextKeys.ChallengeOver),
                ItemsScore = text.Format(TextKeys.ChallengeSorted, model.FirstTryCount),
                TimeBonus = text.Format(TextKeys.ChallengeBest, best.Best),
                Total = text.Format(TextKeys.ChallengeScore, model.Score),
                TotalValue = model.Score,
                TotalFormat = text.Get(TextKeys.ChallengeScore),
                Missed = text.Format(TextKeys.ResultsMissed, model.MissedCount),
                Contamination = text.Format(TextKeys.ResultsContamination,
                    Contamination.Percent(model.WrongDropCount, model.DropCount), model.WrongDropCount, model.DropCount),
                HideStars = true,
                Fact = facts.Count > 0 ? text.Get(facts[random.Next(facts.Count)]) : string.Empty,
                NextLabel = text.Get(TextKeys.ChallengePlayAgain),
                ShowMenuButton = true,
                Golden = text.Format(TextKeys.ChallengeGolden, model.GoldenSortedFirstTry, model.GoldenAppeared),
                Leaderboard = LeaderboardLine(entry)
            });
        }

        string LeaderboardLine(LeaderboardSubmission entry) => entry.Outcome switch
        {
            LeaderboardOutcome.NeedJourney => text.Get(TextKeys.LeaderboardNeedJourney),
            LeaderboardOutcome.NeedNickname => text.Get(TextKeys.LeaderboardNeedNickname),
            LeaderboardOutcome.Placed => text.Format(TextKeys.LeaderboardPlaced, entry.Rank),
            _ => string.Empty
        };

        void ShowLives() => hud.ShowLevel(text.Format(TextKeys.ChallengeLives, model.LivesLeft));

        void OnCountdownStepped(int index, bool isGo) => EventBus<CountdownTicked>.Publish(new CountdownTicked(isGo));

        void OnMenuClicked() => scenes.Load(SceneNames.MainMenu);

        public void Dispose()
        {
            presenter.Dropped -= OnDropped;
            presenter.Missed -= OnMissed;
            countdown.Stepped -= OnCountdownStepped;
            results.NextClicked -= Begin;
            results.MenuClicked -= OnMenuClicked;
            if (timer != null) timer.TimeRanOut -= OnTimeRanOut;
            if (field != null) field.Spawned -= OnItemSpawned;
        }
    }
}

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
    /// leaderboard once Journey is finished and a nickname is chosen (D41). Since v1.6: mystery items (D52), the
    /// Freeze power-up (D53), and a missed item can be rescued while it flies to its bin, so its life is only lost
    /// when it lands (D54). Since D120 the stray cat, the tied bag and the passer-by come at random, one at a time and
    /// more often as the run speeds up.
    public class ChallengeController : IDisposable
    {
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
        readonly NicknamePrompt nickname;
        readonly FreezeController freeze;
        readonly SkillCheckController skill;
        readonly BinFillController binFill;
        readonly CatController cat;
        readonly BagController bag;
        readonly PasserByController passer;
        readonly ILocalizationService text;
        readonly ISceneLoader scenes;
        readonly Random random;
        readonly StreakCounter streak = new();

        ChallengeModel model;
        ItemField field;
        SkillTokenSchedule tokens;
        LevelTimer timer;
        bool playing;
        bool runOver;
        float finishDelay = -1f;
        float obstacleIn; // seconds without an obstacle left
        int lastObstacle;

        readonly Recreo.Town.JourneyRoute route;

        public ChallengeController(IReadOnlyList<WasteItemData> pool, ChallengeConfig config, ScoreModel score,
            ItemFieldPresenter presenter, IReadOnlyList<BinView> bins, CategoryCatalog catalog, HudView hud,
            TimerController timers, StreakView streakView, CountdownView countdown, ResultsView results,
            IChallengeBestStore best, ILeaderboardStore leaderboard, IPlayerProfileStore profile,
            NicknamePrompt nickname, FreezeController freeze, SkillCheckController skill, BinFillController binFill,
            CatController cat, BagController bag, PasserByController passer,
            ILocalizationService text, ISceneLoader scenes, Random random, Recreo.Town.JourneyRoute route = null)
        {
            this.route = route;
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
            this.nickname = nickname;
            this.freeze = freeze;
            this.skill = skill;
            this.binFill = binFill;
            this.cat = cat;
            this.bag = bag;
            this.passer = passer;
            this.text = text;
            this.scenes = scenes;
            this.random = random;

            Bins.Setup(bins, catalog, text);
            presenter.Dropped += OnDropped;
            presenter.Missed += OnMissed;
            skill.Completed += OnSkillCompleted;
            cat.Escaped += OnCatEscaped;
            countdown.Stepped += OnCountdownStepped;
            results.NextClicked += Begin; // Play again
            results.MenuClicked += OnMenuClicked;
        }

        public void Begin()
        {
            EventBus<PlayStarted>.Publish(new PlayStarted());

            results.Hide();
            hud.SetVisible(true);
            ResetObstacles();
            presenter.ClearAll();
            streakView.Hide();
            foreach (var bin in bins) bin.SetVisible(true);
            hud.ShowSetting(null);

            playing = false;
            runOver = false;
            finishDelay = -1f;
            streak.Reset();
            if (field != null) field.Spawned -= OnItemSpawned;
            field = null;
            freeze.Reset(null);
            skill.Reset();
            binFill.Begin(config.BinCapacity);
            model = new ChallengeModel(pool, config, score, random);
            obstacleIn = model.ObstacleGapSeconds;
            skill.ShowMultiplier(model.Multiplier);
            tokens = SkillTokenSchedule.ForChallenge(config.SkillAfterSorts, config.SkillOneIn,
                config.SkillCooldownSeconds, config.SkillMaxPerRun);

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
                freeze.Reset(field);
                playing = true;
            });
        }

        /// Every frame.
        public void Tick(float deltaSeconds)
        {
            if (playing)
            {
                freeze.Tick(deltaSeconds);
                skill.Tick(deltaSeconds);
                tokens.Tick(deltaSeconds);
                timers.Tick(deltaSeconds);
                field?.Tick(deltaSeconds);
                cat.Tick(deltaSeconds);
                passer.Tick(deltaSeconds);
                SendObstacle(deltaSeconds);
            }
            presenter.Tick(deltaSeconds);

            if (finishDelay < 0f) return;
            finishDelay -= deltaSeconds;
            if (finishDelay <= 0f)
            {
                finishDelay = -1f;
                Finish();
            }
        }

        bool ObstacleOut => cat.Busy || bag.Busy || passer.Busy;

        // One of the three (never the same twice in a row), after a while without any (D120). Never with a skill check.
        void SendObstacle(float deltaSeconds)
        {
            if (field == null || ObstacleOut || skill.TokenShown || skill.IsOpen) return;
            obstacleIn -= deltaSeconds;
            if (obstacleIn > 0f) return;

            var next = (lastObstacle + 1 + random.Next(2)) % 3;
            // The cat waits for an item he can reach, so this can fail; the next frame tries again.
            var sent = next == 0 ? cat.TryStart(field, true)
                : next == 1 ? bag.TryStart(field, config.ObstacleBagItems) : passer.TryStart(field, config.ObstaclePasserItems);
            if (!sent) return;
            lastObstacle = next;
            obstacleIn = model.ObstacleGapSeconds;
        }

        void ResetObstacles()
        {
            cat.Reset();
            bag.Reset();
            passer.Reset();
        }

        // The cat got away with an item: a miss, so a life is lost.
        void OnCatEscaped(FieldItem item)
        {
            if (runOver) return;

            field.Remove(item);
            presenter.Stolen(item, text.Get(TextKeys.FeedbackMissed));
            CountMiss(item);
        }

        void OnDropped(FieldItem item, BinView bin)
        {
            if (!playing || runOver)
            {
                presenter.ReturnHome(item);
                return;
            }

            // D64: a full bin takes nothing until it is emptied; the drop isn't judged (no life lost).
            if (binFill.IsFull(bin.Category))
            {
                presenter.Refuse(item, bin, text.Get(TextKeys.FeedbackBinFull));
                return;
            }

            var comboBefore = model.ComboActive;
            var result = model.Sort(item, bin.Category);
            var sort = result.Sort;
            EventBus<ItemSorted>.Publish(new ItemSorted(sort.Correct, sort.Attempt, sort.ShowGuide, item.Data.IsTricky,
                item.Data.Id));

            if (sort.Correct)
            {
                field.Remove(item);
                binFill.Add(bin.Category);
                // Golden points are gold and bigger; combo points are bigger (D40).
                var kind = result.Golden ? BinFeedback.Golden
                    : result.Combo || sort.MysteryBonus || sort.Multiplier > 1f ? BinFeedback.Bonus : BinFeedback.Correct;
                presenter.Accept(item, bin, GuideMessage.WithReason(Points(sort), item.Data, text, item.Data.IsTricky), kind);
                timer.AddSeconds(result.SecondsAdded);
                freeze.Record(sort.Attempt == 1);
                skill.ShowMultiplier(model.Multiplier);
                if (streak.Hit(sort.Attempt == 1) >= 2)
                {
                    streakView.Show(text.Format(TextKeys.StreakLabel, streak.Count), model.ComboActive);
                    EventBus<StreakReached>.Publish(new StreakReached(streak.Count));
                }
                if (!comboBefore && model.ComboActive) EventBus<ComboStarted>.Publish(new ComboStarted());
                // Harder as the run goes on: more items at once, shorter lifetimes.
                field.MaxOnScreen = model.MaxOnScreen;
                field.LifetimeSeconds = model.LifetimeSeconds;
                // A skill check token (D56) now and then, when the run's schedule allows one.
                if (!ObstacleOut && tokens.IsDue(model.SortedCount, random.NextDouble()) && skill.Offer(config.SkillTokenSeconds))
                    tokens.MarkOffered();
                return;
            }

            streak.Reset();
            freeze.Record(false);
            presenter.Reject(item, bin, text.Format(TextKeys.ChallengeLivesLeft, result.LivesLeft),
                GuideMessage.Build(item.Data, text));
            ShowLives();
            hud.ShowLifeLost();
            if (result.OutOfLives) EndRun();
        }

        // "+10", "+10 Mystery!", "+18 ×1.8" or "+18 Mystery! ×1.8".
        string Points(SortResult sort)
        {
            var points = $"+{sort.Points}";
            if (sort.MysteryBonus) points = text.Format(TextKeys.FeedbackMystery, points);
            return sort.Multiplier > 1f
                ? text.Format(TextKeys.FeedbackMultiplied, points, SkillCheckController.Format(sort.Multiplier))
                : points;
        }

        // The skill check is over (D56): its hits give a multiplier and extra seconds, shown on the overlay and HUD.
        void OnSkillCompleted(int hits, int rounds)
        {
            if (runOver || model == null) return;

            var seconds = model.ApplySkillReward(hits);
            if (seconds > 0f) timer.AddSeconds(seconds);
            var multiplier = model.Multiplier;
            skill.ShowResult(multiplier.Active
                ? text.Format(TextKeys.SkillResultTime, hits, rounds, SkillCheckController.Format(multiplier.Value),
                    multiplier.SortsLeft, Math.Round(seconds, 1))
                : text.Format(TextKeys.SkillNone, hits, rounds));
            skill.ShowMultiplier(multiplier);
        }

        // An item ran out of time. The first time, it can be rescued while it shows its bin and flies there (D54),
        // so the life is only lost if it lands; an item that was already rescued once is missed at once.
        void OnMissed(FieldItem item)
        {
            if (runOver) return;

            var bin = text.Get(TextKeys.CategoryName(item.Data.Category));
            // The bin's "Missed!" appears when the item lands about a second later, so it doesn't repeat the
            // lives count: another miss may have changed it by then.
            if (item.Rescued)
            {
                presenter.ShowMissed(item, text.Format(TextKeys.GuideMissedNote, bin), text.Get(TextKeys.FeedbackMissed));
                CountMiss(item);
                return;
            }

            presenter.ShowMissed(item, text.Format(TextKeys.GuideMissedNoteRescue, bin), text.Get(TextKeys.FeedbackMissed),
                () => OnRescued(item), () => CountMiss(item));
        }

        void OnRescued(FieldItem item)
        {
            if (runOver || field == null || field.IsStopped) return;

            field.Return(item, presenter.RescueLifetimeSeconds);
            presenter.Rescue(item);
            EventBus<ItemRescued>.Publish(new ItemRescued());
        }

        void CountMiss(FieldItem item)
        {
            if (runOver) return;

            var livesLeft = model.Miss(item);
            binFill.AddMissed(item.Data.Category); // the missed item flew into its bin (fills it only if Misses Fill Bins is on)
            streak.Reset();
            freeze.Record(false);
            EventBus<ItemMissed>.Publish(new ItemMissed(item.Data.Id, item.Data.IsTricky));
            ShowLives();
            hud.ShowLifeLost();
            if (livesLeft <= 0) EndRun();
        }

        // A new item may be golden (D40) or, if not, a mystery item (D52): the model decides, the presenter shows it.
        void OnItemSpawned(FieldItem item)
        {
            if (runOver) return;

            if (model.TryMakeGolden(item))
            {
                presenter.MarkGolden(item);
                EventBus<GoldenItemAppeared>.Publish(new GoldenItemAppeared());
                return;
            }
            if (!model.TryMakeMystery(item, random.NextDouble())) return;

            presenter.MarkMystery(item);
            EventBus<MysteryItemAppeared>.Publish(new MysteryItemAppeared());
        }

        void OnTimeRanOut() => EndRun();

        /// "End the game" from the pause menu (D49): the run ends as if the clock had run out, so the end card, the
        /// best score and the leaderboard work as usual. Works during the 3-2-1 too (a score of 0).
        public void EndNow()
        {
            if (runOver) return;

            countdown.Stop();
            EndRun();
        }

        // No more items or drops; the end screen opens once the last animation has played.
        void EndRun()
        {
            if (runOver) return;

            runOver = true;
            playing = false;
            field?.Stop();
            ResetObstacles();
            timer.Stop();
            freeze.Reset(null);
            skill.Reset();
            binFill.Reset();
            finishDelay = presenter.ResultsDelaySeconds;
        }

        void Finish()
        {
            presenter.ClearAll();
            streakView.Hide();

            var isNewBest = best.Submit(model.Score);
            EventBus<ChallengeFinished>.Publish(new ChallengeFinished(model.Score, isNewBest));
            var canPrompt = profile.JourneyFinished && new LeaderboardModel(leaderboard.Load()).CanEnter(model.Score);
            var initialLine = !profile.JourneyFinished ? text.Get(TextKeys.LeaderboardNeedJourney) : string.Empty;

            var facts = config.FactKeys;
            hud.SetVisible(false);
            results.Show(new ResultsDisplay
            {
                Title = text.Get(isNewBest ? TextKeys.ChallengeNewBest : TextKeys.ChallengeOver),
                ItemsScore = text.Format(TextKeys.ChallengeSorted, model.FirstTryCount),
                TimeBonus = text.Format(TextKeys.ChallengeBest, best.Best),
                Total = text.Format(TextKeys.ChallengeScore, model.Score),
                TotalValue = model.Score,
                TotalFormat = text.Get(TextKeys.ChallengeScore),
                Missed = text.Format(TextKeys.ResultsMissed, model.MissedCount),
                HideStars = true,
                Fact = facts.Count > 0 ? text.Get(facts[random.Next(facts.Count)]) : string.Empty,
                NextLabel = text.Get(TextKeys.ChallengePlayAgain),
                NextIcon = ResultsNextIcon.Again,
                ShowMenuButton = true,
                Golden = text.Format(TextKeys.ChallengeGolden, model.GoldenSortedFirstTry, model.GoldenAppeared),
                Leaderboard = initialLine
            });

            // Ask for a nickname at the end of every qualifying Challenge run (pre-filled with the last saved name),
            // so returning players confirm in one tap and another player on the same device can enter their own name.
            if (!canPrompt) return;
            var score = model.Score;
            nickname.Open(TextKeys.NicknameJoinTitle, saved =>
            {
                if (!saved) return;
                results.SetLeaderboardLine(LeaderboardLine(LeaderboardSubmission.Enter(profile, leaderboard, score, DateTime.Now)));
            });
        }

        string LeaderboardLine(LeaderboardSubmission entry) => entry.Outcome switch
        {
            LeaderboardOutcome.NeedJourney => text.Get(TextKeys.LeaderboardNeedJourney),
            LeaderboardOutcome.NeedNickname => text.Get(TextKeys.LeaderboardNeedNickname),
            LeaderboardOutcome.Placed => text.Format(TextKeys.LeaderboardPlaced, entry.Rank),
            _ => string.Empty
        };

        // v1.8: hearts when the HUD has them (the Challenge scene does), otherwise the lives as text, as before.
        void ShowLives()
        {
            if (hud.HasHearts) hud.ShowLives(model.LivesLeft);
            else hud.ShowLevel(text.Format(TextKeys.ChallengeLives, model.LivesLeft));
        }

        void OnCountdownStepped(int index, bool isGo) => EventBus<CountdownTicked>.Publish(new CountdownTicked(isGo));

        // From the town's recycling corner (28 Nov 2026), Menu goes back to the town.
        void OnMenuClicked()
        {
            if (route != null && route.ChallengeFromTown)
            {
                route.ReturnToTown(0);
                scenes.Load(SceneNames.MainMenu, Recreo.Town.LoadingCards.Town(text)); // D95
                return;
            }
            route?.Clear();
            scenes.Load(SceneNames.MainMenu);
        }

        public void Dispose()
        {
            presenter.Dropped -= OnDropped;
            presenter.Missed -= OnMissed;
            cat.Escaped -= OnCatEscaped;
            countdown.Stepped -= OnCountdownStepped;
            results.NextClicked -= Begin;
            results.MenuClicked -= OnMenuClicked;
            if (timer != null) timer.TimeRanOut -= OnTimeRanOut;
            if (field != null) field.Spawned -= OnItemSpawned;
        }
    }
}

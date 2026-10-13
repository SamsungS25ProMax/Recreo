using System;
using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;
using Recreo.Gameplay;
using Random = System.Random;

namespace Recreo.Challenge
{
    /// One Challenge run (M3): drop → rule check → feedback → next item or retry, until the lives or the
    /// clock run out; then the end-of-run screen with the score and best score. Reuses the gameplay views.
    public class ChallengeController : IDisposable
    {
        readonly IReadOnlyList<WasteItemData> pool;
        readonly ChallengeConfig config;
        readonly ScoreModel score;
        readonly DraggableItemView item;
        readonly IReadOnlyList<BinView> bins;
        readonly FeedbackView feedback;
        readonly HintView hint;
        readonly HudView hud;
        readonly TimerController timers;
        readonly ResultsView results;
        readonly IChallengeBestStore best;
        readonly ILocalizationService text;
        readonly ISceneLoader scenes;
        readonly Random random;

        ChallengeModel model;
        LevelTimer timer;
        bool feedbackShowing;
        bool advanceAfterFeedback;
        bool runOver;
        bool finished;

        public ChallengeController(IReadOnlyList<WasteItemData> pool, ChallengeConfig config, ScoreModel score,
            DraggableItemView item, IReadOnlyList<BinView> bins, CategoryCatalog catalog, FeedbackView feedback,
            HintView hint, HudView hud, TimerController timers, ResultsView results, IChallengeBestStore best,
            ILocalizationService text, ISceneLoader scenes, Random random)
        {
            this.pool = pool;
            this.config = config;
            this.score = score;
            this.item = item;
            this.bins = bins;
            this.feedback = feedback;
            this.hint = hint;
            this.hud = hud;
            this.timers = timers;
            this.results = results;
            this.best = best;
            this.text = text;
            this.scenes = scenes;
            this.random = random;

            Bins.Setup(bins, catalog, text);
            foreach (var bin in bins) bin.ItemDropped += OnItemDropped;
            feedback.Hidden += OnFeedbackHidden;
            results.NextClicked += Begin; // Play again
            results.MenuClicked += OnMenuClicked;
        }

        public void Begin()
        {
            EventBus<PlayStarted>.Publish(new PlayStarted());

            results.Hide();
            feedback.HideImmediate();
            ClearGuide();
            foreach (var bin in bins) bin.SetVisible(true);
            hud.ShowSetting(null);

            feedbackShowing = false;
            runOver = false;
            finished = false;
            model = new ChallengeModel(pool, config, score, random);

            if (timer != null) timer.TimeRanOut -= OnTimeRanOut;
            timer = new LevelTimer(config.StartSeconds);
            timer.TimeRanOut += OnTimeRanOut;
            timers.Begin(timer);

            ShowLives();
            PresentCurrentItem();
        }

        void OnItemDropped(BinView bin)
        {
            if (model == null || runOver)
            {
                item.ReturnHome();
                return;
            }

            var result = model.Sort(bin.Category);
            var sort = result.Sort;
            EventBus<ItemSorted>.Publish(new ItemSorted(sort.Correct, sort.Attempt, sort.ShowGuide, sort.Item.IsTricky,
                sort.Item.Id));
            item.SetInteractable(false);
            advanceAfterFeedback = sort.Correct;
            feedbackShowing = true;

            if (sort.Correct)
            {
                item.AcceptInto(bin.DropPoint);
                ClearGuide();
                timer.AddSeconds(result.SecondsAdded);
                feedback.ShowCorrect(text.Get(TextKeys.FeedbackCorrect), $"+{sort.Points}");
                return;
            }

            item.ReturnHome();
            hint.Show(GuideMessage.Build(sort.Item, text));
            foreach (var b in bins) b.SetHighlighted(b.Category == sort.CorrectCategory);
            ShowLives();
            if (result.OutOfLives) runOver = true;
            feedback.ShowIncorrect(text.Get(TextKeys.FeedbackIncorrect),
                text.Format(TextKeys.ChallengeLivesLeft, result.LivesLeft));
        }

        void OnFeedbackHidden()
        {
            feedbackShowing = false;
            if (runOver)
            {
                Finish();
                return;
            }

            if (advanceAfterFeedback) PresentCurrentItem();
            else item.SetInteractable(true); // retry the same item, now with the guide showing
        }

        void OnTimeRanOut()
        {
            if (runOver) return;

            runOver = true;
            item.SetInteractable(false);
            // A popup that is still showing closes first; OnFeedbackHidden then ends the run.
            if (!feedbackShowing) Finish();
        }

        void Finish()
        {
            if (finished) return;

            finished = true;
            timer.Stop();
            item.SetInteractable(false);
            ClearGuide();

            var isNewBest = best.Submit(model.Score);
            EventBus<ChallengeFinished>.Publish(new ChallengeFinished(model.Score, isNewBest));

            var facts = config.FactKeys;
            results.Show(new ResultsDisplay
            {
                Title = text.Get(isNewBest ? TextKeys.ChallengeNewBest : TextKeys.ChallengeOver),
                ItemsScore = text.Format(TextKeys.ChallengeSorted, model.FirstTryCount),
                TimeBonus = text.Format(TextKeys.ChallengeBest, best.Best),
                Total = text.Format(TextKeys.ChallengeScore, model.Score),
                Contamination = text.Format(TextKeys.ResultsContamination,
                    Contamination.Percent(model.WrongDropCount, model.DropCount), model.WrongDropCount, model.DropCount),
                HideStars = true,
                Fact = facts.Count > 0 ? text.Get(facts[random.Next(facts.Count)]) : string.Empty,
                NextLabel = text.Get(TextKeys.ChallengePlayAgain),
                ShowMenuButton = true
            });
        }

        void PresentCurrentItem()
        {
            var current = model.CurrentItem;
            item.Show(text.Get(TextKeys.ItemName(current)), current.Icon);
            item.SetInteractable(true);
        }

        void ShowLives() => hud.ShowLevel(text.Format(TextKeys.ChallengeLives, model.LivesLeft));

        void ClearGuide()
        {
            hint.Hide();
            foreach (var bin in bins) bin.SetHighlighted(false);
        }

        void OnMenuClicked() => scenes.Load(SceneNames.MainMenu);

        public void Dispose()
        {
            foreach (var bin in bins) bin.ItemDropped -= OnItemDropped;
            feedback.Hidden -= OnFeedbackHidden;
            results.NextClicked -= Begin;
            results.MenuClicked -= OnMenuClicked;
            if (timer != null) timer.TimeRanOut -= OnTimeRanOut;
        }
    }
}

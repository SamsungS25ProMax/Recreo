using System;
using Recreo.Core;
using Recreo.Data;

namespace Recreo.Gameplay
{
    /// A level's sorting rules on top of the items on screen (D27): a drop → LevelModel.Sort → points, or a
    /// retry (with the guide after repeated mistakes); an item that runs out of time → a miss. Raises
    /// AllItemsDone the moment every item has been sorted or missed (to stop the clock), and LevelFinished a
    /// moment later, once the last animation has played.
    public class SortingController : IDisposable
    {
        const float FinishDelaySeconds = 1.3f;

        readonly ItemFieldPresenter presenter;
        readonly StreakView streakView;
        readonly ILocalizationService text;
        readonly StreakCounter streak = new();

        LevelModel level;
        ItemField field;
        float finishDelay = -1f;

        public event Action AllItemsDone;
        public event Action<LevelModel> LevelFinished;

        public SortingController(ItemFieldPresenter presenter, StreakView streakView, ILocalizationService text)
        {
            this.presenter = presenter;
            this.streakView = streakView;
            this.text = text;

            presenter.Dropped += OnDropped;
            presenter.Missed += OnMissed;
        }

        public void Begin(LevelModel newLevel)
        {
            level = newLevel;
            field = new ItemField(level.TakeNext, level.Data.MaxOnScreen, level.Data.ItemLifetimeSeconds,
                level.Data.SpawnDelaySeconds);
            presenter.ClearGuide();
            presenter.Bind(field);
            streak.Reset();
            streakView.Hide();
            finishDelay = -1f;
        }

        /// Stops the level at once and removes its items, without results (Restart from the pause menu).
        public void Abort()
        {
            field?.Stop();
            presenter.Unbind();
            presenter.ClearAll();
            streak.Reset();
            streakView.Hide();
            finishDelay = -1f;
            level = null;
            field = null;
        }

        /// Every frame while the level is being played.
        public void Tick(float deltaSeconds)
        {
            field?.Tick(deltaSeconds);
            presenter.Tick();
            if (finishDelay < 0f) return;

            finishDelay -= deltaSeconds;
            if (finishDelay > 0f) return;

            finishDelay = -1f;
            LevelFinished?.Invoke(level);
        }

        void OnDropped(FieldItem item, BinView bin)
        {
            if (level == null || level.IsComplete)
            {
                presenter.ReturnHome(item);
                return;
            }

            var result = level.Sort(item, bin.Category);
            EventBus<ItemSorted>.Publish(new ItemSorted(result.Correct, result.Attempt, result.ShowGuide,
                item.Data.IsTricky, item.Data.Id));
            // The bin's own meter moves in the same frame as its bounce or shake (D39).
            bin.ShowContamination(level.PerBin.Rate(bin.Category),
                text.Format(TextKeys.BinContamination, level.PerBin.Percent(bin.Category)));

            if (result.Correct)
            {
                field.Remove(item);
                presenter.Accept(item, bin, $"+{result.Points}");
                ShowStreak(streak.Hit(result.Attempt == 1));
                CheckDone();
                return;
            }

            streak.Reset();
            presenter.Reject(item, bin, text.Get(TextKeys.FeedbackIncorrect),
                result.ShowGuide ? GuideMessage.Build(item.Data, text) : null);
        }

        void OnMissed(FieldItem item)
        {
            if (level == null || level.IsComplete) return;

            level.Miss(item);
            streak.Reset();
            EventBus<ItemMissed>.Publish(new ItemMissed(item.Data.Id, item.Data.IsTricky));
            var bin = text.Get(TextKeys.CategoryName(item.Data.Category));
            presenter.ShowMissed(item, text.Format(TextKeys.GuideMissedNote, bin), text.Get(TextKeys.FeedbackMissed));
            CheckDone();
        }

        void CheckDone()
        {
            if (!level.IsComplete) return;

            field.Stop();
            AllItemsDone?.Invoke();
            finishDelay = FinishDelaySeconds;
        }

        void ShowStreak(int count)
        {
            if (count < 2) return;

            streakView.Show(text.Format(TextKeys.StreakLabel, count));
            EventBus<StreakReached>.Publish(new StreakReached(count));
        }

        public void Dispose()
        {
            presenter.Dropped -= OnDropped;
            presenter.Missed -= OnMissed;
        }
    }
}

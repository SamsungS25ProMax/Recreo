using System;
using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;

namespace Recreo.Gameplay
{
    /// The core loop: drop → rule check → feedback → retry or next item.
    public class SortingController : IDisposable
    {
        readonly DraggableItemView item;
        readonly IReadOnlyList<BinView> bins;
        readonly FeedbackView feedback;
        readonly HintView hint;
        readonly ILocalizationService text;

        LevelModel level;
        bool advanceAfterFeedback;

        /// Raised the moment the last item is sorted correctly (before its feedback popup closes).
        public event Action AllItemsSorted;
        /// Raised after the last feedback popup closes; the results screen opens next.
        public event Action<LevelModel> LevelFinished;

        public SortingController(DraggableItemView item, IReadOnlyList<BinView> bins, FeedbackView feedback,
            HintView hint, ILocalizationService text)
        {
            this.item = item;
            this.bins = bins;
            this.feedback = feedback;
            this.hint = hint;
            this.text = text;

            foreach (var bin in bins) bin.ItemDropped += OnItemDropped;
            feedback.Hidden += OnFeedbackHidden;
        }

        public void Begin(LevelModel newLevel)
        {
            level = newLevel;
            feedback.HideImmediate();
            ClearGuide();

            if (level.IsComplete)
            {
                AllItemsSorted?.Invoke();
                LevelFinished?.Invoke(level);
            }
            else
            {
                PresentCurrentItem();
            }
        }

        void OnItemDropped(BinView bin)
        {
            if (level == null || level.IsComplete)
            {
                item.ReturnHome();
                return;
            }

            var result = level.Sort(bin.Category);
            EventBus<ItemSorted>.Publish(new ItemSorted(result.Correct, result.Attempt, result.ShowGuide,
                result.Item.IsTricky, result.Item.Id));
            item.SetInteractable(false);
            advanceAfterFeedback = result.Correct;

            if (result.Correct)
            {
                item.AcceptInto(bin.DropPoint);
                ClearGuide();
                feedback.ShowCorrect(text.Get(TextKeys.FeedbackCorrect), $"+{result.Points}");
                if (level.IsComplete) AllItemsSorted?.Invoke();
                return;
            }

            item.ReturnHome();
            var incorrect = text.Get(TextKeys.FeedbackIncorrect);
            if (result.ShowGuide)
            {
                hint.Show(GuideMessage.Build(result.Item, text));
                foreach (var b in bins) b.SetHighlighted(b.Category == result.CorrectCategory);
                feedback.ShowIncorrect(incorrect, text.Get(TextKeys.FeedbackSeeHint));
            }
            else
            {
                feedback.ShowIncorrect(incorrect, text.Get(TextKeys.FeedbackTryAgain));
            }
        }

        void OnFeedbackHidden()
        {
            if (!advanceAfterFeedback)
            {
                item.SetInteractable(true); // retry the same item
                return;
            }

            if (level.IsComplete) LevelFinished?.Invoke(level);
            else PresentCurrentItem();
        }

        void PresentCurrentItem()
        {
            var current = level.CurrentItem;
            item.Show(text.Get(TextKeys.ItemName(current)), current.Icon);
            item.SetInteractable(true);
        }

        void ClearGuide()
        {
            hint.Hide();
            foreach (var bin in bins) bin.SetHighlighted(false);
        }

        public void Dispose()
        {
            foreach (var bin in bins) bin.ItemDropped -= OnItemDropped;
            feedback.Hidden -= OnFeedbackHidden;
        }
    }
}

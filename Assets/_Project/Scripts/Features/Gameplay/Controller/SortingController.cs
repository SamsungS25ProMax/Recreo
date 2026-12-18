using System;
using Recreo.Core;
using Recreo.Data;
using Random = System.Random;

namespace Recreo.Gameplay
{
    /// A level's sorting rules on top of the items on screen (D27): a drop → LevelModel.Sort → points, or a
    /// retry (with the guide after repeated mistakes); an item that runs out of time → a miss. Raises
    /// AllItemsDone the moment every item has been sorted or missed (to stop the clock), and LevelFinished a
    /// moment later, once the last animation has played. Since v1.6 it also runs the play-field extras: a new item
    /// may be a mystery item (D52), sorts and misses charge the Freeze power-up (D53), a missed item can be rescued
    /// while it flies to its bin, so its miss only counts when it lands (D54), and the level's skill check tokens
    /// appear when its schedule says so; the check's hits give a points multiplier (D56).
    public class SortingController : IDisposable
    {
        readonly ItemFieldPresenter presenter;
        readonly StreakView streakView;
        readonly ILocalizationService text;
        readonly FreezeController freeze;
        readonly SkillCheckController skill;
        readonly BinFillController binFill;
        readonly Random random;
        readonly StreakCounter streak = new();

        LevelModel level;
        ItemField field;
        SkillTokenSchedule tokens;
        float finishDelay = -1f;

        public event Action AllItemsDone;
        public event Action<LevelModel> LevelFinished;

        public SortingController(ItemFieldPresenter presenter, StreakView streakView, ILocalizationService text,
            FreezeController freeze, SkillCheckController skill, BinFillController binFill, Random random)
        {
            this.presenter = presenter;
            this.streakView = streakView;
            this.text = text;
            this.freeze = freeze;
            this.skill = skill;
            this.binFill = binFill;
            this.random = random;

            presenter.Dropped += OnDropped;
            presenter.Missed += OnMissed;
            skill.Completed += OnSkillCompleted;
            binFill.Cleaned += OnBinCleaned;
        }

        public void Begin(LevelModel newLevel)
        {
            level = newLevel;
            field = new ItemField(level.TakeNext, level.Data.MaxOnScreen, level.Data.ItemLifetimeSeconds,
                level.Data.SpawnDelaySeconds);
            presenter.ClearGuide();
            presenter.Bind(field);
            // Subscribed after the presenter, so the item's card already exists when it may become a mystery.
            field.Spawned += OnItemSpawned;
            freeze.Reset(field);
            skill.Reset();
            binFill.Begin(level.Data.BinCapacity, level.Data.ContaminateAfter);
            tokens = SkillTokenSchedule.ForLevel(level.ItemCount, level.Data.SkillTokens, level.Data.SkillTokenFrom,
                level.Data.SkillTokenTo, () => (float)random.NextDouble());
            skill.ShowMultiplier(level.Multiplier);
            streak.Reset();
            streakView.Hide();
            finishDelay = -1f;
        }

        /// Stops the level at once and removes its items, without results (Restart from the pause menu).
        public void Abort()
        {
            if (field != null)
            {
                field.Stop();
                field.Spawned -= OnItemSpawned;
            }
            presenter.Unbind();
            presenter.ClearAll();
            freeze.Reset(null);
            skill.Reset();
            binFill.Reset();
            skill.ShowMultiplier(null);
            streak.Reset();
            streakView.Hide();
            finishDelay = -1f;
            level = null;
            field = null;
        }

        /// "End the game" from the pause menu (D49): stops the level at once, removes its items and counts every item
        /// not yet sorted as missed. Returns the ended level, or null if no level was running (still in the 3-2-1).
        public LevelModel EndEarly()
        {
            var ended = level;
            ForfeitContaminated();
            Abort();
            ended?.EndEarly();
            return ended;
        }

        /// Every frame while the level is being played.
        public void Tick(float deltaSeconds)
        {
            freeze.Tick(deltaSeconds);
            skill.Tick(deltaSeconds);
            field?.Tick(deltaSeconds);
            presenter.Tick(deltaSeconds);
            if (finishDelay < 0f) return;

            finishDelay -= deltaSeconds;
            if (finishDelay > 0f) return;

            finishDelay = -1f;
            LevelFinished?.Invoke(level);
        }

        // A new item may be a mystery item (D52): the model decides, the presenter shows it.
        void OnItemSpawned(FieldItem item)
        {
            if (level == null || !level.TryMakeMystery(item, random.NextDouble())) return;

            presenter.MarkMystery(item);
            EventBus<MysteryItemAppeared>.Publish(new MysteryItemAppeared());
        }

        void OnDropped(FieldItem item, BinView bin)
        {
            if (level == null || level.IsComplete)
            {
                presenter.ReturnHome(item);
                return;
            }

            // D89: a contaminated bin takes nothing until it is cleaned; the drop isn't judged (no attempt, no penalty).
            if (binFill.IsContaminated(bin.Category))
            {
                presenter.Refuse(item, bin, text.Get(TextKeys.FeedbackBinContaminated));
                return;
            }

            // D64: a full bin takes nothing until it is emptied; the drop isn't judged (no attempt, no penalty).
            if (binFill.IsFull(bin.Category))
            {
                presenter.Refuse(item, bin, text.Get(TextKeys.FeedbackBinFull));
                return;
            }

            var result = level.Sort(item, bin.Category);
            EventBus<ItemSorted>.Publish(new ItemSorted(result.Correct, result.Attempt, result.ShowGuide,
                item.Data.IsTricky, item.Data.Id));

            if (result.Correct)
            {
                field.Remove(item);
                binFill.Add(bin.Category, result.Points); // D89: the points join the bin's batch
                presenter.Accept(item, bin, GuideMessage.WithReason(Points(result), item.Data, text, item.Data.IsTricky),
                    result.MysteryBonus || result.Multiplier > 1f ? BinFeedback.Bonus : BinFeedback.Correct);
                ShowStreak(streak.Hit(result.Attempt == 1));
                freeze.Record(result.Attempt == 1);
                skill.ShowMultiplier(level.Multiplier);
                CheckDone();
                OfferSkillCheck();
                return;
            }

            streak.Reset();
            freeze.Record(false);
            presenter.Reject(item, bin, GuideMessage.WithReason(text.Get(TextKeys.FeedbackIncorrect), item.Data, text, !result.ShowGuide),
                result.ShowGuide ? GuideMessage.Build(item.Data, text) : null);
            // D89: the bin it was dropped on gets a step dirtier (contaminated at the level's Contaminate After).
            binFill.AddWrong(bin.Category);
        }

        // D89: the player cleaned a contaminated bin: its batch went to landfill, so its points come off the score (the
        // bin already shows "−N"); the results count it.
        void OnBinCleaned(WasteCategory category, BatchLoss loss)
        {
            if (level == null || level.IsComplete) return;
            level.ForfeitBatch(loss);
        }

        // D89: bins still contaminated when the level ends lose their batches too (before the bins are reset and the
        // result is made), so the verdict never says "All bins clean" over a dirty bin.
        void ForfeitContaminated()
        {
            if (level == null) return;
            foreach (var loss in binFill.TakeContaminatedBatches()) level.ForfeitBatch(loss);
        }

        // "+10", "+15 Mystery!", "+18 ×1.8" or "+27 Mystery! ×1.8".
        string Points(SortResult result)
        {
            var points = $"+{result.Points}";
            if (result.MysteryBonus) points = text.Format(TextKeys.FeedbackMystery, points);
            return result.Multiplier > 1f
                ? text.Format(TextKeys.FeedbackMultiplied, points, SkillCheckController.Format(result.Multiplier))
                : points;
        }

        // A skill check token (D56) when the level's schedule says one is due (and none is up yet).
        void OfferSkillCheck()
        {
            if (level == null || level.IsComplete || tokens == null) return;
            if (tokens.IsDue(level.SortedCount + level.MissedCount) && skill.Offer(level.Data.SkillTokenSeconds))
                tokens.MarkOffered();
        }

        // The skill check is over: its hits give the level's multiplier, shown on the overlay and the HUD.
        void OnSkillCompleted(int hits, int rounds)
        {
            if (level == null) return;

            var multiplier = level.ApplySkillReward(hits);
            skill.ShowResult(multiplier > 1f
                ? text.Format(TextKeys.SkillResult, hits, rounds, SkillCheckController.Format(multiplier),
                    level.Multiplier.SortsLeft)
                : text.Format(TextKeys.SkillNone, hits, rounds));
            skill.ShowMultiplier(level.Multiplier);
        }

        // An item ran out of time. The first time, it can be rescued while it shows its bin and flies there (D54), so
        // the miss only counts if it lands; an item that was already rescued once is missed at once.
        void OnMissed(FieldItem item)
        {
            if (level == null || level.IsComplete) return;

            var bin = text.Get(TextKeys.CategoryName(item.Data.Category));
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
            if (level == null || field == null || field.IsStopped) return;

            field.Return(item, presenter.RescueLifetimeSeconds);
            presenter.Rescue(item);
            EventBus<ItemRescued>.Publish(new ItemRescued());
        }

        void CountMiss(FieldItem item)
        {
            if (level == null || level.IsComplete) return;

            level.Miss(item);
            binFill.AddMissed(item.Data.Category); // the missed item flew into its bin (fills it only if Misses Fill Bins is on)
            streak.Reset();
            freeze.Record(false);
            EventBus<ItemMissed>.Publish(new ItemMissed(item.Data.Id, item.Data.IsTricky));
            CheckDone();
            OfferSkillCheck();
        }

        void CheckDone()
        {
            if (!level.IsComplete) return;

            field.Stop();
            // No token or Freeze is left on screen over the results.
            skill.Reset();
            ForfeitContaminated();
            binFill.Reset();
            freeze.Reset(null);
            AllItemsDone?.Invoke();
            finishDelay = presenter.ResultsDelaySeconds;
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
            skill.Completed -= OnSkillCompleted;
            binFill.Cleaned -= OnBinCleaned;
            if (field != null) field.Spawned -= OnItemSpawned;
        }
    }
}

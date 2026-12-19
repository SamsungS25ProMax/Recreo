using System;
using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;
using UnityEngine;
using Random = System.Random;

namespace Recreo.Gameplay
{
    /// Full bins (D64, 4 Nov 2026), shared by the levels and Challenge like FreezeController. Each bin fills as items go
    /// into it (BinFill); a full bin refuses drops (the mode asks IsFull before judging a drop) until the player holds
    /// it (mouse or finger, Empty Hold Seconds) and passes one skill check round on the skill check panel, with the game
    /// paused like the token's check. A hit empties the bin; a miss leaves it full, and the player can hold it again.
    /// The bins show their dirt, the "Full!" tag and the hold progress (BinView); sounds go through BinFilled and
    /// BinEmptied on the EventBus. Numbers: the level's or Challenge's capacity, and PlayFieldConfig → Full bins.
    /// Since D89 (3 Dec 2026) it also runs batch contamination (BinContaminationState, one per bin): each wrong sort
    /// dropped on a bin makes it a step dirtier (a grime tint); at the level's Contaminate After it is contaminated: it
    /// refuses drops and glows murky until the player holds it and hits one skill check round to clean it. Cleaning also
    /// empties it and sends its batch to landfill: Cleaned reports the loss, so the mode takes the points off. A
    /// contaminated bin's hold cleans it even if it is also full (contaminated wins). Sounds: BinContaminated, BinCleaned.
    public class BinFillController : IDisposable
    {
        const float MaxStepSeconds = 0.05f;

        readonly PlayFieldConfig look;
        readonly IReadOnlyList<BinView> bins;
        readonly SkillCheckPanelView panel;
        readonly SkillCheckController skill;
        readonly HudView hud;
        readonly ILocalizationService text;
        readonly Random random;
        readonly Dictionary<WasteCategory, BinFill> fills = new();
        readonly Dictionary<WasteCategory, BinContaminationState> dirt = new();

        SkillCheckSeries series;
        BinView emptying;
        bool cleaning;
        bool open;
        float resultLeft = -1f;

        public BinFillController(PlayFieldConfig look, IReadOnlyList<BinView> bins, SkillCheckPanelView panel,
            SkillCheckController skill, HudView hud, ILocalizationService text, Random random)
        {
            this.look = look;
            this.bins = bins;
            this.panel = panel;
            this.skill = skill;
            this.hud = hud;
            this.text = text;
            this.random = random;

            foreach (var bin in bins) bin.HoldCompleted += OnHoldCompleted;
            panel.Pressed += OnPressed;
        }

        /// D89: a contaminated bin was cleaned (a hit): its category and what its batch cost. The mode takes the points
        /// off its score (LevelModel.ForfeitBatch) and the bin shows "−N".
        public event Action<WasteCategory, BatchLoss> Cleaned;

        /// The emptying check is open (the game is paused by it).
        public bool IsOpen => open;

        /// A new level or run: every bin clean and empty; capacity items fill one (0 = bins never fill), contaminateAfter
        /// wrong sorts contaminate one (D89; 0 = off: Level 1, Challenge).
        public void Begin(int capacity, int contaminateAfter = 0)
        {
            Reset();
            foreach (var bin in bins)
            {
                if (!fills.TryGetValue(bin.Category, out var fill)) fills[bin.Category] = fill = new BinFill(capacity);
                else fill.Reset(capacity);
                State(bin.Category).Reset(contaminateAfter);
                Show(bin);
            }
        }

        public bool IsFull(WasteCategory category) => fills.TryGetValue(category, out var fill) && fill.IsFull;

        /// D89: the bin refuses drops until it is cleaned.
        public bool IsContaminated(WasteCategory category) =>
            dirt.TryGetValue(category, out var state) && state.IsContaminated;

        /// D89: a wrong sort was dropped on this bin: one step dirtier; at the limit it becomes contaminated
        /// (BinContaminated on the EventBus). Returns true when this drop contaminated it.
        public bool AddWrong(WasteCategory category)
        {
            if (!dirt.TryGetValue(category, out var state)) return false;
            var nowContaminated = state.AddWrong();
            var bin = Find(category);
            if (bin != null) Show(bin);
            if (nowContaminated) EventBus<BinContaminated>.Publish(new BinContaminated(category));
            return nowContaminated;
        }

        /// D89, the tutorial's dirty-bin lesson: this bin gets steps of dirt out of limit (limit − 1 = one wrong sort
        /// from contaminated), the others keep theirs.
        public void Soil(WasteCategory category, int steps, int limit)
        {
            var state = State(category);
            state.Soil(steps, limit);
            var bin = Find(category);
            if (bin != null) Show(bin);
            if (state.IsContaminated) EventBus<BinContaminated>.Publish(new BinContaminated(category));
        }

        /// D89: the level is ending with bins still contaminated. Their batches go to landfill as if they had been cleaned,
        /// so leaving a bin dirty never keeps its points and the results' verdict counts it (Play check, 3 Dec 2026).
        /// Returns one loss per such bin (an empty batch too); call it before Reset.
        public List<BatchLoss> TakeContaminatedBatches()
        {
            var losses = new List<BatchLoss>();
            foreach (var state in dirt.Values)
                if (state.IsContaminated) losses.Add(state.Clean());
            return losses;
        }

        /// A missed item flew into its bin: it fills the bin only with PlayFieldConfig → Misses Fill Bins on (off by
        /// default since 4 Nov 2026, so only the player's sorts fill bins).
        public void AddMissed(WasteCategory category)
        {
            if (look.MissesFillBins) Add(category);
        }

        /// An item went into this bin (a correct sort), earning points (D89: they join the bin's batch, lost if the bin is
        /// contaminated and cleaned before it is emptied).
        public void Add(WasteCategory category, int points = 0)
        {
            if (!fills.TryGetValue(category, out var fill)) return;
            var nowFull = fill.Add();
            State(category).AddToBatch(points);
            var bin = Find(category);
            if (bin != null) Show(bin);
            if (nowFull) EventBus<BinFilled>.Publish(new BinFilled(category));
        }

        /// The tutorial's full-bin lesson (D81): this bin becomes full at once (capacity items in it), the others keep
        /// theirs. After it is emptied it holds capacity items again.
        public void FillUp(WasteCategory category, int capacity)
        {
            if (!fills.TryGetValue(category, out var fill)) fills[category] = fill = new BinFill(capacity);
            else fill.Reset(capacity);
            for (var i = 0; i < capacity; i++) fill.Add();
            var bin = Find(category);
            if (bin != null) Show(bin);
            if (fill.IsFull) EventBus<BinFilled>.Publish(new BinFilled(category));
        }

        /// Real time, every frame: the emptying check's needle, then its result.
        public void TickUnscaled(float deltaSeconds)
        {
            if (series != null && series.Running)
            {
                series.Tick(Mathf.Min(deltaSeconds, MaxStepSeconds));
                if (series.Running && !series.InGap && !series.InWarning) panel.SetNeedle(series.Check.NeedleDegrees);
                return;
            }
            if (resultLeft < 0f) return;

            resultLeft -= deltaSeconds;
            if (resultLeft <= 0f) Close();
        }

        /// The level or run ended or restarted: no check open, the game running, and every bin empty and clean again, so
        /// the next level's 3-2-1 (or the results) never shows the last level's dirt and "Full!" tags (fixed 4 Nov 2026).
        public void Reset()
        {
            if (series != null && series.Running) series.Cancel();
            if (open) Close();
            emptying = null;
            foreach (var bin in bins)
            {
                if (fills.TryGetValue(bin.Category, out var fill)) fill.Empty();
                if (dirt.TryGetValue(bin.Category, out var state)) state.Reset(state.Limit);
                Show(bin);
            }
        }

        void OnHoldCompleted(BinView bin)
        {
            if (open || skill.IsOpen || Time.timeScale <= 0f) return;
            // D89: a contaminated bin is cleaned (even if it is also full); otherwise a full bin is emptied.
            var contaminated = IsContaminated(bin.Category);
            if (!contaminated && !IsFull(bin.Category)) return;

            emptying = bin;
            cleaning = contaminated;
            open = true;
            Time.timeScale = 0f;
            hud.SetPauseEnabled(false);
            foreach (var b in bins) b.SetPromptsSuppressed(true);

            Unhook();
            var sweep = look.EmptySweepSeconds;
            var zone = look.EmptyZoneDegrees;
            series = new SkillCheckSeries(new SkillCheckSettings(1, sweep, sweep, zone, zone, look.SkillZoneEarliest,
                look.SkillZoneLatest, 0f, look.SkillWarnSeconds), () => (float)random.NextDouble());
            series.RoundStarted += OnRoundStarted;
            series.RoundWarned += OnRoundWarned;
            series.RoundEnded += OnRoundEnded;
            series.Completed += OnCompleted;
            panel.Open(series.Rounds, text.Get(cleaning ? TextKeys.BinCleanTitle : TextKeys.BinEmptyTitle));
            series.Begin();
        }

        void OnPressed()
        {
            if (open && series != null && series.Running) series.Press();
        }

        void OnRoundStarted(int round) => panel.ShowRound(series.Check.ZoneStartDegrees, series.Check.ZoneDegrees);

        // D94: the same heads-up as the skill check's rounds: the ring flashes and the warning sound plays.
        void OnRoundWarned(int round)
        {
            panel.FlashRing(look.SkillWarnSeconds);
            EventBus<SkillCheckRoundWarned>.Publish(new SkillCheckRoundWarned());
        }

        void OnRoundEnded(int round, bool hit)
        {
            panel.SetPip(round, hit);
            EventBus<SkillCheckRoundEnded>.Publish(new SkillCheckRoundEnded(hit));
        }

        void OnCompleted(int hits)
        {
            var done = hits > 0 && emptying != null && fills.ContainsKey(emptying.Category);
            if (done)
            {
                var category = emptying.Category;
                fills[category].Empty();
                var state = State(category);
                if (cleaning)
                {
                    // D89: cleaned and emptied; the batch goes to landfill.
                    var loss = state.Clean();
                    Show(emptying);
                    emptying.PlayEmptied();
                    if (loss.Points > 0)
                        emptying.ShowFeedback(text.Format(TextKeys.FeedbackBatchLost, loss.Points), BinFeedback.Lost);
                    EventBus<BinCleaned>.Publish(new BinCleaned(category, loss.Items, loss.Points));
                    Cleaned?.Invoke(category, loss);
                }
                else
                {
                    // D64: emptied; the batch went to recycling, so its points are safe (the dirt stays, D89).
                    state.BankBatch();
                    Show(emptying);
                    emptying.PlayEmptied();
                    EventBus<BinEmptied>.Publish(new BinEmptied(category));
                }
            }
            panel.ShowResult(text.Get(cleaning
                ? done ? TextKeys.BinCleaned : TextKeys.BinStillContaminated
                : done ? TextKeys.BinEmptied : TextKeys.BinStillFull));
            resultLeft = look.SkillResultSeconds;
        }

        void Close()
        {
            resultLeft = -1f;
            open = false;
            emptying = null;
            cleaning = false;
            panel.Close();
            foreach (var b in bins) b.SetPromptsSuppressed(false);
            Time.timeScale = 1f;
            hud.SetPauseEnabled(true);
        }

        // The bin's fill (D64) and its dirt (D89): the tag, the models, the tints and the glow.
        void Show(BinView bin)
        {
            var state = State(bin.Category);
            bin.ShowContamination(state.Dirt, state.IsContaminated, text.Get(TextKeys.BinContaminatedTag), look);
            if (fills.TryGetValue(bin.Category, out var fill))
                bin.ShowFill(fill.Fullness, fill.IsFull, text.Get(TextKeys.BinFullTag), look);
        }

        BinContaminationState State(WasteCategory category)
        {
            if (!dirt.TryGetValue(category, out var state)) dirt[category] = state = new BinContaminationState(0);
            return state;
        }

        BinView Find(WasteCategory category)
        {
            foreach (var bin in bins)
                if (bin.Category == category) return bin;
            return null;
        }

        void Unhook()
        {
            if (series == null) return;
            series.RoundStarted -= OnRoundStarted;
            series.RoundWarned -= OnRoundWarned;
            series.RoundEnded -= OnRoundEnded;
            series.Completed -= OnCompleted;
        }

        public void Dispose()
        {
            foreach (var bin in bins) bin.HoldCompleted -= OnHoldCompleted;
            panel.Pressed -= OnPressed;
            Unhook();
            if (open) Time.timeScale = 1f;
        }
    }
}

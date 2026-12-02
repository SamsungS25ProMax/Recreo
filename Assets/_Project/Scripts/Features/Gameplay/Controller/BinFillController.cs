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

        SkillCheckSeries series;
        BinView emptying;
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

        /// The emptying check is open (the game is paused by it).
        public bool IsOpen => open;

        /// A new level or run: every bin empty; capacity items fill one (0 = bins never fill).
        public void Begin(int capacity)
        {
            Reset();
            foreach (var bin in bins)
            {
                if (!fills.TryGetValue(bin.Category, out var fill)) fills[bin.Category] = fill = new BinFill(capacity);
                else fill.Reset(capacity);
                Show(bin, fill);
            }
        }

        public bool IsFull(WasteCategory category) => fills.TryGetValue(category, out var fill) && fill.IsFull;

        /// A missed item flew into its bin: it fills the bin only with PlayFieldConfig → Misses Fill Bins on (off by
        /// default since 4 Nov 2026, so only the player's sorts fill bins).
        public void AddMissed(WasteCategory category)
        {
            if (look.MissesFillBins) Add(category);
        }

        /// An item went into this bin (a correct sort).
        public void Add(WasteCategory category)
        {
            if (!fills.TryGetValue(category, out var fill)) return;
            var nowFull = fill.Add();
            var bin = Find(category);
            if (bin != null) Show(bin, fill);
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
            if (bin != null) Show(bin, fill);
            if (fill.IsFull) EventBus<BinFilled>.Publish(new BinFilled(category));
        }

        /// Real time, every frame: the emptying check's needle, then its result.
        public void TickUnscaled(float deltaSeconds)
        {
            if (series != null && series.Running)
            {
                series.Tick(Mathf.Min(deltaSeconds, MaxStepSeconds));
                if (series.Running && !series.InGap) panel.SetNeedle(series.Check.NeedleDegrees);
                return;
            }
            if (resultLeft < 0f) return;

            resultLeft -= deltaSeconds;
            if (resultLeft <= 0f) Close();
        }

        /// The level or run ended or restarted: no check open, the game running, and every bin empty again, so the
        /// next level's 3-2-1 (or the results) never shows the last level's dirt and "Full!" tags (fixed 4 Nov 2026).
        public void Reset()
        {
            if (series != null && series.Running) series.Cancel();
            if (open) Close();
            emptying = null;
            foreach (var bin in bins)
            {
                if (!fills.TryGetValue(bin.Category, out var fill)) continue;
                fill.Empty();
                Show(bin, fill);
            }
        }

        void OnHoldCompleted(BinView bin)
        {
            if (open || skill.IsOpen || Time.timeScale <= 0f) return;
            if (!fills.TryGetValue(bin.Category, out var fill) || !fill.IsFull) return;

            emptying = bin;
            open = true;
            Time.timeScale = 0f;
            hud.SetPauseEnabled(false);

            Unhook();
            var sweep = look.EmptySweepSeconds;
            var zone = look.EmptyZoneDegrees;
            series = new SkillCheckSeries(new SkillCheckSettings(1, sweep, sweep, zone, zone, look.SkillZoneEarliest,
                look.SkillZoneLatest, 0f), () => (float)random.NextDouble());
            series.RoundStarted += OnRoundStarted;
            series.RoundEnded += OnRoundEnded;
            series.Completed += OnCompleted;
            panel.Open(series.Rounds, text.Get(TextKeys.BinEmptyTitle));
            series.Begin();
        }

        void OnPressed()
        {
            if (open && series != null && series.Running) series.Press();
        }

        void OnRoundStarted(int round) => panel.ShowRound(series.Check.ZoneStartDegrees, series.Check.ZoneDegrees);

        void OnRoundEnded(int round, bool hit)
        {
            panel.SetPip(round, hit);
            EventBus<SkillCheckRoundEnded>.Publish(new SkillCheckRoundEnded(hit));
        }

        void OnCompleted(int hits)
        {
            var emptied = hits > 0 && emptying != null && fills.TryGetValue(emptying.Category, out var fill);
            if (emptied)
            {
                var binFill = fills[emptying.Category];
                binFill.Empty();
                Show(emptying, binFill);
                emptying.PlayEmptied();
                EventBus<BinEmptied>.Publish(new BinEmptied(emptying.Category));
            }
            panel.ShowResult(text.Get(emptied ? TextKeys.BinEmptied : TextKeys.BinStillFull));
            resultLeft = look.SkillResultSeconds;
        }

        void Close()
        {
            resultLeft = -1f;
            open = false;
            emptying = null;
            panel.Close();
            Time.timeScale = 1f;
            hud.SetPauseEnabled(true);
        }

        void Show(BinView bin, BinFill fill) =>
            bin.ShowFill(fill.Fullness, fill.IsFull, text.Get(TextKeys.BinFullTag), look);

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

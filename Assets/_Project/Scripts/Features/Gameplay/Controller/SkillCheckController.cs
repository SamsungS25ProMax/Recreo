using System;
using System.Collections.Generic;
using System.Globalization;
using Recreo.Core;
using Recreo.Data;
using UnityEngine;
using Random = System.Random;

namespace Recreo.Gameplay
{
    /// The skill check quick-time event (D56) on the play field, for the levels and Challenge mode alike. The mode's
    /// controller decides when a token is due (SkillTokenSchedule) and calls Offer; this puts the token on a free spot
    /// and counts down its life on game time. Tapping it pauses the game (Time.timeScale = 0, like the pause menu,
    /// with the pause button off), opens the overlay and runs the rounds (SkillCheckSeries) on real time. When they are
    /// over it raises Completed(hits, rounds), so the mode can give its reward and call ShowResult; it holds the result
    /// for a moment, then closes the overlay and lets the game run again. The look and timing come from PlayFieldConfig.
    public class SkillCheckController : IDisposable
    {
        const float MaxStepSeconds = 0.05f;

        readonly PlayFieldConfig look;
        readonly SkillTokenView token;
        readonly SkillCheckPanelView panel;
        readonly HudView hud;
        readonly ItemFieldPresenter presenter;
        readonly ILocalizationService text;
        readonly Random random;

        SkillCheckSeries series;
        bool tokenUp;
        float tokenLifetime;
        float tokenLeft;
        bool open;
        float resultLeft = -1f;

        public SkillCheckController(PlayFieldConfig look, SkillTokenView token, SkillCheckPanelView panel, HudView hud,
            ItemFieldPresenter presenter, ILocalizationService text, Random random)
        {
            this.look = look;
            this.token = token;
            this.panel = panel;
            this.hud = hud;
            this.presenter = presenter;
            this.text = text;
            this.random = random;

            token.Clicked += OnTokenClicked;
            panel.Pressed += OnPressed;
        }

        /// The mode's multiplier table (ScoringConfig or ChallengeConfig → Skill Multipliers), set by the installer, so the
        /// overlay can show the multiplier earned so far in the middle of its ring (v1.8). Null: the middle stays empty.
        public IReadOnlyList<float> Multipliers { get; set; }

        int hits;

        /// A token is on the field, waiting for a tap.
        public bool TokenShown => tokenUp;
        /// The overlay is open (the game is paused by it).
        public bool IsOpen => open;

        /// The check is over: hits and rounds. The handler gives the reward and calls ShowResult.
        public event Action<int, int> Completed;

        /// Puts a token on the field for lifetimeSeconds (game time), unless one is already there or a check is
        /// running. Returns true when it appeared.
        public bool Offer(float lifetimeSeconds)
        {
            if (tokenUp || open) return false;

            tokenUp = true;
            tokenLifetime = Mathf.Max(0.5f, lifetimeSeconds);
            tokenLeft = tokenLifetime;
            token.Show(presenter.FreeSpot(), look.SkillTokenSize, look.SkillTokenPulse, look.SkillTokenPulseSeconds);
            EventBus<SkillTokenAppeared>.Publish(new SkillTokenAppeared());
            return true;
        }

        /// Game time, while the level or run is played: the token's life.
        public void Tick(float deltaSeconds)
        {
            if (!tokenUp) return;

            tokenLeft -= deltaSeconds;
            token.SetTimeLeft(tokenLeft / tokenLifetime);
            if (tokenLeft <= 0f) HideToken();
        }

        /// Real time, every frame (the game is paused while the check runs): the rounds, then the result.
        public void TickUnscaled(float deltaSeconds)
        {
            if (series != null && series.Running)
            {
                // A slow frame (a hitch, or the frame the tap landed in) mustn't jump the needle past a whole zone, so
                // one frame moves it at most MaxStepSeconds; below 20 frames a second the needle just slows down.
                series.Tick(Mathf.Min(deltaSeconds, MaxStepSeconds));
                if (series.Running && !series.InGap && !series.InWarning) panel.SetNeedle(series.Check.NeedleDegrees);
                return;
            }
            if (resultLeft < 0f) return;

            resultLeft -= deltaSeconds;
            if (resultLeft <= 0f) Close();
        }

        /// The result line, e.g. "4/5 · ×1.8 for the next 5 sorts", set by the mode in its Completed handler.
        public void ShowResult(string message) => panel.ShowResult(message);

        /// The HUD's multiplier line while a reward lasts (hidden when there is none, or for null).
        public void ShowMultiplier(SkillMultiplier multiplier)
        {
            hud.ShowMultiplier(multiplier != null && multiplier.Active
                ? text.Format(TextKeys.HudMultiplier, Format(multiplier.Value), multiplier.SortsLeft)
                : null);
        }

        /// "1.8", the way the game writes a multiplier.
        public static string Format(float multiplier) => multiplier.ToString("0.#", CultureInfo.InvariantCulture);

        /// The level or run ended (or restarted): no token, no check, the game running.
        public void Reset()
        {
            HideToken();
            if (series != null && series.Running) series.Cancel();
            if (open) Close();
        }

        void HideToken()
        {
            tokenUp = false;
            token.Hide();
        }

        void OnTokenClicked()
        {
            if (!tokenUp || open || Time.timeScale <= 0f) return;

            HideToken();
            open = true;
            Time.timeScale = 0f;
            hud.SetPauseEnabled(false);

            Unhook();
            series = new SkillCheckSeries(new SkillCheckSettings(look.SkillRounds, look.SkillFirstSweepSeconds,
                look.SkillLastSweepSeconds, look.SkillFirstZoneDegrees, look.SkillLastZoneDegrees,
                look.SkillZoneEarliest, look.SkillZoneLatest, look.SkillGapSeconds, look.SkillWarnSeconds),
                () => (float)random.NextDouble());
            series.RoundStarted += OnRoundStarted;
            series.RoundWarned += OnRoundWarned;
            series.RoundEnded += OnRoundEnded;
            series.Completed += OnCompleted;
            panel.Open(series.Rounds);
            hits = 0;
            ShowEarned();
            series.Begin();
        }

        // v1.8: "×1.4" in the middle of the ring, the multiplier the hits so far would give.
        void ShowEarned()
        {
            if (Multipliers != null) panel.ShowValue("×" + Format(SkillMultiplier.For(Multipliers, hits)));
        }

        void OnPressed() => series?.Press();

        void OnRoundStarted(int round) => panel.ShowRound(series.Check.ZoneStartDegrees, series.Check.ZoneDegrees);

        // D94: the heads-up before the needle moves: the ring flashes and the warning sound plays (GameAudio).
        void OnRoundWarned(int round)
        {
            panel.FlashRing(look.SkillWarnSeconds);
            EventBus<SkillCheckRoundWarned>.Publish(new SkillCheckRoundWarned());
        }

        void OnRoundEnded(int round, bool hit)
        {
            panel.SetPip(round, hit);
            if (hit) { hits++; ShowEarned(); }
            EventBus<SkillCheckRoundEnded>.Publish(new SkillCheckRoundEnded(hit, hit ? hits : 0));
        }

        void OnCompleted(int hits)
        {
            EventBus<SkillCheckFinished>.Publish(new SkillCheckFinished(hits, series.Rounds));
            panel.ShowResult($"{hits}/{series.Rounds}");
            Completed?.Invoke(hits, series.Rounds);
            resultLeft = look.SkillResultSeconds;
        }

        void Close()
        {
            resultLeft = -1f;
            open = false;
            panel.Close();
            Time.timeScale = 1f;
            hud.SetPauseEnabled(true);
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
            token.Clicked -= OnTokenClicked;
            panel.Pressed -= OnPressed;
            Unhook();
            if (open) Time.timeScale = 1f;
        }
    }
}

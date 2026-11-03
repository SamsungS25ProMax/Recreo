using System;
using Recreo.Core;
using Recreo.Data;

namespace Recreo.Gameplay
{
    /// Drives the current level's LevelTimer and shows it on the HUD (D11).
    /// Ticked every frame by the GameplayInstaller; paused through the PauseController.
    public class TimerController : IDisposable
    {
        readonly HudView hud;
        readonly ILocalizationService text;
        readonly bool showTimeUpMessage;
        readonly PlayFieldConfig look;
        LevelTimer timer;
        string shownText;
        bool shownWarning;

        /// look: when the clock turns red (PlayFieldConfig). showTimeUpMessage: levels carry on after time runs out and
        /// say so; Challenge mode ends the run instead.
        public TimerController(HudView hud, ILocalizationService text, PlayFieldConfig look, bool showTimeUpMessage = true)
        {
            this.hud = hud;
            this.text = text;
            this.look = look;
            this.showTimeUpMessage = showTimeUpMessage;
        }

        public LevelTimer Current => timer;

        public void Begin(LevelTimer newTimer)
        {
            if (timer != null) timer.TimeRanOut -= OnTimeRanOut;

            timer = newTimer;
            timer.TimeRanOut += OnTimeRanOut;
            hud.HideTimeUp();
            shownText = null;
            shownWarning = false;
            Refresh();
        }

        public void Tick(float deltaSeconds)
        {
            if (timer == null) return;

            timer.Tick(deltaSeconds);
            Refresh();
        }

        public void SetPaused(bool paused)
        {
            if (timer == null) return;

            if (paused) timer.Pause();
            else timer.Resume();
        }

        /// Freezes the countdown the moment the last item is sorted.
        public void Stop() => timer?.Stop();

        // Only touch the label when the shown second or colour changes, not every frame.
        void Refresh()
        {
            var display = LevelTimer.Format(timer.RemainingSeconds);
            var warning = timer.RemainingSeconds <= look.ClockWarningSeconds;
            if (display == shownText && warning == shownWarning) return;

            // The clock turning red is news (for its sound); in Challenge it can happen more than once.
            if (warning && !shownWarning && timer.RemainingSeconds > 0f) EventBus<ClockLow>.Publish(new ClockLow());

            shownText = display;
            shownWarning = warning;
            hud.ShowTime(display, warning);
        }

        void OnTimeRanOut()
        {
            EventBus<TimeUp>.Publish(new TimeUp());
            if (showTimeUpMessage) hud.ShowTimeUp(text.Get(TextKeys.HudTimeUp));
        }

        public void Dispose()
        {
            if (timer != null) timer.TimeRanOut -= OnTimeRanOut;
        }
    }
}

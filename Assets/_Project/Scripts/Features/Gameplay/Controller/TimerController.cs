using System;
using Recreo.Core;
using Recreo.Data;

namespace Recreo.Gameplay
{
    /// Drives the current level's LevelTimer and shows it on the HUD (D11).
    /// Ticked every frame by the GameplayInstaller; paused through the PauseController.
    public class TimerController : IDisposable
    {
        const float WarningSeconds = 10f;

        readonly HudView hud;
        readonly ILocalizationService text;
        readonly bool showTimeUpMessage;
        LevelTimer timer;
        string shownText;
        bool shownWarning;

        /// showTimeUpMessage: levels carry on after time runs out and say so; Challenge mode ends the run instead.
        public TimerController(HudView hud, ILocalizationService text, bool showTimeUpMessage = true)
        {
            this.hud = hud;
            this.text = text;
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
            var warning = timer.RemainingSeconds <= WarningSeconds;
            if (display == shownText && warning == shownWarning) return;

            shownText = display;
            shownWarning = warning;
            hud.ShowTime(display, warning);
        }

        void OnTimeRanOut()
        {
            if (showTimeUpMessage) hud.ShowTimeUp(text.Get(TextKeys.HudTimeUp));
        }

        public void Dispose()
        {
            if (timer != null) timer.TimeRanOut -= OnTimeRanOut;
        }
    }
}

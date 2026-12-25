using System;
using Recreo.Core;
using UnityEngine;

namespace Recreo.Gameplay
{
    /// Pause freezes scaled time, so feedback timers and animations stop too, and tells
    /// listeners (the level timer) through PausedChanged. Restart asks the scene's flow (a level or a Challenge run)
    /// to start again through RestartRequested, and End game (D49) asks it to end now and show its end card through
    /// EndRequested; this controller doesn't know which one it is.
    public class PauseController : IDisposable
    {
        readonly HudView hud;
        readonly PauseView view;

        public PauseController(HudView hud, PauseView view)
        {
            this.hud = hud;
            this.view = view;

            hud.PauseClicked += OnPauseClicked;
            view.ResumeClicked += OnResumeClicked;
            view.RestartClicked += OnRestartClicked;
            view.SettingsClicked += OnSettingsClicked;
            view.SettingsBackClicked += OnSettingsBackClicked;
            view.EndClicked += OnEndClicked;
            view.Hide();
        }

        public event Action<bool> PausedChanged;
        /// Restart was pressed: the game is already unpaused; start the level or run again.
        public event Action RestartRequested;
        /// End game was pressed (D49): the game is already unpaused; end the level or run and show its end card.
        public event Action EndRequested;

        void OnPauseClicked()
        {
            Time.timeScale = 0f;
            view.Show();
            PausedChanged?.Invoke(true);
            EventBus<GameplayPaused>.Publish(new GameplayPaused(true));
        }

        void OnResumeClicked()
        {
            view.Hide();
            Time.timeScale = 1f;
            PausedChanged?.Invoke(false);
            EventBus<GameplayPaused>.Publish(new GameplayPaused(false));
        }

        void OnRestartClicked()
        {
            OnResumeClicked();
            RestartRequested?.Invoke();
        }

        void OnSettingsClicked() => view.ShowSettings(true);
        void OnSettingsBackClicked() => view.ShowSettings(false);

        void OnEndClicked()
        {
            OnResumeClicked();
            EndRequested?.Invoke();
        }

        public void Dispose()
        {
            hud.PauseClicked -= OnPauseClicked;
            view.ResumeClicked -= OnResumeClicked;
            view.RestartClicked -= OnRestartClicked;
            view.SettingsClicked -= OnSettingsClicked;
            view.SettingsBackClicked -= OnSettingsBackClicked;
            view.EndClicked -= OnEndClicked;
            Time.timeScale = 1f;
            EventBus<GameplayPaused>.Publish(new GameplayPaused(false));
        }
    }
}

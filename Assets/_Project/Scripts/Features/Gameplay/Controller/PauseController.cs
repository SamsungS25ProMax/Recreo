using System;
using Recreo.Core;
using UnityEngine;

namespace Recreo.Gameplay
{
    /// Pause freezes scaled time, so feedback timers and animations stop too, and tells
    /// listeners (the level timer) through PausedChanged. Restart asks the scene's flow (a level or a Challenge run)
    /// to start again through RestartRequested; this controller doesn't know which one it is.
    public class PauseController : IDisposable
    {
        readonly HudView hud;
        readonly PauseView view;
        readonly ISceneLoader scenes;

        public PauseController(HudView hud, PauseView view, ISceneLoader scenes)
        {
            this.hud = hud;
            this.view = view;
            this.scenes = scenes;

            hud.PauseClicked += OnPauseClicked;
            view.ResumeClicked += OnResumeClicked;
            view.RestartClicked += OnRestartClicked;
            view.SettingsClicked += OnSettingsClicked;
            view.SettingsBackClicked += OnSettingsBackClicked;
            view.MenuClicked += OnMenuClicked;
            view.Hide();
        }

        public event Action<bool> PausedChanged;
        /// Restart was pressed: the game is already unpaused; start the level or run again.
        public event Action RestartRequested;

        void OnPauseClicked()
        {
            Time.timeScale = 0f;
            view.Show();
            PausedChanged?.Invoke(true);
        }

        void OnResumeClicked()
        {
            view.Hide();
            Time.timeScale = 1f;
            PausedChanged?.Invoke(false);
        }

        void OnRestartClicked()
        {
            OnResumeClicked();
            RestartRequested?.Invoke();
        }

        void OnSettingsClicked() => view.ShowSettings(true);
        void OnSettingsBackClicked() => view.ShowSettings(false);

        // The game stays frozen while the screen fades out (D37); Dispose sets time back to normal when the scene
        // closes.
        void OnMenuClicked() => scenes.Load(SceneNames.MainMenu);

        public void Dispose()
        {
            hud.PauseClicked -= OnPauseClicked;
            view.ResumeClicked -= OnResumeClicked;
            view.RestartClicked -= OnRestartClicked;
            view.SettingsClicked -= OnSettingsClicked;
            view.SettingsBackClicked -= OnSettingsBackClicked;
            view.MenuClicked -= OnMenuClicked;
            Time.timeScale = 1f;
        }
    }
}

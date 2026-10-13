using System;
using Recreo.Core;
using UnityEngine;

namespace Recreo.Gameplay
{
    /// Pause freezes scaled time, so feedback timers and animations stop too, and tells
    /// listeners (the level timer) through PausedChanged.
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
            view.MenuClicked += OnMenuClicked;
            view.Hide();
        }

        public event Action<bool> PausedChanged;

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

        void OnMenuClicked()
        {
            Time.timeScale = 1f;
            scenes.Load(SceneNames.MainMenu);
        }

        public void Dispose()
        {
            hud.PauseClicked -= OnPauseClicked;
            view.ResumeClicked -= OnResumeClicked;
            view.MenuClicked -= OnMenuClicked;
            Time.timeScale = 1f;
        }
    }
}

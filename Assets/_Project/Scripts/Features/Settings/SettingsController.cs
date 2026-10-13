using System;
using System.Collections.Generic;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;

namespace Recreo.Settings
{
    public class SettingsController : IDisposable
    {
        readonly SettingsView view;
        readonly ILocalizationService text;
        readonly IReadOnlyList<IResettableProgress> progress;
        readonly ISceneLoader scenes;

        /// progress: everything Reset progress clears (achievements, Recycling Guide cards, Challenge best score).
        public SettingsController(SettingsView view, ILocalizationService text,
            IReadOnlyList<IResettableProgress> progress, ISceneLoader scenes)
        {
            this.view = view;
            this.text = text;
            this.progress = progress;
            this.scenes = scenes;

            view.ShowLanguage(text.Language);
            view.ShowConfirm(false);
            view.ShowStatus(null);

            view.LanguageChosen += OnLanguageChosen;
            view.ResetClicked += OnResetClicked;
            view.ConfirmClicked += OnConfirmClicked;
            view.CancelClicked += OnCancelClicked;
            view.BackClicked += OnBackClicked;
        }

        // Labels with LocalizedText update themselves through LanguageChanged.
        void OnLanguageChosen(string language)
        {
            text.SetLanguage(language);
            view.ShowLanguage(text.Language);
            view.ShowStatus(null);
        }

        void OnResetClicked() => view.ShowConfirm(true);
        void OnCancelClicked() => view.ShowConfirm(false);

        void OnConfirmClicked()
        {
            foreach (var saved in progress) saved.ResetAll();
            view.ShowConfirm(false);
            view.ShowStatus(text.Get(TextKeys.SettingsResetDone));
        }

        void OnBackClicked() => scenes.Load(SceneNames.MainMenu);

        public void Dispose()
        {
            view.LanguageChosen -= OnLanguageChosen;
            view.ResetClicked -= OnResetClicked;
            view.ConfirmClicked -= OnConfirmClicked;
            view.CancelClicked -= OnCancelClicked;
            view.BackClicked -= OnBackClicked;
        }
    }
}

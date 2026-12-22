using System;
using System.Collections.Generic;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Recreo.Leaderboard;

namespace Recreo.Settings
{
    public class SettingsController : IDisposable
    {
        readonly SettingsView view;
        readonly ILocalizationService text;
        readonly IReadOnlyList<IResettableProgress> progress;
        readonly ILeaderboardStore leaderboard;
        readonly IMotionSettings motion;
        readonly IMenuScreens screens; // D70: Back shows the main menu screen of the menu scene
        // Which button opened the confirmation: Reset progress or Clear leaderboard.
        bool confirmingClear;

        /// progress: everything Reset progress clears (achievements, Recycling Guide cards, Challenge best score,
        /// personal bests, the nickname and the Journey-finished mark). The language, the volumes and the leaderboard
        /// are kept; Clear leaderboard empties the leaderboard only (D41). motion: the Reduce animations setting (D37),
        /// also kept by Reset.
        public SettingsController(SettingsView view, ILocalizationService text,
            IReadOnlyList<IResettableProgress> progress, ILeaderboardStore leaderboard, IMotionSettings motion,
            IMenuScreens screens)
        {
            this.view = view;
            this.text = text;
            this.progress = progress;
            this.leaderboard = leaderboard;
            this.motion = motion;
            this.screens = screens;

            view.ShowLanguage(text.Language);
            ShowReduceMotion();
            view.ShowBinNames(BinNamesSetting.On);
            view.ShowGraphics((int)GraphicsSetting.Level);
            view.ShowSixtyFps(GraphicsSetting.SixtyFps);
            view.HideConfirm();
            view.ShowStatus(null);

            view.LanguageChosen += OnLanguageChosen;
            view.ReduceMotionChanged += OnReduceMotionChanged;
            view.BinNamesChanged += OnBinNamesChanged;
            view.GraphicsChosen += OnGraphicsChosen;
            view.SixtyFpsChanged += OnSixtyFpsChanged;
            view.ResetClicked += OnResetClicked;
            view.ClearLeaderboardClicked += OnClearLeaderboardClicked;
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

        void OnReduceMotionChanged(bool on) => motion.SetReduceMotion(on);

        void ShowReduceMotion() => view.ShowReduceMotion(motion.ReduceMotion);

        // D92: the bins' paper name strips; Reset progress keeps the choice.
        void OnBinNamesChanged(bool on) => BinNamesSetting.On = on;

        // D105: applied at once, so the town behind the screen shows the difference.
        void OnGraphicsChosen(int chosen)
        {
            GraphicsSetting.Level = (GraphicsLevel)chosen;
            view.ShowGraphics(chosen);
        }

        void OnSixtyFpsChanged(bool on) => GraphicsSetting.SixtyFps = on;

        void OnResetClicked() => OpenConfirm(false);
        void OnClearLeaderboardClicked() => OpenConfirm(true);
        void OnCancelClicked() => view.HideConfirm();

        void OpenConfirm(bool clear)
        {
            confirmingClear = clear;
            view.ShowStatus(null);
            view.ShowConfirm(text.Get(clear ? TextKeys.SettingsClearLeaderboardConfirm : TextKeys.SettingsResetConfirm));
        }

        void OnConfirmClicked()
        {
            if (confirmingClear)
            {
                leaderboard.Clear();
            }
            else
            {
                foreach (var saved in progress) saved.ResetAll();
            }

            view.HideConfirm();
            view.ShowStatus(text.Get(confirmingClear ? TextKeys.SettingsClearLeaderboardDone : TextKeys.SettingsResetDone));
        }

        void OnBackClicked() => screens.Show(MenuScreen.MainMenu);

        public void Dispose()
        {
            view.LanguageChosen -= OnLanguageChosen;
            view.ReduceMotionChanged -= OnReduceMotionChanged;
            view.BinNamesChanged -= OnBinNamesChanged;
            view.GraphicsChosen -= OnGraphicsChosen;
            view.SixtyFpsChanged -= OnSixtyFpsChanged;
            view.ResetClicked -= OnResetClicked;
            view.ClearLeaderboardClicked -= OnClearLeaderboardClicked;
            view.ConfirmClicked -= OnConfirmClicked;
            view.CancelClicked -= OnCancelClicked;
            view.BackClicked -= OnBackClicked;
        }
    }
}

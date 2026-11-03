using System;
using Recreo.Core;

namespace Recreo.Leaderboard
{
    /// Runs the nickname pop-up (D41), after a finished Journey and, since v1.6, on the Challenge end card when the
    /// player has finished Journey but has no nickname yet (D50): shows the saved
    /// nickname, keeps Save off until the text is valid, saves the cleaned nickname, and tells the caller whether it
    /// was saved (true) or skipped (false).
    public class NicknamePrompt : IDisposable
    {
        readonly NicknamePanelView view;
        readonly IPlayerProfileStore profile;
        readonly ILocalizationService text;
        Action<bool> done;

        public NicknamePrompt(NicknamePanelView view, IPlayerProfileStore profile, ILocalizationService text)
        {
            this.view = view;
            this.profile = profile;
            this.text = text;

            view.TextChanged += OnTextChanged;
            view.SaveClicked += OnSaveClicked;
            view.SkipClicked += OnSkipClicked;
        }

        /// titleKey: the panel's title (e.g. "Journey complete!"). onDone gets true when a nickname was saved.
        public void Open(string titleKey, Action<bool> onDone)
        {
            done = onDone;
            view.Open(text.Get(titleKey), profile.Nickname);
            view.SetSaveEnabled(NicknameRules.IsValid(profile.Nickname));
        }

        void OnTextChanged(string value) => view.SetSaveEnabled(NicknameRules.IsValid(value));

        void OnSaveClicked()
        {
            if (!NicknameRules.IsValid(view.Text)) return;

            profile.SetNickname(view.Text);
            Finish(true);
        }

        void OnSkipClicked() => Finish(false);

        void Finish(bool saved)
        {
            view.Close();
            var callback = done;
            done = null;
            callback?.Invoke(saved);
        }

        public void Dispose()
        {
            view.TextChanged -= OnTextChanged;
            view.SaveClicked -= OnSaveClicked;
            view.SkipClicked -= OnSkipClicked;
        }
    }
}

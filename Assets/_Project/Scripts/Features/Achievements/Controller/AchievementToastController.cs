using System;
using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;

namespace Recreo.Achievements
{
    /// Shows one toast per unlocked achievement, one after another (several can unlock together).
    public class AchievementToastController : IDisposable
    {
        readonly AchievementToastView view;
        readonly ILocalizationService text;
        readonly Queue<string> pending = new();
        bool showing;

        public AchievementToastController(AchievementToastView view, ILocalizationService text)
        {
            this.view = view;
            this.text = text;
            view.Hidden += ShowNext;
        }

        public void Enqueue(string achievementId)
        {
            pending.Enqueue(achievementId);
            if (!showing) ShowNext();
        }

        void ShowNext()
        {
            showing = pending.Count > 0;
            if (!showing) return;

            var id = pending.Dequeue();
            view.Show(text.Get(TextKeys.AchievementUnlocked), text.Get(TextKeys.AchievementName(id)));
        }

        public void Dispose() => view.Hidden -= ShowNext;
    }
}

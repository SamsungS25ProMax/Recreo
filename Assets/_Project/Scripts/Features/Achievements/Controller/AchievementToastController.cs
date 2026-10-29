using System;
using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;

namespace Recreo.Achievements
{
    /// Published on the EventBus when an achievement's toast appears (for its sound). Several unlocks queue, so
    /// this follows the toasts, not the unlocks.
    public readonly struct AchievementShown
    {
        public readonly string Id;

        public AchievementShown(string id) => Id = id;
    }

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
            EventBus<AchievementShown>.Publish(new AchievementShown(id));
        }

        public void Dispose() => view.Hidden -= ShowNext;
    }
}

using System;
using Recreo.Core;
using Recreo.Data;

namespace Recreo.Achievements
{
    public class AchievementsController : IDisposable
    {
        readonly AchievementsView view;
        readonly ISceneLoader scenes;

        public AchievementsController(AchievementsView view, AchievementCatalog catalog, IAchievementStore store,
            ILocalizationService text, ISceneLoader scenes)
        {
            this.view = view;
            this.scenes = scenes;

            var unlocked = 0;
            foreach (var id in catalog.Ids)
            {
                var isUnlocked = store.IsUnlocked(id);
                if (isUnlocked) unlocked++;
                view.AddRow().Show(text.Get(TextKeys.AchievementName(id)),
                    text.Get(TextKeys.AchievementDescription(id)), isUnlocked);
            }
            view.ShowCount(text.Format(TextKeys.AchievementsCount, unlocked, catalog.Ids.Count));

            view.BackClicked += OnBackClicked;
        }

        void OnBackClicked() => scenes.Load(SceneNames.MainMenu);

        public void Dispose() => view.BackClicked -= OnBackClicked;
    }
}

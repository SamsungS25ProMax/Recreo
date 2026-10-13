using System.Linq;
using Recreo.Achievements;
using Recreo.Challenge;
using Recreo.Core;
using Recreo.Data;
using Recreo.RecyclingGuide;
using UnityEngine;

namespace Recreo.Systems
{
    /// Composition root of the persistent Systems prefab: saved progress (achievements, Recycling Guide cards,
    /// Challenge best score), the rules that unlock them, and the achievement toast. Runs after the Core
    /// services, which register themselves first (DefaultExecutionOrder -1000).
    public class SystemsInstaller : MonoBehaviour
    {
        [SerializeField] AchievementToastView toast;
        [SerializeField] WasteItemCatalog items;
        [SerializeField] string achievementsPrefsKey = "achievements.unlocked";
        [SerializeField] string recyclingGuidePrefsKey = "recyclingGuide.unlocked";
        [SerializeField] string challengeBestPrefsKey = "challenge.best";

        AchievementTracker tracker;
        RecyclingGuideTracker guideTracker;
        AchievementToastController toasts;

        void Awake()
        {
            // Registered in Awake so scene installers can read them in their Start.
            var store = new PlayerPrefsAchievementStore(achievementsPrefsKey);
            Services.Register<IAchievementStore>(store);
            var guideStore = new PlayerPrefsRecyclingGuideStore(recyclingGuidePrefsKey);
            Services.Register<IRecyclingGuideStore>(guideStore);
            Services.Register<IChallengeBestStore>(new PlayerPrefsChallengeBestStore(challengeBestPrefsKey));

            tracker = new AchievementTracker(store);
            tracker.Unlocked += id => toasts?.Enqueue(id);
            tracker.Attach();

            if (!References.AllAssigned(this, (nameof(items), items))) return;
            guideTracker = new RecyclingGuideTracker(guideStore, items.Items.Select(item => item.Id));
            guideTracker.Attach();
        }

        void Start()
        {
            if (!References.AllAssigned(this, (nameof(toast), toast))) return;

            toasts = new AchievementToastController(toast, Services.Get<ILocalizationService>());
        }

        void OnDestroy()
        {
            tracker?.Dispose();
            guideTracker?.Dispose();
            toasts?.Dispose();
        }
    }
}

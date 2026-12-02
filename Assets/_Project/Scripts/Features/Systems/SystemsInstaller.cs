using System.Linq;
using Recreo.Achievements;
using Recreo.Challenge;
using Recreo.Core;
using Recreo.Data;
using Recreo.Leaderboard;
using Recreo.Progress;
using Recreo.RecyclingGuide;
using Recreo.Town;
using Recreo.Tutorial;
using UnityEngine;

namespace Recreo.Systems
{
    /// Composition root of the persistent Systems prefab: saved progress (achievements, Recycling Guide cards,
    /// Challenge best score, personal bests, the Challenge leaderboard and the player's nickname), the rules that unlock them, and the achievement toast. Runs after the Core
    /// services, which register themselves first (DefaultExecutionOrder -1000).
    public class SystemsInstaller : MonoBehaviour
    {
        [SerializeField] AchievementToastView toast;
        [SerializeField] WasteItemCatalog items;
        [Tooltip("How the menus look (D59): registered as a service so the menus' shadow, backdrop, 3D bin and post-processing helpers can read it.")]
        [SerializeField] UiLookConfig uiLook;
        [SerializeField] string achievementsPrefsKey = "achievements.unlocked";
        [SerializeField] string recyclingGuidePrefsKey = "recyclingGuide.unlocked";
        [SerializeField] string challengeBestPrefsKey = "challenge.best";
        [SerializeField] string personalBestsPrefsKey = "personalBests";
        [SerializeField] string leaderboardPrefsKey = "leaderboard.challenge";
        [SerializeField] string nicknamePrefsKey = "player.nickname";
        [SerializeField] string journeyFinishedPrefsKey = "journey.finished";
        [Tooltip("D81: set once the tutorial was finished or skipped (the first Journey runs it only once).")]
        [SerializeField] string tutorialSeenPrefsKey = "tutorial.seen";
        [Tooltip("D81: set once the tutorial was finished through its door.")]
        [SerializeField] string tutorialFinishedPrefsKey = "tutorial.finished";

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
            Services.Register<IPersonalBestStore>(new PlayerPrefsPersonalBestStore(personalBestsPrefsKey));
            Services.Register<ILeaderboardStore>(new PlayerPrefsLeaderboardStore(leaderboardPrefsKey));
            Services.Register<IPlayerProfileStore>(new PlayerPrefsPlayerProfileStore(nicknamePrefsKey, journeyFinishedPrefsKey));
            Services.Register<ITutorialProgressStore>(new PlayerPrefsTutorialProgressStore(tutorialSeenPrefsKey, tutorialFinishedPrefsKey));
            // The walkable town's link to the levels (28 Nov 2026): kept across scene loads, never saved.
            if (!Services.TryGet<JourneyRoute>(out _)) Services.Register(new JourneyRoute());
            if (uiLook != null) Services.Register(uiLook);
            else Debug.LogWarning("SystemsInstaller: 'uiLook' is not assigned in the Inspector; the menus show no visual effects.");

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

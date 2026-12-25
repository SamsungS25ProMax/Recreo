using Recreo.Common;
using Recreo.Core;
using Recreo.Cursors;
using Recreo.Data;
using Recreo.Town;
using Unity.Cinemachine;
using UnityEngine;

namespace Recreo.Tutorial
{
    /// The tutorial's sky island screen (D86, 3 Dec 2026), on Screen_SkyIsland in the MainMenu scene: a screen of
    /// MenuScreens like the walkable town. It builds SkyIslandController when the screen is switched on and disposes it
    /// when it is switched off. It sets the island camera (Shot_SkyIsland: follows the player at TutorialConfig's fixed
    /// offset and angle, with the handheld wobble) and opens and closes the island (its sun and its wind).
    /// Built and wired by Recreo → Tools → Tutorial → Build sky island (MainMenu, open scene).
    public class SkyIslandInstaller : MonoBehaviour
    {
        [Tooltip("The island (Dioramas/SkyIsland): its places, door, sun, wind and life.")]
        [SerializeField] SkyIslandView island;
        [Tooltip("The walking player on the island (Dioramas/SkyIsland/Player).")]
        [SerializeField] TownPlayerView player;
        [Tooltip("The island canvas: its tower-door card (a copy of the town's spot card).")]
        [SerializeField] TownHudView card;
        [Tooltip("The island canvas's CanvasGroup: taps only count once the screen has come in.")]
        [SerializeField] CanvasGroup ui;
        [Tooltip("The tutorial's bubble, Skip and pointer (a copy of the practice room's overlay).")]
        [SerializeField] TutorialOverlayView overlay;
        [Tooltip("An empty in the overlay the pointer follows; moved every frame to the point it shows.")]
        [SerializeField] RectTransform pointerAnchor;
        [Tooltip("The camera that draws the island (the menu town rig's camera).")]
        [SerializeField] Camera islandCamera;
        [Tooltip("What a tap can hit: the island's walking ground and the door's tap area (Diorama3D).")]
        [SerializeField] LayerMask tapMask;
        [SerializeField] TutorialConfig config;
        [Tooltip("The menu scene's screens (Skip opens the walkable town).")]
        [SerializeField] MenuScreens screens;
        [Tooltip("The island's Cinemachine shot: follows the player.")]
        [SerializeField] CinemachineCamera shot;
        [Tooltip("The green path to the door. Optional.")]
        [SerializeField] TownPathView path;
        [Tooltip("The click ripples where a tap sends the player. Optional.")]
        [SerializeField] TapRipplePool ripples;
        [Tooltip("The shared diorama settings, for the handheld wobble. Optional: empty = steady.")]
        [SerializeField] DioramaConfig dioramas;

        SkyIslandController controller;
        IAudioService audioService;

        void OnEnable()
        {
            if (!References.AllAssigned(this, (nameof(island), island), (nameof(player), player), (nameof(card), card),
                    (nameof(overlay), overlay), (nameof(islandCamera), islandCamera), (nameof(config), config),
                    (nameof(screens), screens))) return;
            if (!Services.TryGet<ILocalizationService>(out var text) || !Services.TryGet<ISceneLoader>(out var scenes)) return;
            Services.TryGet<JourneyRoute>(out var route);
            Services.TryGet<ITutorialProgressStore>(out var store);
            Services.TryGet<ICursorService>(out var cursor);
            Services.TryGet(out audioService);

            ApplyCamera();
            island.Enter(WindVolume, config.WindFadeSeconds);
            var hasTown = screens.Has(MenuScreen.Town) && (dioramas == null || dioramas.Dioramas);
            controller = new SkyIslandController(island, player, card, overlay, pointerAnchor, islandCamera, tapMask, config,
                route, scenes, screens, hasTown, text, store, path, ripples, cursor);
            controller.Open();
        }

        float WindVolume => config.WindVolume * (audioService != null ? audioService.SfxVolume : 1f);

        void ApplyCamera()
        {
            if (shot == null) return;
            var lens = shot.Lens;
            lens.FieldOfView = config.IslandFieldOfView;
            shot.Lens = lens;
            var offset = config.IslandCameraOffset;
            // the camera sits at player + offset and looks at player + aim: a fixed angle that never turns
            var look = config.IslandAimOffset - offset;
            if (look.sqrMagnitude > 0.01f) shot.transform.rotation = Quaternion.LookRotation(look.normalized, Vector3.up);
            if (shot.TryGetComponent<CinemachineFollow>(out var follow))
            {
                follow.FollowOffset = offset;
                var tracker = follow.TrackerSettings;
                tracker.BindingMode = Unity.Cinemachine.TargetTracking.BindingMode.WorldSpace;
                var d = config.IslandFollowDamping;
                tracker.PositionDamping = new Vector3(d, d, d);
                follow.TrackerSettings = tracker;
            }
            HandheldCamera.Apply(shot, dioramas);
        }

        void Update()
        {
            if (controller == null) return;
            island.SetWindVolume(WindVolume); // follows the sound effects slider
            if (ui != null && !ui.interactable) return;
            controller.Tick(Time.unscaledDeltaTime);
        }

        void OnDisable()
        {
            controller?.Dispose();
            controller = null;
            if (island != null) island.Exit(config != null ? config.WindFadeSeconds : 0f);
            if (path != null) path.Hide();
            if (ripples != null) ripples.HideAll();
            if (overlay != null) overlay.HidePointer();
        }
    }
}

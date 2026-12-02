using Recreo.Challenge;
using Recreo.Common;
using Recreo.Core;
using Recreo.Data;
using Recreo.Progress;
using Unity.Cinemachine;
using UnityEngine;

namespace Recreo.Town
{
    /// The walkable town's composition root (28 Nov 2026), on Screen_Town in the MainMenu scene. Like the other menu
    /// screens (D70) it builds its controller when the screen is switched on and disposes it when it is switched off.
    /// It also sets the town camera (Shot_Town: follows the player at TownConfig's fixed offset and angle, never turns).
    public class TownInstaller : MonoBehaviour
    {
        [SerializeField] TownHudView hud;
        [Tooltip("The town canvas's CanvasGroup: taps on the street only count once the screen has come in.")]
        [SerializeField] CanvasGroup ui;
        [SerializeField] TownPlayerView player;
        [SerializeField] TownSpotView[] spots;
        [Tooltip("Where the player stands when the town opens from the main menu.")]
        [SerializeField] Transform startPoint;
        [Tooltip("The camera that draws the town (the menu town rig's camera).")]
        [SerializeField] Camera townCamera;
        [Tooltip("What a tap can hit: the walking floor and the spots' tap areas (triggers on the Diorama3D layer).")]
        [SerializeField] LayerMask tapMask;
        [SerializeField] TownConfig config;
        [Tooltip("The menu scene's screens (Back returns to the main menu).")]
        [SerializeField] MenuScreens screens;
        [Tooltip("The town's Cinemachine shot: follows the player.")]
        [SerializeField] CinemachineCamera shot;
        [Tooltip("The dotted path to the next spot to clean (Town/NextPath). Optional.")]
        [SerializeField] TownPathView path;
        [Tooltip("The fog that closes the town's border (on the Town rig); shown while this screen is open. Optional.")]
        [SerializeField] TownBorderFog borderFog;

        TownController controller;

        void OnEnable()
        {
            if (!References.AllAssigned(this, (nameof(hud), hud), (nameof(player), player), (nameof(townCamera), townCamera),
                    (nameof(config), config), (nameof(screens), screens))) return;
            if (!Services.TryGet<ILocalizationService>(out var text) || !Services.TryGet<ISceneLoader>(out var scenes)) return;
            Services.TryGet<JourneyRoute>(out var route);
            Services.TryGet<IPersonalBestStore>(out var bests);
            Services.TryGet<IChallengeBestStore>(out var challenge);

            ApplyCamera();
            if (borderFog != null) borderFog.SetVisible(true);
            controller = new TownController(hud, player, spots, townCamera, tapMask, screens, scenes, route, bests, challenge,
                text, config, path);
            controller.Open(startPoint != null ? startPoint.position : player.transform.position);
        }

        void ApplyCamera()
        {
            if (shot == null) return;
            var lens = shot.Lens;
            lens.FieldOfView = config.FieldOfView;
            shot.Lens = lens;
            var offset = config.CameraOffset;
            // the camera sits at player + offset and looks at player + aim: a fixed angle that never turns
            var look = config.AimOffset - offset;
            if (look.sqrMagnitude > 0.01f) shot.transform.rotation = Quaternion.LookRotation(look.normalized, Vector3.up);
            if (shot.TryGetComponent<CinemachineFollow>(out var follow))
            {
                follow.FollowOffset = offset;
                var tracker = follow.TrackerSettings;
                tracker.BindingMode = Unity.Cinemachine.TargetTracking.BindingMode.WorldSpace;
                var d = config.FollowDamping;
                tracker.PositionDamping = new Vector3(d, d, d);
                follow.TrackerSettings = tracker;
            }
        }

        void Update()
        {
            if (controller == null || (ui != null && !ui.interactable)) return;
            controller.Tick();
        }

        void OnDisable()
        {
            controller?.Dispose();
            controller = null;
            // the town rig stays visible behind the other menu screens: its finding aids and fog belong to this screen
            if (path != null) path.Hide();
            if (borderFog != null) borderFog.SetVisible(false);
            if (spots == null) return;
            foreach (var spot in spots)
                if (spot != null) spot.HideAids();
        }
    }
}

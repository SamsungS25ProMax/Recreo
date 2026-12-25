using Recreo.Challenge;
using Recreo.Common;
using Recreo.Core;
using Recreo.Cursors;
using Recreo.Data;
using Recreo.Leaderboard;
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
        [Tooltip("D84: the click ripples on the ground where a tap sends the player (Town/TapRipples). Optional: empty = no ripple.")]
        [SerializeField] TapRipplePool ripples;
        [Tooltip("D86: the shared diorama settings, for the camera's handheld wobble (Configuration → Visual Effects → Handheld camera). Optional: empty = steady.")]
        [SerializeField] DioramaConfig dioramas;

        [Tooltip("D126: the bench the player can sit on (Town/BenchSeat). Optional.")]
        [SerializeField] TownSeatView seat;

        [Tooltip("The front of Level 2's house (Town_Walk/Landmark_Home). Only this screen shows it: on the main menu its grille stood behind the Play button. Optional.")]
        [SerializeField] GameObject homeFront;

        [Header("The talk with Amy (D129)")]
        [Tooltip("Amy and everything of hers (Town/Amy). Optional.")]
        [SerializeField] TownAmyView amy;
        [SerializeField] TownTalkView talkView;
        [SerializeField] TownTalkConfig talkConfig;

        TownController controller;

        void OnEnable()
        {
            if (!References.AllAssigned(this, (nameof(hud), hud), (nameof(player), player), (nameof(townCamera), townCamera),
                    (nameof(config), config), (nameof(screens), screens))) return;
            if (!Services.TryGet<ILocalizationService>(out var text) || !Services.TryGet<ISceneLoader>(out var scenes)) return;
            Services.TryGet<JourneyRoute>(out var route);
            Services.TryGet<IPersonalBestStore>(out var bests);
            Services.TryGet<IChallengeBestStore>(out var challenge);
            Services.TryGet<IPlayerProfileStore>(out var profile);
            Services.TryGet<ICursorService>(out var cursor); // D85: the arrow over spots (Windows, Editor)

            ApplyCamera();
            if (borderFog != null) borderFog.SetVisible(true);
            if (homeFront != null) homeFront.SetActive(true);
            var talk = amy != null && talkView != null && talkConfig != null ? new TalkController(talkConfig, talkView, amy, text) : null;
            controller = new TownController(hud, player, spots, townCamera, tapMask, screens, scenes, route, bests, challenge,
                text, config, path, ripples, cursor, seat, amy, talk,
                profile != null && profile.JourneyFinished);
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
            HandheldCamera.Apply(shot, dioramas); // D86: a little handheld wobble (none with Reduce animations)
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
            if (ripples != null) ripples.HideAll();
            if (borderFog != null) borderFog.SetVisible(false);
            if (homeFront != null) homeFront.SetActive(false);
            if (amy != null) amy.SetShown(false);
            if (spots == null) return;
            foreach (var spot in spots)
                if (spot != null) spot.HideAids();
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Recreo.Core;
using Recreo.Data;
using Recreo.Gameplay;
using Unity.Cinemachine;
using UnityEngine;

namespace Recreo.Common
{
    /// The camera moves between the menu screens (D69, v1.8). The main menu, Recycling Guide, Achievements,
    /// Leaderboard and Settings all show the same 3D town (Diorama_Menu), each from its own spot. Every scene saves the
    /// same rig: the town, its camera with a CinemachineBrain, and one CinemachineCamera ("Shot") under each camera
    /// that came from Blender (DioramaCamera for the main menu, DioramaCamera_<Screen> for the others). The scene's
    /// own shot has the highest priority, so Edit Mode and the first frame show that screen's spot.
    ///
    /// A move ("load first, fly after", 14 Nov 2026): this screen's buttons and text fade out, the camera staying
    /// still; then `arrived` is called and the controller opens the next screen without the fade to black (it has been
    /// loading in the background meanwhile). The next screen starts its camera at this screen's spot (`flyFrom`) and
    /// Cinemachine eases it to its own (its brain's default blend, Ease In Out, DioramaConfig → Move Seconds), the
    /// diorama drawn every frame (DioramaRig); then its title, buttons and text come in (DioramaConfig → Menu screen
    /// entrance). Unity's scene switch costs one long frame (about 0.4 s in the Editor); flying after it puts that frame
    /// on a still picture right after the click, instead of freezing the end of the flight (the developer saw a stutter
    /// there). Made and wired by Recreo → Tools → Rebuild diorama rigs (open scene).
    public class MenuCameraMoves : MonoBehaviour, IMenuMoves
    {
        [Serializable]
        public struct Shot
        {
            [Tooltip("The screen this spot belongs to (a scene name: MainMenu, RecyclingGuide, ...).")]
            public string scene;
            [Tooltip("Its CinemachineCamera (the Shot under that screen's Blender camera).")]
            public CinemachineCamera camera;
        }

        const int HomePriority = 10;
        const int StartPriority = 20;   // the previous screen's spot, while the camera waits to fly from it

        [Tooltip("The shared diorama settings: moves on or off, how long they take (Sandbox → Visual Effects).")]
        [SerializeField] DioramaConfig config;
        [Tooltip("The town's rig in this scene (it draws the town every frame during a move).")]
        [SerializeField] DioramaRig rig;
        [Tooltip("The CinemachineBrain on the rig's camera.")]
        [SerializeField] CinemachineBrain brain;
        [Tooltip("This scene's name: its own shot is the one shown when the scene opens.")]
        [SerializeField] string home;
        [Tooltip("Every screen's spot in the town.")]
        [SerializeField] Shot[] shots;
        [Tooltip("This screen's buttons and text (a CanvasGroup on the UI canvas). The town picture is on BackgroundCanvas, behind it, so it never fades: at alpha 0 Unity stops drawing the whole UI canvas.")]
        [SerializeField] CanvasGroup ui;
        [Tooltip("On for Recycling Guide, Achievements, Leaderboard and Settings: the town behind the text is blurred and washed light (DioramaConfig → Screen Blur, Screen Wash), fading with the buttons. Off on the main menu.")]
        [SerializeField] bool calmBackground;

        // Set just before a move opens the next screen: that screen flies its camera from `flyFrom` (the screen being
        // left) and then brings its buttons and text in. Static because they have to outlive this scene; read and
        // cleared by the next screen's MenuCameraMoves.
        static bool arrivingByMove;
        static string flyFrom;

        bool moving;
        CinemachineCamera startShot;

        void Awake()
        {
            // The picture starts calm on a screen over the town, or sharp when it is about to fade in after a move.
            if (rig != null) rig.Calm = calmBackground && !arrivingByMove ? 1f : 0f;
            if (!arrivingByMove) return;
            if (ui != null)
            {
                ui.alpha = 0f;           // hidden from the very first frame, then brought in after the flight
                ui.interactable = false;
                ui.blocksRaycasts = false;
            }
            // The camera starts where the previous screen's was: its shot gets the highest priority, so the brain's
            // first update (the rig's, before the first frame is drawn) puts the camera there without a blend.
            startShot = flyFrom != null && flyFrom != home ? Find(flyFrom) : null;
            if (startShot != null && brain != null && config != null)
            {
                startShot.Priority = StartPriority;
                brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, config.MoveSeconds);
            }
        }

        void Start()
        {
            if (!arrivingByMove) return;
            arrivingByMove = false;
            flyFrom = null;
            StartCoroutine(Arrive());
        }

        // After a move: wait for the scene's first (slow) frames to pass, fly from the previous screen's spot to this
        // one, then bring the buttons and text in.
        IEnumerator Arrive()
        {
            yield return Settle();
            if (startShot != null && brain != null)
            {
                startShot.Priority = 0;  // this screen's own shot is now the highest: the brain flies there
                var limit = config.MoveSeconds + 1.5f;
                var waited = 0f;
                yield return null;       // the rig updates the brain once, which starts the blend
                while (brain.IsBlending && waited < limit)
                {
                    waited += Time.unscaledDeltaTime;
                    yield return null;
                }
            }
            if (ui != null) yield return Appear();
        }

        // Two quick frames in a row (at most about a second): the first frames after a scene opens can be slow
        // (about 0.4 s in the Editor, 14 Nov 2026), which would cut into a flight or swallow an entrance.
        static IEnumerator Settle()
        {
            for (int quick = 0, i = 0; quick < 2 && i < 60; i++)
            {
                yield return null;
                quick = Time.unscaledDeltaTime < 0.05f ? quick + 1 : 0;
            }
        }

        public bool CanMoveTo(string sceneName) =>
            !moving && config != null && config.MenuCameraMoves && config.Dioramas && !MotionPreference.Reduced
            && brain != null && rig != null && rig.isActiveAndEnabled && sceneName != home && Find(sceneName) != null;

        public void MoveTo(string sceneName, Action arrived) => StartCoroutine(Move(sceneName, arrived));

        // Leaving: the buttons and text fade out with the camera still; the next screen does the flight.
        IEnumerator Move(string sceneName, Action arrived)
        {
            moving = true;
            if (ui != null)
            {
                ui.interactable = false;
                ui.blocksRaycasts = false;
                yield return FadeUi(0f);
            }
            flyFrom = home;
            arrivingByMove = true;
            arrived?.Invoke();
        }

        // Before a move: the buttons and text fade out (and the town's blur and wash with them).
        IEnumerator FadeUi(float target)
        {
            var seconds = config != null ? config.UiFadeOutSeconds : 0f;
            var from = ui.alpha;
            for (var t = 0f; t < seconds; t += Mathf.Min(Time.unscaledDeltaTime, MenuEntrance.MaxStep))
            {
                ui.alpha = Mathf.Lerp(from, target, Ease.OutCubic(t / seconds));
                if (rig != null && calmBackground) rig.Calm = ui.alpha;   // the town blurs and washes with the text
                yield return null;
            }
            ui.alpha = target;
            if (rig != null) rig.Calm = calmBackground ? target : 0f;
            ui.interactable = target > 0.5f;
            ui.blocksRaycasts = target > 0.5f;
        }

        // After a move: the screen's elements come in (DioramaConfig → Menu screen entrance). The elements are the UI
        // canvas's direct children that are switched on and don't cover the whole screen (the Backdrop just fades),
        // from the top of the screen down. The whole UI fades in with the first element's timing; each element rises
        // or grows on its own, a stagger after the one above. Clicks work once it has finished.
        IEnumerator Appear()
        {
            if (config == null)
            {
                ui.alpha = 1f;
                ui.interactable = true;
                ui.blocksRaycasts = true;
                yield break;
            }
            // The first frames after a scene opens can be slow (about 0.4 s in the Editor, 14 Nov 2026), which used to
            // swallow the whole fade: wait for two quick frames first (after a flight they pass at once), then the delay.
            yield return Settle();
            for (var wait = config.AppearDelay; wait > 0f; wait -= Mathf.Min(Time.unscaledDeltaTime, MenuEntrance.MaxStep))
                yield return null;

            var items = EntranceItems();
            var style = config.AppearStyle;
            var seconds = config.AppearSeconds;
            var stagger = style == MenuAppearStyle.Fade ? 0f : config.AppearStagger;
            var total = MenuEntrance.Total(items.Count, seconds, stagger);
            // Each element's place, read again every frame: if something else moved it this frame (the main menu's
            // floating title), that becomes its place, so the entrance never fights it and ends without a jump.
            var basePos = items.Select(r => r.anchoredPosition).ToArray();
            var baseScale = items.Select(r => r.localScale).ToArray();
            var lastPos = new Vector2[items.Count];
            var lastScale = new Vector3[items.Count];

            void Pose(float t)
            {
                var fade = Ease.OutCubic(MenuEntrance.Progress(t, 0, seconds, 0f));
                ui.alpha = fade;
                if (rig != null) rig.Calm = calmBackground ? fade : 0f;
                for (var i = 0; i < items.Count; i++)
                {
                    var item = items[i];
                    if (item == null) continue;
                    if (item.anchoredPosition != lastPos[i]) basePos[i] = item.anchoredPosition;
                    if (item.localScale != lastScale[i]) baseScale[i] = item.localScale;
                    var k = MenuEntrance.Curve(config.AppearEase, MenuEntrance.Progress(t, i, seconds, stagger));
                    var pos = basePos[i];
                    var scale = baseScale[i];
                    if (style == MenuAppearStyle.FadeAndRise) pos += new Vector2(0f, -config.AppearRise * (1f - k));
                    if (style == MenuAppearStyle.FadeAndGrow) scale *= Mathf.LerpUnclamped(config.AppearGrowFrom, 1f, k);
                    item.anchoredPosition = lastPos[i] = pos;
                    item.localScale = lastScale[i] = scale;
                }
            }

            for (var i = 0; i < items.Count; i++) { lastPos[i] = items[i].anchoredPosition; lastScale[i] = items[i].localScale; }
            for (var t = 0f; t < total; t += Mathf.Min(Time.unscaledDeltaTime, MenuEntrance.MaxStep))
            {
                Pose(t);
                yield return null;
            }
            Pose(total);
            ui.interactable = true;
            ui.blocksRaycasts = true;
        }

        List<RectTransform> EntranceItems()
        {
            var items = new List<RectTransform>();
            foreach (Transform child in ui.transform)
            {
                if (!child.gameObject.activeSelf || child is not RectTransform rect) continue;
                if (rect.anchorMin == Vector2.zero && rect.anchorMax == Vector2.one) continue; // full-screen: just fades
                items.Add(rect);
            }
            // from the top of the screen down
            return items.OrderByDescending(r => r.position.y).ToList();
        }

        CinemachineCamera Find(string sceneName)
        {
            if (shots == null) return null;
            foreach (var shot in shots)
                if (shot.scene == sceneName && shot.camera != null) return shot.camera;
            return null;
        }
    }
}

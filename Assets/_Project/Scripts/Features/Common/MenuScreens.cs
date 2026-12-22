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
    /// The screens of the menu scene (D70, v1.8): the main menu and the four screens over the same 3D town, and since
    /// 28 Nov 2026 the walkable town itself (Journey's way into the levels), and since 3 Dec 2026 the tutorial's sky
    /// island (D86, its own 3D place far from the town), and since 22 Dec 2026 How to Play (D115). New values go at the end: the screen list stores the number.
    public enum MenuScreen { MainMenu, RecyclingGuide, Achievements, Leaderboard, Settings, Town, SkyIsland, HowToPlay }

    /// Shows one menu screen at a time (MenuScreens is the real one; controllers only see this).
    public interface IMenuScreens
    {
        /// Switches to that screen: with a camera flight through the town when moves are on, otherwise at once.
        void Show(MenuScreen screen);

        /// Switches at once, with no camera flight and no fade (28 Nov 2026: coming back from a level to the walkable
        /// town, so the main menu never shows in between).
        void ShowNow(MenuScreen screen);
    }

    /// The menu scene's screens (D70, 14 Nov 2026). Since v1.8 the main menu, Recycling Guide, Achievements, Leaderboard
    /// and Settings are panels of one scene (MainMenu) over one 3D town, instead of five scenes each with its own copy of
    /// the town: switching screens loads nothing, so there is no pause (opening a scene cost one long frame, about
    /// 0.4 s in the Editor), and the camera simply flies from one screen's spot to the next.
    ///
    /// Each screen is a `Screen_<Name>` object holding its canvas (with a CanvasGroup) and its installer; only the shown
    /// one is switched on. A screen's installer builds its controller when the screen is switched on and disposes it when
    /// it is switched off, so its lists are always up to date (as when it was a scene of its own).
    ///
    /// A switch: the next screen is switched on (hidden), its shot gets the highest priority and Cinemachine flies the
    /// camera there (Ease In Out, DioramaConfig → Move Seconds) while the current screen's buttons and text fade out
    /// (UI Fade Out Seconds); the current screen is then switched off; when the camera arrives, the next screen comes in
    /// (DioramaConfig → Menu screen entrance). On the four screens over the town the picture is blurred and washed light
    /// (Calm), fading with their buttons. With Reduce animations on, moves off or dioramas off, the switch is instant.
    /// Built and wired by Recreo → Tools → Rebuild diorama rigs (open scene); one-time merge: Recreo → Tools → Menu
    /// screens → Merge the four menu screens into MainMenu.
    [DefaultExecutionOrder(-100)] // before the screens' installers: the start state is set before any screen builds
    public class MenuScreens : MonoBehaviour, IMenuScreens
    {
        [Serializable]
        public struct Entry
        {
            public MenuScreen id;
            [Tooltip("Screen_<Name>: switched on only while the screen is shown.")]
            public GameObject root;
            [Tooltip("The screen's canvas's CanvasGroup (its buttons and text fade with it).")]
            public CanvasGroup ui;
            [Tooltip("Its spot in the town: the Shot under the Blender camera named for it.")]
            public CinemachineCamera shot;
        }

        const int LivePriority = 10;

        [Tooltip("The shared diorama settings: moves, times, entrance, blur and wash (Configuration → Visual Effects).")]
        [SerializeField] DioramaConfig config;
        [Tooltip("The town's rig (it draws the town every frame while the camera flies).")]
        [SerializeField] DioramaRig rig;
        [Tooltip("The CinemachineBrain on the rig's camera.")]
        [SerializeField] CinemachineBrain brain;
        [Tooltip("The five screens.")]
        [SerializeField] Entry[] screens;

        MenuScreen current = MenuScreen.MainMenu;
        bool busy;

        /// The screen shown now.
        public MenuScreen Current => current;

        /// The four screens over the town have their picture blurred and washed light; the main menu's, the walkable
        /// town's and the sky island's are sharp.
        public static bool IsCalm(MenuScreen screen) =>
            screen != MenuScreen.MainMenu && screen != MenuScreen.Town && screen != MenuScreen.SkyIsland;

        /// Whether this scene has the screen (the walkable town is optional).
        public bool Has(MenuScreen screen) => Find(screen, out _);

        /// Whether a switch flies the camera and fades (otherwise it is instant).
        public static bool Animates(DioramaConfig config, bool reduceAnimations) =>
            config != null && config.MenuCameraMoves && config.Dioramas && !reduceAnimations;

        void Awake()
        {
            // The scene always starts on the main menu, whatever screen was being previewed when it was saved.
            current = MenuScreen.MainMenu;
            foreach (var screen in screens ?? Array.Empty<Entry>())
            {
                if (screen.root != null) screen.root.SetActive(screen.id == current);
                if (screen.shot != null) screen.shot.Priority = screen.id == current ? LivePriority : 0;
                if (screen.ui != null)
                {
                    screen.ui.alpha = 1f;
                    screen.ui.interactable = true;
                    screen.ui.blocksRaycasts = true;
                }
            }
            if (rig != null) rig.Calm = 0f;
        }

        public void Show(MenuScreen screen)
        {
            if (busy || screen == current || !Find(screen, out _)) return;
            StartCoroutine(Switch(screen));
        }

        public void ShowNow(MenuScreen screen)
        {
            if (busy || screen == current || !Find(screen, out _)) return;
            // Not animated, so the coroutine runs to its end inside this call (it never yields).
            StartCoroutine(Switch(screen, instant: true));
        }

        IEnumerator Switch(MenuScreen target, bool instant = false)
        {
            busy = true;
            Find(current, out var from);
            Find(target, out var to);
            var animate = !instant && Animates(config, MotionPreference.Reduced) && brain != null && rig != null && rig.isActiveAndEnabled;

            if (from.ui != null)
            {
                from.ui.interactable = false;
                from.ui.blocksRaycasts = false;
            }
            // The next screen is switched on now, hidden: its installer builds its lists while the camera flies, and a
            // list (ListStagger) waits until its screen can be seen before its rows come in.
            if (to.ui != null)
            {
                to.ui.alpha = 0f;
                to.ui.interactable = false;
                to.ui.blocksRaycasts = false;
            }
            if (to.root != null) to.root.SetActive(true);

            if (brain != null)
            {
                brain.DefaultBlend = animate
                    ? new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, config.MoveSeconds)
                    : new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f);
                foreach (var screen in screens)
                    if (screen.shot != null) screen.shot.Priority = screen.id == target ? LivePriority : 0;
            }

            if (animate && from.ui != null) yield return FadeOut(from, IsCalm(current));
            if (from.root != null) from.root.SetActive(false);

            if (animate && brain != null)
            {
                // The rig updates the brain every frame; wait for the flight to end (with a time limit, so a switch can
                // never leave the player on an empty screen).
                var limit = config.MoveSeconds + 1.5f;
                var waited = 0f;
                yield return null;
                while (brain.IsBlending && waited < limit)
                {
                    waited += Time.unscaledDeltaTime;
                    yield return null;
                }
            }
            current = target;

            if (animate && to.ui != null) yield return Appear(to, IsCalm(target));
            else
            {
                if (to.ui != null)
                {
                    to.ui.alpha = 1f;
                    to.ui.interactable = true;
                    to.ui.blocksRaycasts = true;
                }
                if (rig != null) rig.Calm = IsCalm(target) ? 1f : 0f;
            }
            busy = false;
        }

        // The current screen's buttons and text fade out, and its blurred, washed picture turns sharp with them.
        IEnumerator FadeOut(Entry screen, bool calm)
        {
            var seconds = config.UiFadeOutSeconds;
            var from = screen.ui.alpha;
            for (var t = 0f; t < seconds; t += Mathf.Min(Time.unscaledDeltaTime, MenuEntrance.MaxStep))
            {
                screen.ui.alpha = Mathf.Lerp(from, 0f, Ease.OutCubic(t / seconds));
                if (rig != null) rig.Calm = calm ? screen.ui.alpha : 0f;
                yield return null;
            }
            screen.ui.alpha = 0f;
            if (rig != null) rig.Calm = 0f;
        }

        // The next screen comes in (DioramaConfig → Menu screen entrance): the canvas fades in (and the picture's blur and
        // wash on the four screens) while each of its elements that doesn't cover the whole screen rises (or grows) into
        // place, from the top of the screen down, Appear Stagger apart. No frame moves it on by more than 1/30 s. Each
        // element's place is read again every frame, so something else that moves it (the main menu's floating title) is
        // followed and nothing jumps at the end. Clicks work once it has finished.
        IEnumerator Appear(Entry screen, bool calm)
        {
            var ui = screen.ui;
            for (var wait = config.AppearDelay; wait > 0f; wait -= Mathf.Min(Time.unscaledDeltaTime, MenuEntrance.MaxStep))
                yield return null;

            var items = EntranceItems(ui.transform);
            var style = config.AppearStyle;
            var seconds = config.AppearSeconds;
            var stagger = style == MenuAppearStyle.Fade ? 0f : config.AppearStagger;
            var total = MenuEntrance.Total(items.Count, seconds, stagger);
            var basePos = items.Select(r => r.anchoredPosition).ToArray();
            var baseScale = items.Select(r => r.localScale).ToArray();
            var lastPos = (Vector2[])basePos.Clone();
            var lastScale = (Vector3[])baseScale.Clone();

            void Pose(float t)
            {
                var fade = Ease.OutCubic(MenuEntrance.Progress(t, 0, seconds, 0f));
                ui.alpha = fade;
                if (rig != null) rig.Calm = calm ? fade : 0f;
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

            for (var t = 0f; t < total; t += Mathf.Min(Time.unscaledDeltaTime, MenuEntrance.MaxStep))
            {
                Pose(t);
                yield return null;
            }
            Pose(total);
            ui.interactable = true;
            ui.blocksRaycasts = true;
        }

        static List<RectTransform> EntranceItems(Transform canvas)
        {
            var items = new List<RectTransform>();
            foreach (Transform child in canvas)
            {
                if (!child.gameObject.activeSelf || child is not RectTransform rect) continue;
                if (rect.anchorMin == Vector2.zero && rect.anchorMax == Vector2.one) continue; // full-screen: just fades
                items.Add(rect);
            }
            return items.OrderByDescending(r => r.position.y).ToList(); // from the top of the screen down
        }

        bool Find(MenuScreen id, out Entry screen)
        {
            foreach (var s in screens ?? Array.Empty<Entry>())
            {
                if (s.id != id) continue;
                screen = s;
                return true;
            }
            screen = default;
            return false;
        }
    }
}

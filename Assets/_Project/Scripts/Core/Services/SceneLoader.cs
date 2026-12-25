using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Recreo.Core
{
    /// Published when a loading card transition covers the screen (so music fades out cleanly during loading).
    public readonly struct LoadingScreenShown { }

    /// Published right after the player taps "Tap to start" on the loading card and the screen reveals.
    public readonly struct LoadingScreenRevealed { }

    public interface ISceneLoader
    {
        /// Loads a scene behind a fade to black (D37). (The menu's five screens are panels of one scene since D70 and
        /// switch without loading: MenuScreens.)
        void Load(string sceneName);

        /// D95 (12 Dec 2026, the beta's F3): loads a scene behind the loading card. The card shows on the dark screen
        /// for at least a couple of seconds, then "Tap to start"; the screen clears only after the tap. The new scene's
        /// start waits for it too (WhenRevealed).
        void Load(string sceneName, LoadingCard card);

        /// Fades to black, runs `whileDark` (a switch inside the scene, e.g. the main menu to the tutorial's sky island,
        /// D86, 3 Dec 2026), then fades back in. Ignored while a fade is already running.
        void FadeThrough(Action whileDark);

        /// D95: the same switch behind the loading card: the dark screen comes, `whileDark` runs, the card shows its
        /// bar for a couple of seconds, then "Tap to start"; the screen clears after the tap (Play into the walkable
        /// town, into the tutorial's sky island).
        void FadeThrough(Action whileDark, LoadingCard card);

        /// True while a scene load or loading-card transition is in progress (used to keep town ambience quiet behind cards).
        bool IsTransitioning => false;

        /// D95: runs `action` once the screen starts to clear: at once, unless a loading card is waiting for its tap.
        /// The levels, Challenge and the tutorial start through it, so their 3-2-1 (or first lesson) begins after the
        /// tap, as the dark screen fades, and not behind the card.
        void WhenRevealed(Action action);
    }

    /// Loads scenes by name. With a fade overlay assigned, it fades the screen out, loads the next scene in the
    /// background, then fades back in (D37). Real time, so it works from the pause menu too. While it fades, the
    /// overlay blocks clicks, and any other Load request is ignored, so a double click can't load two scenes. With
    /// Reduce animations on, the screen goes dark and comes back at once (a cut instead of a fade).
    /// D95: a Load or FadeThrough with a LoadingCard also shows the card on the dark screen and keeps it there until the
    /// player taps.
    [DefaultExecutionOrder(-1000)] // register before any other Awake/Start needs it
    public class SceneLoader : MonoBehaviour, ISceneLoader
    {
        [Tooltip("Optional full-screen layer on the Systems overlay. Empty = scenes change instantly.")]
        [SerializeField] CanvasGroup fade;
        [Tooltip("Seconds for each half of the fade (out, then in).")]
        [SerializeField, Min(0f)] float fadeSeconds = 0.25f;

        [Header("Loading card (D95)")]
        [Tooltip("The loading card on the fade layer (Systems/Overlay/SceneFade/LoadingCard, a LoadingCardView). Empty = a Load with a card loads without one.")]
        [SerializeField] MonoBehaviour loadingCard;
        [Tooltip("Seconds the card shows at least (its bar fills over them) before Tap to start, however fast the scene loads.")]
        [SerializeField, Min(0f)] float cardMinSeconds = 2f;

        readonly List<Action> whenRevealed = new();
        bool loading;
        bool holding;

        public bool IsTransitioning => loading;

        ILoadingCardView Card => loadingCard as ILoadingCardView;

        void OnValidate()
        {
            if (loadingCard != null && !(loadingCard is ILoadingCardView))
            {
                Debug.LogWarning($"SceneLoader: {loadingCard.GetType().Name} is not a loading card view (ILoadingCardView).", this);
                loadingCard = null;
            }
        }

        void Awake()
        {
            Services.Register<ISceneLoader>(this);
            Card?.Hide();
            if (fade == null) return;

            fade.alpha = 0f;
            fade.blocksRaycasts = false;
        }

        public void Load(string sceneName) => Begin(sceneName, null);

        public void Load(string sceneName, LoadingCard card) => Begin(sceneName, card);

        void Begin(string sceneName, LoadingCard? card)
        {
            if (loading) return;

            if (fade == null)
            {
                SceneManager.LoadScene(sceneName);
                return;
            }
            StartCoroutine(FadeAndLoad(sceneName, Card != null ? card : null));
        }

        public void FadeThrough(Action whileDark) => BeginSwitch(whileDark, null);

        public void FadeThrough(Action whileDark, LoadingCard card) => BeginSwitch(whileDark, card);

        void BeginSwitch(Action whileDark, LoadingCard? card)
        {
            if (loading) return;
            if (fade == null)
            {
                whileDark?.Invoke();
                return;
            }
            StartCoroutine(FadeAround(whileDark, Card != null ? card : null));
        }

        public void WhenRevealed(Action action)
        {
            if (action == null) return;
            if (holding) whenRevealed.Add(action);
            else action();
        }

        IEnumerator FadeAround(Action whileDark, LoadingCard? card)
        {
            loading = true;
            fade.blocksRaycasts = true;
            holding = card.HasValue;
            if (holding)
            {
                Card.Show(card.Value);
                EventBus<LoadingScreenShown>.Publish(new LoadingScreenShown());
            }
            yield return FadeTo(1f);
            var started = Time.unscaledTime;
            whileDark?.Invoke();
            yield return null; // one frame for the new view to settle (a camera cut, a screen switched on)
            if (holding) yield return HoldCard(started);
            yield return FadeTo(0f);
            if (card.HasValue) Card.Hide();
            fade.blocksRaycasts = false;
            loading = false;
        }

        IEnumerator FadeAndLoad(string sceneName, LoadingCard? card)
        {
            loading = true;
            fade.blocksRaycasts = true;
            // Held from the start, so the new scene's Start (which runs as the load finishes) queues its level instead
            // of starting it behind the card.
            holding = card.HasValue;
            if (holding) Card.Show(card.Value);
            EventBus<LoadingScreenShown>.Publish(new LoadingScreenShown());
            yield return FadeTo(1f);

            // Loading in the background keeps the dark screen up until the new scene is ready.
            var started = Time.unscaledTime;
            float Shown() => cardMinSeconds > 0f ? (Time.unscaledTime - started) / cardMinSeconds : 1f;
            var operation = SceneManager.LoadSceneAsync(sceneName);
            if (operation != null)
            {
                while (!operation.isDone)
                {
                    // Unity reports 0–0.9 while loading and the last 0.1 while switching the scene on. The bar never
                    // runs ahead of the time shown, so it fills evenly over the card's few seconds on a fast device.
                    if (holding) Card.SetProgress(Mathf.Min(operation.progress / 0.9f, Shown()));
                    yield return null;
                }
            }

            if (holding) yield return HoldCard(started);
            else EventBus<LoadingScreenRevealed>.Publish(new LoadingScreenRevealed());

            yield return FadeTo(0f);
            if (card.HasValue) Card.Hide();
            fade.blocksRaycasts = false;
            loading = false;
        }

        /// The card's bar fills to the end of its few seconds (counted from `started`), "Tap to start" shows, and after
        /// the tap whatever waited for it (WhenRevealed) runs: the level's 3-2-1 begins as the screen clears.
        IEnumerator HoldCard(float started)
        {
            float Shown() => cardMinSeconds > 0f ? (Time.unscaledTime - started) / cardMinSeconds : 1f;
            while (Shown() < 1f)
            {
                Card.SetProgress(Shown());
                yield return null;
            }
            Card.SetProgress(1f);
            Card.ShowReady();
            while (!Card.Tapped) yield return null;

            holding = false;
            EventBus<LoadingScreenRevealed>.Publish(new LoadingScreenRevealed());
            var queued = whenRevealed.ToArray();
            whenRevealed.Clear();
            foreach (var action in queued)
            {
                // one broken start mustn't leave the screen dark and every later Load ignored
                try { action(); }
                catch (Exception e) { Debug.LogException(e, this); }
            }
        }

        IEnumerator FadeTo(float target)
        {
            if (MotionPreference.Reduced)
            {
                fade.alpha = target;
                yield break;
            }

            var from = fade.alpha;
            for (var t = 0f; t < fadeSeconds; t += Time.unscaledDeltaTime)
            {
                fade.alpha = Mathf.Lerp(from, target, Ease.OutCubic(t / fadeSeconds));
                yield return null;
            }
            fade.alpha = target;
        }
    }
}

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Recreo.Core
{
    public interface ISceneLoader
    {
        /// Loads a scene behind a fade to black (D37). (The menu's five screens are panels of one scene since D70 and
        /// switch without loading: MenuScreens.)
        void Load(string sceneName);

        /// Fades to black, runs `whileDark` (a switch inside the scene, e.g. the main menu to the tutorial's sky island,
        /// D86, 3 Dec 2026), then fades back in. Ignored while a fade is already running.
        void FadeThrough(Action whileDark);
    }

    /// Loads scenes by name. With a fade overlay assigned, it fades the screen out, loads the next scene in the
    /// background, then fades back in (D37). Real time, so it works from the pause menu too. While it fades, the
    /// overlay blocks clicks, and any other Load request is ignored, so a double click can't load two scenes. With
    /// Reduce animations on, the screen goes dark and comes back at once (a cut instead of a fade).
    [DefaultExecutionOrder(-1000)] // register before any other Awake/Start needs it
    public class SceneLoader : MonoBehaviour, ISceneLoader
    {
        [Tooltip("Optional full-screen layer on the Systems overlay. Empty = scenes change instantly.")]
        [SerializeField] CanvasGroup fade;
        [Tooltip("Seconds for each half of the fade (out, then in).")]
        [SerializeField, Min(0f)] float fadeSeconds = 0.25f;

        bool loading;

        void Awake()
        {
            Services.Register<ISceneLoader>(this);
            if (fade == null) return;

            fade.alpha = 0f;
            fade.blocksRaycasts = false;
        }

        public void Load(string sceneName)
        {
            if (loading) return;

            if (fade == null)
            {
                SceneManager.LoadScene(sceneName);
                return;
            }
            StartCoroutine(FadeAndLoad(sceneName));
        }

        public void FadeThrough(Action whileDark)
        {
            if (loading) return;
            if (fade == null)
            {
                whileDark?.Invoke();
                return;
            }
            StartCoroutine(FadeAround(whileDark));
        }

        IEnumerator FadeAround(Action whileDark)
        {
            loading = true;
            fade.blocksRaycasts = true;
            yield return FadeTo(1f);
            whileDark?.Invoke();
            yield return null; // one frame for the new view to settle (a camera cut, a screen switched on)
            yield return FadeTo(0f);
            fade.blocksRaycasts = false;
            loading = false;
        }

        IEnumerator FadeAndLoad(string sceneName)
        {
            loading = true;
            fade.blocksRaycasts = true;
            yield return FadeTo(1f);

            // Loading in the background keeps the dark screen up until the new scene is ready.
            var operation = SceneManager.LoadSceneAsync(sceneName);
            if (operation != null)
            {
                while (!operation.isDone) yield return null;
            }

            yield return FadeTo(0f);
            fade.blocksRaycasts = false;
            loading = false;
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

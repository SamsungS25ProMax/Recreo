using System.Collections;
using System.Collections.Generic;
using Recreo.Core;
using UnityEngine;

namespace Recreo.Common
{
    /// Brings a list's items in one after another when the screen opens (D37): each fades in while sliding a little
    /// into place, a few hundredths of a second after the one before. Used on the Achievements rows, the Recycling
    /// Guide cards and the Leaderboard rows. Real time. Put it on the list's container, next to its layout group.
    /// The installers fill the list in Start, so it waits a frame and lets the layout place the items before moving
    /// them. Each item keeps the alpha it was given (a locked achievement stays faded). With Reduce animations on
    /// the list simply appears.
    [RequireComponent(typeof(CanvasGroup))]
    public class ListStagger : MonoBehaviour
    {
        [SerializeField, Min(0f)] float delayBetween = 0.03f;
        [SerializeField, Min(0.01f)] float itemSeconds = 0.25f;
        [Tooltip("Where each item starts, relative to its place (pixels).")]
        [SerializeField] Vector2 slideFrom = new(0f, -24f);

        void OnEnable() => StartCoroutine(Play());

        /// Plays the entrance again for the list's current items (D72: the Recycling Guide's cards after a tab
        /// change). The items of the earlier run are expected to be gone (destroyed), so stopping their motion is safe.
        public void Replay()
        {
            StopAllCoroutines();
            StartCoroutine(Play());
        }

        IEnumerator Play()
        {
            var group = GetComponent<CanvasGroup>();
            if (UiTween.Reduced)
            {
                group.alpha = 1f;
                yield break;
            }

            group.alpha = 0f;
            yield return null;
            // D69/D70: a menu screen is switched on hidden and comes in after the camera's flight (MenuScreens); wait
            // until it can be seen, so the rows come in where the player sees them (at most ten seconds).
            var parentCanvas = GetComponentInParent<Canvas>();
            var screen = parentCanvas != null ? parentCanvas.rootCanvas.GetComponent<CanvasGroup>() : null;
            for (var waited = 0f; screen != null && screen.alpha < 0.05f && waited < 10f; waited += Time.unscaledDeltaTime)
                yield return null;
            Canvas.ForceUpdateCanvases();

            var items = new List<RectTransform>();
            foreach (Transform child in transform)
            {
                if (child.gameObject.activeSelf && child is RectTransform rect) items.Add(rect);
            }

            var targets = new float[items.Count];
            var groups = new CanvasGroup[items.Count];
            for (var i = 0; i < items.Count; i++)
            {
                // Each row or card prefab carries its own CanvasGroup (editor-first, 8 Nov 2026: UI_AchievementRow,
                // UI_LeaderboardRow, UI_GuideCard). One is added here only as a fallback for a new list whose prefab
                // lacks it, with a warning in the Editor so the prefab gets fixed.
                groups[i] = items[i].GetComponent<CanvasGroup>();
                if (groups[i] == null)
                {
#if UNITY_EDITOR
                    Debug.LogWarning($"ListStagger: '{items[i].name}' has no CanvasGroup; add one to its prefab.", items[i]);
#endif
                    groups[i] = items[i].gameObject.AddComponent<CanvasGroup>();
                }
                targets[i] = groups[i].alpha;
                groups[i].alpha = 0f;
            }
            group.alpha = 1f;

            for (var i = 0; i < items.Count; i++) StartCoroutine(Item(items[i], groups[i], targets[i], i * delayBetween));
        }

        IEnumerator Item(RectTransform item, CanvasGroup itemGroup, float targetAlpha, float delay)
        {
            var home = item.anchoredPosition;
            item.anchoredPosition = home + slideFrom;
            if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
            yield return UiTween.Run(itemSeconds, true, Ease.OutCubic, k =>
            {
                itemGroup.alpha = targetAlpha * k;
                item.anchoredPosition = home + slideFrom * (1f - k);
            });
        }
    }
}

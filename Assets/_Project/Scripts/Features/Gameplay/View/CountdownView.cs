using System;
using System.Collections;
using System.Collections.Generic;
using Recreo.Common;
using TMPro;
using UnityEngine;

namespace Recreo.Gameplay
{
    /// The 3-2-1 before a level or a Challenge run (D32). Shows each step in turn, then calls back. Since v1.4 (D37)
    /// each step punches in from 140 % and fades out towards the end of its time. Uses the game's clock, so pausing
    /// during the countdown pauses it too.
    [RequireComponent(typeof(CanvasGroup))]
    public class CountdownView : MonoBehaviour
    {
        [SerializeField] TMP_Text label;
        [SerializeField] float stepSeconds = 0.7f;
        [SerializeField, Min(1f)] float punchScale = 1.4f;
        [SerializeField, Min(0f)] float punchSeconds = 0.25f;
        [Tooltip("Part of each step (0–1) after which the number fades out.")]
        [SerializeField, Range(0f, 1f)] float fadeFrom = 0.6f;

        CanvasGroup group;
        Coroutine routine;

        /// Raised as each step appears: its index and whether it is the last ("Mula!").
        public event Action<int, bool> Stepped;

        void Awake()
        {
            group = GetComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;
        }

        public void Play(IReadOnlyList<string> steps, Action finished)
        {
            Stop();
            routine = StartCoroutine(Run(steps, finished));
        }

        public void Stop()
        {
            if (routine != null) StopCoroutine(routine);
            routine = null;
            group.alpha = 0f;
            label.alpha = 1f;
        }

        IEnumerator Run(IReadOnlyList<string> steps, Action finished)
        {
            for (var i = 0; i < steps.Count; i++)
            {
                label.text = steps[i];
                label.alpha = 1f;
                group.alpha = 1f;
                Stepped?.Invoke(i, i == steps.Count - 1);
                StartCoroutine(UiTween.Scale(label.transform, punchScale, 1f, punchSeconds));
                var fadeAt = stepSeconds * fadeFrom;
                for (var t = 0f; t < stepSeconds; t += Time.deltaTime)
                {
                    // The last step ("Mula!") stays solid until the level starts; the numbers fade out.
                    if (t > fadeAt && i < steps.Count - 1 && !UiTween.Reduced)
                        label.alpha = 1f - (t - fadeAt) / (stepSeconds - fadeAt);
                    yield return null;
                }
            }
            label.alpha = 1f;
            group.alpha = 0f;
            routine = null;
            finished?.Invoke();
        }
    }
}

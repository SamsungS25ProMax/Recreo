using System.Collections.Generic;
using PrimeTween;
using Recreo.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// The row of bins at the bottom of the play field (PlayArea/Bins), for the tutorial (D81): bins can arrive one by
    /// one. A new bin pops up from below while the bins already there slide aside to make room, so the row always stays
    /// centred. The row's HorizontalLayoutGroup decides where every bin ends up; while the bins move it is switched off,
    /// then on again. The motion is PrimeTween's (the developer's choice of tween package, 14 Nov 2026). With Reduce
    /// animations on, the bins are placed at once. The levels and Challenge don't use it (they show their bins at once).
    public class BinRowMotion : MonoBehaviour
    {
        [Tooltip("The bins' row (this object's HorizontalLayoutGroup).")]
        [SerializeField] HorizontalLayoutGroup layout;
        [Tooltip("How far below its place a new bin starts, in canvas pixels.")]
        [SerializeField, Range(0f, 400f)] float riseFrom = 140f;

        readonly List<Tween> running = new();
        Sequence done;

        /// Shows exactly these bins at once (no motion), the others hidden.
        public void ShowOnly(IEnumerable<BinView> all, ICollection<BinView> visible)
        {
            Stop();
            foreach (var bin in all)
            {
                bin.SetVisible(visible.Contains(bin));
                bin.transform.localScale = Vector3.one;
            }
            Rebuild();
        }

        /// The arriving bins appear; the bins already shown slide to their new places (seconds, game time).
        public void Arrive(IEnumerable<BinView> all, IReadOnlyCollection<BinView> arriving, float seconds)
        {
            Stop();
            var before = new Dictionary<RectTransform, Vector2>();
            foreach (var bin in all)
                if (bin.gameObject.activeSelf) before[(RectTransform)bin.transform] = ((RectTransform)bin.transform).anchoredPosition;

            foreach (var bin in arriving) bin.SetVisible(true);
            Rebuild();
            if (UiTween.Reduced || seconds <= 0f) return;

            layout.enabled = false;
            foreach (var bin in all)
            {
                if (!bin.gameObject.activeSelf) continue;
                var rect = (RectTransform)bin.transform;
                var target = rect.anchoredPosition;
                if (before.TryGetValue(rect, out var from))
                {
                    rect.anchoredPosition = from;
                    running.Add(Tween.UIAnchoredPosition(rect, target, seconds, Ease.OutCubic));
                }
                else
                {
                    rect.anchoredPosition = target + new Vector2(0f, -riseFrom);
                    rect.localScale = Vector3.one * 0.4f;
                    running.Add(Tween.UIAnchoredPosition(rect, target, seconds, Ease.OutBack));
                    running.Add(Tween.Scale(rect, 1f, seconds, Ease.OutBack));
                }
            }
            done = Sequence.Create().ChainDelay(seconds).ChainCallback(() => layout.enabled = true);
        }

        // Ends any motion at once, with every bin in its place and the layout back on.
        void Stop()
        {
            foreach (var tween in running) if (tween.isAlive) tween.Complete();
            running.Clear();
            if (done.isAlive) done.Stop();
            if (layout != null) layout.enabled = true;
        }

        void Rebuild()
        {
            if (layout == null) return;
            layout.enabled = true;
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)layout.transform);
        }

        void OnDisable() => Stop();
    }
}

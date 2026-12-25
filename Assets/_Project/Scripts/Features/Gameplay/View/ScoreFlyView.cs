using System.Collections;
using Recreo.Common;
using Recreo.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// Editor-first pool of comic-ink stars that arc from a bin into the HUD Score chip on every correct sort,
    /// giving the Score chip a crisp scale punch on impact (skipped when Reduce animations is on).
    public class ScoreFlyView : MonoBehaviour
    {
        static ScoreFlyView active;

        [Tooltip("The HUD score chip (ScoreLabelChip) that the flying stars land on and punch.")]
        [SerializeField] RectTransform target;
        [Tooltip("Optional score text sibling (ScoreLabel) punched in sync with the score chip.")]
        [SerializeField] RectTransform targetLabel;
        [Tooltip("Pre-built pool of star Images saved as children in Edit Mode (no runtime Instantiate).")]
        [SerializeField] Image[] pool;
        [SerializeField, Min(0.15f)] float flySeconds = 0.48f;
        [SerializeField, Min(0f)] float staggerSeconds = 0.045f;
        [SerializeField, Min(1f)] float punchScale = 1.12f;

        RectTransform layer;
        int nextIndex;
        Coroutine punch;
        Vector3 targetBaseScale = Vector3.one;
        Vector3 labelBaseScale = Vector3.one;

        void Awake()
        {
            layer = (RectTransform)transform;
            if (target != null) targetBaseScale = target.localScale;
            if (targetLabel != null) labelBaseScale = targetLabel.localScale;
            if (pool != null)
                foreach (var img in pool)
                    if (img != null) img.gameObject.SetActive(false);
        }

        void OnEnable() => active = this;

        void OnDisable()
        {
            if (active == this) active = null;
        }

        /// Launches a small burst of stars from a bin's RectTransform toward the Score chip.
        public static void PlayFrom(RectTransform from, BinFeedback kind)
        {
            if (active == null || from == null || UiTween.Reduced || !active.isActiveAndEnabled) return;
            var count = kind == BinFeedback.Golden ? 6 : kind == BinFeedback.Bonus ? 5 : 3;
            active.Launch(from, count, kind == BinFeedback.Golden);
        }

        public void Launch(RectTransform from, int count, bool golden)
        {
            if (target == null || pool == null || pool.Length == 0 || layer == null) return;
            var start = LocalPos(from);
            var end = LocalPos(target);
            var punched = false;
            var n = Mathf.Min(count, pool.Length);
            for (var i = 0; i < n; i++)
            {
                var img = pool[nextIndex % pool.Length];
                nextIndex++;
                if (img == null) continue;
                var fan = (i - (n - 1) * 0.5f) * 34f;
                var arc = new Vector2(fan * 1.4f, 110f + Mathf.Abs(fan) * 0.5f);
                var delay = i * staggerSeconds;
                var doPunch = !punched;
                punched = true;
                StartCoroutine(FlyToken(img, start + new Vector2(fan * 0.4f, 40f), end, arc, delay, golden ? 1.15f : 0.92f, doPunch));
            }
        }

        Vector2 LocalPos(RectTransform rt)
        {
            var world = rt.TransformPoint(rt.rect.center);
            return layer.InverseTransformPoint(world);
        }

        IEnumerator FlyToken(Image img, Vector2 start, Vector2 end, Vector2 arcLift, float delay, float baseScale, bool doPunch)
        {
            var rt = img.rectTransform;
            if (delay > 0f) yield return new WaitForSeconds(delay);
            img.gameObject.SetActive(true);
            var c = img.color;
            c.a = 1f;
            img.color = c;
            rt.anchoredPosition = start;
            rt.localScale = Vector3.zero;

            var ctrl = Vector2.Lerp(start, end, 0.38f) + arcLift;
            var spin = (Random.value > 0.5f ? 1f : -1f) * Random.Range(140f, 260f);

            for (var t = 0f; t < flySeconds; t += Time.deltaTime)
            {
                var k = Mathf.Clamp01(t / flySeconds);
                var e = k < 0.5f ? 4f * k * k * k : 1f - Mathf.Pow(-2f * k + 2f, 3f) * 0.5f;
                var inv = 1f - e;
                rt.anchoredPosition = inv * inv * start + 2f * inv * e * ctrl + e * e * end;
                var pop = k < 0.2f ? Mathf.Lerp(0.2f, 1.15f, k / 0.2f)
                    : k > 0.82f ? Mathf.Lerp(1f, 0.35f, (k - 0.82f) / 0.18f)
                    : 1f;
                rt.localScale = Vector3.one * (baseScale * pop);
                rt.localEulerAngles = new Vector3(0f, 0f, spin * k);
                yield return null;
            }

            img.gameObject.SetActive(false);
            if (doPunch && target != null)
            {
                if (punch != null) StopCoroutine(punch);
                punch = StartCoroutine(PunchTarget());
            }
        }

        IEnumerator PunchTarget()
        {
            yield return UiTween.Run(0.16f, false, Ease.Linear, k =>
            {
                var s = 1f + Mathf.Sin(k * Mathf.PI) * (punchScale - 1f);
                target.localScale = targetBaseScale * s;
                if (targetLabel != null) targetLabel.localScale = labelBaseScale * s;
            });
            target.localScale = targetBaseScale;
            if (targetLabel != null) targetLabel.localScale = labelBaseScale;
            punch = null;
        }
    }
}

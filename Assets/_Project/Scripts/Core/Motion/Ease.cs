using UnityEngine;

namespace Recreo.Core
{
    /// Easing curves for animations. Each takes the linear progress of an animation (0 at the start, 1 at the end)
    /// and returns a curved progress, so motion starts quickly and settles gently instead of moving at one speed.
    /// Pure functions, shared by UiTween and the scene fade.
    public static class Ease
    {
        public static float Linear(float x) => x;

        /// Fast start, gentle stop.
        public static float OutQuad(float x) => 1f - (1f - x) * (1f - x);

        /// Like OutQuad, a little snappier.
        public static float OutCubic(float x)
        {
            var k = 1f - x;
            return 1f - k * k * k;
        }

        /// Slow start, fast finish: for things leaving the screen.
        public static float InCubic(float x) => x * x * x;

        /// Overshoots the end a little (about 10 %), then settles back: a springy "pop".
        public static float OutBack(float x)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
        }
    }
}

using Recreo.Core;
using Recreo.Data;
using UnityEngine;

namespace Recreo.Common
{
    /// D69: the timing of a menu screen's entrance after a camera move (MenuCameraMoves): each element starts a little
    /// after the one above it (the stagger) and takes the same time to come in. Plain maths, so it can be tested.
    public static class MenuEntrance
    {
        /// The longest a single frame may move the entrance on, in seconds: a slow frame (the first frames after a
        /// scene opens can take 0.4 s in the Editor) then slows the animation down instead of skipping it.
        public const float MaxStep = 1f / 30f;

        /// How far element `index` (0 = the top one) is into its entrance at time t, from 0 (not started) to 1 (in
        /// place), before the curve.
        public static float Progress(float t, int index, float seconds, float stagger) =>
            Mathf.Clamp01((t - index * stagger) / Mathf.Max(0.01f, seconds));

        /// How long the whole entrance takes for `count` elements.
        public static float Total(int count, float seconds, float stagger) => seconds + stagger * Mathf.Max(0, count - 1);

        /// The chosen curve applied to a progress value (0 to 1; Springy goes a little past 1 before settling).
        public static float Curve(MenuAppearEase ease, float x) => ease switch
        {
            MenuAppearEase.Gentle => Ease.OutQuad(x),
            MenuAppearEase.Springy => Ease.OutBack(x),
            _ => Ease.OutCubic(x),
        };
    }
}

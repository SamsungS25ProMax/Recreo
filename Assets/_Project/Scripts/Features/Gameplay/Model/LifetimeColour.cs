using Recreo.Data;
using UnityEngine;

namespace Recreo.Gameplay
{
    /// The colour of an item's timer outline for the share of its life it has left (D48, the developer's choice):
    /// the full colour (white) for the first half, then warming quickly as the item is about to disappear: yellow at
    /// half the time, orange at 30 %, red from 15 % until it is gone. The shares and colours live in PlayFieldConfig,
    /// so they can be tuned in the Inspector.
    public static class LifetimeColour
    {
        /// fractionLeft: time left ÷ the item's lifetime (1 = just appeared, 0 = gone).
        public static Color For(float fractionLeft, PlayFieldConfig config)
        {
            var f = Mathf.Clamp01(fractionLeft);
            if (f >= config.WhiteUntil) return config.FullColor;
            // InverseLerp gives 0 when two stops are equal, so a stop moved onto its neighbour never divides by zero.
            if (f >= config.YellowAt)
                return Color.Lerp(config.YellowColor, config.FullColor, Mathf.InverseLerp(config.YellowAt, config.WhiteUntil, f));
            if (f >= config.OrangeAt)
                return Color.Lerp(config.OrangeColor, config.YellowColor, Mathf.InverseLerp(config.OrangeAt, config.YellowAt, f));
            if (f >= config.RedAt)
                return Color.Lerp(config.RedColor, config.OrangeColor, Mathf.InverseLerp(config.RedAt, config.OrangeAt, f));
            return config.RedColor;
        }
    }
}

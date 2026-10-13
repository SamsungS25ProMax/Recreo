using System;

namespace Recreo.Gameplay
{
    /// Contamination rate (M1): the share of drops that went into a wrong bin. In real recycling, one wrong
    /// item can spoil a whole load, so the results screen shows this next to the score.
    public static class Contamination
    {
        /// Wrong drops ÷ all drops, 0 when nothing was dropped.
        public static float Rate(int wrongDrops, int totalDrops) =>
            totalDrops <= 0 ? 0f : Math.Min(1f, (float)Math.Max(0, wrongDrops) / totalDrops);

        /// The rate as a whole percentage, rounded half away from zero.
        public static int Percent(int wrongDrops, int totalDrops) =>
            (int)Math.Round(Rate(wrongDrops, totalDrops) * 100f, MidpointRounding.AwayFromZero);
    }
}

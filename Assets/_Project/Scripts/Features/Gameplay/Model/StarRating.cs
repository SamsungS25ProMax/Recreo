using Recreo.Data;

namespace Recreo.Gameplay
{
    public static class StarRating
    {
        public static int Calculate(float accuracy, ScoringConfig config)
        {
            if (accuracy >= config.ThreeStarAccuracy) return 3;
            if (accuracy >= config.TwoStarAccuracy) return 2;
            if (accuracy >= config.OneStarAccuracy) return 1;
            return 0;
        }
    }
}

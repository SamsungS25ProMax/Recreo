using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Gameplay
{
    /// Where a new item appears (D27): a random point inside the play area, outside the areas that must stay
    /// clear (such as the hint banner), and not too close to the items already on screen. When the screen is
    /// crowded it returns the free point farthest from the others. Plain C#, so it can be unit tested.
    public static class SpawnPositions
    {
        public static Vector2 Pick(Rect area, IReadOnlyList<Rect> blocked, IReadOnlyList<Vector2> taken,
            float minDistance, System.Random random, int tries = 40)
        {
            var best = area.center;
            var bestDistance = float.MinValue;
            for (var i = 0; i < tries; i++)
            {
                var point = new Vector2(
                    Mathf.Lerp(area.xMin, area.xMax, (float)random.NextDouble()),
                    Mathf.Lerp(area.yMin, area.yMax, (float)random.NextDouble()));
                if (IsBlocked(blocked, point)) continue;

                var nearest = NearestDistance(taken, point);
                if (nearest >= minDistance) return point;
                if (nearest > bestDistance)
                {
                    bestDistance = nearest;
                    best = point;
                }
            }
            return best;
        }

        static bool IsBlocked(IReadOnlyList<Rect> blocked, Vector2 point)
        {
            for (var i = 0; i < blocked.Count; i++)
                if (blocked[i].Contains(point)) return true;
            return false;
        }

        static float NearestDistance(IReadOnlyList<Vector2> taken, Vector2 point)
        {
            var nearest = float.MaxValue;
            for (var i = 0; i < taken.Count; i++) nearest = Mathf.Min(nearest, Vector2.Distance(taken[i], point));
            return nearest;
        }
    }
}

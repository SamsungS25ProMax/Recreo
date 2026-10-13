using UnityEngine;

namespace Recreo.Data
{
    [CreateAssetMenu(menuName = "Recreo/Config/Scoring", fileName = "ScoringConfig")]
    public class ScoringConfig : ScriptableObject
    {
        [Tooltip("Points for a correct sort on attempt 1, 2, 3... The last value is used for every later attempt.")]
        [SerializeField] int[] pointsByAttempt = { 10, 5, 2 };

        [Header("Stars (first-try accuracy)")]
        [SerializeField, Range(0f, 1f)] float threeStarAccuracy = 0.9f;
        [SerializeField, Range(0f, 1f)] float twoStarAccuracy = 0.7f;
        [SerializeField, Range(0f, 1f)] float oneStarAccuracy = 0.5f;

        [Header("Timer")]
        [Tooltip("Bonus points per full second left when the level ends. No bonus once time has run out.")]
        [SerializeField, Min(0)] int timeBonusPerSecond = 1;

        public int TimeBonusPerSecond => timeBonusPerSecond;
        public float ThreeStarAccuracy => threeStarAccuracy;
        public float TwoStarAccuracy => twoStarAccuracy;
        public float OneStarAccuracy => oneStarAccuracy;

        /// attempt is 1-based: 1 = first try.
        public int PointsForAttempt(int attempt)
        {
            if (pointsByAttempt == null || pointsByAttempt.Length == 0) return 0;

            var index = Mathf.Clamp(attempt - 1, 0, pointsByAttempt.Length - 1);
            return pointsByAttempt[index];
        }
    }
}

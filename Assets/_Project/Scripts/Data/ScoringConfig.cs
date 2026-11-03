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

        [Header("Skill check reward in the levels (D56)")]
        [Tooltip("The points multiplier for 0, 1, 2, 3, 4, 5 hits (one value per number of hits; more hits than values use the last one). 1 = no reward.")]
        [SerializeField] float[] skillMultipliers = { 1f, 1.2f, 1.4f, 1.6f, 1.8f, 2f };
        [Tooltip("How many of the next sorts that earn points are multiplied.")]
        [SerializeField, Min(0)] int skillMultiplierSorts = 5;

        [Header("Mystery item (D52)")]
        [Tooltip("Mystery items appear from this level on (Level 1 is the warm-up).")]
        [SerializeField, Min(1)] int mysteryFromLevel = 2;
        [Tooltip("A new item has a 1-in-this chance of being a mystery item (never two at once). 0 = never.")]
        [SerializeField, Min(0)] int mysteryOneIn = 8;
        [Tooltip("Extra points for a mystery item sorted right on the first try.")]
        [SerializeField, Min(0)] int mysteryBonusPoints = 5;

        [Header("Rescue (D54)")]
        [Tooltip("A rescued item sorted right earns this share of its points (0.5 = half), and never counts as a first try.")]
        [SerializeField, Range(0f, 1f)] float rescuePointsFactor = 0.5f;

        public int TimeBonusPerSecond => timeBonusPerSecond;
        public System.Collections.Generic.IReadOnlyList<float> SkillMultipliers => skillMultipliers;
        public int SkillMultiplierSorts => skillMultiplierSorts;
        public int MysteryFromLevel => mysteryFromLevel;
        public int MysteryOneIn => mysteryOneIn;
        public int MysteryBonusPoints => mysteryBonusPoints;
        public float RescuePointsFactor => rescuePointsFactor;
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

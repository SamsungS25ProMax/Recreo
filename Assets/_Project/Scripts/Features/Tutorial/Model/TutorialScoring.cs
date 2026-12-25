using System;
using Recreo.Data;
using Recreo.Gameplay;

namespace Recreo.Tutorial
{
    /// The tutorial's sorting rules (D81): the same points as a level (ScoringConfig: +10 / +5 / +2 by attempt, half for
    /// a rescued item, the mystery bonus, the skill check multiplier; LevelModel.Sort), but the run never ends by itself
    /// and the guide shows on the first mistake. The score is shown on the HUD and never saved (no personal best, no
    /// leaderboard, no rank title). Plain C#, unit tested.
    public class TutorialScoring
    {
        readonly ScoringConfig scoring;
        readonly ScoreModel score;

        public TutorialScoring(ScoringConfig scoring, ScoreModel score)
        {
            this.scoring = scoring ?? throw new ArgumentNullException(nameof(scoring));
            this.score = score ?? throw new ArgumentNullException(nameof(score));
        }

        /// The skill check's reward (D56) for the next few sorts.
        public SkillMultiplier Multiplier { get; } = new();

        /// rush: the final rush lesson's double points (D119).
        /// A drop of item into the chosen bin. A wrong drop counts a mistake on the item and always asks for the guide.
        public SortResult Sort(FieldItem item, WasteCategory chosen, bool rush = false)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            var attempt = item.WrongAttempts + 1;
            if (chosen != item.Data.Category)
            {
                item.WrongAttempts++;
                return SortResult.ForWrong(item.Data, attempt, true);
            }

            var firstTry = attempt == 1 && !item.Rescued;
            var points = scoring.PointsForAttempt(attempt);
            if (item.Rescued)
                points = (int)Math.Round(points * scoring.RescuePointsFactor, MidpointRounding.AwayFromZero);
            var mystery = firstTry && item.IsMystery;
            if (mystery) points += scoring.MysteryBonusPoints;
            if (rush) points *= LevelModel.RushPoints;
            points = Multiplier.Apply(points, out var used);
            score.Add(points);
            return SortResult.ForCorrect(item.Data, item.Rescued ? Math.Max(2, attempt) : attempt, points, mystery, used);
        }

        /// The skill check's hits give the multiplier (as in a level). Returns it (1 when none).
        public float ApplySkillReward(int hits)
        {
            Multiplier.Set(SkillMultiplier.For(scoring.SkillMultipliers, hits), scoring.SkillMultiplierSorts);
            return Multiplier.Value;
        }

        /// D89: a cleaned contaminated bin's batch is lost: its points come off (never below 0), as in a level.
        public void Forfeit(int points)
        {
            var taken = Math.Min(Math.Max(0, points), Math.Max(0, score.Value));
            if (taken > 0) score.Add(-taken);
        }

        /// Back to 0 points and no multiplier (a restart).
        public void Reset()
        {
            score.Reset();
            Multiplier.Clear();
        }
    }
}

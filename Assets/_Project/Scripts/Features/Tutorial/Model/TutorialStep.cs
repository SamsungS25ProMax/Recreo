using System;
using Recreo.Data;

namespace Recreo.Tutorial
{
    /// The rules of one lesson's goal, without Unity: what must happen, how often, whether the field must be cleared
    /// too, and how many restarts are allowed before the tutorial moves on anyway.
    public readonly struct TutorialStep
    {
        public readonly TutorialGoal Goal;
        public readonly int Count;
        public readonly bool ClearField;
        public readonly int MaxTries;

        public TutorialStep(TutorialGoal goal, int count = 1, bool clearField = false, int maxTries = 0)
        {
            Goal = goal;
            Count = Math.Max(1, count);
            ClearField = clearField;
            MaxTries = Math.Max(0, maxTries);
        }

        public static TutorialStep From(TutorialLesson lesson) =>
            new(lesson.Goal, lesson.GoalCount, lesson.ClearField, lesson.MaxTries);
    }
}

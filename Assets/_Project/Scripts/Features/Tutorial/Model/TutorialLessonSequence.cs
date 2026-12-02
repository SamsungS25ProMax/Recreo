using System;
using System.Collections.Generic;
using Recreo.Data;

namespace Recreo.Tutorial
{
    /// The tutorial's progress through its lessons (D81). Plain C#, so the rules are unit tested; TutorialController
    /// reports what the player does and asks what happens next. A lesson is done when its goal has happened Count
    /// times and, with ClearField, none of its items is left on the field. A lesson whose items are all gone before the
    /// goal starts again (Retry), at most MaxTries times; after that it is passed, so no player gets stuck.
    public class TutorialLessonSequence
    {
        readonly IReadOnlyList<TutorialStep> steps;
        int progress;
        int tries;

        public TutorialLessonSequence(IReadOnlyList<TutorialStep> steps)
        {
            this.steps = steps ?? throw new ArgumentNullException(nameof(steps));
        }

        /// The current lesson (0-based). Equal to Count once the tutorial is finished.
        public int Index { get; private set; }
        public int Count => steps.Count;
        public bool IsFinished => Index >= steps.Count;
        public TutorialStep Current => IsFinished ? default : steps[Index];
        /// The current lesson's goal has happened often enough.
        public bool GoalMet => !IsFinished && progress >= Current.Count;
        /// Restarts of the current lesson so far.
        public int Tries => tries;

        /// Something happened. Returns true when it counted towards the current lesson's goal.
        public bool Report(TutorialGoal what)
        {
            if (IsFinished || GoalMet || what != Current.Goal) return false;
            progress++;
            return true;
        }

        /// True when the lesson can end now: its goal is met and, if it must clear the field, no lesson item is left.
        public bool CanAdvance(int lessonItemsOnField) =>
            GoalMet && (!Current.ClearField || lessonItemsOnField <= 0);

        /// The lesson's items are all gone and its goal isn't met. Returns true to show the lesson again (spawn its items
        /// again); false when it has used up its tries and should be passed instead.
        public bool Retry()
        {
            if (IsFinished) return false;
            tries++;
            return Current.MaxTries <= 0 || tries < Current.MaxTries;
        }

        /// Moves to the next lesson.
        public void Advance()
        {
            if (IsFinished) return;
            Index++;
            progress = 0;
            tries = 0;
        }

        /// Back to the first lesson (pause menu → Restart).
        public void Restart()
        {
            Index = 0;
            progress = 0;
            tries = 0;
        }
    }
}

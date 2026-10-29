namespace Recreo.Challenge
{
    /// Published when a golden item appears in a Challenge run (D40), for its sound.
    public readonly struct GoldenItemAppeared { }

    /// Published when the combo starts in a Challenge run (D40), for its sound.
    public readonly struct ComboStarted { }

    /// Published on the EventBus when a Challenge run ends (out of lives or out of time).
    public readonly struct ChallengeFinished
    {
        public readonly int Score;
        public readonly bool IsNewBest;

        public ChallengeFinished(int score, bool isNewBest)
        {
            Score = score;
            IsNewBest = isNewBest;
        }
    }
}

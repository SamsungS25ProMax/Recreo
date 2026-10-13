namespace Recreo.Challenge
{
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

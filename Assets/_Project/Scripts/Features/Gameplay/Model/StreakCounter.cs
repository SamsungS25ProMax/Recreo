namespace Recreo.Gameplay
{
    /// Counts first-try sorts in a row for the on-screen streak message (D32). Display only: it never changes
    /// the points.
    public class StreakCounter
    {
        public int Count { get; private set; }

        /// A correct sort: the streak grows on a first try and restarts otherwise. Returns the new count.
        public int Hit(bool firstTry)
        {
            Count = firstTry ? Count + 1 : 0;
            return Count;
        }

        /// A wrong drop or a missed item.
        public void Reset() => Count = 0;
    }
}

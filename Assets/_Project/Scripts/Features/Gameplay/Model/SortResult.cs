using Recreo.Data;

namespace Recreo.Gameplay
{
    /// The outcome of dropping the current item into one bin.
    public readonly struct SortResult
    {
        public readonly WasteItemData Item;
        public readonly bool Correct;
        /// 1-based: 1 = first try.
        public readonly int Attempt;
        public readonly int Points;
        /// True when a wrong sort should show the guide instead of "Try again".
        public readonly bool ShowGuide;

        SortResult(WasteItemData item, bool correct, int attempt, int points, bool showGuide)
        {
            Item = item;
            Correct = correct;
            Attempt = attempt;
            Points = points;
            ShowGuide = showGuide;
        }

        public WasteCategory CorrectCategory => Item.Category;

        public static SortResult ForCorrect(WasteItemData item, int attempt, int points) =>
            new(item, true, attempt, points, false);

        public static SortResult ForWrong(WasteItemData item, int attempt, bool showGuide) =>
            new(item, false, attempt, 0, showGuide);
    }
}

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
        /// A mystery item sorted right on the first try: its bonus is in Points (D52).
        public readonly bool MysteryBonus;
        /// The skill check's multiplier applied to Points (D56); 1 when none.
        public readonly float Multiplier;

        SortResult(WasteItemData item, bool correct, int attempt, int points, bool showGuide, bool mysteryBonus = false,
            float multiplier = 1f)
        {
            Item = item;
            Correct = correct;
            Attempt = attempt;
            Points = points;
            ShowGuide = showGuide;
            MysteryBonus = mysteryBonus;
            Multiplier = multiplier;
        }

        public WasteCategory CorrectCategory => Item.Category;

        public static SortResult ForCorrect(WasteItemData item, int attempt, int points, bool mysteryBonus = false,
            float multiplier = 1f) =>
            new(item, true, attempt, points, false, mysteryBonus, multiplier);

        public static SortResult ForWrong(WasteItemData item, int attempt, bool showGuide) =>
            new(item, false, attempt, 0, showGuide);
    }
}

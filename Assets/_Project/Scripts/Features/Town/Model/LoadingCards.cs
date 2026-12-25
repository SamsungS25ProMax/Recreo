using Recreo.Core;
using Recreo.Data;

namespace Recreo.Town
{
    /// D95 (12 Dec 2026): what each loading card says, in one place, so every way into a place shows the same card: the
    /// place's name on the paper strip, as on the town's name chips (D92), and nothing else (the cardboard plate with
    /// the level's number was removed the same day: "Just the paper UI"). Agreed with the developer: the card on the way
    /// from the town into Levels 1–3 and Challenge, from the sky island into the practice room, from the main menu's
    /// Challenge tile, back to the town, and (asked after the first look) from Play into the town and into the tutorial.
    public static class LoadingCards
    {
        /// A town spot's level: its name key from the spot (TownSpotView.NameKey), "Hentian Bas Kampus".
        public static LoadingCard Place(ILocalizationService text, string placeKey) => new(text.Get(placeKey));

        /// "Sudut Kitar Semula": Challenge, from the town's recycling corner or the main menu's Challenge tile.
        public static LoadingCard Challenge(ILocalizationService text) => new(text.Get(TextKeys.TownSpotChallenge));

        /// "Bilik Latihan": the practice room (from the sky island's door).
        public static LoadingCard Practice(ILocalizationService text) => new(text.Get(TextKeys.TutorialSetting));

        /// "Bandar": the walkable town, from Play, or back from a level, Challenge or the tutorial.
        public static LoadingCard Town(ILocalizationService text) => new(text.Get(TextKeys.LoadingTown));

        /// "Tutorial": the tutorial's sky island, from the first Play or How to Play → Play the Tutorial.
        public static LoadingCard Tutorial(ILocalizationService text) => new(text.Get(TextKeys.LoadingTutorial));
    }
}

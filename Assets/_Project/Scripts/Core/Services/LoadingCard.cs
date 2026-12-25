namespace Recreo.Core
{
    /// What the loading card says (D95, 12 Dec 2026, the beta's F3): the name of the place being entered, hand-written
    /// on the torn paper strip, as on the town's name chips ("Hentian Bas Kampus", "Bandar"). Nothing else: first a
    /// cardboard plate above it held the level's number, and the developer had it removed the same day ("Can we remove
    /// the cardbox UI in loading screen? Just the paper UI."). The caller writes it in the game's language.
    public readonly struct LoadingCard
    {
        public readonly string Name;

        public LoadingCard(string name) => Name = name ?? string.Empty;
    }

    /// The loading card's view, on the Systems overlay's fade layer (Common/LoadingCardView). An interface because
    /// SceneLoader is in Core, which can't see the UI or TextMeshPro.
    public interface ILoadingCardView
    {
        /// Writes the card, empties the bar, hides "Tap to start" and switches the card on.
        void Show(LoadingCard card);

        /// How far the bar is filled, 0–1.
        void SetProgress(float share);

        /// The bar gives way to "Tap to start"; from now on a tap (or Space / Enter) sets Tapped.
        void ShowReady();

        /// True once the player has tapped after ShowReady.
        bool Tapped { get; }

        /// Switches the card off.
        void Hide();
    }
}

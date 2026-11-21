namespace Recreo
{
    /// The only place scene names are written. They must match the scenes in Build Settings.
    public static class SceneNames
    {
        public const string MainMenu = "MainMenu";
        public const string HowToPlay = "HowToPlay";
        public const string Gameplay = "Gameplay";
        public const string Challenge = "Challenge";
        // Recycling Guide, Achievements, Leaderboard and Settings are panels of MainMenu since D70 (14 Nov 2026):
        // MenuScreens shows them (MenuScreen). Their old scenes are in Archive/2026-11-14_menu_scenes/.
    }
}

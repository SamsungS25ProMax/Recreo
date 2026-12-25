using UnityEngine;

namespace Recreo.Core
{
    /// The player's Bin names choice (D92, 10 Dec 2026): whether each play-field bin shows its name on a paper strip
    /// under its lid. On by default and saved on the device; Reset progress keeps it, like the language and Reduce
    /// animations. Read when a level sets up its bins, so a change in Settings shows from the next level.
    public static class BinNamesSetting
    {
        const string PrefsKey = "settings.binNames";

        public static bool On
        {
            get => PlayerPrefs.GetInt(PrefsKey, 1) == 1;
            set
            {
                PlayerPrefs.SetInt(PrefsKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }
    }
}

using System.Collections.Generic;
using Recreo.Common;
using UnityEngine;

namespace Recreo.Progress
{
    /// Where the personal bests are kept (D38). ResetAll comes from Settings → Reset progress.
    public interface IPersonalBestStore : IResettableProgress
    {
        IReadOnlyDictionary<int, LevelBest> All { get; }
        void Save(int levelNumber, LevelBest best);
    }

    /// All the bests in one PlayerPrefs value (works in Windows, Web and Android builds).
    public class PlayerPrefsPersonalBestStore : IPersonalBestStore
    {
        readonly string prefsKey;
        readonly Dictionary<int, LevelBest> bests;

        public PlayerPrefsPersonalBestStore(string prefsKey)
        {
            this.prefsKey = prefsKey;
            bests = PersonalBestFormat.Parse(PlayerPrefs.GetString(prefsKey, string.Empty));
        }

        public IReadOnlyDictionary<int, LevelBest> All => bests;

        public void Save(int levelNumber, LevelBest best)
        {
            bests[levelNumber] = best;
            PlayerPrefs.SetString(prefsKey, PersonalBestFormat.Write(bests));
            PlayerPrefs.Save();
        }

        public void ResetAll()
        {
            bests.Clear();
            PlayerPrefs.DeleteKey(prefsKey);
            PlayerPrefs.Save();
        }
    }
}

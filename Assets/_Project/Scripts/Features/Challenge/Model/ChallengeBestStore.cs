using Recreo.Common;
using UnityEngine;

namespace Recreo.Challenge
{
    /// The best Challenge score on this device. ResetAll comes from Settings → Reset progress.
    public interface IChallengeBestStore : IResettableProgress
    {
        int Best { get; }
        /// Saves the score if it beats the best; returns true when it does.
        bool Submit(int score);
    }

    public class PlayerPrefsChallengeBestStore : IChallengeBestStore
    {
        readonly string prefsKey;

        public PlayerPrefsChallengeBestStore(string prefsKey)
        {
            this.prefsKey = prefsKey;
            Best = PlayerPrefs.GetInt(prefsKey, 0);
        }

        public int Best { get; private set; }

        public bool Submit(int score)
        {
            if (score <= Best) return false;

            Best = score;
            PlayerPrefs.SetInt(prefsKey, score);
            PlayerPrefs.Save();
            return true;
        }

        public void ResetAll()
        {
            Best = 0;
            PlayerPrefs.DeleteKey(prefsKey);
            PlayerPrefs.Save();
        }
    }
}

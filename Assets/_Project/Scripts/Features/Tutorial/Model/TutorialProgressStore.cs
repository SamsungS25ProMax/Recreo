using Recreo.Common;
using UnityEngine;

namespace Recreo.Tutorial
{
    /// Whether this device's player has been through the tutorial (D81): Seen once it was finished or skipped, so the
    /// first Journey runs it only once; Finished only when the door was reached. Reset progress clears both.
    public interface ITutorialProgressStore : IResettableProgress
    {
        bool Seen { get; }
        bool Finished { get; }
        /// The tutorial was finished (true) or skipped (false); either way it won't open by itself again.
        void Mark(bool finished);
    }

    /// The tutorial's two flags in PlayerPrefs.
    public class PlayerPrefsTutorialProgressStore : ITutorialProgressStore
    {
        readonly string seenKey;
        readonly string finishedKey;

        public PlayerPrefsTutorialProgressStore(string seenKey, string finishedKey)
        {
            this.seenKey = seenKey;
            this.finishedKey = finishedKey;
            Seen = PlayerPrefs.GetInt(seenKey, 0) == 1;
            Finished = PlayerPrefs.GetInt(finishedKey, 0) == 1;
        }

        public bool Seen { get; private set; }
        public bool Finished { get; private set; }

        public void Mark(bool finished)
        {
            Seen = true;
            PlayerPrefs.SetInt(seenKey, 1);
            if (finished)
            {
                Finished = true;
                PlayerPrefs.SetInt(finishedKey, 1);
            }
            PlayerPrefs.Save();
        }

        public void ResetAll()
        {
            Seen = false;
            Finished = false;
            PlayerPrefs.DeleteKey(seenKey);
            PlayerPrefs.DeleteKey(finishedKey);
            PlayerPrefs.Save();
        }
    }
}

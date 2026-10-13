using Recreo.Common;

namespace Recreo.RecyclingGuide
{
    /// Which Recycling Guide cards are unlocked on this device (M2). ResetAll comes from Settings → Reset progress.
    public interface IRecyclingGuideStore : IResettableProgress
    {
        bool IsUnlocked(string itemId);
        /// Returns true only the first time a card is unlocked.
        bool Unlock(string itemId);
    }

    public class PlayerPrefsRecyclingGuideStore : IRecyclingGuideStore
    {
        readonly PlayerPrefsIdSet unlocked;

        public PlayerPrefsRecyclingGuideStore(string prefsKey) => unlocked = new PlayerPrefsIdSet(prefsKey);

        public bool IsUnlocked(string itemId) => unlocked.Contains(itemId);
        public bool Unlock(string itemId) => unlocked.Add(itemId);
        public void ResetAll() => unlocked.Clear();
    }
}

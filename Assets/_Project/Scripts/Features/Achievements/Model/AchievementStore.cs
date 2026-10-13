using Recreo.Common;

namespace Recreo.Achievements
{
    /// Which achievements are unlocked on this device. ResetAll comes from Settings → Reset progress.
    public interface IAchievementStore : IResettableProgress
    {
        bool IsUnlocked(string id);
        /// Returns true only the first time an id is unlocked.
        bool Unlock(string id);
        int UnlockedCount { get; }
    }

    public class PlayerPrefsAchievementStore : IAchievementStore
    {
        readonly PlayerPrefsIdSet unlocked;

        public PlayerPrefsAchievementStore(string prefsKey) => unlocked = new PlayerPrefsIdSet(prefsKey);

        public int UnlockedCount => unlocked.Count;
        public bool IsUnlocked(string id) => unlocked.Contains(id);
        public bool Unlock(string id) => unlocked.Add(id);
        public void ResetAll() => unlocked.Clear();
    }
}

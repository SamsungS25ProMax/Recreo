using System.Collections.Generic;
using Recreo.Common;
using UnityEngine;

namespace Recreo.Leaderboard
{
    /// Where the Challenge leaderboard is kept (D41). Not cleared by Reset progress (the developer's choice, 22 Oct:
    /// scores build up across testers on a shared laptop); Settings has its own "Clear leaderboard" button.
    public interface ILeaderboardStore
    {
        IReadOnlyList<LeaderboardEntry> Load();
        void Save(IReadOnlyList<LeaderboardEntry> entries);
        void Clear();
    }

    /// The leaderboard as JSON in one PlayerPrefs value.
    public class PlayerPrefsLeaderboardStore : ILeaderboardStore
    {
        readonly string prefsKey;

        public PlayerPrefsLeaderboardStore(string prefsKey) => this.prefsKey = prefsKey;

        public IReadOnlyList<LeaderboardEntry> Load() => LeaderboardJson.Read(PlayerPrefs.GetString(prefsKey, string.Empty));

        public void Save(IReadOnlyList<LeaderboardEntry> entries)
        {
            PlayerPrefs.SetString(prefsKey, LeaderboardJson.Write(entries));
            PlayerPrefs.Save();
        }

        public void Clear()
        {
            PlayerPrefs.DeleteKey(prefsKey);
            PlayerPrefs.Save();
        }
    }

    /// The player on this device (D41): their nickname and whether Journey has been finished here. Reset progress
    /// clears both, so the next tester on a shared laptop starts fresh.
    public interface IPlayerProfileStore : IResettableProgress
    {
        /// Empty when no nickname has been chosen.
        string Nickname { get; }
        bool JourneyFinished { get; }
        void SetNickname(string nickname);
        void MarkJourneyFinished();
    }

    public class PlayerPrefsPlayerProfileStore : IPlayerProfileStore
    {
        readonly string nicknameKey;
        readonly string journeyFinishedKey;

        public PlayerPrefsPlayerProfileStore(string nicknameKey, string journeyFinishedKey)
        {
            this.nicknameKey = nicknameKey;
            this.journeyFinishedKey = journeyFinishedKey;
            Nickname = PlayerPrefs.GetString(nicknameKey, string.Empty);
            JourneyFinished = PlayerPrefs.GetInt(journeyFinishedKey, 0) == 1;
        }

        public string Nickname { get; private set; }
        public bool JourneyFinished { get; private set; }

        public void SetNickname(string nickname)
        {
            Nickname = NicknameRules.Clean(nickname);
            PlayerPrefs.SetString(nicknameKey, Nickname);
            PlayerPrefs.Save();
        }

        public void MarkJourneyFinished()
        {
            if (JourneyFinished) return;

            JourneyFinished = true;
            PlayerPrefs.SetInt(journeyFinishedKey, 1);
            PlayerPrefs.Save();
        }

        public void ResetAll()
        {
            Nickname = string.Empty;
            JourneyFinished = false;
            PlayerPrefs.DeleteKey(nicknameKey);
            PlayerPrefs.DeleteKey(journeyFinishedKey);
            PlayerPrefs.Save();
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Common
{
    /// Something Settings → Reset progress clears: achievements, Recycling Guide cards, the Challenge best score.
    public interface IResettableProgress
    {
        void ResetAll();
    }

    /// A set of ids saved as one comma-separated PlayerPrefs value (works in Windows, Web and Android builds).
    /// Shared by the achievement and Recycling Guide stores.
    public class PlayerPrefsIdSet
    {
        readonly string prefsKey;
        readonly HashSet<string> ids;

        public PlayerPrefsIdSet(string prefsKey)
        {
            this.prefsKey = prefsKey;
            var saved = PlayerPrefs.GetString(prefsKey, string.Empty);
            ids = new HashSet<string>(saved.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
        }

        public int Count => ids.Count;

        public bool Contains(string id) => ids.Contains(id);

        /// Returns true only the first time an id is added.
        public bool Add(string id)
        {
            if (string.IsNullOrEmpty(id) || !ids.Add(id)) return false;

            PlayerPrefs.SetString(prefsKey, string.Join(",", ids));
            PlayerPrefs.Save();
            return true;
        }

        public void Clear()
        {
            ids.Clear();
            PlayerPrefs.DeleteKey(prefsKey);
            PlayerPrefs.Save();
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Core
{
    /// All visible text for one language, as key → value pairs.
    [CreateAssetMenu(menuName = "Recreo/Localization/String Table", fileName = "StringTable_")]
    public class StringTable : ScriptableObject
    {
        [Serializable]
        public class Entry
        {
            [SerializeField] string key;
            [SerializeField, TextArea] string value;

            public Entry(string key, string value)
            {
                this.key = key;
                this.value = value;
            }

            public string Key => key;
            public string Value => value;
        }

        [Tooltip("Language code, e.g. 'ms' or 'en'.")]
        [SerializeField] string languageCode;
        [SerializeField] List<Entry> entries = new();

        public string LanguageCode => languageCode;
        public IReadOnlyList<Entry> Entries => entries;

        /// Later duplicates overwrite earlier ones; the StringTable tests catch duplicates.
        public Dictionary<string, string> ToDictionary()
        {
            var map = new Dictionary<string, string>(entries.Count);
            foreach (var entry in entries)
            {
                if (!string.IsNullOrEmpty(entry.Key)) map[entry.Key] = entry.Value;
            }
            return map;
        }
    }
}

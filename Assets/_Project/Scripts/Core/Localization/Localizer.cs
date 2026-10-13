using System;
using System.Collections.Generic;

namespace Recreo.Core
{
    /// Key lookup with fallback: current language → fallback language → the key itself.
    /// Plain C# so it can be unit tested without Unity objects.
    public class Localizer
    {
        readonly Dictionary<string, IReadOnlyDictionary<string, string>> tables;
        readonly string fallbackLanguage;
        readonly HashSet<string> reportedMissing = new();

        public Localizer(Dictionary<string, IReadOnlyDictionary<string, string>> tables, string language,
            string fallbackLanguage)
        {
            this.tables = tables;
            this.fallbackLanguage = fallbackLanguage;
            Language = tables.ContainsKey(language) ? language : fallbackLanguage;
        }

        public event Action LanguageChanged;
        /// Raised once per key that is missing in every table, so it can be logged.
        public event Action<string> MissingKey;

        public string Language { get; private set; }
        public IEnumerable<string> Languages => tables.Keys;

        public bool HasLanguage(string language) => tables.ContainsKey(language);

        public void SetLanguage(string language)
        {
            if (!tables.ContainsKey(language) || language == Language) return;

            Language = language;
            LanguageChanged?.Invoke();
        }

        public bool TryGet(string key, out string value)
        {
            if (Lookup(Language, key, out value)) return true;
            return Lookup(fallbackLanguage, key, out value);
        }

        public string Get(string key)
        {
            if (TryGet(key, out var value)) return value;

            if (reportedMissing.Add(key)) MissingKey?.Invoke(key);
            return key;
        }

        public string Format(string key, params object[] args) => string.Format(Get(key), args);

        bool Lookup(string language, string key, out string value)
        {
            value = null;
            return key != null && tables.TryGetValue(language, out var table) && table.TryGetValue(key, out value)
                   && !string.IsNullOrEmpty(value);
        }
    }
}

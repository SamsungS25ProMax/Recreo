using System;
using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Core
{
    public interface ILocalizationService
    {
        string Language { get; }
        event Action LanguageChanged;
        string Get(string key);
        bool TryGet(string key, out string value);
        string Format(string key, params object[] args);
        /// Switches language, saves the choice on the device and raises LanguageChanged.
        void SetLanguage(string language);
    }

    /// Lives on the Systems prefab. Loads the saved language choice on start-up.
    [DefaultExecutionOrder(-1000)] // register before any other Awake/Start needs it
    public class LocalizationService : MonoBehaviour, ILocalizationService
    {
        [SerializeField] StringTable[] tables;
        [SerializeField] string defaultLanguage = "ms";
        [SerializeField] string fallbackLanguage = "en";
        [SerializeField] string prefsKey = "language";

        Localizer localizer;

        public event Action LanguageChanged;

        public string Language => localizer.Language;

        void Awake()
        {
            var map = new Dictionary<string, IReadOnlyDictionary<string, string>>();
            foreach (var table in tables)
            {
                if (table != null) map[table.LanguageCode] = table.ToDictionary();
            }

            localizer = new Localizer(map, PlayerPrefs.GetString(prefsKey, defaultLanguage), fallbackLanguage);
            localizer.MissingKey += key => Debug.LogWarning($"Localization: no text for key '{key}'.");
            localizer.LanguageChanged += () => LanguageChanged?.Invoke();
            Services.Register<ILocalizationService>(this);
        }

        public string Get(string key) => localizer.Get(key);
        public bool TryGet(string key, out string value) => localizer.TryGet(key, out value);
        public string Format(string key, params object[] args) => localizer.Format(key, args);

        public void SetLanguage(string language)
        {
            if (!localizer.HasLanguage(language)) return;

            PlayerPrefs.SetString(prefsKey, language);
            PlayerPrefs.Save();
            localizer.SetLanguage(language);
        }
    }
}

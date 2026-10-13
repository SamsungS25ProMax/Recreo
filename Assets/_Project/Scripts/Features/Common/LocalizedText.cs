using Recreo.Core;
using TMPro;
using UnityEngine;

namespace Recreo.Common
{
    /// Fixed label text in the current language, refreshed live when the language changes.
    /// A deliberate, documented exception to "only Installers read Services" (UNITY_ARCHITECTURE.md §13):
    /// it is a self-contained display helper with no game logic.
    [RequireComponent(typeof(TMP_Text))]
    public class LocalizedText : MonoBehaviour
    {
        [SerializeField] string key;

        TMP_Text label;
        ILocalizationService text;

        public string Key => key;

        void Awake() => label = GetComponent<TMP_Text>();

        void OnEnable()
        {
            if (!Services.TryGet(out text)) return;

            text.LanguageChanged += Refresh;
            Refresh();
        }

        void OnDisable()
        {
            if (text != null) text.LanguageChanged -= Refresh;
        }

        void Refresh() => label.text = text.Get(key);
    }
}

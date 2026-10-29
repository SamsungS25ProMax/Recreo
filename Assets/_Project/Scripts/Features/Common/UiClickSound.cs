using Recreo.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Common
{
    public readonly struct UiClicked { }

    /// Announces a click on a button, or a tick on a checkbox (Toggle), so the Audio feature can play the click cue.
    public class UiClickSound : MonoBehaviour
    {
        void Awake()
        {
            if (TryGetComponent(out Button button)) button.onClick.AddListener(Publish);
            else if (TryGetComponent(out Toggle toggle)) toggle.onValueChanged.AddListener(_ => Publish());
        }

        static void Publish() => EventBus<UiClicked>.Publish(new UiClicked());
    }
}

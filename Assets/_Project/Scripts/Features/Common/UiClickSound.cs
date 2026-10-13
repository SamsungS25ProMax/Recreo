using Recreo.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Common
{
    public readonly struct UiClicked { }

    /// Announces a button click so the Audio feature can play the click cue.
    [RequireComponent(typeof(Button))]
    public class UiClickSound : MonoBehaviour
    {
        void Awake() => GetComponent<Button>().onClick.AddListener(() => EventBus<UiClicked>.Publish(new UiClicked()));
    }
}

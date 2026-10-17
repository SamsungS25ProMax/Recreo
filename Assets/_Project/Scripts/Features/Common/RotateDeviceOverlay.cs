using UnityEngine;

namespace Recreo.Common
{
    /// Asks the player to turn a phone or tablet to landscape. The game is designed for 1920×1080,
    /// so in portrait everything would be too small to read (for example the web build on a phone).
    public class RotateDeviceOverlay : MonoBehaviour
    {
        [SerializeField] GameObject panel;

        bool? lastPortrait;

        void Update()
        {
            var portrait = Screen.height > Screen.width;
            if (portrait == lastPortrait) return;

            lastPortrait = portrait;
            panel.SetActive(portrait);
        }
    }
}

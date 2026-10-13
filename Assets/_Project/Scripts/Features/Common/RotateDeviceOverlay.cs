using UnityEngine;

namespace Recreo.Common
{
    /// Asks the player to turn a phone or tablet to landscape. The game is designed for 1920×1080,
    /// so in portrait everything would be too small to read (web build on mobile, §9 of the update).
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

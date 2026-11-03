using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// The skill check's ring (D56), in the skill check overlay: a dark track, a green zone and a needle that sweeps
    /// clockwise from 12 o'clock. It only draws what it is told (SkillCheckController runs the check).
    public class SkillRingView : MonoBehaviour
    {
        [Tooltip("The green zone: a ring image set to Filled, Radial 360, origin Top, clockwise.")]
        [SerializeField] Image zone;
        [Tooltip("The needle, pivoted at the ring's centre (pivot 0.5, 0).")]
        [SerializeField] RectTransform needle;

        public void Show(float zoneStartDegrees, float zoneDegrees)
        {
            gameObject.SetActive(true);
            zone.fillAmount = Mathf.Clamp01(zoneDegrees / 360f);
            // A UI rotation is anticlockwise for positive angles, so the zone and the needle turn by minus degrees.
            zone.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -zoneStartDegrees);
        }

        public void SetNeedle(float degrees) => needle.localRotation = Quaternion.Euler(0f, 0f, -degrees);

        public void Hide() => gameObject.SetActive(false);
    }
}

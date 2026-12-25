using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// The skill check's ring (D56), in the skill check overlay: a dark track, a green zone and a needle that sweeps
    /// clockwise from 12 o'clock. It only draws what it is told (SkillCheckController runs the check). Since D94 its
    /// zone can flash (Flash) during a round's heads-up; a colour blink, no motion, so it also plays with Reduce
    /// animations on. The flash runs on real time, since the game is paused during a check.
    public class SkillRingView : MonoBehaviour
    {
        [Tooltip("The green zone: a ring image set to Filled, Radial 360, origin Top, clockwise.")]
        [SerializeField] Image zone;
        [Tooltip("The needle, pivoted at the ring's centre (pivot 0.5, 0).")]
        [SerializeField] RectTransform needle;
        [Tooltip("D94: the colour the zone blinks to during a round's heads-up (chalk yellow).")]
        [SerializeField] Color flashColor = new(1f, 0.93f, 0.55f);
        [Tooltip("D94: how many blinks fit in one heads-up.")]
        [SerializeField, Range(1, 4)] int flashBlinks = 1;

        Color zoneColor;
        bool zoneColorRead;
        float flashTotal;
        float flashLeft;

        void Update()
        {
            if (flashLeft <= 0f) return;

            flashLeft -= Time.unscaledDeltaTime;
            if (flashLeft <= 0f)
            {
                zone.color = zoneColor;
                return;
            }
            // Each blink goes from the zone's colour to the flash colour and back (a sine hump).
            var t = 1f - flashLeft / flashTotal;
            var hump = Mathf.Abs(Mathf.Sin(t * flashBlinks * Mathf.PI));
            zone.color = Color.Lerp(zoneColor, flashColor, hump);
        }

        void OnDisable() => StopFlash();

        /// D94: blinks the zone for seconds (real time); a new round's Show stops a flash still running.
        public void Flash(float seconds)
        {
            if (zone == null || seconds <= 0f) return;

            ReadZoneColor();
            flashTotal = seconds;
            flashLeft = seconds;
        }

        void ReadZoneColor()
        {
            if (zoneColorRead) return;
            zoneColor = zone.color;
            zoneColorRead = true;
        }

        void StopFlash()
        {
            flashLeft = 0f;
            if (zoneColorRead && zone != null) zone.color = zoneColor;
        }

        public void Show(float zoneStartDegrees, float zoneDegrees)
        {
            StopFlash();
            gameObject.SetActive(true);
            zone.fillAmount = Mathf.Clamp01(zoneDegrees / 360f);
            // A UI rotation is anticlockwise for positive angles, so the zone and the needle turn by minus degrees.
            zone.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -zoneStartDegrees);
        }

        public void SetNeedle(float degrees) => needle.localRotation = Quaternion.Euler(0f, 0f, -degrees);

        public void Hide() => gameObject.SetActive(false);
    }
}

using UnityEngine;

namespace Recreo.Gameplay
{
    /// D110 (18 Dec 2026, Antigravity): pure math curves for Batch 2 tactile game feel — drag velocity tilt,
    /// last-2-seconds urgent item wiggle, grounded bin squash-and-stretch, and Collection Report rubber-stamp slam.
    /// Kept pure so every curve is verified by Edit Mode unit tests and cleanly bypassed when Reduce animations is on.
    public static class TactileMotion
    {
        /// Tilts a dragged item's body proportionally to horizontal pointer velocity (UI units/sec), clamped to
        /// [-maxDegrees, +maxDegrees]. Dragging right yields a gentle clockwise lean (negative Z).
        public static float DragTiltAngle(float velocityX, float sensitivity = 0.012f, float maxDegrees = 16f)
        {
            if (maxDegrees <= 0f || sensitivity <= 0f) return 0f;
            return Mathf.Clamp(-velocityX * sensitivity, -maxDegrees, maxDegrees);
        }

        /// Rhythmic shiver angle (degrees) for an item about to vanish in its final warning seconds.
        public static float UrgentWiggleAngle(float phaseSeconds, float amplitudeDegrees = 5.5f, float frequencyHz = 5.5f)
        {
            if (amplitudeDegrees <= 0f || frequencyHz <= 0f) return 0f;
            return Mathf.Sin(phaseSeconds * Mathf.PI * 2f * frequencyHz) * amplitudeDegrees;
        }

        /// Subtle scale pulse paired with UrgentWiggleAngle so expiring items catch peripheral vision cleanly.
        public static float UrgentPulseScale(float phaseSeconds, float boost = 0.035f, float frequencyHz = 5.5f)
        {
            if (boost <= 0f || frequencyHz <= 0f) return 1f;
            return 1f + boost * Mathf.Abs(Mathf.Sin(phaseSeconds * Mathf.PI * 2f * frequencyHz));
        }

        /// Grounded squash-and-stretch scale over progress [0, 1] when a bin catches a sorted item:
        /// 0.00–0.25 squash wide & low, 0.25–0.60 stretch tall & narrow, 0.60–1.00 settle cleanly to (1, 1).
        public static Vector2 SquashScale(float progress, float strength = 1f)
        {
            var t = Mathf.Clamp01(progress);
            var s = Mathf.Max(0f, strength);
            if (t <= 0f || t >= 1f || s <= 0f) return Vector2.one;

            var squash = new Vector2(1f + 0.14f * s, 1f - 0.12f * s);
            var stretch = new Vector2(1f - 0.06f * s, 1f + 0.12f * s);

            if (t < 0.25f)
            {
                var k = t / 0.25f;
                var ease = 1f - (1f - k) * (1f - k);
                return Vector2.Lerp(Vector2.one, squash, ease);
            }
            if (t < 0.60f)
            {
                var k = (t - 0.25f) / 0.35f;
                var ease = k * k * (3f - 2f * k);
                return Vector2.Lerp(squash, stretch, ease);
            }
            {
                var k = (t - 0.60f) / 0.40f;
                var ease = 1f - (1f - k) * (1f - k);
                return Vector2.Lerp(stretch, Vector2.one, ease);
            }
        }

        /// Rubber-stamp slam for the Results Collection Report column over progress [0, 1]:
        /// drops heavily from slightly enlarged + tilted (0..0.65) to a brief compressed impact, then rebounds to rest.
        public static void StampSlam(float progress, out float scale, out float tiltDegrees, out float alpha)
        {
            var t = Mathf.Clamp01(progress);
            if (t >= 1f)
            {
                scale = 1f;
                tiltDegrees = 0f;
                alpha = 1f;
                return;
            }
            if (t <= 0f)
            {
                scale = 1.24f;
                tiltDegrees = -4.5f;
                alpha = 0f;
                return;
            }

            alpha = Mathf.Clamp01(t / 0.35f);
            if (t < 0.65f)
            {
                var k = t / 0.65f;
                var impact = k * k * k; // heavy acceleration down onto the desk
                scale = Mathf.Lerp(1.24f, 0.96f, impact);
                tiltDegrees = Mathf.Lerp(-4.5f, 0.7f, impact);
            }
            else
            {
                var k = (t - 0.65f) / 0.35f;
                var settle = 1f - (1f - k) * (1f - k);
                scale = Mathf.Lerp(0.96f, 1f, settle);
                tiltDegrees = Mathf.Lerp(0.7f, 0f, settle);
            }
        }
    }
}

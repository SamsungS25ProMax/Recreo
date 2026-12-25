using NUnit.Framework;
using Recreo.Gameplay;
using UnityEngine;

namespace Recreo.Tests
{
    /// D110 (18 Dec 2026, Antigravity): verifies the pure math curves for Batch 2 tactile game feel —
    /// drag velocity tilt, urgent item wiggle/pulse, grounded bin squash-and-stretch, and Collection Report stamp slam.
    public class TactileMotionTests
    {
        [Test]
        public void DragTilt_TiltsOppositeToHorizontalVelocity_AndClamps()
        {
            Assert.AreEqual(0f, TactileMotion.DragTiltAngle(0f), 1e-4f);
            Assert.Less(TactileMotion.DragTiltAngle(500f), 0f, "dragging right leans clockwise (negative Z)");
            Assert.Greater(TactileMotion.DragTiltAngle(-500f), 0f, "dragging left leans counter-clockwise (positive Z)");
            Assert.AreEqual(-16f, TactileMotion.DragTiltAngle(50000f, 0.012f, 16f), 1e-4f);
            Assert.AreEqual(16f, TactileMotion.DragTiltAngle(-50000f, 0.012f, 16f), 1e-4f);
        }

        [Test]
        public void UrgentWiggle_OscillatesSymmetricallyWithinAmplitude_AndPulsesScaleAboveOne()
        {
            var period = 1f / 5.5f;
            var peakPos = TactileMotion.UrgentWiggleAngle(period * 0.25f, 5.5f, 5.5f);
            var peakNeg = TactileMotion.UrgentWiggleAngle(period * 0.75f, 5.5f, 5.5f);
            Assert.AreEqual(5.5f, peakPos, 1e-3f);
            Assert.AreEqual(-5.5f, peakNeg, 1e-3f);

            Assert.AreEqual(1f, TactileMotion.UrgentPulseScale(0f, 0.035f, 5.5f), 1e-4f);
            Assert.AreEqual(1.035f, TactileMotion.UrgentPulseScale(period * 0.25f, 0.035f, 5.5f), 1e-3f);
        }

        [Test]
        public void SquashScale_SquashesWideThenStretchesTall_AndStartsAndEndsAtOne()
        {
            Assert.AreEqual(Vector2.one, TactileMotion.SquashScale(0f));
            Assert.AreEqual(Vector2.one, TactileMotion.SquashScale(1f));

            var squashed = TactileMotion.SquashScale(0.25f, 1f);
            Assert.Greater(squashed.x, 1.1f, "wide on catch");
            Assert.Less(squashed.y, 0.9f, "short on catch");

            var stretched = TactileMotion.SquashScale(0.60f, 1f);
            Assert.Less(stretched.x, 0.98f, "narrow on rebound stretch");
            Assert.Greater(stretched.y, 1.08f, "tall on rebound stretch");
        }

        [Test]
        public void StampSlam_StartsEnlargedTiltedHidden_CompressesOnImpact_AndSettlesAtRest()
        {
            TactileMotion.StampSlam(0f, out var s0, out var t0, out var a0);
            Assert.Greater(s0, 1.15f);
            Assert.Less(t0, -3f);
            Assert.AreEqual(0f, a0, 1e-4f);

            TactileMotion.StampSlam(0.65f, out var sHit, out var tHit, out var aHit);
            Assert.Less(sHit, 1f, "brief compression on impact");
            Assert.Greater(tHit, 0f, "tiny overshoot tilt on impact");
            Assert.AreEqual(1f, aHit, 1e-4f);

            TactileMotion.StampSlam(1f, out var sEnd, out var tEnd, out var aEnd);
            Assert.AreEqual(1f, sEnd, 1e-4f);
            Assert.AreEqual(0f, tEnd, 1e-4f);
            Assert.AreEqual(1f, aEnd, 1e-4f);
        }
    }
}

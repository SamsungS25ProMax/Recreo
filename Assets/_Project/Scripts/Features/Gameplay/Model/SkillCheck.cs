using System;

namespace Recreo.Gameplay
{
    /// One round of the skill check (D56), after Dead by Daylight's: a needle sweeps round a ring from 12 o'clock and
    /// a green zone sits somewhere on it; a press while the needle is inside the zone is a hit. Plain C#, so the timing
    /// rule is tested: SkillCheckSeries runs the rounds and SkillCheckPanelView's ring draws them. (Until 31 Oct it was
    /// the Perfect drop on the bins, D51, replaced by D56.)
    public class SkillCheck
    {
        readonly Func<float> roll;
        float sweepSeconds = 1f;

        /// roll: a random number from 0 to 1, used to place the zone (the tests pass a fixed one).
        public SkillCheck(Func<float> roll) => this.roll = roll;

        public bool Active { get; private set; }
        /// Where the needle is, in degrees clockwise from 12 o'clock (0 to 360).
        public float NeedleDegrees { get; private set; }
        /// Where the green zone starts, in degrees clockwise from 12 o'clock.
        public float ZoneStartDegrees { get; private set; }
        /// How wide the green zone is, in degrees.
        public float ZoneDegrees { get; private set; }

        /// A new check: the needle back at 12 o'clock, one turn every sweepSeconds, and a new zone zoneDegrees wide
        /// that starts somewhere between zoneMinStart and zoneMaxStart (so it is never right where the needle starts).
        public void Start(float sweepSeconds, float zoneDegrees, float zoneMinStart, float zoneMaxStart)
        {
            this.sweepSeconds = Math.Max(0.05f, sweepSeconds);
            ZoneDegrees = Math.Clamp(zoneDegrees, 0f, 360f);
            var low = Math.Clamp(zoneMinStart, 0f, 360f);
            var high = Math.Clamp(Math.Max(low, zoneMaxStart), 0f, 360f);
            ZoneStartDegrees = low + (high - low) * Math.Clamp(roll(), 0f, 1f);
            NeedleDegrees = 0f;
            Active = true;
        }

        /// Moves the needle on (the series passes real time: the game is paused during a skill check).
        public void Tick(float seconds)
        {
            if (!Active) return;
            NeedleDegrees = (NeedleDegrees + 360f * seconds / sweepSeconds) % 360f;
        }

        public void Stop() => Active = false;

        /// True while the needle is inside the zone (a zone may run past 12 o'clock).
        public bool IsInZone
        {
            get
            {
                if (!Active || ZoneDegrees <= 0f) return false;
                var into = (NeedleDegrees - ZoneStartDegrees + 360f) % 360f;
                return into <= ZoneDegrees;
            }
        }
    }
}

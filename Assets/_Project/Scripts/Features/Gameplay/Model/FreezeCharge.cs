using System;

namespace Recreo.Gameplay
{
    /// The Freeze power-up's rules (D53): a run of first-try sorts in a row charges it (up to a limit), and using a
    /// charge stops every item's countdown for a few seconds. Plain C#, so the rules are tested; FreezeController runs
    /// it and the HUD shows it.
    public class FreezeCharge
    {
        readonly int streakToCharge;
        readonly int maxCharges;
        readonly float seconds;

        public FreezeCharge(int streakToCharge, int maxCharges, float seconds)
        {
            this.streakToCharge = Math.Max(1, streakToCharge);
            this.maxCharges = Math.Max(0, maxCharges);
            this.seconds = Math.Max(0f, seconds);
        }

        /// Charges ready to use.
        public int Charges { get; private set; }
        /// First-try sorts in a row towards the next charge.
        public int Run { get; private set; }
        /// Seconds of freeze left; 0 when not frozen.
        public float SecondsLeft { get; private set; }
        public bool Active => SecondsLeft > 0f;
        /// First-try sorts in a row that charge one.
        public int StreakToCharge => streakToCharge;
        /// How long a Freeze lasts.
        public float Seconds => seconds;
        /// Freeze is switched off (no charges allowed).
        public bool Off => maxCharges <= 0 || seconds <= 0f;
        /// The meter (D57): 0 to 1 towards the next charge, or 1 while one is ready.
        public float Progress => Charges > 0 ? 1f : Math.Clamp(Run / (float)streakToCharge, 0f, 1f);

        /// A judged sort or a miss: a first-try correct sort grows the run; anything else (a wrong drop, a sort after
        /// a mistake, a missed item) breaks it. Returns true when this sort charged a Freeze.
        public bool Record(bool firstTryCorrect)
        {
            if (!firstTryCorrect)
            {
                Run = 0;
                return false;
            }

            Run++;
            if (Run < streakToCharge) return false;

            Run = 0;
            if (Charges >= maxCharges) return false;
            Charges++;
            return true;
        }

        /// Gives a ready charge at once (the tutorial's Freeze lesson, D81), up to the limit. Returns true when it added one.
        public bool Grant()
        {
            if (Off || Charges >= maxCharges) return false;
            Charges++;
            Run = 0;
            return true;
        }

        /// Uses a charge, unless there is none or a freeze is already running. Returns true when it started.
        public bool Use()
        {
            if (Charges <= 0 || Active || seconds <= 0f) return false;

            Charges--;
            SecondsLeft = seconds;
            return true;
        }

        /// Game time, so pausing stops the freeze too.
        public void Tick(float deltaSeconds)
        {
            if (Active) SecondsLeft = Math.Max(0f, SecondsLeft - deltaSeconds);
        }
    }
}

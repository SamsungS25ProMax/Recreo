using UnityEngine;

namespace Recreo.Common
{
    /// How far a press-and-hold has got, from 0 to 1 (D90, 6 Dec 2026: the tutorial's hold-to-skip). Plain C#, so it is
    /// tested without a scene. While the button is held the value rises to 1 in HoldSeconds; let go early and it drains
    /// back to 0 in DrainSeconds, so a quick tap never completes it. Tick returns true once, on the frame the hold
    /// completes; it can only complete again after the button has been let go.
    public sealed class HoldProgress
    {
        bool completed;

        public HoldProgress(float holdSeconds, float drainSeconds = 0.3f)
        {
            HoldSeconds = holdSeconds;
            DrainSeconds = drainSeconds;
        }

        /// Seconds of holding from 0 to complete (at least 0.05 s).
        public float HoldSeconds { get; private set; }

        /// Seconds a full bar takes to drain back to 0 after letting go (0 = at once).
        public float DrainSeconds { get; }

        /// 0 (not held) to 1 (complete).
        public float Value { get; private set; }

        public void SetHoldSeconds(float seconds) => HoldSeconds = seconds;

        /// One frame: held = the button is pressed now. True only on the frame the hold completes.
        public bool Tick(float deltaSeconds, bool held)
        {
            if (completed)
            {
                if (held) return false;
                completed = false; // let go after completing: it can start again
                Value = 0f;
                return false;
            }
            if (held)
                Value = Mathf.Min(1f, Value + deltaSeconds / Mathf.Max(0.05f, HoldSeconds));
            else
                Value = DrainSeconds <= 0f ? 0f : Mathf.Max(0f, Value - deltaSeconds / DrainSeconds);
            if (Value < 1f) return false;
            completed = true;
            return true;
        }

        public void Reset()
        {
            Value = 0f;
            completed = false;
        }
    }
}

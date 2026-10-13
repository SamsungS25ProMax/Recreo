using System;

namespace Recreo.Gameplay
{
    /// Countdown for one level (D11). Running out of time does not end the level; it only
    /// removes the time bonus. Ticked by the TimerController; plain C# so it can be unit tested.
    public class LevelTimer
    {
        bool timeRanOutRaised;

        public LevelTimer(float limitSeconds)
        {
            LimitSeconds = Math.Max(0f, limitSeconds);
            RemainingSeconds = LimitSeconds;
        }

        /// Raised once, on the tick that reaches 0.
        public event Action TimeRanOut;

        public float LimitSeconds { get; }
        public float RemainingSeconds { get; private set; }
        public bool IsPaused { get; private set; }
        public bool IsStopped { get; private set; }
        public bool IsTimeUp => RemainingSeconds <= 0f;

        /// Full seconds left; this is what the time bonus counts.
        public int WholeSecondsLeft => (int)Math.Floor(RemainingSeconds);

        public void Tick(float deltaSeconds)
        {
            if (IsPaused || IsStopped || IsTimeUp || deltaSeconds <= 0f) return;

            RemainingSeconds = Math.Max(0f, RemainingSeconds - deltaSeconds);
            if (IsTimeUp && !timeRanOutRaised)
            {
                timeRanOutRaised = true;
                TimeRanOut?.Invoke();
            }
        }

        /// Challenge mode: extra time for a first-try sort. Ignored once time is up.
        public void AddSeconds(float seconds)
        {
            if (IsTimeUp || IsStopped || seconds <= 0f) return;

            RemainingSeconds += seconds;
        }

        public void Pause() => IsPaused = true;
        public void Resume() => IsPaused = false;

        /// Freezes the timer when the last item is sorted, so the bonus reflects that moment.
        public void Stop() => IsStopped = true;

        public int TimeBonus(int pointsPerSecond) => IsTimeUp ? 0 : WholeSecondsLeft * pointsPerSecond;

        /// Countdown display as m:ss. Rounds up, so it shows 1:00 at the start and 0:00 only when time is up.
        public static string Format(float seconds)
        {
            var whole = (int)Math.Ceiling(Math.Max(0f, seconds));
            return $"{whole / 60}:{whole % 60:00}";
        }
    }
}

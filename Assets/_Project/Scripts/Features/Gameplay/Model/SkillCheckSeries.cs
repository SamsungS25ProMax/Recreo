using System;

namespace Recreo.Gameplay
{
    /// How hard the skill check's rounds are (D56): the first round's sweep and zone, eased in a straight line to the
    /// last round's, the angles the zone may start between, the pause between rounds, and (D94) the heads-up before
    /// each round's needle moves. PlayFieldConfig holds the numbers; the controller copies them in here, so the rules
    /// don't depend on a Unity asset.
    public readonly struct SkillCheckSettings
    {
        public readonly int Rounds;
        public readonly float FirstSweepSeconds;
        public readonly float LastSweepSeconds;
        public readonly float FirstZoneDegrees;
        public readonly float LastZoneDegrees;
        public readonly float ZoneEarliestStart;
        public readonly float ZoneLatestStart;
        public readonly float GapSeconds;
        /// D94 (the beta's F2): how long each round shows its zone, with the warning sound and a flash of the ring,
        /// before the needle starts to move. 0 = no heads-up (the needle starts at once, as before D94).
        public readonly float WarnSeconds;

        public SkillCheckSettings(int rounds, float firstSweepSeconds, float lastSweepSeconds, float firstZoneDegrees,
            float lastZoneDegrees, float zoneEarliestStart, float zoneLatestStart, float gapSeconds,
            float warnSeconds = 0f)
        {
            Rounds = Math.Max(1, rounds);
            FirstSweepSeconds = firstSweepSeconds;
            LastSweepSeconds = lastSweepSeconds;
            FirstZoneDegrees = firstZoneDegrees;
            LastZoneDegrees = lastZoneDegrees;
            ZoneEarliestStart = zoneEarliestStart;
            ZoneLatestStart = zoneLatestStart;
            GapSeconds = Math.Max(0f, gapSeconds);
            WarnSeconds = Math.Max(0f, warnSeconds);
        }
    }

    /// The skill check quick-time event (D56): a run of rounds, each one turn of the needle from 12 o'clock with a
    /// green zone somewhere on the ring. A press while the needle is in the zone is a hit; a press outside it, or no
    /// press before the needle has passed it, is a miss. Every round is played, each a little faster with a smaller
    /// zone, and the hits are counted. Since D94 each round can open with a heads-up: the zone shows, RoundWarned is
    /// raised (the warning sound, the ring's flash) and the needle waits WarnSeconds before it moves; presses are
    /// ignored meanwhile. Plain C#, so the rules are tested; SkillCheckController runs it on real time (the game is
    /// paused meanwhile) and SkillCheckPanelView draws it.
    public class SkillCheckSeries
    {
        readonly SkillCheckSettings settings;
        readonly SkillCheck check;
        float travelled;
        float gapLeft;
        float warnLeft;

        /// roll: a random number from 0 to 1, used to place each round's zone (the tests pass a fixed one).
        public SkillCheckSeries(SkillCheckSettings settings, Func<float> roll)
        {
            this.settings = settings;
            check = new SkillCheck(roll);
        }

        /// The needle and the zone of the current round.
        public SkillCheck Check => check;
        public int Rounds => settings.Rounds;
        /// 0-based index of the current round.
        public int Round { get; private set; }
        public int Hits { get; private set; }
        public bool Running { get; private set; }
        /// Between two rounds (or after the last one): presses are ignored.
        public bool InGap { get; private set; }
        /// D94: a round's heads-up, before its needle moves: presses are ignored and the needle stays at 12 o'clock.
        public bool InWarning { get; private set; }
        public bool Finished { get; private set; }
        public float SweepSeconds { get; private set; }

        /// A round started: its index; read Check for the zone.
        public event Action<int> RoundStarted;
        /// D94: a round's heads-up began (raised right after RoundStarted, only when WarnSeconds is above 0): its index.
        public event Action<int> RoundWarned;
        /// A round ended: its index and whether it was a hit.
        public event Action<int, bool> RoundEnded;
        /// Every round has been played: the number of hits.
        public event Action<int> Completed;

        public void Begin()
        {
            Round = 0;
            Hits = 0;
            Finished = false;
            Running = true;
            StartRound(0);
        }

        /// Real time, so the check runs while the game is paused.
        public void Tick(float seconds)
        {
            if (!Running || seconds <= 0f) return;

            if (InGap)
            {
                gapLeft -= seconds;
                if (gapLeft > 0f) return;

                if (Round + 1 < settings.Rounds) StartRound(Round + 1);
                else Complete();
                return;
            }

            if (InWarning)
            {
                // The needle waits at 12 o'clock; the time left over when the heads-up ends isn't carried into the
                // sweep, so every round's needle starts from the same place.
                warnLeft -= seconds;
                if (warnLeft <= 0f) InWarning = false;
                return;
            }

            travelled += 360f * seconds / SweepSeconds;
            check.Tick(seconds);
            // The zone always ends before 12 o'clock, so a needle past its end has missed it.
            if (travelled > check.ZoneStartDegrees + check.ZoneDegrees) EndRound(false);
        }

        /// Space, a click or a tap. Returns false when it was ignored (between rounds, or not running).
        public bool Press()
        {
            if (!Running || InGap || InWarning) return false;

            EndRound(check.IsInZone);
            return true;
        }

        /// Stops at once without finishing (the level or run ended).
        public void Cancel()
        {
            Running = false;
            InGap = false;
            InWarning = false;
            check.Stop();
        }

        /// The sweep time and zone width of round index (0-based), eased in a straight line from the first round's
        /// values to the last's.
        public (float sweepSeconds, float zoneDegrees) Difficulty(int index)
        {
            var t = settings.Rounds > 1 ? Math.Clamp(index / (float)(settings.Rounds - 1), 0f, 1f) : 0f;
            var sweep = settings.FirstSweepSeconds + (settings.LastSweepSeconds - settings.FirstSweepSeconds) * t;
            var zone = settings.FirstZoneDegrees + (settings.LastZoneDegrees - settings.FirstZoneDegrees) * t;
            return (Math.Max(0.1f, sweep), Math.Clamp(zone, 1f, 350f));
        }

        void StartRound(int index)
        {
            Round = index;
            InGap = false;
            travelled = 0f;
            var (sweep, zone) = Difficulty(index);
            SweepSeconds = sweep;
            // The zone must end before 12 o'clock, or a needle that has gone past it couldn't be told from one that
            // hasn't reached it.
            var latest = Math.Min(settings.ZoneLatestStart, 359f - zone);
            var earliest = Math.Min(Math.Max(0f, settings.ZoneEarliestStart), latest);
            check.Start(sweep, zone, earliest, latest);
            RoundStarted?.Invoke(index);
            if (settings.WarnSeconds <= 0f) return;

            InWarning = true;
            warnLeft = settings.WarnSeconds;
            RoundWarned?.Invoke(index);
        }

        void EndRound(bool hit)
        {
            check.Stop();
            if (hit) Hits++;
            InGap = true;
            gapLeft = settings.GapSeconds;
            RoundEnded?.Invoke(Round, hit);
            if (gapLeft <= 0f && Round + 1 >= settings.Rounds) Complete();
            else if (gapLeft <= 0f) StartRound(Round + 1);
        }

        void Complete()
        {
            Running = false;
            InGap = false;
            InWarning = false;
            Finished = true;
            Completed?.Invoke(Hits);
        }
    }
}

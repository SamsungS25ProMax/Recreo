using Recreo.Data;

namespace Recreo.Gameplay
{
    /// One waste item on the screen right now (D27): which item it is, how long it has left before it
    /// disappears, and how many wrong drops it has had (for the points and the guide).
    public class FieldItem
    {
        public FieldItem(int id, WasteItemData data, float lifetimeSeconds)
        {
            Id = id;
            Data = data;
            LifetimeSeconds = lifetimeSeconds;
            TimeLeft = lifetimeSeconds;
        }

        public int Id { get; }
        public WasteItemData Data { get; }
        public float LifetimeSeconds { get; }
        public float TimeLeft { get; internal set; }
        public int WrongAttempts { get; internal set; }
        /// True while the player is dragging it. A held item can't disappear.
        public bool Held { get; internal set; }
        /// A golden item in Challenge mode (D40): the same waste item, worth more when sorted right first time.
        public bool IsGolden { get; internal set; }

        public bool IsAboutToVanish(float warningSeconds) => TimeLeft <= warningSeconds;
    }
}

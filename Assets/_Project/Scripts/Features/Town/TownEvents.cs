using UnityEngine;

namespace Recreo.Town
{
    /// The player has sat on the town's bench for more than 5 seconds (D126): unlocks the "lazy_boy" achievement.
    public readonly struct BenchRested { }

    public enum TalkMomentKind { CanTaken, CanBinned, Clapped }

    /// Something that can be heard at the end of the talk with Amy (D129): she takes her can, it falls into the bin, the
    /// player's palms meet. Published by TownAmyView.
    public readonly struct TalkMoment
    {
        public readonly TalkMomentKind Kind;
        public TalkMoment(TalkMomentKind kind) => Kind = kind;
    }

    /// A tap in the walkable town has sent the player walking (D84, 2 Dec 2026): to a point on the street, or to a
    /// spot's stand point. Published by TownController; the Audio feature plays the tap sound (AudioConfig → Town Tap).
    public readonly struct TownWalkStarted
    {
        /// Where the player is walking to, on the walking area (the NavMesh).
        public readonly Vector3 Destination;

        public TownWalkStarted(Vector3 destination) => Destination = destination;
    }
}

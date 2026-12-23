using UnityEngine;

namespace Recreo.Town
{
    /// The player has sat on the town's bench for more than 5 seconds (D126): unlocks the "lazy_boy" achievement.
    public readonly struct BenchRested { }

    /// A tap in the walkable town has sent the player walking (D84, 2 Dec 2026): to a point on the street, or to a
    /// spot's stand point. Published by TownController; the Audio feature plays the tap sound (AudioConfig → Town Tap).
    public readonly struct TownWalkStarted
    {
        /// Where the player is walking to, on the walking area (the NavMesh).
        public readonly Vector3 Destination;

        public TownWalkStarted(Vector3 destination) => Destination = destination;
    }
}

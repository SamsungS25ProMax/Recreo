using UnityEngine;

namespace Recreo.Town
{
    /// The bench in the walkable town (D126, 23 Dec 2026): a tap on it walks the player there and sits them down. This
    /// object's position is where the feet go, in front of the bench; it faces the way the player looks when seated.
    public class TownSeatView : MonoBehaviour
    {
        [Tooltip("The area round the bench that a tap hits (a trigger on the Diorama3D layer).")]
        [SerializeField] Collider tapArea;

        public bool Owns(Collider area) => area != null && area == tapArea;
    }
}

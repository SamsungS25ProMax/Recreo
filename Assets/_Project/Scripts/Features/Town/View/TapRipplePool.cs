using Recreo.Core;
using UnityEngine;

namespace Recreo.Town
{
    /// The click ripples' pool (D84, 2 Dec 2026), on Town/TapRipples. Its ripples are saved copies of the prefab
    /// `Prefabs/Town/Town_TapRipple`, kept inactive in the scene (so they can be seen and edited in Edit Mode); nothing is
    /// made at run time. Each tap that moves the player plays the next free one, so quick taps leave two or three
    /// fading ripples; when all are busy, the oldest starts again. With Reduce animations on there is no ripple at all
    /// (the developer's choice, 2 Dec 2026). The town controller calls Play; the Editor tool Recreo → Tools → Town →
    /// Build tap ripples makes the pool.
    public class TapRipplePool : MonoBehaviour
    {
        [Tooltip("The saved ripples (copies of Prefabs/Town/Town_TapRipple, children of this object, saved inactive).")]
        [SerializeField] TapRippleView[] ripples;

        /// How many ripples the pool holds.
        public int Count => ripples != null ? ripples.Length : 0;

        /// Plays a ripple at `ground`, a point on the walking area.
        public void Play(Vector3 ground)
        {
            if (MotionPreference.Reduced || ripples == null) return;
            TapRippleView free = null, oldest = null;
            foreach (var ripple in ripples)
            {
                if (ripple == null) continue;
                if (!ripple.Playing)
                {
                    free = ripple;
                    break;
                }
                if (oldest == null || ripple.StartedAt < oldest.StartedAt) oldest = ripple;
            }
            var pick = free != null ? free : oldest;
            if (pick != null) pick.Play(ground);
        }

        /// Hides every ripple at once (the town screen closing).
        public void HideAll()
        {
            if (ripples == null) return;
            foreach (var ripple in ripples)
                if (ripple != null) ripple.Hide();
        }
    }
}

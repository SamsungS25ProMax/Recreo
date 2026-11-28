using TMPro;
using UnityEngine;

namespace Recreo.Town
{
    /// One spot in the walkable town (28 Nov 2026): a litter pile with a signpost that leads into a Journey level (or
    /// Challenge at the recycling corner). While its level's goal is not reached the pile shows; once it is, the pile
    /// goes and the spot is clean (messy to clean, the developer's choice on 28 Nov 2026: recreō, "restore"). A locked spot shows a padlock on its sign. Saved in the
    /// MainMenu scene under Screen_Town/TownSpots (Recreo → Tools → Town → Build town in MainMenu).
    public class TownSpotView : MonoBehaviour
    {
        [Tooltip("The Journey level this spot opens (1-3). 0 = Challenge (the recycling corner).")]
        [SerializeField] int levelNumber = 1;
        [Tooltip("String table key of the spot's name on its sign and card, e.g. town.spot.campus.")]
        [SerializeField] string nameKey;
        [Tooltip("Where the player stands to use the spot (on the walking area, in front of the sign).")]
        [SerializeField] Transform standPoint;
        [Tooltip("Tapping this collider walks the player to the spot (a trigger on the Diorama3D layer).")]
        [SerializeField] Collider tapArea;
        [Tooltip("The litter pile: shown while the spot is dirty.")]
        [SerializeField] GameObject mess;
        [Tooltip("Optional things that appear once the spot is clean.")]
        [SerializeField] GameObject cleanExtras;
        [Tooltip("The name on the sign's board (a world-space TextMeshPro).")]
        [SerializeField] TMP_Text signLabel;
        [Tooltip("Shown on the sign while the spot is locked.")]
        [SerializeField] GameObject lockedMark;
        [Tooltip("Shown above the spot while it is open and still dirty (a small bobbing marker).")]
        [SerializeField] GameObject marker;
        [Tooltip("Plays once when the spot turns clean.")]
        [SerializeField] ParticleSystem cleanBurst;

        public int LevelNumber => levelNumber;
        public bool IsChallenge => levelNumber <= 0;
        public string NameKey => nameKey;
        public Collider TapArea => tapArea;
        public Vector3 StandPoint => standPoint != null ? standPoint.position : transform.position;
        public Vector3 Position => transform.position;

        public void Show(string displayName, SpotState state)
        {
            if (signLabel != null) signLabel.text = displayName;
            if (mess != null) mess.SetActive(!state.Cleaned);
            if (cleanExtras != null) cleanExtras.SetActive(state.Cleaned);
            if (lockedMark != null) lockedMark.SetActive(!state.Unlocked);
            if (marker != null) marker.SetActive(state.Unlocked && !state.Cleaned);
        }

        /// The clean-up moment: the pile is already hidden by Show; this plays the burst.
        public void Celebrate()
        {
            if (cleanBurst != null) cleanBurst.Play(true);
        }
    }
}

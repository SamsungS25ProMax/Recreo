using UnityEngine;

namespace Recreo.Town
{
    /// One spot in the walkable town (28 Nov 2026): a litter pile that leads into a Journey level (or Challenge at the
    /// recycling corner); its name is on a chip on the town screen (D91, 9 Dec 2026: TownSpotChipView, over its
    /// ChipAnchor; the 3D signpost with its name was removed). While its level's goal is not reached the pile shows; once it is, the pile
    /// goes and the spot is clean (messy to clean, the developer's choice on 28 Nov 2026: recreō, "restore"). Since
    /// Iteration 51 (28 Nov 2026) a spot is easier to find from the higher walking camera: a ring on the ground pulses
    /// while it is open and dirty (grey while locked) and a locked spot is taped off (the ring and tape were removed from
    /// the scene on 28 Nov, the green "!" on 22 Dec 2026). Saved in the MainMenu scene under Dioramas/Diorama_Menu/Town/Spots (Recreo → Tools → Town).
    public class TownSpotView : MonoBehaviour
    {
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [Tooltip("The Journey level this spot opens (1-3). 0 = Challenge (the recycling corner).")]
        [SerializeField] int levelNumber = 1;
        [Tooltip("String table key of the spot's name on its chip and card, e.g. town.spot.campus.")]
        [SerializeField] string nameKey;
        [Tooltip("Where the player stands to use the spot (on the walking area, in front of the sign).")]
        [SerializeField] Transform standPoint;
        [Tooltip("The litter pile's tap area: tapping it walks the player to the spot (a trigger on the Diorama3D layer, fitted round the pile by Recreo → Tools → Town → Fit spot tap areas). Switched off once the spot is clean, so a tap there walks on the street.")]
        [SerializeField] Collider tapArea;
        [Tooltip("The litter pile: shown while the spot is dirty.")]
        [SerializeField] GameObject mess;
        [Tooltip("Optional things that appear once the spot is clean.")]
        [SerializeField] GameObject cleanExtras;
        [Tooltip("D91: the spot's name chip on the town screen (TownCanvas/SpotChips). Tapping it walks the player here; TownController fills it.")]
        [SerializeField] TownSpotChipView chip;
        [Tooltip("Shown while the spot is locked (the barrier tape round it).")]
        [SerializeField] GameObject lockedMark;
        [Tooltip("Plays once when the spot turns clean.")]
        [SerializeField] ParticleSystem cleanBurst;

        [Header("Finding the spot")]
        [Tooltip("The flat ring on the ground round the spot (Mesh_SpotRing with the TOWN_SpotRing material). Hidden once the spot is clean.")]
        [SerializeField] Renderer ring;
        [Tooltip("The ring's colour while the spot is open and dirty (it pulses).")]
        [SerializeField] Color ringOpen = new(0.33f, 0.86f, 0.50f, 0.9f);
        [Tooltip("The ring's colour while the spot is locked (it stays still).")]
        [SerializeField] Color ringLocked = new(0.62f, 0.60f, 0.56f, 0.55f);
        [Tooltip("Ring pulses per second.")]
        [Range(0f, 4f)] [SerializeField] float pulseSpeed = 0.8f;

        MaterialPropertyBlock block;
        Vector3 ringHome;
        bool homesSet;
        bool pulsing;

        public int LevelNumber => levelNumber;
        public bool IsChallenge => levelNumber <= 0;
        public string NameKey => nameKey;
        public Collider TapArea => tapArea;
        /// The spot's name chip on the town screen (D91), or null.
        public TownSpotChipView Chip => chip;

        /// True when `hit` is this spot's tap area (the pile).
        public bool Owns(Collider hit) => hit != null && hit == tapArea;
        public Vector3 StandPoint => standPoint != null ? standPoint.position : transform.position;
        public Vector3 Position => transform.position;

        /// Shows the spot's state in the town.
        public void Show(SpotState state)
        {
            SetHomes();
            if (mess != null) mess.SetActive(!state.Cleaned);
            if (tapArea != null) tapArea.enabled = !state.Cleaned; // no pile, no pile to tap: the chip still leads to the spot
            if (cleanExtras != null) cleanExtras.SetActive(state.Cleaned);
            if (lockedMark != null) lockedMark.SetActive(!state.Unlocked);
            pulsing = state.Unlocked && !state.Cleaned;
            if (ring != null)
            {
                ring.gameObject.SetActive(!state.Cleaned);
                ring.transform.localScale = ringHome;
                SetRing(pulsing ? ringOpen : ringLocked);
            }
        }

        /// The clean-up moment: the pile is already hidden by Show; this plays the burst.
        public void Celebrate()
        {
            if (cleanBurst != null) cleanBurst.Play(true);
        }

        /// Hides what only the town screen uses (the ring, the tape), so the main menu's view of the town shows none of it.
        public void HideAids()
        {
            pulsing = false;
            if (ring != null) ring.gameObject.SetActive(false);
            if (lockedMark != null) lockedMark.SetActive(false);
        }

        // The town is the main menu's background, so this runs when the menu scene starts, before the town screen
        // first calls Show: the ring's saved size must be read here, not in Show.
        void Awake()
        {
            SetHomes();
            HideAids();
        }

        void Update()
        {
            var t = Time.unscaledTime;
            if (pulsing && ring != null && ring.gameObject.activeSelf)
            {
                var wave = 0.5f + 0.5f * Mathf.Sin(t * pulseSpeed * Mathf.PI * 2f);   // 0..1
                var c = ringOpen;
                c.a *= Mathf.Lerp(0.45f, 1f, wave);
                SetRing(c);
                ring.transform.localScale = ringHome * Mathf.Lerp(0.96f, 1.05f, wave);
            }
        }

        // The ring's saved size, so the pulse moves round it and never drifts.
        void SetHomes()
        {
            if (homesSet) return;
            homesSet = true;
            if (ring != null) ringHome = ring.transform.localScale;
        }

        void SetRing(Color color)
        {
            if (ring == null) return;
            if (block == null) block = new MaterialPropertyBlock();
            ring.GetPropertyBlock(block);
            block.SetColor(BaseColor, color);
            ring.SetPropertyBlock(block);
        }
    }
}

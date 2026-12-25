using PrimeTween;
using UnityEngine;

namespace Recreo.Town
{
    /// One click ripple on the ground (D84, 2 Dec 2026): where a tap sends the player, a ring grows and fades while four
    /// chevrons close in on it, in about 0.4 s (the Figma frame "Main menu extras · V", Click/Ring and Click/Chevron).
    /// The ring and chevrons are flat quads saved in the prefab `Prefabs/Town/Town_TapRipple` (URP Unlit, transparent,
    /// the textures Px_ClickRing and Px_ClickChevron): white parts are tinted by multiplying, so the ink edge stays dark.
    /// Only their size, place and alpha change at run time, through one PrimeTween value tween and a
    /// MaterialPropertyBlock (no material copies). TapRipplePool picks which saved copy plays.
    public class TapRippleView : MonoBehaviour
    {
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        // where each chevron sits around the ring, in the order of the `chevrons` slots (N, E, S, W)
        static readonly Vector3[] Directions = { Vector3.forward, Vector3.right, Vector3.back, Vector3.left };

        [Tooltip("The ring: a flat quad with the TOWN_ClickRing material.")]
        [SerializeField] Renderer ring;
        [Tooltip("The four chevrons (N, E, S, W): flat quads with the TOWN_ClickChevron material. Each is turned to point at the middle.")]
        [SerializeField] Renderer[] chevrons = new Renderer[4];

        [Header("Timing")]
        [Tooltip("Seconds from the tap until the ripple has gone.")]
        [Range(0.1f, 1.5f)] [SerializeField] float seconds = 0.4f;
        [Tooltip("When the ring starts to fade, as a share of the time (0.45 = a little before halfway).")]
        [Range(0f, 1f)] [SerializeField] float ringFadeFrom = 0.45f;
        [Tooltip("When the chevrons start to fade, as a share of the time.")]
        [Range(0f, 1f)] [SerializeField] float chevronFadeFrom = 0.6f;

        [Header("Size (metres on the ground)")]
        [Tooltip("The ring's width when it appears.")]
        [Min(0.01f)] [SerializeField] float ringStartSize = 0.3f;
        [Tooltip("The ring's width when it has faded.")]
        [Min(0.01f)] [SerializeField] float ringEndSize = 1.05f;
        [Tooltip("How far the chevrons start from the middle (outside the small ring).")]
        [Min(0f)] [SerializeField] float chevronStartRadius = 0.85f;
        [Tooltip("How far from the middle the chevrons end (inside the grown ring).")]
        [Min(0f)] [SerializeField] float chevronEndRadius = 0.25f;
        [Tooltip("The width of one chevron.")]
        [Min(0.01f)] [SerializeField] float chevronSize = 0.2f;

        [Header("Look")]
        [Tooltip("Multiplies the white parts (the ink edge stays dark). The kit green from the Figma preview, #5DBB63.")]
        [SerializeField] Color tint = new(0.365f, 0.733f, 0.388f, 1f);
        [Tooltip("Height above the walking area, in metres, so the ripple clears the paving and its grooves without flickering (the same as the dotted path).")]
        [Range(0f, 0.2f)] [SerializeField] float lift = 0.05f;

        Tween tween;
        MaterialPropertyBlock block;

        /// True while the ripple is showing.
        public bool Playing => tween.isAlive;

        /// When the ripple last started (unscaled time): the pool restarts the oldest one when all are busy.
        public float StartedAt { get; private set; } = float.NegativeInfinity;

        /// Starts the ripple at `ground` (a point on the walking area), from the beginning if it was already playing.
        public void Play(Vector3 ground)
        {
            if (tween.isAlive) tween.Stop();
            transform.SetPositionAndRotation(ground + Vector3.up * lift, Quaternion.identity);
            StartedAt = Time.unscaledTime;
            gameObject.SetActive(true);
            Apply(0f);
            // unscaled: the town is a menu screen, and a paused time scale must not freeze a ripple on the street
            tween = Tween.Custom(this, 0f, 1f, seconds, (self, t) => self.Apply(t), Ease.Linear, useUnscaledTime: true)
                .OnComplete(this, self => self.gameObject.SetActive(false));
        }

        /// Stops and hides it at once (the town screen closing).
        public void Hide()
        {
            if (tween.isAlive) tween.Stop();
            gameObject.SetActive(false);
        }

        /// Draws the ripple at `t` (0 = the tap, 1 = gone). Also used by the Editor tool for the Edit Mode preview.
        public void Apply(float t)
        {
            t = Mathf.Clamp01(t);
            if (block == null) block = new MaterialPropertyBlock();

            if (ring != null)
            {
                var grow = 1f - (1f - t) * (1f - t); // fast at first, then slowing (ease out)
                var size = Mathf.Lerp(ringStartSize, ringEndSize, grow);
                ring.transform.localScale = new Vector3(size, size, 1f);
                SetAlpha(ring, Fade(t, ringFadeFrom));
            }

            var close = t * t * (3f - 2f * t); // smooth start and end
            var radius = Mathf.Lerp(chevronStartRadius, chevronEndRadius, close);
            var appear = Mathf.Clamp01(t / 0.08f); // a quick fade-in so they don't pop
            for (var i = 0; i < chevrons.Length && i < Directions.Length; i++)
            {
                var chevron = chevrons[i];
                if (chevron == null) continue;
                var tr = chevron.transform;
                tr.localPosition = Directions[i] * radius;
                tr.localScale = new Vector3(chevronSize, chevronSize, 1f);
                SetAlpha(chevron, appear * Fade(t, chevronFadeFrom));
            }
        }

        static float Fade(float t, float from) => t <= from ? 1f : 1f - Mathf.Clamp01((t - from) / Mathf.Max(0.0001f, 1f - from));

        void SetAlpha(Renderer target, float alpha)
        {
            target.GetPropertyBlock(block);
            var c = tint;
            c.a *= alpha;
            block.SetColor(BaseColorId, c);
            target.SetPropertyBlock(block);
        }

        /// The turn that lays a chevron flat with its point toward the middle. The texture's V points down (toward the
        /// quad's -y, which lies along -z once the quad is laid flat), so it is turned round the up axis to face -direction.
        public static Quaternion ChevronRotation(int index)
        {
            var d = Directions[Mathf.Clamp(index, 0, Directions.Length - 1)];
            var yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            return Quaternion.Euler(90f, yaw, 0f);
        }

        void OnDisable()
        {
            if (tween.isAlive) tween.Stop();
        }
    }
}

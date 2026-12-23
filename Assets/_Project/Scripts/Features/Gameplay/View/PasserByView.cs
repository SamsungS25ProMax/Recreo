using System.Linq;
using Recreo.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// The careless passer-by (D120), behind the bins and the items: a picture of their 3D model, drawn by a permanent rig
    /// (ModelStage/PasserByRig). It moves where PasserByController says, walks by the distance covered and throws with the
    /// upper body only, so the legs keep walking. Taps go through it. Saved switched off, with its rig; made by
    /// Recreo → Tools → Obstacles → Build the passer-by.
    public class PasserByView : MonoBehaviour
    {
        [SerializeField] RawImage picture;
        [SerializeField] ModelStage stage;
        [SerializeField] ModelRig rig;
        [Tooltip("The item layer: where a thrown item leaves the hand is given in its units.")]
        [SerializeField] RectTransform itemLayer;
        [Header("The clips (from PasserBy.fbx)")]
        [SerializeField] Animation clips;
        [Tooltip("The hand that throws.")]
        [SerializeField] Transform hand;
        [Tooltip("How far one stride carries them, in model units (build_passer_by.py prints it), so their feet don't slide.")]
        [SerializeField, Range(0.2f, 3f)] float stride = 0.766f;
        [Tooltip("How much of the model the picture shows from top to bottom, in model units. Written by the tool.")]
        [SerializeField] float visibleHeight = 1.5f;
        [SerializeField, Range(0.3f, 2f)] float throwSeconds = 0.9f;
        [Tooltip("The item leaves the hand at this share of the throw.")]
        [SerializeField, Range(0f, 1f)] float releaseAt = 0.5f;

        const string Walk = "Walk", Throw = "Throw";
        // The throw moves these bones; true = everything below them too.
        static readonly (string bone, bool below)[] ThrowBones = { ("Spine", false), ("Chest", false), ("Neck", false), ("Head", true), ("UpR", true) };

        ModelSlot slot;
        float walked;
        float lastX;

        public float ThrowSeconds => throwSeconds;
        public float ReleaseSeconds => throwSeconds * releaseAt;

        /// Half the width of the screen in the play field's units.
        public float HalfScreen => ((RectTransform)GetComponentInParent<Canvas>(true).rootCanvas.transform).rect.width * 0.5f;

        /// Where the throwing hand is, in the item layer's units from its middle.
        public Vector2 Hand
        {
            get
            {
                var rect = (RectTransform)transform;
                var seen = rig.Camera.WorldToViewportPoint(hand.position);
                var local = new Vector2((seen.x - 0.5f) * picture.rectTransform.localScale.x, seen.y) * rect.sizeDelta;
                return itemLayer.InverseTransformPoint(rect.TransformPoint(local));
            }
        }

        void Awake()
        {
            slot = stage.AdoptRig(rig); // the game's toon style, and drawn only while they walk
            clips[Walk].weight = 1f;
            var toss = clips[Throw];
            toss.layer = 1;
            var bones = clips.GetComponentsInChildren<Transform>(true);
            foreach (var (bone, below) in ThrowBones) toss.AddMixingTransform(bones.First(b => b.name == bone), below);
        }

        /// x: where they start, so the way there doesn't count as walking.
        public void Show(float size, float x)
        {
            ((RectTransform)transform).sizeDelta = new Vector2(size, size);
            rig.gameObject.SetActive(true);
            gameObject.SetActive(true);
            // Unity switches the clips off each time the model is hidden, so every walk needs this (D124)
            foreach (AnimationState clip in clips)
            {
                clip.enabled = true;
                clip.speed = 0f; // Place moves the time on
            }
            walked = 0f;
            lastX = x;
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            rig.gameObject.SetActive(false);
        }

        /// direction: 1 = facing right (as modelled), -1 = left (the picture mirrored). throwTime: seconds into a throw, or
        /// below 0 for none.
        public void Place(float x, int direction, float throwTime)
        {
            var rect = (RectTransform)transform;
            picture.rectTransform.localScale = new Vector3(direction, 1f, 1f);
            rect.anchoredPosition = new Vector2(x, rect.anchoredPosition.y);
            walked += Mathf.Abs(x - lastX) / (stride * rect.sizeDelta.y / visibleHeight);
            lastX = x;

            var still = UiTween.Reduced; // they glide in one pose
            clips[Walk].normalizedTime = still ? 0f : walked % 1f;
            var at = throwTime < 0f || still ? 0f : Mathf.Clamp01(throwTime / throwSeconds);
            clips[Throw].normalizedTime = at;
            clips[Throw].weight = Mathf.Clamp01(Mathf.Min(at / 0.15f, (1f - at) / 0.2f));
            clips.Sample();
            slot.Redraw();
        }
    }
}

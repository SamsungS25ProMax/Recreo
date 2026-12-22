using System;
using Recreo.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// The stray cat on the play field (D116): a button that shows his 3D model, drawn by a permanent rig
    /// (ModelStage/CatRig) like a bin. It moves where CatController says, plays his trot or gallop by the distance he
    /// covers, and reports taps. Saved switched off, with its rig; made by Recreo → Tools → Obstacles → Build the stray cat.
    public class CatView : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] RawImage picture;
        [SerializeField] ModelStage stage;
        [SerializeField] ModelRig rig;
        [Header("The run (clips from StrayCat.fbx, one stride each)")]
        [SerializeField] Animation gaits;
        [Tooltip("How far one trot stride carries him, in model units (animate_stray_cat.py prints it), so his paws don't slide.")]
        [SerializeField, Range(0.2f, 3f)] float trotStride = 0.784f;
        [SerializeField, Range(0.2f, 3f)] float gallopStride = 1.402f;
        [Tooltip("How long he takes to change from a trot to a gallop.")]
        [SerializeField, Range(0f, 1f)] float changeSeconds = 0.15f;

        const string Trot = "Trot", Gallop = "Gallop";

        ModelSlot slot;
        float stride;
        float gallop;
        float lastX;

        public event Action Clicked;

        /// Half the width of the screen in the play field's units.
        public float HalfScreen => ((RectTransform)GetComponentInParent<Canvas>(true).rootCanvas.transform).rect.width * 0.5f;

        void Awake()
        {
            button.onClick.AddListener(() => Clicked?.Invoke());
            slot = stage.AdoptRig(rig); // the game's toon style, and drawn only while he moves
            foreach (AnimationState gait in gaits)
            {
                gait.enabled = true;
                gait.speed = 0f; // Place moves the time on
            }
        }

        /// x: where he starts, so the way there doesn't count as running.
        public void Show(float size, float x)
        {
            ((RectTransform)transform).sizeDelta = new Vector2(size, size);
            rig.gameObject.SetActive(true);
            gameObject.SetActive(true);
            transform.SetAsLastSibling(); // over the items, so a tap reaches him
            stride = gallop = 0f;
            lastX = x;
            Pose();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            rig.gameObject.SetActive(false);
        }

        /// direction: 1 = facing right (as modelled), -1 = left (the picture mirrored).
        public void Place(Vector2 position, int direction, bool galloping)
        {
            var rect = (RectTransform)transform;
            picture.rectTransform.localScale = new Vector3(direction, 1f, 1f);
            rect.anchoredPosition = position;
            var moved = Mathf.Abs(position.x - lastX);
            lastX = position.x;
            if (UiTween.Reduced) return; // he glides in one pose

            gallop = Mathf.MoveTowards(gallop, galloping ? 1f : 0f, changeSeconds > 0f ? Time.deltaTime / changeSeconds : 1f);
            var pixelsPerUnit = rect.sizeDelta.x / (2f * rig.Camera.orthographicSize);
            stride += moved / (Mathf.Lerp(trotStride, gallopStride, gallop) * pixelsPerUnit);
            Pose();
        }

        void Pose()
        {
            var (trot, run) = (gaits[Trot], gaits[Gallop]);
            trot.weight = 1f - gallop;
            run.weight = gallop;
            trot.normalizedTime = run.normalizedTime = stride % 1f;
            gaits.Sample();
            slot.Redraw();
        }
    }
}

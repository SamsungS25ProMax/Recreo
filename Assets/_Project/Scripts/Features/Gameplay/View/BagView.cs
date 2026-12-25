using System;
using System.Collections;
using Recreo.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// The tied rubbish bag on the play field (D117): a button with a picture of the 3D bag, tied or torn open. It drops in,
    /// shakes and swells at each tap, and slumps and fades once it is open. It only shows things and reports taps;
    /// BagController decides. Saved switched off; made by Recreo → Tools → Obstacles → Build the tied bag.
    public class BagView : MonoBehaviour
    {
        [SerializeField] Button button;
        [Tooltip("The bag's picture; its pivot is the bag's bottom, so it squashes against the ground.")]
        [SerializeField] Image picture;
        [SerializeField] CanvasGroup group;
        [SerializeField] Sprite tied;
        [SerializeField] Sprite open;
        [Tooltip("How far above its place it starts to fall, in pixels.")]
        [SerializeField, Range(0f, 900f)] float dropHeight = 420f;
        [SerializeField, Range(0.05f, 1f)] float dropSeconds = 0.32f;
        [Tooltip("How long the open bag stays before it has faded.")]
        [SerializeField, Range(0.1f, 2f)] float openSeconds = 0.8f;

        Coroutine motion;

        public event Action Clicked;

        void Awake() => button.onClick.AddListener(() => Clicked?.Invoke());

        public void Show(Vector2 position, float size)
        {
            var rect = (RectTransform)transform;
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(size, size);
            picture.sprite = tied;
            group.alpha = 1f;
            group.blocksRaycasts = true;
            gameObject.SetActive(true);
            transform.SetAsLastSibling(); // over the items, so a tap reaches it
            Play(Drop());
        }

        /// opened: how far it is from tied (0) to open (1); it swells with it.
        public void Shake(float opened) => Play(Wobble(1f + 0.14f * opened));

        public void Open()
        {
            group.blocksRaycasts = false; // the items lie under it
            picture.sprite = open;
            Play(Slump());
        }

        public void Hide()
        {
            motion = null;
            gameObject.SetActive(false);
        }

        void Play(IEnumerator next)
        {
            if (motion != null) StopCoroutine(motion);
            var rect = picture.rectTransform;
            rect.anchoredPosition = Rest;
            rect.localEulerAngles = Vector3.zero;
            rect.localScale = Vector3.one;
            motion = StartCoroutine(next);
        }

        // The picture's pivot is at the bottom of its square.
        static Vector2 Rest => Vector2.zero;

        IEnumerator Drop()
        {
            var rect = picture.rectTransform;
            yield return UiTween.Run(dropSeconds, false, t => t * t, k => rect.anchoredPosition = Rest + Vector2.up * (dropHeight * (1f - k)));
            yield return Squash(1f, 0.22f, 0.3f);
        }

        IEnumerator Wobble(float size)
        {
            var rect = picture.rectTransform;
            return UiTween.Run(0.3f, false, null, k =>
            {
                rect.localEulerAngles = Vector3.forward * (Mathf.Sin(k * Mathf.PI * 5f) * 9f * (1f - k));
                var swell = 0.1f * Mathf.Sin(k * Mathf.PI);
                rect.localScale = new Vector3(size - swell, size + swell, 1f);
            });
        }

        IEnumerator Slump()
        {
            yield return Squash(1.1f, 0.3f, openSeconds * 0.5f);
            yield return UiTween.Fade(group, 0f, openSeconds * 0.5f, false);
            Hide();
        }

        // Pressed flat against the ground, then back.
        IEnumerator Squash(float size, float amount, float seconds)
        {
            var rect = picture.rectTransform;
            return UiTween.Run(seconds, false, null, k =>
            {
                var press = amount * Mathf.Cos(k * Mathf.PI * 2.5f) * (1f - k);
                rect.localScale = new Vector3(size + press, size - press, 1f);
            });
        }
    }
}

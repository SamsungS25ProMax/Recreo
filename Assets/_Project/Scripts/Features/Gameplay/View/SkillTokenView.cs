using System;
using Recreo.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// The skill check token (D56): a gold button on the play field that starts the skill check when tapped. A ring
    /// around it drains clockwise as its time runs out, and it pulses gently (game time, so it holds still while the
    /// game is paused; no pulse with Reduce animations). It only shows things and reports the tap;
    /// SkillCheckController decides when it appears and what a tap does. Keep the object switched off in the scene.
    public class SkillTokenView : MonoBehaviour
    {
        [SerializeField] Button button;
        [Tooltip("The ring that drains as the token's time runs out (an Image set to Filled, Radial 360, top, clockwise).")]
        [SerializeField] Image timeRing;
        [Tooltip("The part that pulses (the coin and its star).")]
        [SerializeField] RectTransform body;

        float pulse = 1f;
        float pulseSeconds = 1f;
        float shownAt;

        public event Action Clicked;

        // Runs the first time the token is shown (the object starts switched off).
        void Awake() => button.onClick.AddListener(() => Clicked?.Invoke());

        /// Shows the token at position (in the item layer, like an item's home), size pixels wide, pulsing up to
        /// pulse times its size once every pulseSeconds.
        public void Show(Vector2 position, float size, float pulse, float pulseSeconds)
        {
            var rect = (RectTransform)transform;
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(size, size);
            this.pulse = pulse;
            this.pulseSeconds = Mathf.Max(0.1f, pulseSeconds);
            shownAt = Time.time;
            SetTimeLeft(1f);
            gameObject.SetActive(true);
            // Above the items already there, so it can be tapped.
            transform.SetAsLastSibling();
        }

        /// fraction: 1 = just appeared, 0 = about to disappear.
        public void SetTimeLeft(float fraction)
        {
            if (timeRing != null) timeRing.fillAmount = Mathf.Clamp01(fraction);
        }

        public void Hide() => gameObject.SetActive(false);

        void Update()
        {
            if (body == null) return;

            var scale = 1f;
            if (pulse > 1f && !UiTween.Reduced)
            {
                var wave = 0.5f + 0.5f * Mathf.Sin((Time.time - shownAt) * Mathf.PI * 2f / pulseSeconds);
                scale = 1f + (pulse - 1f) * wave;
            }
            body.localScale = Vector3.one * scale;
        }
    }
}

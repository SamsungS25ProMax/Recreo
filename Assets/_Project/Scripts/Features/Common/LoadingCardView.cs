using Recreo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Recreo.Common
{
    /// D95 (12 Dec 2026, the beta's F3: "they recommend a loading screen so people can wait and process that they are
    /// moving to the level"). The loading card on the Systems overlay's dark fade layer: the place's name hand-written on
    /// torn paper in marker pen, as on the town's name chips, straight on the dark screen (the cardboard plate with the
    /// level's number was removed at the developer's word, 12 Dec 2026: "Just the paper UI"). A pencil line draws itself
    /// under the paper from left to right while the scene loads (a filled Image; it replaced a plain tape bar the
    /// developer found "too generic"), then "Tap to start" takes its place and blinks slowly (it stays still with Reduce animations on) until the player taps anywhere, or
    /// presses Space or Enter.
    /// Passive: SceneLoader says what to show and reads Tapped. Built by Recreo → Tools → UI kit → Loading card
    /// (Systems prefab) and saved switched off in place (LoadingCardTool).
    public class LoadingCardView : MonoBehaviour, ILoadingCardView
    {
        [Tooltip("The paper strip; hidden when a card has no name.")]
        [SerializeField] GameObject paper;
        [Tooltip("The name hand-written on the paper (Permanent Marker).")]
        [SerializeField] TMP_Text nameText;
        [Tooltip("The pencil line under the paper (shown while loading).")]
        [SerializeField] GameObject bar;
        [Tooltip("The pencil line's Image, Filled Horizontal from the left: its fill amount follows the loading.")]
        [SerializeField] Image line;
        [Tooltip("\"Tap to start\" (a LocalizedText, loading.tap), shown once the scene is ready.")]
        [SerializeField] TMP_Text tapHint;
        [Tooltip("The full-screen, see-through button that takes the tap.")]
        [SerializeField] Button tapArea;
        [Tooltip("Seconds for one blink of Tap to start.")]
        [SerializeField, Min(0.1f)] float blinkSeconds = 1.6f;
        [Tooltip("The hint's faintest point in a blink (0–1).")]
        [SerializeField, Range(0f, 1f)] float blinkLow = 0.45f;

        bool ready;
        float readyAt;

        public bool Tapped { get; private set; }

        void Awake()
        {
            if (tapArea != null) tapArea.onClick.AddListener(OnTap);
        }

        void OnDestroy()
        {
            if (tapArea != null) tapArea.onClick.RemoveListener(OnTap);
        }

        public void Show(LoadingCard card)
        {
            gameObject.SetActive(true);
            if (nameText != null) nameText.text = card.Name;
            if (paper != null) paper.SetActive(!string.IsNullOrEmpty(card.Name));
            SetProgress(0f);
            if (bar != null) bar.SetActive(true);
            if (tapHint != null) tapHint.gameObject.SetActive(false);
            if (tapArea != null) tapArea.interactable = false;
            ready = false;
            Tapped = false;
        }

        public void SetProgress(float share)
        {
            if (line != null) line.fillAmount = Mathf.Clamp01(share);
        }

        public void ShowReady()
        {
            if (bar != null) bar.SetActive(false);
            if (tapHint != null)
            {
                tapHint.gameObject.SetActive(true);
                tapHint.alpha = 1f;
            }
            if (tapArea != null) tapArea.interactable = true;
            ready = true;
            readyAt = Time.unscaledTime;
        }

        public void Hide()
        {
            ready = false;
            if (tapArea != null) tapArea.interactable = false;
            gameObject.SetActive(false);
        }

        void OnTap()
        {
            if (!ready || Tapped) return;
            Tapped = true;
            if (tapHint != null) tapHint.alpha = 1f;
        }

        void Update()
        {
            if (!ready || Tapped) return;
            var keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame ||
                                     keyboard.numpadEnterKey.wasPressedThisFrame))
            {
                EventBus<UiClicked>.Publish(new UiClicked()); // the same click as a tap on the button
                OnTap();
                return;
            }
            // A slow blink says "waiting for you"; with Reduce animations the hint stays still.
            if (tapHint == null || UiTween.Reduced) return;
            var wave = 0.5f + 0.5f * Mathf.Cos((Time.unscaledTime - readyAt) * Mathf.PI * 2f / blinkSeconds);
            tapHint.alpha = Mathf.Lerp(blinkLow, 1f, wave);
        }
    }
}

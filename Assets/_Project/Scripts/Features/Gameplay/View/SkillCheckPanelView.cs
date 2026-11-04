using System;
using Recreo.Common;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// The skill check overlay (D56): a dim layer over the paused game and a card with the title, a hint, the big ring
    /// (SkillRingView) and one pip per round, then the result. A tap or click anywhere on it, or Space, is a press. It
    /// only shows things and reports presses; SkillCheckController runs the check. It pops in and out through
    /// PopupPanel (real time, so it animates while the game is paused).
    [RequireComponent(typeof(CanvasGroup))]
    public class SkillCheckPanelView : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] SkillRingView ring;
        [Tooltip("One pip per round, left to right; extra pips are hidden.")]
        [SerializeField] Image[] pips;
        [Tooltip("\"Press Space or tap…\", hidden while the result shows.")]
        [SerializeField] GameObject hint;
        [SerializeField] TMP_Text resultLabel;
        [Tooltip("D64: the panel's title, replaced while a bin is being emptied (its own text otherwise). Optional.")]
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] Color pipWaiting = new(0.8f, 0.82f, 0.85f);
        [SerializeField] Color pipHit = new(0.2f, 0.7f, 0.35f);
        [SerializeField] Color pipMiss = new(0.86f, 0.26f, 0.21f);

        bool open;

        /// Space, a click or a tap while the overlay is open.
        public event Action Pressed;

        void Update()
        {
            if (open && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) Pressed?.Invoke();
        }

        // A press, not a click: it counts the moment the finger or button goes down.
        public void OnPointerDown(PointerEventData eventData)
        {
            if (open) Pressed?.Invoke();
        }

        /// title: another title for this check (D64, emptying a bin); null keeps the panel's own.
        public void Open(int rounds, string title = null)
        {
            open = true;
            for (var i = 0; i < pips.Length; i++)
            {
                pips[i].gameObject.SetActive(i < rounds);
                pips[i].color = pipWaiting;
            }
            if (hint != null) hint.SetActive(true);
            resultLabel.gameObject.SetActive(false);
            PopupPanel.SetOpen(gameObject, true);
            // Set after opening, so the title's LocalizedText (re-applied when the panel switches on) doesn't undo it.
            if (titleLabel != null && title != null) titleLabel.text = title;
            else if (titleLabel != null && titleLabel.TryGetComponent<Recreo.Common.LocalizedText>(out var localized))
            {
                // Back to the panel's own title after a bin check: switching it off and on re-applies its text.
                localized.enabled = false;
                localized.enabled = true;
            }
        }

        /// A new round: its green zone from zoneStart, zoneDegrees wide, clockwise from 12 o'clock.
        public void ShowRound(float zoneStart, float zoneDegrees)
        {
            ring.Show(zoneStart, zoneDegrees);
            ring.SetNeedle(0f);
        }

        public void SetNeedle(float degrees) => ring.SetNeedle(degrees);

        public void SetPip(int index, bool hit)
        {
            if (index >= 0 && index < pips.Length) pips[index].color = hit ? pipHit : pipMiss;
        }

        public void ShowResult(string text)
        {
            resultLabel.text = text;
            resultLabel.gameObject.SetActive(true);
            if (hint != null) hint.SetActive(false);
        }

        public void Close()
        {
            open = false;
            PopupPanel.SetOpen(gameObject, false);
        }
    }
}

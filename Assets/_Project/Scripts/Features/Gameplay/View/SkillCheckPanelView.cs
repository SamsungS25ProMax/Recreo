using System;
using Recreo.Common;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// The skill check overlay (D56): a dim layer over the paused game and a card with the ring (SkillRingView), one pip
    /// per round and a short hint, then the result. Since v1.8 (the developer: no "Skill check!" title, cleaner and
    /// compact) it is a small chalkboard card: the title shows only when a check passes its own (D64, emptying a bin),
    /// and the middle of the ring shows the multiplier earned so far (ShowValue). A tap or click anywhere on it, or
    /// Space, is a press. It only shows things and reports presses; SkillCheckController runs the check. It pops in and
    /// out through PopupPanel (real time, so it animates while the game is paused).
    [RequireComponent(typeof(CanvasGroup))]
    public class SkillCheckPanelView : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] SkillRingView ring;
        [Tooltip("One pip per round, left to right; extra pips are hidden.")]
        [SerializeField] Image[] pips;
        [Tooltip("\"Press Space or tap…\", hidden while the result shows.")]
        [SerializeField] GameObject hint;
        [SerializeField] TMP_Text resultLabel;
        [Tooltip("D64: a title for a check that passes one (emptying a bin); hidden otherwise (v1.8). Optional.")]
        [SerializeField] TMP_Text titleLabel;
        [Tooltip("v1.8: the middle of the ring, the multiplier earned so far (\"×1.4\"). Optional.")]
        [SerializeField] TMP_Text valueLabel;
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

        /// title: a title for this check (D64, emptying a bin); null shows none (v1.8: no "Skill check!" title).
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
            ShowValue(null);
            PopupPanel.SetOpen(gameObject, true);
            if (titleLabel != null)
            {
                titleLabel.gameObject.SetActive(title != null);
                // Set after opening, so a LocalizedText on the title (re-applied when it switches on) doesn't undo it.
                if (title != null) titleLabel.text = title;
            }
        }

        /// The middle of the ring (v1.8): the multiplier earned so far, or empty for null.
        public void ShowValue(string text)
        {
            if (valueLabel != null) valueLabel.text = text ?? string.Empty;
        }

        /// A new round: its green zone from zoneStart, zoneDegrees wide, clockwise from 12 o'clock.
        public void ShowRound(float zoneStart, float zoneDegrees)
        {
            ring.Show(zoneStart, zoneDegrees);
            ring.SetNeedle(0f);
        }

        public void SetNeedle(float degrees) => ring.SetNeedle(degrees);

        /// D94: the round's heads-up, the ring's zone flashing for seconds (real time) before the needle moves.
        public void FlashRing(float seconds) => ring.Flash(seconds);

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

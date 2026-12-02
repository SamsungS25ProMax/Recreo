using System;
using Recreo.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Town
{
    /// The walkable town's interface (28 Nov 2026), on TownCanvas under Screen_Town in the MainMenu scene: a Back button,
    /// the "tap to walk" hint, the star total, and the card that opens when the player reaches a spot (its name, its
    /// stars or why it is locked, Enter and Close). Passive: the TownController fills it and listens to its buttons.
    public class TownHudView : MonoBehaviour
    {
        [SerializeField] Button backButton;
        [SerializeField] TMP_Text hint;
        [SerializeField] TMP_Text starTotal;

        [Header("Spot card")]
        [SerializeField] GameObject card;
        [SerializeField] TMP_Text cardTitle;
        [SerializeField] TMP_Text cardBody;
        [SerializeField] Button enterButton;
        [SerializeField] TMP_Text enterLabel;
        [SerializeField] Button closeButton;

        public event Action BackClicked;
        public event Action EnterClicked;
        public event Action CloseClicked;

        void OnEnable()
        {
            if (backButton != null) backButton.onClick.AddListener(OnBack);
            if (enterButton != null) enterButton.onClick.AddListener(OnEnter);
            if (closeButton != null) closeButton.onClick.AddListener(OnClose);
        }

        void OnDisable()
        {
            if (backButton != null) backButton.onClick.RemoveListener(OnBack);
            if (enterButton != null) enterButton.onClick.RemoveListener(OnEnter);
            if (closeButton != null) closeButton.onClick.RemoveListener(OnClose);
        }

        void OnBack() => BackClicked?.Invoke();
        void OnEnter() => EnterClicked?.Invoke();
        void OnClose() => CloseClicked?.Invoke();

        public void ShowHint(string text)
        {
            if (hint == null) return;
            hint.gameObject.SetActive(!string.IsNullOrEmpty(text));
            hint.text = text ?? string.Empty;
        }

        public void ShowStars(string text)
        {
            if (starTotal != null) starTotal.text = text;
        }

        public void ShowCard(string title, string body, string enterText, bool canEnter)
        {
            if (card == null) return;
            if (cardTitle != null) cardTitle.text = title;
            if (cardBody != null) cardBody.text = body;
            if (enterLabel != null) enterLabel.text = enterText;
            if (enterButton != null)
            {
                enterButton.gameObject.SetActive(canEnter);
                enterButton.interactable = canEnter;
            }
            PopupPanel.SetOpen(card, true);
        }

        public void HideCard()
        {
            if (card != null) PopupPanel.SetOpen(card, false);
        }

        public bool CardOpen => card != null && card.activeSelf;
    }
}

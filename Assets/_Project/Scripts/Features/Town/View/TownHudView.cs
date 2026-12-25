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
        [SerializeField] TMP_Text cardSubtitle;
        [SerializeField] GameObject cardStarsRow;
        [SerializeField] Image[] cardStars;
        [SerializeField] Sprite starOnSprite;
        [SerializeField] Sprite starOffSprite;
        [SerializeField] TMP_Text cardBody;
        [SerializeField] Button enterButton;
        [SerializeField] TMP_Text enterLabel;
        [SerializeField] Button closeButton;

        [Tooltip("Everything that goes away while the player talks to Amy (D129).")]
        [SerializeField] GameObject[] hiddenWhileTalking;

        public event Action BackClicked;
        public event Action EnterClicked;
        public event Action CloseClicked;

        // Short guard after opening so a double-tap on a spot chip cannot click straight through onto Enter.
        const float CardInputGuardSeconds = 0.25f;
        float cardOpenedAt = -1f;
        bool cardOpen;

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
        void OnEnter()
        {
            if (Time.unscaledTime - cardOpenedAt < CardInputGuardSeconds) return;
            EnterClicked?.Invoke();
        }
        void OnClose() => CloseClicked?.Invoke();

        /// Hides the town's own buttons, chips and hint while the player talks to Amy.
        public void SetTalking(bool talking)
        {
            foreach (var part in hiddenWhileTalking ?? Array.Empty<GameObject>())
                if (part != null) part.SetActive(!talking);
        }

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

        public void ShowCard(string title, string body, string enterText, bool canEnter, int stars = -1, string subtitle = null)
        {
            if (card == null) return;
            if (cardTitle != null) cardTitle.text = title;
            if (cardSubtitle != null)
            {
                cardSubtitle.text = subtitle ?? string.Empty;
                cardSubtitle.gameObject.SetActive(!string.IsNullOrEmpty(subtitle));
            }
            if (cardStarsRow != null)
            {
                var showStars = stars >= 0 && cardStars != null && cardStars.Length > 0;
                cardStarsRow.SetActive(showStars);
                if (showStars)
                {
                    for (var i = 0; i < cardStars.Length; i++)
                    {
                        if (cardStars[i] == null) continue;
                        var on = i < stars;
                        if (starOnSprite != null && starOffSprite != null)
                        {
                            cardStars[i].sprite = on ? starOnSprite : starOffSprite;
                            cardStars[i].color = Color.white;
                        }
                    }
                }
            }
            if (cardBody != null) cardBody.text = body;
            if (enterLabel != null) enterLabel.text = enterText;
            if (enterButton != null)
            {
                enterButton.gameObject.SetActive(canEnter);
                enterButton.interactable = canEnter;
            }
            cardOpenedAt = Time.unscaledTime;
            cardOpen = true;
            PopupPanel.SetOpen(card, true);
        }

        public void HideCard()
        {
            cardOpen = false;
            if (card != null) PopupPanel.SetOpen(card, false);
        }

        // Not activeSelf: the card stays active while it closes, and the path must come back at once.
        public bool CardOpen => cardOpen;
    }
}

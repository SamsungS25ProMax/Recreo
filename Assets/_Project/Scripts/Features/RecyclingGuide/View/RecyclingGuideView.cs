using System;
using Recreo.Common;
using Recreo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.RecyclingGuide
{
    /// What the detail pop-up shows for the picked card, already in the current language.
    public struct GuideCardDetail
    {
        public string Name;
        public Sprite Icon;
        public bool Unlocked;
        public string BinName;
        public Color BinColor;
        /// The item's description (D72); empty for a locked card.
        public string Description;
        /// The bin's teaching sentence, or how to unlock the card when it is locked.
        public string Explanation;
        /// The item's own hint; empty when it has none.
        public string Hint;
        /// The developer's note about the item (D72); empty when it has none or the card is locked.
        public string Note;
    }

    /// The Recycling Guide screen (M2). Since D72 (23 Nov 2026, the cardboard UI): four bin tabs over a grid of the
    /// open bin's cards, and a pop-up card with the picked item's details. The tabs, the grid and the pop-up are saved
    /// objects in the MainMenu scene (the pop-up saved inactive); only the cards are made at run time, from the catalog.
    public class RecyclingGuideView : MonoBehaviour
    {
        [SerializeField] RectTransform cardContainer;
        [SerializeField] GuideCardView cardPrefab;
        [Tooltip("Optional: plays the cards' entrance again when another tab opens.")]
        [SerializeField] ListStagger cardEntrance;
        [SerializeField] Button backButton;

        [Header("Bin tabs (D72), in WasteCategory order: Paper, Plastic & Metal, Glass, General")]
        [SerializeField] Button[] tabs = new Button[0];
        [Tooltip("The tabs' labels, in the same order (LocalizedText gives the bin names).")]
        [SerializeField] TMP_Text[] tabLabels = new TMP_Text[0];
        [Tooltip("The open tab: a box tinted with its bin's colour.")]
        [SerializeField] Sprite openTabSprite;
        [Tooltip("The other tabs: the kraft card.")]
        [SerializeField] Sprite closedTabSprite;
        [Tooltip("The other tabs' tint. White on the kraft card; on D108's grey crumpled cardboard (16 Dec 2026) the kraft colour divided by the box body, like the open tab's bin colour.")]
        [SerializeField] Color closedTabColor = Color.white;
        [SerializeField] Color openLabelColor = new(0.965f, 0.922f, 0.839f);  // V's cream
        [SerializeField] Color closedLabelColor = new(0.165f, 0.114f, 0.067f); // V's ink
        [Tooltip("Px_Box's grey body (235 / 255): a bin colour is divided by it so the box shows the colour itself.")]
        [SerializeField, Range(0.5f, 1f)] float boxBody = 235f / 255f;

        [Header("Detail pop-up (D72)")]
        [Tooltip("The pop-up's root (a PopupPanel), saved inactive.")]
        [SerializeField] GameObject detailPopup;
        [Tooltip("Closes the pop-up: its ✕ button.")]
        [SerializeField] Button closeButton;
        [Tooltip("Optional: the dark layer behind the card; a click on it also closes the pop-up.")]
        [SerializeField] Button backdropButton;
        [SerializeField] Image detailIcon;
        [SerializeField] TMP_Text detailName;
        [SerializeField] GameObject binPill;
        [SerializeField] Image binPillBackground;
        [SerializeField] TMP_Text binLabel;
        [SerializeField] TMP_Text descriptionLabel;
        [SerializeField] TMP_Text explanationLabel;
        [SerializeField] TMP_Text hintLabel;
        [SerializeField] TMP_Text noteLabel;
        [SerializeField] Sprite lockedIcon;
        [SerializeField] Color placeholderIconColor = new(0.7f, 0.74f, 0.78f);
        [SerializeField] Color lockedIconColor = new(0.45f, 0.48f, 0.52f);
        [Tooltip("D109: dark ink-brown tint for locked item silhouettes in the detail pop-up.")]
        [SerializeField] Color lockedSilhouetteColor = new(0.23f, 0.17f, 0.11f, 0.82f);

        Sprite placeholderIcon;
        int spawnedCards;

        public event Action BackClicked;
        /// The player opened a tab: its index (the bin, in WasteCategory order).
        public event Action<int> TabClicked;
        /// The player closed the detail pop-up.
        public event Action DetailClosed;

        void Awake()
        {
            placeholderIcon = detailIcon.sprite;
            backButton.onClick.AddListener(() => BackClicked?.Invoke());
            for (var i = 0; i < tabs.Length; i++)
            {
                var index = i;
                if (tabs[i] != null) tabs[i].onClick.AddListener(() => TabClicked?.Invoke(index));
            }
            if (closeButton != null) closeButton.onClick.AddListener(CloseDetail);
            if (backdropButton != null) backdropButton.onClick.AddListener(CloseDetail);
        }

        public GuideCardView AddCard()
        {
            var card = Instantiate(cardPrefab, cardContainer);
            var variant = card.GetComponentInChildren<CardboardFaceVariant>(true);
            if (variant != null) variant.ApplyIndex(spawnedCards);
            spawnedCards++;
            return card;
        }

        /// Removes the cards shown before (another tab, or an earlier visit: D70 builds the screen each time it is
        /// shown). They are switched off at once, so the grid and the cards' entrance ignore them before they go.
        public void ClearCards()
        {
            spawnedCards = 0;
            for (var i = cardContainer.childCount - 1; i >= 0; i--)
            {
                var card = cardContainer.GetChild(i).gameObject;
                card.SetActive(false);
                Destroy(card);
            }
        }

        /// Plays the cards' entrance again (after a tab change; the first time it plays by itself).
        public void ReplayCardEntrance()
        {
            if (cardEntrance != null && cardEntrance.isActiveAndEnabled) cardEntrance.Replay();
        }

        /// Shows which tab is open: that tab takes its bin's colour with a light label, the others are kraft.
        public void ShowTab(int index, Color binColor)
        {
            for (var i = 0; i < tabs.Length; i++)
            {
                if (tabs[i] == null) continue;
                var open = i == index;
                var image = tabs[i].image;
                if (image != null)
                {
                    // D109: tabs with a CrumpledWidthPicker own their non-stretched wide cardboard sprite; only tint here.
                    if (openTabSprite != null && closedTabSprite != null && tabs[i].GetComponent<CrumpledWidthPicker>() == null)
                        image.sprite = open ? openTabSprite : closedTabSprite;
                    image.color = open
                        ? new Color(Mathf.Min(1f, binColor.r / boxBody), Mathf.Min(1f, binColor.g / boxBody), Mathf.Min(1f, binColor.b / boxBody), 1f)
                        : closedTabColor;
                }
                if (i < tabLabels.Length && tabLabels[i] != null) tabLabels[i].color = open ? openLabelColor : closedLabelColor;
            }
        }

        public void ShowDetail(GuideCardDetail detail)
        {
            detailName.text = detail.Name;
            SetText(descriptionLabel, detail.Description);
            SetText(explanationLabel, detail.Explanation);
            SetText(hintLabel, detail.Hint);
            SetText(noteLabel, detail.Note);
            binPill.SetActive(detail.Unlocked);

            if (detail.Unlocked)
            {
                detailIcon.sprite = detail.Icon != null ? detail.Icon : placeholderIcon;
                detailIcon.color = detail.Icon != null ? Color.white : placeholderIconColor;
                binLabel.text = detail.BinName;
                binPillBackground.color = new Color(Mathf.Min(1f, detail.BinColor.r / boxBody),
                    Mathf.Min(1f, detail.BinColor.g / boxBody), Mathf.Min(1f, detail.BinColor.b / boxBody), 1f);
            }
            else if (detail.Icon != null)
            {
                detailIcon.sprite = detail.Icon;
                detailIcon.color = lockedSilhouetteColor;
            }
            else
            {
                detailIcon.sprite = lockedIcon;
                detailIcon.color = lockedIconColor;
            }
            PopupPanel.SetOpen(detailPopup, true);
        }

        public void CloseDetail()
        {
            if (detailPopup == null || !detailPopup.activeSelf) return;
            PopupPanel.SetOpen(detailPopup, false);
            DetailClosed?.Invoke();
        }

        static void SetText(TMP_Text label, string value)
        {
            if (label == null) return;
            label.text = value ?? string.Empty;
            label.gameObject.SetActive(!string.IsNullOrEmpty(value));
        }
    }
}

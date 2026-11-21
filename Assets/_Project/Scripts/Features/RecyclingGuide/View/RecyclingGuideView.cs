using System;
using Recreo.Common;
using Recreo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.RecyclingGuide
{
    /// What the detail panel shows for the selected card, already in the current language.
    public struct GuideCardDetail
    {
        public string Name;
        public Sprite Icon;
        public bool Unlocked;
        public string BinName;
        public Color BinColor;
        /// The bin's teaching sentence, or how to unlock the card when it is locked.
        public string Explanation;
        /// The item's own hint; empty when it has none.
        public string Hint;
    }

    /// The Recycling Guide screen (M2): a count, a grid of item cards and a detail panel.
    public class RecyclingGuideView : MonoBehaviour
    {
        [SerializeField] TMP_Text countLabel;
        [SerializeField] RectTransform cardContainer;
        [SerializeField] GuideCardView cardPrefab;
        [SerializeField] Button backButton;

        [Header("Detail panel")]
        [SerializeField] TMP_Text pickLabel;
        [SerializeField] GameObject detailContent;
        [Tooltip("Optional: fades the detail in when a card is picked (D37). On Detail/Content.")]
        [SerializeField] CanvasGroup detailGroup;
        [SerializeField, Min(0f)] float detailFadeSeconds = 0.2f;
        [SerializeField] Image detailIcon;
        [SerializeField] TMP_Text detailName;
        [SerializeField] GameObject binPill;
        [SerializeField] Image binPillBackground;
        [SerializeField] TMP_Text binLabel;
        [SerializeField] TMP_Text explanationLabel;
        [SerializeField] TMP_Text hintLabel;
        [SerializeField] Sprite lockedIcon;
        [SerializeField] Color placeholderIconColor = new(0.7f, 0.74f, 0.78f);
        [SerializeField] Color lockedIconColor = new(0.45f, 0.48f, 0.52f);

        Sprite placeholderIcon;
        Coroutine detailFade;

        public event Action BackClicked;

        void Awake()
        {
            placeholderIcon = detailIcon.sprite;
            backButton.onClick.AddListener(() => BackClicked?.Invoke());
        }

        public void ShowCount(string text) => countLabel.text = text;

        public GuideCardView AddCard() => Instantiate(cardPrefab, cardContainer);

        /// Removes the cards of an earlier visit (D70: the screen is a panel of the menu scene, built each time it is
        /// shown). They are switched off at once, so the grid and the cards' entrance ignore them before they go.
        public void ClearCards()
        {
            for (var i = cardContainer.childCount - 1; i >= 0; i--)
            {
                var card = cardContainer.GetChild(i).gameObject;
                card.SetActive(false);
                Destroy(card);
            }
        }

        public void ShowNothingSelected(string message)
        {
            detailContent.SetActive(false);
            pickLabel.text = message;
            pickLabel.gameObject.SetActive(true);
        }

        public void ShowDetail(GuideCardDetail detail)
        {
            pickLabel.gameObject.SetActive(false);
            detailContent.SetActive(true);

            detailName.text = detail.Name;
            explanationLabel.text = detail.Explanation;
            hintLabel.text = detail.Hint;
            hintLabel.gameObject.SetActive(!string.IsNullOrEmpty(detail.Hint));
            binPill.SetActive(detail.Unlocked);

            if (detail.Unlocked)
            {
                detailIcon.sprite = detail.Icon != null ? detail.Icon : placeholderIcon;
                detailIcon.color = detail.Icon != null ? Color.white : placeholderIconColor;
                binLabel.text = detail.BinName;
                binPillBackground.color = detail.BinColor;
            }
            else
            {
                detailIcon.sprite = lockedIcon;
                detailIcon.color = lockedIconColor;
            }

            // The new card's details fade in over the old ones.
            if (detailGroup == null || !isActiveAndEnabled) return;
            if (detailFade != null) StopCoroutine(detailFade);
            detailGroup.alpha = 0f;
            detailFade = StartCoroutine(UiTween.Fade(detailGroup, 1f, detailFadeSeconds, true, Ease.OutQuad));
        }
    }
}

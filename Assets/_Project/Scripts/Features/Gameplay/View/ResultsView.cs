using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// Text for the results screen, already in the current language.
    public struct ResultsDisplay
    {
        public string Title;
        public string ItemsScore;
        public string TimeBonus;
        public string Total;
        /// Contamination rate line (M1).
        public string Contamination;
        public int Stars;
        /// Challenge mode has no stars.
        public bool HideStars;
        public string Fact;
        public string NextLabel;
        public bool ShowMenuButton;
    }

    /// Level Complete screen (storyboard Scene 6): score breakdown, contamination rate, stars and a recycling
    /// fact (D11, D14, M1). Challenge mode reuses it for the end of a run.
    public class ResultsView : MonoBehaviour
    {
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] TMP_Text itemsScoreLabel;
        [SerializeField] TMP_Text timeBonusLabel;
        [SerializeField] TMP_Text totalLabel;
        [SerializeField] TMP_Text contaminationLabel;
        [SerializeField] GameObject starsGroup;
        [SerializeField] Image[] stars;
        [SerializeField] Color starOnColor = new(1f, 0.76f, 0.15f);
        [SerializeField] Color starOffColor = new(0.8f, 0.8f, 0.8f);
        [SerializeField] TMP_Text factLabel;
        [SerializeField] Button nextButton;
        [SerializeField] TMP_Text nextButtonLabel;
        [SerializeField] Button menuButton;

        public event Action NextClicked;
        public event Action MenuClicked;

        void Awake()
        {
            nextButton.onClick.AddListener(() => NextClicked?.Invoke());
            menuButton.onClick.AddListener(() => MenuClicked?.Invoke());
        }

        public void Show(ResultsDisplay display)
        {
            titleLabel.text = display.Title;
            itemsScoreLabel.text = display.ItemsScore;
            timeBonusLabel.text = display.TimeBonus;
            totalLabel.text = display.Total;
            contaminationLabel.text = display.Contamination;
            starsGroup.SetActive(!display.HideStars);
            for (var i = 0; i < stars.Length; i++) stars[i].color = i < display.Stars ? starOnColor : starOffColor;
            factLabel.text = display.Fact;

            nextButtonLabel.text = display.NextLabel;
            menuButton.gameObject.SetActive(display.ShowMenuButton);
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}

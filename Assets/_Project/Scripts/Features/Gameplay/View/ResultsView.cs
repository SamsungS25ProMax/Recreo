using System;
using System.Collections;
using System.Collections.Generic;
using Recreo.Common;
using Recreo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Recreo.Gameplay
{
    /// D97 (13 Dec 2026): the picture beside the Next button's word, which changes with where the button leads.
    public enum ResultsNextIcon { Next, Finish, Town, Again }

    /// Text for the results screen, already in the current language.
    public struct ResultsDisplay
    {
        public string Title;
        public string ItemsScore;
        public string TimeBonus;
        public string Total;
        /// The total as a number and its text with one {0} (e.g. "Jumlah: {0}"), so the card can count it up (D37).
        /// An empty TotalFormat shows Total as it is.
        public int TotalValue;
        public string TotalFormat;
        /// The level's best total (D38). Empty hides the line (Challenge mode).
        public string Best;
        /// The total beat the level's best: shows the "New best!" badge (D38).
        public bool IsNewBest;
        /// "Rank up! [title]" when this result raised the rank (D38). Empty hides the badge.
        public string RankUp;
        /// Items that disappeared before they were sorted (D27).
        public string Missed;
        public int Stars;
        /// Challenge mode has no stars.
        public bool HideStars;
        public string Fact;
        public string NextLabel;
        /// The Next button's icon (D97): the arrow, the tick (Finish), the house (To Town) or the round arrow (Play Again).
        public ResultsNextIcon NextIcon;
        public bool ShowMenuButton;
        /// Levels only: play the same level again (D34).
        public bool ShowRetryButton;
        /// Challenge only: "Golden items: N of M" (D40). Empty hides the line.
        public string Golden;
        /// Challenge only: the leaderboard place, or how to join it (D41). Empty hides the line.
        public string Leaderboard;
        /// D89: the collection report, a column on the right of the card (levels only; hidden in Challenge).
        public bool ShowReport;
        /// The verdict ("All bins clean ..." or "1 bin contaminated: ..."). Empty hides it (Level 1: contamination off).
        public string Verdict;
        /// The mistakes, one row each in a list that scrolls (D128). Empty: the "no mistakes" line.
        public ResultsMistake[] Mistakes;
        /// The line shown when there are no mistakes.
        public string NoMistakes;
    }

    /// One mistake in the collection report (D128): the item and its right bin, as pictures and words.
    public struct ResultsMistake
    {
        public Sprite ItemPicture;
        public string Item;
        public Sprite BinPicture;
        public string Bin;
        public Color BinColour;
    }

    /// Level Complete screen (storyboard Scene 6): score breakdown, the level's best, stars and a recycling fact (D11, D14,
    /// D38, M1), with Menu, Retry (D34) and Next; since D89 (3 Dec 2026) a collection report beside the card (the verdict
    /// on contaminated bins and the list of mistakes), for which the card moves left. Challenge mode reuses it for the end
    /// of a run (no report). The card pops in (D37), then reveals itself in order (real time): the total counts up, the stars pop in
    /// one by one, then the "New best!" and "Rank up!" badges, then the buttons fade in. A tap anywhere on the panel
    /// skips to the end; with Reduce animations everything shows at once.
    public class ResultsView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] TMP_Text itemsScoreLabel;
        [SerializeField] TMP_Text timeBonusLabel;
        [SerializeField] TMP_Text totalLabel;
        [SerializeField] TMP_Text bestLabel;
        [SerializeField] TMP_Text missedLabel;
        [Header("Two-column tally slip (optional)")]
        [SerializeField] TMP_Text itemsValueLabel;
        [SerializeField] TMP_Text timeBonusValueLabel;
        [SerializeField] TMP_Text totalValueLabel;
        [SerializeField] TMP_Text metaLabel;
        [Tooltip("Challenge only: the golden-items line, in the space the stars use in a level (D40).")]
        [SerializeField] TMP_Text goldenLabel;
        [Tooltip("Challenge only: the leaderboard line, under the golden line (D41).")]
        [SerializeField] TMP_Text leaderboardLabel;
        [Header("Collection report (D89)")]
        [Tooltip("The results card (Card); moved left by Card Shift while the report shows beside it.")]
        [SerializeField] RectTransform card;
        [Tooltip("How far the card moves left while the report shows, so the two are centred together.")]
        [SerializeField] float cardShift = -272f;
        [Tooltip("Card/Report: the column on the card's right (saved switched off).")]
        [SerializeField] GameObject reportColumn;
        [SerializeField] TMP_Text verdictLabel;
        [Tooltip("Card/Report/MistakesPanel/List: scrolls when the mistakes don't fit (D128).")]
        [SerializeField] ScrollRect mistakesList;
        [Tooltip("UI_MistakeRow, copied into the list once for each mistake.")]
        [SerializeField] MistakeRowView mistakeRowPrefab;
        [SerializeField] TMP_Text noMistakesLabel;
        [SerializeField] GameObject starsGroup;
        [SerializeField] Image[] stars;
        [SerializeField] Sprite starOnSprite;
        [SerializeField] Sprite starOffSprite;
        [SerializeField] Color starOnColor = new(1f, 0.76f, 0.15f);
        [SerializeField] Color starOffColor = new(0.8f, 0.8f, 0.8f);
        [SerializeField] TMP_Text factLabel;
        [SerializeField] Button nextButton;
        [SerializeField] TMP_Text nextButtonLabel;
        [SerializeField] Button menuButton;
        [SerializeField] Button retryButton;

        [Header("The Next button's icon (D97)")]
        [Tooltip("NextButton/Icon: its picture follows the button's word (Results Display → Next Icon).")]
        [SerializeField] Image nextButtonIcon;
        [SerializeField] Sprite nextIcon;
        [SerializeField] Sprite finishIcon;
        [SerializeField] Sprite townIcon;
        [SerializeField] Sprite againIcon;

        [Header("Badges beside the stars (D38)")]
        [SerializeField] RectTransform newBestBadge;
        [SerializeField] RectTransform rankUpBadge;
        [SerializeField] TMP_Text rankUpLabel;

        [Header("Reveal (D37)")]
        [Tooltip("The row of buttons; it fades in last.")]
        [SerializeField] CanvasGroup buttonsGroup;
        [SerializeField, Min(0f)] float startDelaySeconds = 0.2f;
        [SerializeField, Min(0f)] float countSeconds = 0.6f;
        [SerializeField, Min(0f)] float stepSeconds = 0.15f;
        [SerializeField, Min(0f)] float popSeconds = 0.3f;
        [Tooltip("D110: rubber-stamp slam duration for the Collection Report column.")]
        [SerializeField, Min(0f)] float reportStampSeconds = 0.24f;
        [SerializeField, Min(0f)] float buttonsFadeSeconds = 0.2f;

        ResultsDisplay shown;
        Coroutine reveal;
        bool revealing;
        CanvasGroup reportGroup;
        float cardRestY;
        bool hasCardRestY;
        readonly List<MistakeRowView> mistakeRows = new();

        public event Action NextClicked;
        public event Action MenuClicked;
        public event Action RetryClicked;
        /// A star appeared during the reveal; true if it is lit (for its sound).
        public event Action<bool> StarShown;
        public event Action NewBestShown;
        public event Action RankUpShown;

        void Awake()
        {
            nextButton.onClick.AddListener(() => NextClicked?.Invoke());
            menuButton.onClick.AddListener(() => MenuClicked?.Invoke());
            retryButton.onClick.AddListener(() => RetryClicked?.Invoke());
        }

        /// Challenge only: changes the leaderboard line on an open card, e.g. once a nickname has been chosen (D50).
        public void SetLeaderboardLine(string line)
        {
            leaderboardLabel.text = line;
            leaderboardLabel.gameObject.SetActive(!string.IsNullOrEmpty(line));
        }

        Sprite IconFor(ResultsNextIcon kind) => kind switch
        {
            ResultsNextIcon.Finish => finishIcon,
            ResultsNextIcon.Town => townIcon,
            ResultsNextIcon.Again => againIcon,
            _ => nextIcon
        };

        static void SetRow(TMP_Text left, TMP_Text right, string full)
        {
            if (right == null)
            {
                if (left != null) left.text = full ?? string.Empty;
                return;
            }
            SplitPair(full, out var label, out var value);
            if (left != null) left.text = label;
            right.text = EvenDigits.InText(value);
        }

        static void SplitPair(string full, out string label, out string value)
        {
            if (string.IsNullOrEmpty(full)) { label = string.Empty; value = string.Empty; return; }
            var colon = full.IndexOf(':');
            if (colon < 0) { label = full; value = string.Empty; return; }
            label = full.Substring(0, colon).Trim();
            value = full.Substring(colon + 1).Trim();
        }

        public void Show(ResultsDisplay display)
        {
            shown = display;
            titleLabel.text = display.Title;
            SetRow(itemsScoreLabel, itemsValueLabel, display.ItemsScore);
            SetRow(timeBonusLabel, timeBonusValueLabel, display.TimeBonus);
            if (metaLabel != null)
            {
                var hasBest = !string.IsNullOrEmpty(display.Best);
                var hasMissed = !string.IsNullOrEmpty(display.Missed);
                metaLabel.text = hasBest && hasMissed ? $"{display.Best}   |   {display.Missed}"
                    : hasBest ? display.Best : display.Missed ?? string.Empty;
                metaLabel.gameObject.SetActive(hasBest || hasMissed);
                if (bestLabel != null) bestLabel.gameObject.SetActive(false);
                if (missedLabel != null) missedLabel.gameObject.SetActive(false);
            }
            else
            {
                bestLabel.text = display.Best;
                bestLabel.gameObject.SetActive(!string.IsNullOrEmpty(display.Best));
                missedLabel.text = display.Missed;
            }
            goldenLabel.text = display.Golden;
            goldenLabel.gameObject.SetActive(!string.IsNullOrEmpty(display.Golden));
            SetLeaderboardLine(display.Leaderboard);
            starsGroup.SetActive(!display.HideStars);
            for (var i = 0; i < stars.Length; i++)
            {
                var on = i < display.Stars;
                if (starOnSprite != null && starOffSprite != null)
                {
                    stars[i].sprite = on ? starOnSprite : starOffSprite;
                    stars[i].color = Color.white;
                }
                else stars[i].color = on ? starOnColor : starOffColor;
            }
            factLabel.text = display.Fact;

            nextButtonLabel.text = display.NextLabel;
            var icon = IconFor(display.NextIcon);
            if (nextButtonIcon != null && icon != null) nextButtonIcon.sprite = icon;
            menuButton.gameObject.SetActive(display.ShowMenuButton);
            retryButton.gameObject.SetActive(display.ShowRetryButton);

            rankUpLabel.text = display.RankUp;
            newBestBadge.gameObject.SetActive(display.IsNewBest);
            rankUpBadge.gameObject.SetActive(!string.IsNullOrEmpty(display.RankUp));
            ShowReport(display);

            PopupPanel.SetOpen(gameObject, true);
            StopReveal();
            if (UiTween.Reduced || !isActiveAndEnabled)
            {
                ShowEndState();
                return;
            }
            reveal = StartCoroutine(Reveal());
        }

        public void Hide()
        {
            StopReveal();
            PopupPanel.SetOpen(gameObject, false);
        }

        // D89: the collection report beside the card: the verdict, then the mistakes in a list that scrolls. The card moves left
        // so the two stay centred; without the report (Challenge) it stays in the middle.
        void ShowReport(ResultsDisplay display)
        {
            if (reportColumn == null) return;
            reportColumn.SetActive(display.ShowReport);
            if (card != null)
            {
                if (!hasCardRestY) { cardRestY = card.anchoredPosition.y; hasCardRestY = true; }
                card.anchoredPosition = new Vector2(display.ShowReport ? cardShift : 0f, cardRestY);
            }
            if (!display.ShowReport) return;

            EnsureReportGroup();

            if (verdictLabel != null)
            {
                verdictLabel.text = display.Verdict;
                verdictLabel.gameObject.SetActive(!string.IsNullOrEmpty(display.Verdict));
            }
            var mistakes = display.Mistakes ?? Array.Empty<ResultsMistake>();
            noMistakesLabel.text = display.NoMistakes;
            noMistakesLabel.gameObject.SetActive(mistakes.Length == 0);
            while (mistakeRows.Count < mistakes.Length) mistakeRows.Add(Instantiate(mistakeRowPrefab, mistakesList.content));
            for (var i = 0; i < mistakeRows.Count; i++)
            {
                mistakeRows[i].gameObject.SetActive(i < mistakes.Length);
                if (i < mistakes.Length) mistakeRows[i].Show(mistakes[i]);
            }
            mistakesList.StopMovement();
            mistakesList.content.anchoredPosition = Vector2.zero;
        }

        /// A tap on the panel (not on a button) during the reveal jumps to the end.
        public void OnPointerClick(PointerEventData eventData)
        {
            if (!revealing) return;

            StopReveal();
            ShowEndState();
        }

        IEnumerator Reveal()
        {
            revealing = true;
            var counts = !string.IsNullOrEmpty(shown.TotalFormat);
            var totalTarget = totalValueLabel != null ? totalValueLabel : totalLabel;
            string totalFormat;
            if (totalValueLabel != null)
            {
                SplitPair(shown.Total, out var label, out var value);
                totalLabel.text = label;
                totalFormat = EvenDigits.InFormat("{0}");
                totalValueLabel.text = counts ? string.Format(totalFormat, 0) : EvenDigits.InText(value);
            }
            else
            {
                totalFormat = EvenDigits.InFormat(shown.TotalFormat);   // D96: even-width digits while it counts up
                totalLabel.text = counts ? string.Format(totalFormat, 0) : EvenDigits.InText(shown.Total);
            }
            foreach (var star in stars) star.transform.localScale = Vector3.zero;
            newBestBadge.localScale = Vector3.zero;
            rankUpBadge.localScale = Vector3.zero;
            if (shown.ShowReport && reportColumn != null) ApplyReportStamp(0f);
            SetButtonsVisible(false);

            yield return new WaitForSecondsRealtime(startDelaySeconds);
            if (counts) yield return UiTween.CountUp(totalTarget, totalFormat, 0, shown.TotalValue, countSeconds, true);

            if (!shown.HideStars)
            {
                for (var i = 0; i < stars.Length; i++)
                {
                    StartCoroutine(Pop(stars[i].transform));
                    StarShown?.Invoke(i < shown.Stars);
                    yield return new WaitForSecondsRealtime(stepSeconds);
                }
            }
            if (shown.IsNewBest)
            {
                StartCoroutine(Pop(newBestBadge));
                NewBestShown?.Invoke();
                yield return new WaitForSecondsRealtime(stepSeconds);
            }
            if (!string.IsNullOrEmpty(shown.RankUp))
            {
                StartCoroutine(Pop(rankUpBadge));
                RankUpShown?.Invoke();
                yield return new WaitForSecondsRealtime(stepSeconds);
            }
            if (shown.ShowReport && reportColumn != null)
                yield return StampReport();

            buttonsGroup.blocksRaycasts = true;
            buttonsGroup.interactable = true;
            yield return UiTween.Fade(buttonsGroup, 1f, buttonsFadeSeconds, true);
            revealing = false;
            reveal = null;
        }

        // Real time, like the card itself: grows past full size, then settles.
        IEnumerator Pop(Transform target) =>
            UiTween.Run(popSeconds, true, Ease.OutBack, k => target.localScale = Vector3.one * k);

        // D110: Collection Report slams onto the desk like a heavy rubber stamp, giving the main card a tiny thud on impact.
        IEnumerator StampReport()
        {
            var thudPlayed = false;
            yield return UiTween.Run(reportStampSeconds, true, Ease.Linear, k =>
            {
                ApplyReportStamp(k);
                if (!thudPlayed && k >= 0.65f)
                {
                    thudPlayed = true;
                    if (card != null) StartCoroutine(CardThud());
                }
            });
            ApplyReportStamp(1f);
        }

        IEnumerator CardThud()
        {
            if (card == null) yield break;
            var rest = new Vector2(shown.ShowReport ? cardShift : 0f, hasCardRestY ? cardRestY : card.anchoredPosition.y);
            yield return UiTween.Run(0.14f, true, Ease.Linear, k =>
            {
                var bump = Mathf.Sin(k * Mathf.PI) * (1f - k * 0.5f) * 6f;
                card.anchoredPosition = rest + new Vector2(-bump * 0.6f, -bump);
            });
            card.anchoredPosition = rest;
        }

        void ApplyReportStamp(float progress)
        {
            if (reportColumn == null) return;
            TactileMotion.StampSlam(progress, out var s, out var tilt, out var a);
            var rt = reportColumn.transform;
            rt.localScale = Vector3.one * s;
            rt.localEulerAngles = new Vector3(0f, 0f, tilt);
            EnsureReportGroup();
            if (reportGroup != null) reportGroup.alpha = a;
        }

        void EnsureReportGroup()
        {
            if (reportGroup != null || reportColumn == null) return;
            if (!reportColumn.TryGetComponent(out reportGroup))
                reportGroup = reportColumn.AddComponent<CanvasGroup>();
        }

        void StopReveal()
        {
            if (reveal != null) StopCoroutine(reveal);
            reveal = null;
            revealing = false;
            StopAllCoroutines(); // the star and badge pops started by the reveal
        }

        void ShowEndState()
        {
            if (totalValueLabel != null) SetRow(totalLabel, totalValueLabel, shown.Total);
            else totalLabel.text = EvenDigits.InText(shown.Total);   // the same even digits as the count-up (D96)
            foreach (var star in stars) star.transform.localScale = Vector3.one;
            newBestBadge.localScale = Vector3.one;
            rankUpBadge.localScale = Vector3.one;
            if (shown.ShowReport && reportColumn != null) ApplyReportStamp(1f);
            if (card != null && hasCardRestY)
                card.anchoredPosition = new Vector2(shown.ShowReport ? cardShift : 0f, cardRestY);
            SetButtonsVisible(true);
        }

        void SetButtonsVisible(bool visible)
        {
            buttonsGroup.alpha = visible ? 1f : 0f;
            buttonsGroup.blocksRaycasts = visible;
            buttonsGroup.interactable = visible;
        }
    }
}

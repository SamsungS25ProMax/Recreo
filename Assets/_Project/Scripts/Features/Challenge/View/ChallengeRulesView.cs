using System;
using Recreo.Common;
using Recreo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Challenge
{
    /// Pre-run Challenge rules card: shows one short rule at a time with Previous/Next arrows and an OK button,
    /// shown once on entering Challenge so the play field stays uncluttered.
    public class ChallengeRulesView : MonoBehaviour
    {
        static readonly string[] RuleKeys = { "challenge.rule1", "challenge.rule2", "challenge.rule3" };

        [SerializeField] TMP_Text bodyLabel;
        [SerializeField] TMP_Text pageLabel;
        [SerializeField] Button prevButton;
        [SerializeField] Button nextButton;
        [SerializeField] Button okButton;

        ILocalizationService text;
        Action onOk;
        int page;

        void Awake()
        {
            if (prevButton != null) prevButton.onClick.AddListener(() => Step(-1));
            if (nextButton != null) nextButton.onClick.AddListener(() => Step(1));
            if (okButton != null) okButton.onClick.AddListener(OnOk);
        }

        public void Show(ILocalizationService localization, Action onDismissed)
        {
            text = localization;
            onOk = onDismissed;
            page = 0;
            Refresh();
            PopupPanel.SetOpen(gameObject, true);
        }

        void Step(int delta)
        {
            var next = Mathf.Clamp(page + delta, 0, RuleKeys.Length - 1);
            if (next == page) return;
            page = next;
            Refresh();
        }

        void Refresh()
        {
            if (bodyLabel != null && text != null) bodyLabel.text = text.Get(RuleKeys[page]);
            if (pageLabel != null) pageLabel.text = $"{page + 1} / {RuleKeys.Length}";
            if (prevButton != null) prevButton.interactable = page > 0;
            if (nextButton != null) nextButton.interactable = page < RuleKeys.Length - 1;
        }

        void OnOk()
        {
            PopupPanel.SetOpen(gameObject, false);
            var cb = onOk;
            onOk = null;
            cb?.Invoke();
        }
    }
}

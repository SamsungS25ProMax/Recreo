using System.Collections;
using Recreo.Common;
using TMPro;
using UnityEngine;

namespace Recreo.Gameplay
{
    /// "x3 berturut-turut!" — pops up for a moment when the player sorts several items right first time in a
    /// row (D32). Display only. In Challenge mode a "Combo!" label shows next to it while the combo is on (D40).
    [RequireComponent(typeof(CanvasGroup))]
    public class StreakView : MonoBehaviour
    {
        [SerializeField] TMP_Text label;
        [Tooltip("Optional \"Combo!\" label beside the streak text (Challenge mode, D40).")]
        [SerializeField] GameObject comboLabel;
        [Tooltip("On: the text keeps its saved look (the final rush's ink on paper, D119). Off: gold with a dark outline.")]
        [SerializeField] bool ownLook;
        [SerializeField] float showSeconds = 1.1f;
        [SerializeField] float fadeSeconds = 0.3f;

        CanvasGroup group;
        Coroutine routine;

        void Awake()
        {
            group = GetComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;
            if (comboLabel != null) comboLabel.SetActive(false);
            if (label != null && !ownLook)
            {
                // High-contrast gold fill with warm dark outline so streak callouts pop cleanly over light skies.
                label.color = new Color(1f, 0.86f, 0.28f, 1f);
                label.outlineWidth = 0.24f;
                label.outlineColor = new Color32(42, 28, 18, 245);
            }
        }

        /// combo: also show the "Combo!" label (Challenge mode).
        public void Show(string text, bool combo = false)
        {
            label.text = text;
            if (comboLabel != null) comboLabel.SetActive(combo);
            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(Run());
        }

        public void Hide()
        {
            if (routine != null) StopCoroutine(routine);
            routine = null;
            group.alpha = 0f;
        }

        IEnumerator Run()
        {
            group.alpha = 1f;
            yield return UiTween.Scale(transform, 0.7f, 1f, 0.2f);
            yield return new WaitForSeconds(showSeconds);
            for (var t = 0f; t < fadeSeconds; t += Time.deltaTime)
            {
                group.alpha = 1f - t / fadeSeconds;
                yield return null;
            }
            group.alpha = 0f;
            routine = null;
        }
    }
}

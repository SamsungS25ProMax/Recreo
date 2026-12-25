using System;
using Recreo.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Recreo.Common
{
    /// D108 (18 Dec 2026): picks the smallest fixed-width crumpled cardboard sprite that fits a label's width
    /// (title plates in 4 widths, main menu hover tooltips in 3 widths, town hint bar in 2 widths) and sizes the
    /// RectTransform to that exact option so the sprite is never stretched.
    /// Refreshes on enable, on language switch, and whenever the child label text changes.
    [RequireComponent(typeof(Image))]
    public class CrumpledWidthPicker : MonoBehaviour
    {
        [Serializable]
        public struct Option
        {
            public float width;
            public float height;
            public Sprite sprite;
        }

        [SerializeField] Option[] options = Array.Empty<Option>();
        [SerializeField] TMP_Text label;
        [SerializeField] float extraWidth;

        Image image;
        RectTransform rect;
        ILocalizationService localization;
        string lastText;

        public Option[] Options => options;

        void Awake()
        {
            image = GetComponent<Image>();
            rect = (RectTransform)transform;
        }

        void OnEnable()
        {
            if (Services.TryGet(out localization)) localization.LanguageChanged += Refresh;
            Refresh();
        }

        void OnDisable()
        {
            if (localization != null) localization.LanguageChanged -= Refresh;
        }

        void LateUpdate()
        {
            if (label != null && label.text != lastText) Refresh();
        }

        /// Picks the smallest option whose width >= neededWidth, or the last (largest) option if none fits.
        /// Assumes options are sorted ascending by width. Returns -1 when list is null or empty.
        public static int PickIndex(float neededWidth, Option[] list)
        {
            if (list == null || list.Length == 0) return -1;
            for (var i = 0; i < list.Length; i++)
                if (list[i].width >= neededWidth) return i;
            return list.Length - 1;
        }

        /// Measures the label plus layout padding and non-label siblings, then applies the matching fixed-size sprite.
        public void Refresh()
        {
            if (options == null || options.Length == 0) return;
            if (image == null) image = GetComponent<Image>();
            if (rect == null) rect = (RectTransform)transform;
            if (label == null) label = GetComponentInChildren<TMP_Text>(true);

            var pad = extraWidth;
            var layout = GetComponent<HorizontalLayoutGroup>();
            if (layout != null)
            {
                if (pad <= 0f) pad = layout.padding.left + layout.padding.right;
                var activeChildren = 0;
                for (var i = 0; i < transform.childCount; i++)
                {
                    var child = transform.GetChild(i) as RectTransform;
                    if (child == null || !child.gameObject.activeSelf) continue;
                    activeChildren++;
                    if (label != null && child == label.rectTransform) continue;
                    pad += child.rect.width;
                }
                if (activeChildren > 1) pad += layout.spacing * (activeChildren - 1);
            }

            var textWidth = 0f;
            if (label != null)
            {
                lastText = label.text;
                // Measure at the label's target font size (fontSizeMax when auto-sizing is enabled so choosing a wider
                // plate lets the text stay full-size instead of staying shrunk from a smaller plate).
                var measureSize = label.enableAutoSizing ? label.fontSizeMax : label.fontSize;
                var prevAuto = label.enableAutoSizing;
                var prevSize = label.fontSize;
                if (prevAuto)
                {
                    label.enableAutoSizing = false;
                    label.fontSize = measureSize;
                }
                textWidth = label.GetPreferredValues(lastText ?? "").x;
                if (prevAuto)
                {
                    label.fontSize = prevSize;
                    label.enableAutoSizing = true;
                }
            }

            var index = PickIndex(textWidth + pad, options);
            if (index < 0) return;

            var chosen = options[index];
            if (chosen.sprite != null && image.sprite != chosen.sprite)
            {
                image.sprite = chosen.sprite;
                image.type = Image.Type.Simple;
                image.preserveAspect = false;
                image.pixelsPerUnitMultiplier = 1f;
            }
            if (chosen.width > 0f)
                rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, chosen.width);
            if (chosen.height > 0f)
                rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, chosen.height);

            if (TryGetComponent<LayoutElement>(out var element))
            {
                if (chosen.width > 0f) element.preferredWidth = element.minWidth = chosen.width;
                if (chosen.height > 0f) element.preferredHeight = element.minHeight = chosen.height;
            }
        }
    }
}

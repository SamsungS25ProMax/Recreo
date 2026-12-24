using System;
using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;
using UnityEngine;

namespace Recreo.Gameplay
{
    /// Stops the whole game while the hint card is read (D128: testers had no time to read the old banner while the
    /// clock ran). Levels and the tutorial only; Challenge has no card, so its run never stops. Each item shows its card
    /// once per level, so a repeated mistake doesn't interrupt again (its right bin still glows green).
    public class HintController : IDisposable
    {
        readonly HintView view;
        readonly HudView hud;
        readonly CategoryCatalog catalog;
        readonly ILocalizationService text;
        readonly HashSet<WasteItemData> seen = new();
        bool open;

        public HintController(HintView view, HudView hud, CategoryCatalog catalog, ILocalizationService text)
        {
            this.view = view;
            this.hud = hud;
            this.catalog = catalog;
            this.text = text;
            view.Closed += OnClosed;
        }

        /// A new level: every item may show its card again.
        public void Reset() => seen.Clear();

        public void Show(WasteItemData item)
        {
            if (!seen.Add(item)) return;
            open = true;
            Time.timeScale = 0f;
            hud.SetPauseEnabled(false);
            view.Show(item.Icon, text.Get(TextKeys.ItemName(item)), catalog.Get(item.Category).BinPicture,
                text.Get(TextKeys.CategoryName(item.Category)), GuideMessage.Reason(item, text));
        }

        void OnClosed()
        {
            open = false;
            Time.timeScale = 1f;
            hud.SetPauseEnabled(true);
        }

        public void Dispose()
        {
            view.Closed -= OnClosed;
            if (open) Time.timeScale = 1f;
        }
    }
}

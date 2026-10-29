using System;
using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace Recreo.Gameplay
{
    /// Shows an ItemField's items on screen (D27), for the levels and Challenge mode alike. It creates a card
    /// where each item appears, keeps track of which card is which item, reports drops and misses, and plays the
    /// results: into the bin, back where it came from, or flying to its correct bin when missed. It holds no
    /// rules: SortingController and ChallengeController decide, then call Accept, Reject or ShowMissed.
    public class ItemFieldPresenter : IDisposable
    {
        /// An item blinks for its last seconds before it disappears.
        public const float WarningSeconds = 2f;
        /// Items don't appear closer than this to each other (canvas units).
        const float MinDistance = 230f;

        readonly ItemLayerView layer;
        readonly IReadOnlyList<BinView> bins;
        readonly HintView hint;
        readonly ILocalizationService text;
        readonly Random random;
        readonly Dictionary<FieldItem, DraggableItemView> views = new();
        readonly Dictionary<DraggableItemView, FieldItem> items = new();
        readonly List<Vector2> taken = new();
        readonly HashSet<FieldItem> warned = new();
        ItemField field;
        FieldItem guideItem;

        public ItemFieldPresenter(ItemLayerView layer, IReadOnlyList<BinView> bins, HintView hint,
            ILocalizationService text, Random random)
        {
            this.layer = layer;
            this.bins = bins;
            this.hint = hint;
            this.text = text;
            this.random = random;

            foreach (var bin in bins) bin.ItemDropped += OnItemDropped;
        }

        /// An item was dropped on a bin. The controller judges it.
        public event Action<FieldItem, BinView> Dropped;
        /// An item's time ran out (it has already left the field). The controller applies the rule, then calls ShowMissed.
        public event Action<FieldItem> Missed;

        public void Bind(ItemField newField)
        {
            Unbind();
            field = newField;
            field.Spawned += OnSpawned;
            field.Expired += OnExpired;
        }

        public void Unbind()
        {
            if (field == null) return;

            field.Spawned -= OnSpawned;
            field.Expired -= OnExpired;
            field = null;
        }

        /// Every frame: blink the items whose time is nearly up (and announce each one once, for its sound).
        public void Tick()
        {
            foreach (var pair in views)
            {
                var warn = !pair.Key.Held && pair.Key.IsAboutToVanish(WarningSeconds);
                pair.Value.SetWarning(warn);
                if (warn && warned.Add(pair.Key)) EventBus<ItemWarned>.Publish(new ItemWarned());
            }
        }

        /// kind: Correct for normal points; Challenge mode passes Bonus (combo) or Golden (D40).
        public void Accept(FieldItem item, BinView bin, string feedback, BinFeedback kind = BinFeedback.Correct)
        {
            var view = Take(item);
            ClearGuideFor(item);
            bin.ShowFeedback(feedback, kind);
            if (view != null) view.AcceptInto(bin.DropPoint, () => Object.Destroy(view.gameObject));
        }

        /// Shows an item's card as golden (Challenge mode, D40): gold frame, glow and a short sparkle.
        public void MarkGolden(FieldItem item)
        {
            if (views.TryGetValue(item, out var view)) view.SetGolden(true);
        }

        /// Wrong bin: the item goes back; guide is the guide message, or null for a plain "try again".
        public void Reject(FieldItem item, BinView bin, string feedback, string guide)
        {
            if (views.TryGetValue(item, out var view)) view.ReturnHome();
            bin.ShowFeedback(feedback, BinFeedback.Wrong);
            if (guide == null) return;

            hint.Show(guide);
            guideItem = item;
            foreach (var b in bins) b.SetHighlighted(b.Category == item.Data.Category);
        }

        /// A drop that can't be judged any more (end of a level or run): just send the item back.
        public void ReturnHome(FieldItem item)
        {
            if (views.TryGetValue(item, out var view)) view.ReturnHome();
        }

        /// A missed item shows a short note, flies into its correct bin (D32) and disappears; the bin shows
        /// the feedback when it lands.
        public void ShowMissed(FieldItem item, string note, string feedback)
        {
            var view = Take(item);
            ClearGuideFor(item);
            var bin = BinFor(item.Data.Category);
            if (view == null) return;

            if (bin == null || !bin.isActiveAndEnabled)
            {
                view.FadeOut(() => Object.Destroy(view.gameObject));
                return;
            }
            view.VanishInto(bin.DropPoint, note, () =>
            {
                bin.ShowFeedback(feedback, BinFeedback.Missed);
                Object.Destroy(view.gameObject);
            });
        }

        /// Removes every card (end of a Challenge run, or Play Again).
        public void ClearAll()
        {
            foreach (var view in new List<DraggableItemView>(items.Keys))
            {
                Unhook(view);
                view.FadeOut(() => Object.Destroy(view.gameObject));
            }
            views.Clear();
            items.Clear();
            taken.Clear();
            warned.Clear();
            ClearGuide();
        }

        public void ClearGuide()
        {
            hint.Hide();
            foreach (var bin in bins) bin.SetHighlighted(false);
            guideItem = null;
        }

        void OnSpawned(FieldItem item)
        {
            taken.Clear();
            foreach (var v in views.Values) taken.Add(v.Home);

            var view = layer.Create();
            view.SetHome(SpawnPositions.Pick(layer.SpawnArea, layer.Blocked, taken, MinDistance, random));
            view.Show(text.Get(TextKeys.ItemName(item.Data)), item.Data.Icon);
            view.DragStarted += OnDragStarted;
            view.DragEnded += OnDragEnded;
            views[item] = view;
            items[view] = item;
            EventBus<ItemAppeared>.Publish(new ItemAppeared());
        }

        void OnExpired(FieldItem item) => Missed?.Invoke(item);

        void OnItemDropped(BinView bin, DraggableItemView view)
        {
            if (items.TryGetValue(view, out var item)) Dropped?.Invoke(item, bin);
            else view.ReturnHome();
        }

        void OnDragStarted(DraggableItemView view)
        {
            if (field != null && items.TryGetValue(view, out var item)) field.SetHeld(item, true);
            EventBus<ItemPickedUp>.Publish(new ItemPickedUp());
        }

        void OnDragEnded(DraggableItemView view)
        {
            if (field != null && items.TryGetValue(view, out var item)) field.SetHeld(item, false);
        }

        DraggableItemView Take(FieldItem item)
        {
            if (!views.TryGetValue(item, out var view)) return null;

            views.Remove(item);
            items.Remove(view);
            warned.Remove(item);
            Unhook(view);
            return view;
        }

        void Unhook(DraggableItemView view)
        {
            view.DragStarted -= OnDragStarted;
            view.DragEnded -= OnDragEnded;
        }

        void ClearGuideFor(FieldItem item)
        {
            if (guideItem == item) ClearGuide();
        }

        BinView BinFor(WasteCategory category)
        {
            foreach (var bin in bins)
                if (bin.Category == category) return bin;
            return null;
        }

        public void Dispose()
        {
            foreach (var bin in bins) bin.ItemDropped -= OnItemDropped;
            foreach (var view in items.Keys) if (view != null) Unhook(view);
            Unbind();
        }
    }
}

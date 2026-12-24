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
    /// The item size, spacing, warning time and timer-outline look come from PlayFieldConfig, read as they are used,
    /// so a change in the Configuration window reaches the next item (the outline colour at once). FreeSpot finds a free place for
    /// the skill check token (D56).
    public class ItemFieldPresenter : IDisposable
    {
        readonly PlayFieldConfig look;
        readonly ItemLayerView layer;
        readonly IReadOnlyList<BinView> bins;
        readonly HintController hint;
        readonly ILocalizationService text;
        readonly Random random;
        readonly Dictionary<FieldItem, DraggableItemView> views = new();
        readonly Dictionary<DraggableItemView, FieldItem> items = new();
        readonly List<Vector2> taken = new();
        readonly HashSet<FieldItem> warned = new();
        ItemField field;
        FieldItem guideItem;
        bool frozen;
        // Missed items that can still be tapped while they fly to their bin (D54): their outline is left alone.
        readonly HashSet<FieldItem> rescuable = new();

        public ItemFieldPresenter(PlayFieldConfig look, ItemLayerView layer, IReadOnlyList<BinView> bins, HintController hint,
            ILocalizationService text, Random random)
        {
            this.look = look;
            this.layer = layer;
            this.bins = bins;
            this.hint = hint;
            this.text = text;
            this.random = random;

            foreach (var bin in bins) bin.ItemDropped += OnItemDropped;
        }

        /// How long the end of a level or run waits for the last animation (a missed item's note and flight) before
        /// the results open (PlayFieldConfig).
        public float ResultsDelaySeconds => look.ResultsDelaySeconds;
        /// How long a rescued item stays before it is missed for good (D54).
        public float RescueLifetimeSeconds => look.RescueLifetimeSeconds;

        /// An item was dropped on a bin. The controller judges it.
        public event Action<FieldItem, BinView> Dropped;
        /// An item's time ran out (it has already left the field). The controller applies the rule, then calls ShowMissed.
        public event Action<FieldItem> Missed;

        public void Bind(ItemField newField)
        {
            Unbind();
            hint?.Reset();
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

        /// Every frame: each item's timer outline shows its time left (D48); an item whose time is nearly up is
        /// announced once, for its sound.
        public void Tick(float deltaSeconds)
        {
            foreach (var pair in views)
            {
                var item = pair.Key;
                if (rescuable.Contains(item)) continue;
                var left = item.LifetimeSeconds > 0f ? item.TimeLeft / item.LifetimeSeconds : 0f;
                pair.Value.SetTimeLeft(left, frozen ? look.FreezeColor : LifetimeColour.For(left, look));
                var warn = !item.Held && item.IsAboutToVanish(look.WarningSeconds);
                pair.Value.SetUrgent(warn && !frozen);
                if (warn && warned.Add(item)) EventBus<ItemWarned>.Publish(new ItemWarned());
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

        /// Shows an item as a mystery item (D52): a silhouette and "???" until it is pointed at or picked up.
        public void MarkMystery(FieldItem item)
        {
            if (views.TryGetValue(item, out var view)) view.SetMystery(true, look.SilhouetteColor, look.MysteryRevealSeconds);
        }

        /// The Freeze power-up (D53): while on, every item's outline is icy blue (its countdown is held by the field).
        public void SetFrozen(bool on) => frozen = on;

        /// Shows an item as golden (Challenge mode, D40): a glow and a short sparkle.
        public void MarkGolden(FieldItem item)
        {
            if (views.TryGetValue(item, out var view)) view.SetGolden(true);
        }

        /// Wrong bin: the item goes back. With guide, the right bin glows green and the hint card stops the game (D128;
        /// Challenge has no card, only the glow).
        public void Reject(FieldItem item, BinView bin, string feedback, bool guide)
        {
            if (views.TryGetValue(item, out var view)) view.ReturnHome();
            bin.ShowFeedback(feedback, BinFeedback.Wrong);
            if (!guide) return;

            guideItem = item;
            foreach (var b in bins) b.SetHighlighted(b.Category == item.Data.Category);
            hint?.Show(item.Data);
        }

        /// A drop that can't be judged any more (end of a level or run): just send the item back.
        public void ReturnHome(FieldItem item)
        {
            if (views.TryGetValue(item, out var view)) view.ReturnHome();
        }

        /// A drop on a full bin (D64): the item goes back home and the bin says so; nothing is judged.
        public void Refuse(FieldItem item, BinView bin, string feedback)
        {
            if (views.TryGetValue(item, out var view)) view.ReturnHome();
            bin.ShowFeedback(feedback, BinFeedback.Missed);
        }

        /// A missed item shows a short note, flies into its correct bin (D32) and disappears; the bin shows
        /// the feedback when it lands. With rescued (D54), a tap on it while it holds and flies calls rescued (the
        /// controller decides, then calls Rescue), and landed is called if it lands; until then it stays on the field.
        public void ShowMissed(FieldItem item, string note, string feedback, Action rescued = null, Action landed = null)
        {
            if (!views.TryGetValue(item, out var view))
            {
                landed?.Invoke();
                return;
            }
            ClearGuideFor(item);
            var bin = BinFor(item.Data.Category);
            if (bin == null || !bin.isActiveAndEnabled)
            {
                Take(item);
                view.FadeOut(() => Object.Destroy(view.gameObject));
                landed?.Invoke();
                return;
            }

            if (rescued == null) Take(item);
            else rescuable.Add(item);
            view.VanishInto(bin.DropPoint, note, () =>
            {
                rescuable.Remove(item);
                Take(item);
                bin.ShowFeedback(feedback, BinFeedback.Missed);
                Object.Destroy(view.gameObject);
                landed?.Invoke();
            }, rescued, look.RescueWindowSeconds);
        }

        /// A rescued item (D54) glides back to its spot and can be dragged again.
        public void Rescue(FieldItem item)
        {
            if (!views.TryGetValue(item, out var view)) return;

            warned.Remove(item);
            rescuable.Remove(item);
            view.Rescue();
            view.SetTimeLeft(1f, frozen ? look.FreezeColor : LifetimeColour.For(1f, look));
        }

        /// The stray cat (D116): where an item lies, the item in his mouth, back in its place, or gone with him.
        public Vector2 HomeOf(FieldItem item) => views.TryGetValue(item, out var view) ? view.Home : Vector2.zero;

        public void Carry(FieldItem item, Vector2 position)
        {
            if (views.TryGetValue(item, out var view)) view.CarryTo(position);
        }

        public void PutBack(FieldItem item)
        {
            if (!views.TryGetValue(item, out var view)) return;
            view.SetInteractable(true);
            view.ReturnHome();
        }

        /// The tied bag (D117): a place new items keep away from, and an item that glides from there to its own place.
        public Vector2? KeepClear { get; set; }

        public void FlyFrom(FieldItem item, Vector2 position)
        {
            Carry(item, position);
            PutBack(item);
        }

        /// The passer-by (D120) lets go of an item: it flies at the screen, then lies in its own place.
        public void ThrowAtScreen(FieldItem item, System.Action hit, System.Action landed)
        {
            if (views.TryGetValue(item, out var view)) view.ThrowAtScreen(look.ThrownItemScale, hit, landed);
        }

        public void Stolen(FieldItem item, string feedback)
        {
            var view = Take(item);
            ClearGuideFor(item);
            if (view != null) Object.Destroy(view.gameObject);
            var bin = BinFor(item.Data.Category);
            if (bin != null && bin.isActiveAndEnabled) bin.ShowFeedback(feedback, BinFeedback.Missed);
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
            rescuable.Clear();
            ClearGuide();
        }

        public void ClearGuide()
        {
            foreach (var bin in bins) bin.SetHighlighted(false);
            guideItem = null;
        }

        /// The card showing item on screen, or null (the tutorial's hand points at it, D81).
        public RectTransform ViewOf(FieldItem item) =>
            item != null && views.TryGetValue(item, out var view) && view != null ? (RectTransform)view.transform : null;

        /// A free place on the field, away from the items on screen (and from extra, e.g. the token itself), for the
        /// skill check token (D56). Same rules as a new item's place.
        public Vector2 FreeSpot(params Vector2[] extra) => FreeSpotFor(look.ItemSize, extra);

        /// The same for something of another size (the tied bag, D117).
        public Vector2 FreeSpotFor(float size, params Vector2[] extra)
        {
            CollectTaken();
            taken.AddRange(extra);
            return SpawnPositions.Pick(layer.SpawnArea(size), layer.Blocked(size), taken, look.MinSpawnDistance, random);
        }

        void OnSpawned(FieldItem item)
        {
            CollectTaken();
            var size = look.ItemSize;
            var view = layer.Create();
            view.SetSize(size, look.ModelOverhang);
            view.SetHome(SpawnPositions.Pick(layer.SpawnArea(size), layer.Blocked(size), taken, look.MinSpawnDistance, random));
            view.Show(text.Get(TextKeys.ItemName(item.Data)), item.Data.Model, item.Data.Icon);
            view.SetOutlineStyle(look.OutlineWidth, look.DarkEdgeStrength, look.DarkEdgeWidth);
            view.SetTimeLeft(1f, LifetimeColour.For(1f, look));
            view.DragStarted += OnDragStarted;
            view.DragEnded += OnDragEnded;
            views[item] = view;
            items[view] = item;
            EventBus<ItemAppeared>.Publish(new ItemAppeared());
        }

        void CollectTaken()
        {
            taken.Clear();
            foreach (var v in views.Values) taken.Add(v.Home);
            if (KeepClear.HasValue) taken.Add(KeepClear.Value);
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
            // A lid left open by a drag that ended away from the bin closes (one taking an item in stays open).
            foreach (var bin in bins) bin.CloseLidIfIdle();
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

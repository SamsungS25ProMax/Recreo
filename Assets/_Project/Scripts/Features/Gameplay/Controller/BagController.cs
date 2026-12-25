using System;
using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;
using UnityEngine;

namespace Recreo.Gameplay
{
    /// The tied rubbish bag (D117), Level 1's obstacle: it lands on the field with the level's next items inside. A few
    /// taps open it and they all spill out at once. It never opens by itself: items left inside when the time runs out
    /// are missed like any other. The owner (SortingController or TutorialController) decides when it lands.
    public class BagController : IDisposable
    {
        readonly PlayFieldConfig look;
        readonly BagView view;
        readonly ItemFieldPresenter presenter;
        IReadOnlyList<WasteItemData> inside;
        ItemField field;
        Vector2 spot;
        int taps;

        public BagController(PlayFieldConfig look, BagView view, ItemFieldPresenter presenter)
        {
            this.look = look;
            this.view = view;
            this.presenter = presenter;
            view.Clicked += OnClicked;
        }

        public bool Busy => inside != null;
        /// The bag on screen, or null (the tutorial's hand points at it).
        public RectTransform Target => Busy ? (RectTransform)view.transform : null;

        /// It is open and its items are on the field.
        public event Action Opened;

        /// Drops a bag with up to count of the field's next items. False if one is already there or no item is left.
        public bool TryStart(ItemField newField, int count)
        {
            if (Busy || newField == null || newField.IsStopped) return false;
            var items = newField.Reserve(count);
            if (items.Count == 0) return false;

            inside = items;
            field = newField;
            taps = 0;
            spot = presenter.FreeSpotFor(look.BagSize);
            presenter.KeepClear = spot; // new items appear beside it
            view.Show(spot, look.BagSize);
            EventBus<BagLanded>.Publish(new BagLanded());
            return true;
        }

        /// It is gone at once (the level ended or started again).
        public void Reset()
        {
            inside = null;
            presenter.KeepClear = null;
            view.Hide();
        }

        void OnClicked()
        {
            if (!Busy || field.IsStopped) return;
            taps++;
            if (taps < look.BagTaps)
            {
                view.Shake((float)taps / look.BagTaps);
                EventBus<BagTapped>.Publish(new BagTapped());
                return;
            }

            var items = inside;
            inside = null;
            presenter.KeepClear = null;
            view.Open();
            foreach (var item in field.Spill(items)) presenter.FlyFrom(item, spot);
            EventBus<BagOpened>.Publish(new BagOpened());
            Opened?.Invoke();
        }

        public void Dispose() => view.Clicked -= OnClicked;
    }
}

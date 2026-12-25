using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;
using UnityEngine;
using Random = System.Random;

namespace Recreo.Gameplay
{
    /// The careless passer-by (D120), Level 3's obstacle: they walk past behind the bins, from either side, and throw one
    /// of the level's next items at the screen (two if LevelData says so). It hits the screen and drops to its place, where
    /// it is sorted like any other. Nothing has to be done about them, and taps go through them. The owner
    /// (SortingController or TutorialController) decides when they come and calls Tick on game time.
    public class PasserByController
    {
        readonly PlayFieldConfig look;
        readonly PasserByView view;
        readonly ItemFieldPresenter presenter;
        readonly Random random;
        readonly PasserByWalk walk = new();
        readonly Queue<WasteItemData> carried = new();
        ItemField field;
        FieldItem inHand;
        float throwTime = -1f; // seconds into a throw, or -1

        public PasserByController(PlayFieldConfig look, PasserByView view, ItemFieldPresenter presenter, Random random)
        {
            this.look = look;
            this.view = view;
            this.presenter = presenter;
            this.random = random;
        }

        public bool Busy => walk.Walking;

        /// Sends them past with up to count of the field's next items. False if they are already out or no item is left.
        public bool TryStart(ItemField newField, int count)
        {
            if (Busy || newField == null || newField.IsStopped) return false;
            foreach (var item in newField.Reserve(count)) carried.Enqueue(item);
            if (carried.Count == 0) return false;

            field = newField;
            throwTime = -1f;
            walk.Start(random.Next(2) == 0 ? 1 : -1, view.HalfScreen + look.PasserBySize * 0.4f, view.HalfScreen, carried.Count);
            view.Show(look.PasserBySize, walk.X);
            view.Place(walk.X, walk.Direction, -1f);
            EventBus<PasserByAppeared>.Publish(new PasserByAppeared());
            return true;
        }

        public void Tick(float deltaSeconds)
        {
            if (!Busy) return;

            if (throwTime >= 0f) throwTime += deltaSeconds;
            if (walk.Tick(deltaSeconds, look.PasserBySpeed) && carried.Count > 0)
            {
                throwTime = 0f;
                inHand = field.Spill(new[] { carried.Dequeue() })[0];
                field.SetHeld(inHand, true); // its countdown starts when it lies in its place
            }
            if (!Busy)
            {
                Reset();
                return;
            }

            view.Place(walk.X, walk.Direction, throwTime);
            if (inHand != null)
            {
                presenter.Carry(inHand, view.Hand);
                if (throwTime >= view.ReleaseSeconds) Release();
            }
            if (throwTime >= view.ThrowSeconds) throwTime = -1f;
        }

        void Release()
        {
            var (item, on) = (inHand, field);
            inHand = null;
            EventBus<ItemThrown>.Publish(new ItemThrown());
            presenter.ThrowAtScreen(item, () => EventBus<ItemHitScreen>.Publish(new ItemHitScreen()), () => on.SetHeld(item, false));
        }

        /// They are gone at once (the level ended or started again).
        public void Reset()
        {
            walk.Reset();
            carried.Clear();
            inHand = null;
            throwTime = -1f;
            view.Hide();
        }
    }
}

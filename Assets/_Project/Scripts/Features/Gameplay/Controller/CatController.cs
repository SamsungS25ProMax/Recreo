using System;
using Recreo.Core;
using Recreo.Data;
using UnityEngine;
using Random = System.Random;

namespace Recreo.Gameplay
{
    /// The stray cat (D116), the first obstacle: he runs in (or drops from above, D124), grabs an item and runs off with it. A tap on him sends him
    /// away and the item goes back to its place; if he gets off the screen, Escaped tells the owner (SortingController
    /// or TutorialController), which counts the miss. The owner decides when he comes (TryStart) and calls Tick on game
    /// time, so he stops with the pause menu and a skill check. The item's countdown waits while he carries it.
    public class CatController : IDisposable
    {
        readonly PlayFieldConfig look;
        readonly CatView view;
        readonly ItemFieldPresenter presenter;
        readonly Random random;
        readonly CatRun run = new();
        ItemField field;
        FieldItem item;
        float y;

        public CatController(PlayFieldConfig look, CatView view, ItemFieldPresenter presenter, Random random)
        {
            this.look = look;
            this.view = view;
            this.presenter = presenter;
            this.random = random;
            view.Clicked += OnClicked;
        }

        public bool Busy => run.State != CatState.Away;
        /// Where he is on screen, or null while he is away (the tutorial's hand points at him).
        public RectTransform Target => Busy ? (RectTransform)view.transform : null;

        /// He got away with this item: it is off the screen, still on the field.
        public event Action<FieldItem> Escaped;
        /// He was tapped in time.
        public event Action Stopped;
        /// He is off the screen without an item.
        public event Action Left;

        // Half of him past the edge of the screen, and the item in his mouth.
        float Edge => view.HalfScreen + look.CatSize * 0.5f + look.ItemSize * 0.5f;
        float Reach => look.CatSize * 0.44f;
        // The item hangs from his mouth by its top, so his face shows.
        float Hang => look.ItemSize * 0.16f;

        /// Sends him after an item. False if he is already out or no item on the field will do. mayDrop: half the time he
        /// drops from above instead of running in (not in the tutorial, where he is new).
        public bool TryStart(ItemField newField, bool mayDrop = false)
        {
            if (Busy || newField == null || newField.IsStopped) return false;
            var height = mayDrop && random.Next(2) == 0 ? view.ScreenHeight : 0f;
            item = CatRun.Pick(newField.Active, i => height > 0f ? height / look.CatFallSpeed
                : (Edge - Mathf.Abs(presenter.HomeOf(i).x)) / look.CatRunSpeed, random);
            if (item == null) return false;

            field = newField;
            var home = presenter.HomeOf(item);
            y = home.y;
            run.Start(home.x, Edge, Reach, height);
            view.Show(look.CatSize, run.X);
            Place();
            EventBus<CatAppeared>.Publish(new CatAppeared());
            return true;
        }

        public void Tick(float deltaSeconds)
        {
            if (!Busy) return;

            var there = false;
            foreach (var active in field.Active) there |= active == item;
            var speed = run.State switch
            {
                CatState.Falling => look.CatFallSpeed,
                CatState.Arriving => look.CatRunSpeed,
                CatState.Carrying => look.CatCarrySpeed,
                _ => look.CatFleeSpeed
            };
            var step = run.Tick(deltaSeconds, speed, there && !item.Held);
            Place();

            if (step == CatStep.Grabbed) field.SetHeld(item, true);
            if (run.State == CatState.Carrying) presenter.Carry(item, new Vector2(run.X + run.Direction * Reach, y - Hang));
            if (step == CatStep.None || step == CatStep.Grabbed) return;

            var stolen = item;
            Reset();
            if (step == CatStep.Escaped) Escaped?.Invoke(stolen);
            else Left?.Invoke();
        }

        // He carries at a trot, and gallops in and away.
        void Place() => view.Place(new Vector2(run.X, y + run.Height), run.Direction, run.State != CatState.Carrying, run.State == CatState.Falling);

        /// He is gone at once (the level ended or started again).
        public void Reset()
        {
            run.Reset();
            item = null;
            view.Hide();
        }

        void OnClicked()
        {
            var carried = run.State == CatState.Carrying;
            if (!run.Shoo()) return;
            if (carried)
            {
                field.SetHeld(item, false);
                presenter.PutBack(item);
            }
            EventBus<CatStopped>.Publish(new CatStopped());
            Stopped?.Invoke();
        }

        public void Dispose() => view.Clicked -= OnClicked;
    }
}

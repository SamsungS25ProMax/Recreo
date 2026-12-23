using System;
using System.Collections.Generic;

namespace Recreo.Gameplay
{
    public enum CatState { Away, Falling, Arriving, Carrying, Leaving }
    public enum CatStep { None, Grabbed, Escaped, Gone }

    /// One visit of the stray cat (D116), as a position along the screen. He runs in from the side nearer his item,
    /// grabs it and carries on to the other side, so there is always time to tap him. Or he drops from above (D124), right
    /// onto the item. Plain C#, so the rules are tested.
    public class CatRun
    {
        float target, edge;
        bool scared; // tapped in the air: he runs off once he lands

        public CatState State { get; private set; }
        public float X { get; private set; }
        /// How far above the item's line he still is (0 unless he drops from above).
        public float Height { get; private set; }
        /// 1 = running right, -1 = running left.
        public int Direction { get; private set; } = 1;

        /// targetX: where the item is; edge: how far from the middle he is out of sight; reach: how far ahead of him his
        /// mouth is; height: how far above the item he starts, or 0 to run in from the side.
        public void Start(float targetX, float edge, float reach, float height = 0f)
        {
            this.edge = edge;
            Direction = targetX <= 0f ? 1 : -1;
            target = targetX - Direction * reach;
            Height = height;
            scared = false;
            X = height > 0f ? target : -Direction * edge;
            State = height > 0f ? CatState.Falling : CatState.Arriving;
        }

        /// speed: pixels a second in the state he is in. itemThere: false once the player picked the item up or sorted
        /// it before he got to it; he then leaves with nothing.
        public CatStep Tick(float seconds, float speed, bool itemThere)
        {
            if (State == CatState.Away) return CatStep.None;
            if (State == CatState.Falling)
            {
                Height = Math.Max(0f, Height - speed * seconds);
                if (Height > 0f) return CatStep.None;
                State = itemThere && !scared ? CatState.Carrying : CatState.Leaving;
                return State == CatState.Carrying ? CatStep.Grabbed : CatStep.None;
            }
            if (State == CatState.Arriving && !itemThere) State = CatState.Leaving;

            X += Direction * speed * seconds;
            if (State == CatState.Arriving && Direction * (X - target) >= 0f)
            {
                X = target;
                State = CatState.Carrying;
                return CatStep.Grabbed;
            }
            if (Direction * X < edge) return CatStep.None;

            var escaped = State == CatState.Carrying;
            State = CatState.Away;
            return escaped ? CatStep.Escaped : CatStep.Gone;
        }

        /// The player tapped him: he runs off without the item. False if he was already leaving.
        public bool Shoo()
        {
            if (State == CatState.Falling && !scared) return scared = true;
            if (State is not (CatState.Arriving or CatState.Carrying)) return false;
            State = CatState.Leaving;
            return true;
        }

        public void Reset() => State = CatState.Away;

        /// The item he goes for: a random one that nobody holds and that is still there when he arrives. Null if none.
        /// secondsToReach gives how long he needs to an item.
        public static FieldItem Pick(IReadOnlyList<FieldItem> items, Func<FieldItem, float> secondsToReach, Random random)
        {
            var good = new List<FieldItem>();
            foreach (var item in items)
                if (!item.Held && item.TimeLeft > secondsToReach(item) + 0.5f) good.Add(item);
            return good.Count > 0 ? good[random.Next(good.Count)] : null;
        }
    }
}

using System;
using System.Collections.Generic;

namespace Recreo.Gameplay
{
    public enum CatState { Away, Arriving, Carrying, Leaving }
    public enum CatStep { None, Grabbed, Escaped, Gone }

    /// One visit of the stray cat (D116), as a position along the screen. He runs in from the side nearer his item,
    /// grabs it and carries on to the other side, so there is always time to tap him. Plain C#, so the rules are tested.
    public class CatRun
    {
        float target, edge;

        public CatState State { get; private set; }
        public float X { get; private set; }
        /// 1 = running right, -1 = running left.
        public int Direction { get; private set; } = 1;

        /// targetX: where the item is; edge: how far from the middle he is out of sight; reach: how far ahead of him his
        /// mouth is.
        public void Start(float targetX, float edge, float reach)
        {
            this.edge = edge;
            Direction = targetX <= 0f ? 1 : -1;
            target = targetX - Direction * reach;
            X = -Direction * edge;
            State = CatState.Arriving;
        }

        /// speed: pixels a second in the state he is in. itemThere: false once the player picked the item up or sorted
        /// it before he got to it; he then leaves with nothing.
        public CatStep Tick(float seconds, float speed, bool itemThere)
        {
            if (State == CatState.Away) return CatStep.None;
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

namespace Recreo.Gameplay
{
    /// How full one bin is (D64, 4 Nov 2026). Every item that goes into the bin (a correct sort, or a missed item that
    /// flies in) adds one; at Capacity the bin is full and refuses drops until it is emptied (a hold and a skill check).
    /// Capacity 0 means bins never fill (Level 1, or the mechanic switched off). Plain C#, so it is unit tested.
    public class BinFill
    {
        public BinFill(int capacity) => Capacity = capacity < 0 ? 0 : capacity;

        /// Items that make the bin full; 0 = it never fills.
        public int Capacity { get; private set; }
        public int Count { get; private set; }
        public bool IsFull => Capacity > 0 && Count >= Capacity;
        /// How full the bin is, 0 to 1 (0 when it never fills).
        public float Fullness => Capacity > 0 ? (float)Count / Capacity : 0f;

        /// An item went in. Returns true when this item made the bin full. A full bin takes no more (a missed item that
        /// still flies into it doesn't count).
        public bool Add()
        {
            if (Capacity <= 0 || IsFull) return false;
            Count++;
            return IsFull;
        }

        /// The bin was emptied: nothing in it.
        public void Empty() => Count = 0;

        /// A new level or run: empty, with a new capacity.
        public void Reset(int capacity)
        {
            Capacity = capacity < 0 ? 0 : capacity;
            Count = 0;
        }
    }
}

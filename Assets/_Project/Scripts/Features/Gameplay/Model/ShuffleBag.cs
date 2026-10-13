using System;
using System.Collections.Generic;

namespace Recreo.Gameplay
{
    /// Hands out every item once in a random order, then reshuffles. Used by Challenge mode so items
    /// don't repeat until the whole pool has been seen, and never twice in a row across reshuffles.
    public class ShuffleBag<T>
    {
        readonly List<T> items;
        readonly Random random;
        int next;

        public ShuffleBag(IEnumerable<T> items, Random random)
        {
            this.items = new List<T>(items);
            if (this.items.Count == 0) throw new ArgumentException("A shuffle bag needs at least one item.", nameof(items));

            this.random = random;
            Shuffle(default, false);
        }

        public int Count => items.Count;

        public T Next()
        {
            if (next >= items.Count) Shuffle(items[items.Count - 1], true);
            return items[next++];
        }

        void Shuffle(T previous, bool avoidPrevious)
        {
            for (var i = items.Count - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                (items[i], items[j]) = (items[j], items[i]);
            }

            // Don't start a new round with the item that ended the last one.
            if (avoidPrevious && items.Count > 1 && EqualityComparer<T>.Default.Equals(items[0], previous))
                (items[0], items[items.Count - 1]) = (items[items.Count - 1], items[0]);

            next = 0;
        }
    }
}

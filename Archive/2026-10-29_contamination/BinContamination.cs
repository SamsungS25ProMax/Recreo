using System.Collections.Generic;
using Recreo.Data;

namespace Recreo.Gameplay
{
    /// The contamination rate of each bin on its own (D39): wrong drops into that bin ÷ all drops into that bin.
    /// A wrong drop counts against the bin it went into, not the item's own bin, because that is the bin it
    /// would contaminate. Missed items are not drops. A new level, retry or Challenge run starts a new one.
    public class BinContamination
    {
        readonly Dictionary<WasteCategory, int> drops = new();
        readonly Dictionary<WasteCategory, int> wrongDrops = new();

        /// A drop into this bin; wrong = the item doesn't belong in it.
        public void Record(WasteCategory bin, bool wrong)
        {
            drops[bin] = Drops(bin) + 1;
            if (wrong) wrongDrops[bin] = WrongDrops(bin) + 1;
        }

        public int Drops(WasteCategory bin) => drops.TryGetValue(bin, out var count) ? count : 0;
        public int WrongDrops(WasteCategory bin) => wrongDrops.TryGetValue(bin, out var count) ? count : 0;
        public bool HasDrops(WasteCategory bin) => Drops(bin) > 0;

        /// Wrong drops ÷ all drops into this bin, 0 when nothing has been dropped in it.
        public float Rate(WasteCategory bin) => Contamination.Rate(WrongDrops(bin), Drops(bin));

        public int Percent(WasteCategory bin) => Contamination.Percent(WrongDrops(bin), Drops(bin));
    }
}

using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;

namespace Recreo.Gameplay
{
    public static class Bins
    {
        /// Name (current language) and colour on every bin. Used by the levels and by Challenge mode.
        public static void Setup(IEnumerable<BinView> bins, CategoryCatalog catalog, ILocalizationService text)
        {
            foreach (var bin in bins)
                bin.Setup(text.Get(TextKeys.CategoryName(bin.Category)), catalog.Get(bin.Category).BinColor);
        }
    }
}

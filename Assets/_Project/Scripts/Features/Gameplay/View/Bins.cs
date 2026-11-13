using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;

namespace Recreo.Gameplay
{
    public static class Bins
    {
        /// Name (current language), colour and 3D model on every bin. Used by the levels and by Challenge mode.
        public static void Setup(IEnumerable<BinView> bins, CategoryCatalog catalog, ILocalizationService text)
        {
            foreach (var bin in bins)
            {
                var entry = catalog.Get(bin.Category);
                bin.Setup(text.Get(TextKeys.CategoryName(bin.Category)), entry.BinColor, entry.BinModel, entry.BinPicture, entry.BinLogo);
                bin.SetVariants(entry.BinModelDirty, entry.BinModelFull);
            }
        }
    }
}

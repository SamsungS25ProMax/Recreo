using System.Collections.Generic;
using Recreo.Core;
using Recreo.Data;

namespace Recreo.Gameplay
{
    public static class Bins
    {
        /// Name (current language), colour, 3D model and label pictures (D88) on every bin. Used by the levels, Challenge
        /// mode and the tutorial.
        public static void Setup(IEnumerable<BinView> bins, CategoryCatalog catalog, ILocalizationService text)
        {
            foreach (var bin in bins)
            {
                var entry = catalog.Get(bin.Category);
                bin.Setup(text.Get(TextKeys.CategoryName(bin.Category)), entry.BinColor, entry.BinModel, entry.BinPicture,
                    entry.BinLabel(BinLabelStyle.MarkerSticker), entry.BinLabel(BinLabelStyle.StencilSpray));
                bin.SetVariants(entry.BinModelDirty, entry.BinModelFull);
            }
        }
    }
}

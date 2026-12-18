using Recreo.Core;
using Recreo.Data;

namespace Recreo.Gameplay
{
    /// Builds the teaching message shown after repeated mistakes on an item, in the current language.
    public static class GuideMessage
    {
        public static string Build(WasteItemData item, ILocalizationService text)
        {
            var bin = text.Get(TextKeys.CategoryName(item.Category));
            var message = text.Format(TextKeys.GuideGoesIn, bin) + "\n" + text.Get(TextKeys.CategoryReason(item.Category));
            return text.TryGet(TextKeys.ItemHint(item), out var hint) ? message + "\n" + hint : message;
        }

        /// D98 (F6): appends the item's short sorting reason below the bin's floating feedback when requested.
        public static string WithReason(string headline, WasteItemData item, ILocalizationService text, bool includeReason)
        {
            if (!includeReason || item == null || text == null) return headline;
            return text.TryGet(TextKeys.ItemHint(item), out var hint) && !string.IsNullOrWhiteSpace(hint)
                ? $"{headline}\n<color=#F6F2E9><size=64%>{hint}</size></color>"
                : headline;
        }
    }
}

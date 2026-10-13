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
    }
}

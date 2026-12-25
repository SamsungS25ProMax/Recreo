using Recreo.Core;
using Recreo.Data;

namespace Recreo.Gameplay
{
    /// The one short reason on the hint card (D128), in the current language: the item's own, or its bin's.
    public static class GuideMessage
    {
        public static string Reason(WasteItemData item, ILocalizationService text) =>
            text.TryGet(TextKeys.ItemHint(item), out var hint) && !string.IsNullOrWhiteSpace(hint)
                ? hint
                : text.Get(TextKeys.CategoryReason(item.Category));
    }
}

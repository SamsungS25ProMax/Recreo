using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Data
{
    /// Every waste item in the game, in level order. The Recycling Guide shows one card per item in this
    /// order, and Challenge mode draws its items from here.
    [CreateAssetMenu(menuName = "Recreo/Config/Waste Item Catalog", fileName = "WasteItemCatalog")]
    public class WasteItemCatalog : ScriptableObject
    {
        [SerializeField] List<WasteItemData> items = new();

        public IReadOnlyList<WasteItemData> Items => items;
    }
}

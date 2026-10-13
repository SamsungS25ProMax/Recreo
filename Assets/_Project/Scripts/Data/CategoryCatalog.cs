using System;
using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Data
{
    /// Bin colour for each waste category. Names and teaching sentences live in the string tables
    /// (see TextKeys.CategoryName / CategoryReason).
    [CreateAssetMenu(menuName = "Recreo/Config/Category Catalog", fileName = "CategoryCatalog")]
    public class CategoryCatalog : ScriptableObject
    {
        [Serializable]
        public class Entry
        {
            [SerializeField] WasteCategory category;
            [SerializeField] Color binColor = Color.white;

            public WasteCategory Category => category;
            public Color BinColor => binColor;
        }

        [SerializeField] List<Entry> entries = new();

        public IReadOnlyList<Entry> Entries => entries;

        public Entry Get(WasteCategory category)
        {
            foreach (var entry in entries)
            {
                if (entry.Category == category) return entry;
            }
            throw new KeyNotFoundException($"CategoryCatalog '{name}' has no entry for {category}.");
        }
    }
}

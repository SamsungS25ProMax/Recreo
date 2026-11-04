using System;
using System.Collections.Generic;
using UnityEngine;

namespace Recreo.Data
{
    /// Bin colour, 3D model and picture for each waste category. Names and teaching sentences live in the string
    /// tables (see TextKeys.CategoryName / CategoryReason).
    [CreateAssetMenu(menuName = "Recreo/Config/Category Catalog", fileName = "CategoryCatalog")]
    public class CategoryCatalog : ScriptableObject
    {
        [Serializable]
        public class Entry
        {
            [SerializeField] WasteCategory category;
            [SerializeField] Color binColor = Color.white;
            [Tooltip("The developer's 3D bin (FBX), shown in play through the model stage (D48).")]
            [SerializeField] GameObject binModel;
            [Tooltip("A still picture of the 3D bin, for the menu and How to Play.")]
            [SerializeField] Sprite binPicture;
            [Tooltip("D64: the bin's dirty version (FBX), shown from about half full. Empty = the clean bin, tinted.")]
            [SerializeField] GameObject binModelDirty;
            [Tooltip("D64: the bin's full version (FBX), shown while it is full. Empty = the dirty or clean bin, tinted.")]
            [SerializeField] GameObject binModelFull;

            public WasteCategory Category => category;
            public GameObject BinModelDirty => binModelDirty;
            public GameObject BinModelFull => binModelFull;
            public Color BinColor => binColor;
            public GameObject BinModel => binModel;
            public Sprite BinPicture => binPicture;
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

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
            [Tooltip("D88: the Marker Sticker label picture (Art/Models/Bins/BinLabel_<NAME>.png, the one the 3D model's label is made with), printed on the label of the bin's front while PlayFieldConfig → Bin Label Style is Marker Sticker.")]
            [SerializeField] Texture2D binLabelMarker;
            [Tooltip("D88: the Stencil Spray label picture (Art/Models/Bins/BinLabel_<NAME>_Stencil.png), printed on the same label while Bin Label Style is Stencil Spray.")]
            [SerializeField] Texture2D binLabelStencil;

            public WasteCategory Category => category;
            /// The label picture for a style (D88); null if it is not set.
            public Texture2D BinLabel(BinLabelStyle style) => style == BinLabelStyle.StencilSpray ? binLabelStencil : binLabelMarker;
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

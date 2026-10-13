using UnityEngine;

namespace Recreo.Data
{
    /// One waste item the player sorts. Its name and optional hint live in the string tables
    /// under "item.<id>" and "item.<id>.hint" (see TextKeys).
    [CreateAssetMenu(menuName = "Recreo/Waste Item", fileName = "Item_")]
    public class WasteItemData : ScriptableObject
    {
        [Tooltip("Lower-case id used for text keys, e.g. 'egg_tray'.")]
        [SerializeField] string id;
        [Tooltip("Leave empty to use the placeholder icon.")]
        [SerializeField] Sprite icon;
        [SerializeField] WasteCategory category;
        [Tooltip("Easy to mis-sort. Counts towards the Sharp Eye achievement.")]
        [SerializeField] bool isTricky;

        public string Id => id;
        public Sprite Icon => icon;
        public WasteCategory Category => category;
        public bool IsTricky => isTricky;
    }
}

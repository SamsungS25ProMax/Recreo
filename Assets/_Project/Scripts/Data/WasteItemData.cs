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
        [Tooltip("The item's picture (a Blender render), used where the item is shown flat: the Recycling Guide and " +
                 "How to Play, and in play if it has no model.")]
        [SerializeField] Sprite icon;
        [Tooltip("The item's 3D model (FBX), shown spinning in play through the item stage (D48).")]
        [SerializeField] GameObject model;
        [SerializeField] WasteCategory category;
        [Tooltip("Easy to mis-sort. Counts towards the Sharp Eye achievement.")]
        [SerializeField] bool isTricky;

        public string Id => id;
        public Sprite Icon => icon;
        public GameObject Model => model;
        public WasteCategory Category => category;
        public bool IsTricky => isTricky;
    }
}

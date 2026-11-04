using Recreo.Data;
using UnityEditor;
using UnityEngine;

namespace Recreo.EditorTools
{
    /// Draws an int marked [ToonStylePopup] as a dropdown of the toon styles' names (D60), like a spinner on Android:
    /// pick a name, and the int becomes its index in the list. Editor only.
    [CustomPropertyDrawer(typeof(ToonStylePopupAttribute))]
    public class ToonStylePopupDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var popup = (ToonStylePopupAttribute)attribute;
            var path = property.propertyPath;
            var stylesPath = path.Substring(0, path.Length - property.name.Length) + popup.StylesField;
            var styles = property.serializedObject.FindProperty(stylesPath);
            if (styles == null || !styles.isArray || styles.arraySize == 0 || property.propertyType != SerializedPropertyType.Integer)
            {
                EditorGUI.PropertyField(position, property, label);
                return;
            }

            var names = new GUIContent[styles.arraySize];
            for (var i = 0; i < names.Length; i++)
            {
                var name = styles.GetArrayElementAtIndex(i).FindPropertyRelative("name");
                names[i] = new GUIContent(name != null && !string.IsNullOrEmpty(name.stringValue) ? name.stringValue : $"Style {i}");
            }

            EditorGUI.BeginProperty(position, label, property);
            var current = Mathf.Clamp(property.intValue, 0, names.Length - 1);
            var picked = EditorGUI.Popup(position, label, current, names);
            if (picked != property.intValue) property.intValue = picked;
            EditorGUI.EndProperty();
        }
    }
}

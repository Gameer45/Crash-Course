[CustomPropertyDrawer(typeof(PositiveOnly))]
public class PositiveOnlyDrawer : PropertyDrawer
{
    readonly string[] vectorAxes = { "x", "y", "z", "w" };
    
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUILayout.Space(-20);
        if (property.propertyType != SerializedPropertyType.Integer && property.propertyType != SerializedPropertyType.Float && !property.propertyType.ToString().Contains("Vector"))
        {
            EditorGUILayout.HelpBox("Only int, float and vector types are supported.", MessageType.Error);
            return;
        }
        var attr = (PositiveOnly)attribute;
        switch (property.propertyType)
        {
            case SerializedPropertyType.Integer:
                property.intValue = attr.IsDelayed ? EditorGUILayout.DelayedIntField(label, Mathf.Abs(property.intValue)) : EditorGUILayout.IntField(label, Mathf.Abs(property.intValue));
                return;
            case SerializedPropertyType.Float:
                property.floatValue = attr.IsDelayed ? EditorGUILayout.DelayedFloatField(label, Mathf.Abs(property.floatValue)) : EditorGUILayout.FloatField(label, property.floatValue);
                return;
            default:
                GUILayout.Label(label, EditorStyles.label);
                EditorGUI.indentLevel++;
                bool isIntVector = property.propertyType.ToString().Contains("Int");
                string axesRaw = property.propertyType.ToString().Remove(0, "Vector".Length);
                string axes = isIntVector ? axesRaw.Remove(1, "Int".Length) : axesRaw;
                for (int i = 0; i < int.Parse(axes); i++)
                {
                    if (isIntVector)
                    {
                        property.FindPropertyRelative(vectorAxes[i]).intValue = attr.IsDelayed
                            ? EditorGUILayout.DelayedIntField(vectorAxes[i].ToUpper(), Mathf.Abs(property.FindPropertyRelative(vectorAxes[i]).intValue))
                            : EditorGUILayout.IntField(vectorAxes[i].ToUpper(), Mathf.Abs(property.FindPropertyRelative(vectorAxes[i]).intValue));
                        continue;
                    }
                    property.FindPropertyRelative(vectorAxes[i]).floatValue = attr.IsDelayed ? EditorGUILayout.DelayedFloatField(vectorAxes[i].ToUpper(), Mathf.Abs(property.FindPropertyRelative(vectorAxes[i]).floatValue)) : EditorGUILayout.FloatField(vectorAxes[i].ToUpper(), property.FindPropertyRelative(vectorAxes[i]).floatValue);
                }
                EditorGUI.indentLevel--;
                break;
        }
    }
}

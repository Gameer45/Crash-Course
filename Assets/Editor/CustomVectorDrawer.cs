[CustomPropertyDrawer(typeof(CustomVector))]
public class CustomVectorDrawer : PropertyDrawer
{
    readonly string[] axisNameDefaults = { "x", "y", "z", "w" };
    bool foldoutIsShown;
    
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUILayout.Space(-20);
        CustomVector customVector = attribute as CustomVector;
        if (!property.propertyType.ToString().Contains("Vector"))
        {
            EditorGUILayout.HelpBox("The 'CustomVector' attribute is only valid on Vector types.", MessageType.Error);
            return;
        }
        bool isInt = property.propertyType.ToString().Contains("Int");
        string axisCountStr = property.propertyType.ToString().Remove(0, "Vector".Length);
        if (isInt)
        {
            axisCountStr = axisCountStr.Remove(1, "Int".Length);
        }
        int axisCount = int.Parse(axisCountStr);
        if (customVector.ShowFoldout)
        {
            foldoutIsShown = EditorGUILayout.Foldout(foldoutIsShown, label);
        }
        else
        {
            GUILayout.Label(label, EditorStyles.label);
        }
        if (!foldoutIsShown && customVector.ShowFoldout) return;
        EditorGUI.indentLevel++;
        for (int i = 0; i < axisCount; i++)
        {
            string labelStr = customVector?.AxisNames[i] ?? axisNameDefaults[i];
            if (isInt)
            {
                property.FindPropertyRelative(axisNameDefaults[i]).intValue = EditorGUILayout.IntField(labelStr, property.FindPropertyRelative(axisNameDefaults[i]).intValue);
            }
            else
            {
                property.FindPropertyRelative(axisNameDefaults[i]).floatValue = EditorGUILayout.FloatField(labelStr, property.FindPropertyRelative(axisNameDefaults[i]).floatValue);
            }
        }
        EditorGUI.indentLevel--;
    }
}

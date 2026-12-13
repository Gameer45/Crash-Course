[CustomPropertyDrawer(typeof(Collapsable))]
public class CollapsableDrawer : PropertyDrawer
{
    bool isVisible;
    
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUILayout.Space(-20);
        isVisible = EditorGUILayout.Foldout(isVisible, label, true);
        if (!isVisible)
        {
            EditorGUILayout.Space(10);
            return;
        }
        EditorGUILayout.PropertyField(property, label);
    }
}

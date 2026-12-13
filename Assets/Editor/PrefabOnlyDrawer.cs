[CustomPropertyDrawer(typeof(PrefabOnly))]
public class PrefabOnlyDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        property.objectReferenceValue = EditorGUILayout.ObjectField(label, property.objectReferenceValue, typeof(GameObject), false);
    }
}
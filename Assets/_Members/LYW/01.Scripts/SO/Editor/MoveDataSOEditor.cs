using UnityEditor;
using UnityEngine;
using _Members.LYW._01.Scripts.SO;

[CustomEditor(typeof(MoveDataSO))]
[CanEditMultipleObjects]
public class MoveDataSOEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        using (new EditorGUI.DisabledScope(true))
        {
            Draw("m_Script");
        }

        Section("이동 방식");
        SerializedProperty moveType = Draw("moveType");

        if (!moveType.hasMultipleDifferentValues)
        {
            EditorGUI.indentLevel++;

            switch ((MoveType)moveType.intValue)
            {
                case MoveType.Rigidbody2D:
                    DrawRigidbodySettings();
                    break;

                case MoveType.DOTween:
                    DrawDOTweenSettings();
                    break;
            }

            EditorGUI.indentLevel--;
        }

        Section("추적 방식");
        SerializedProperty chaseType = Draw("chaseType");

        if (!chaseType.hasMultipleDifferentValues)
        {
            EditorGUI.indentLevel++;

            switch ((ChaseType)chaseType.intValue)
            {
                case ChaseType.None:
                    Draw("nothingN");
                    break;

                case ChaseType.Target:
                    Draw("nothingT");
                    break;

                case ChaseType.Position:
                    Draw("dirVec");
                    break;
            }

            EditorGUI.indentLevel--;
        }

        Section("공통 설정");
        Draw("offset");
        Draw("normalize");

        serializedObject.ApplyModifiedProperties();
    }

    private void DrawRigidbodySettings()
    {
        SerializedProperty forceType = Draw("rigidbody2DForceType");

        if (forceType.hasMultipleDifferentValues)
            return;

        EditorGUI.indentLevel++;

        switch ((Rigidbody2DForceType)forceType.intValue)
        {
            case Rigidbody2DForceType.AddForce:
                Draw("forceMode");
                Draw("force");
                break;

            case Rigidbody2DForceType.LinearVelocity:
                Draw("speed");
                break;
        }

        EditorGUI.indentLevel--;
    }

    private void DrawDOTweenSettings()
    {
        Draw("duration");

        SerializedProperty easeType = Draw("DOTweenEaseType");

        if (easeType.hasMultipleDifferentValues)
            return;

        EditorGUI.indentLevel++;

        switch ((DOTweenEaseType)easeType.intValue)
        {
            case DOTweenEaseType.Select:
                Draw("ease");
                break;

            case DOTweenEaseType.Custom:
                Draw("easeCurve");
                break;
        }

        EditorGUI.indentLevel--;
    }

    private SerializedProperty Draw(string propertyName)
    {
        SerializedProperty property =
            serializedObject.FindProperty(propertyName);

        EditorGUILayout.PropertyField(property, true);
        return property;
    }

    private static void Section(string title)
    {
        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
    }
}
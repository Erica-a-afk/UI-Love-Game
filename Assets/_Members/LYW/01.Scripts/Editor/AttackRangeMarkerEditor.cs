using UnityEditor;

namespace _Members.LYW._01.Scripts.Editor
{
    [CustomEditor(typeof(AttackRangeMarker))]
    public class AttackRangeMarkerEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            // 스크립트 참조는 수정할 수 없도록 표시
            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.PropertyField(
                    serializedObject.FindProperty("m_Script"));
            }

            // 공통 필드 표시. 모양별 필드는 여기서 제외
            DrawPropertiesExcluding(
                serializedObject,
                "m_Script",
                "attackBoxSize",
                "attackRange");

            var shapeProperty =
                serializedObject.FindProperty("attackShapeType");

            var shape = (AttackShapeType)shapeProperty.intValue;

            // 선택한 모양에 필요한 필드만 표시
            switch (shape)
            {
                case AttackShapeType.Box:
                    EditorGUILayout.PropertyField(
                        serializedObject.FindProperty("attackBoxSize"));
                    break;

                case AttackShapeType.Circle:
                    EditorGUILayout.PropertyField(
                        serializedObject.FindProperty("attackRange"));
                    break;

                case AttackShapeType.Point:
                    break;
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
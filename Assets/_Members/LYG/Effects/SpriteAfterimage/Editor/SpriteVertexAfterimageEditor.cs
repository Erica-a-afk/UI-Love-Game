using UnityEditor;
using UnityEngine;

namespace _Members.LYG.Effects.Editor
{
    [CustomEditor(typeof(SpriteVertexAfterimage))]
    internal sealed class SpriteVertexAfterimageEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditorGUILayout.Space();
            EditorGUILayout.HelpBox(
                "이동 반대 방향으로 버텍스와 실루엣을 늘립니다. Minimum Speed를 높이면 대시처럼 빠른 이동에서만 나타납니다.\n" +
                "Preview In Edit Mode: 정지 상태에서 Scene 뷰로 확인합니다. Direction은 잔상이 뻗는 월드 방향입니다.",
                MessageType.Info);
            if (GUILayout.Button("잔상 즉시 지우기"))
                ((SpriteVertexAfterimage)target).ClearTrail();
        }

        [MenuItem("GameObject/Effects/Sprite Vertex Afterimage", false, 20)]
        private static void AddToSelection()
        {
            GameObject selected = Selection.activeGameObject;
            SpriteRenderer sprite = selected != null ? selected.GetComponentInChildren<SpriteRenderer>(true) : null;
            if (sprite == null)
            {
                EditorUtility.DisplayDialog("Sprite Vertex Afterimage", "플레이어나 SpriteRenderer 오브젝트를 선택하세요.", "확인");
                return;
            }

            SpriteVertexAfterimage effect = sprite.GetComponent<SpriteVertexAfterimage>();
            if (effect == null)
                effect = Undo.AddComponent<SpriteVertexAfterimage>(sprite.gameObject);
            Selection.activeGameObject = effect.gameObject;
        }
    }
}

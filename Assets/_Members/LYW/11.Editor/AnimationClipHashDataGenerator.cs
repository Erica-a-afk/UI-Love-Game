#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Place this file in Assets/Editor/.
// Uses your existing HashDataSO class; does not declare a replacement class.
public sealed class AnimationClipHashDataGenerator : EditorWindow
{
    [SerializeField] private DefaultAsset sourceFolder;
    [SerializeField] private DefaultAsset destinationFolder;
    [SerializeField] private bool includeSubfolders = true;
    [SerializeField] private string hashField = "Hash";

    [MenuItem("Tools/Animation/Create HashDataSO From Clips")]
    private static void Open()
    {
        var window = GetWindow<AnimationClipHashDataGenerator>("Clip to HashDataSO");
        window.minSize = new Vector2(440, 240);
        if (AssetDatabase.IsValidFolder(AssetDatabase.GetAssetPath(Selection.activeObject)))
            window.sourceFolder = Selection.activeObject as DefaultAsset;
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("AnimationClip → HashDataSO", EditorStyles.boldLabel);
        EditorGUILayout.Space();
        sourceFolder = (DefaultAsset)EditorGUILayout.ObjectField(
            "Clip Folder", sourceFolder, typeof(DefaultAsset), false);
        destinationFolder = (DefaultAsset)EditorGUILayout.ObjectField(
            "Output Folder", destinationFolder, typeof(DefaultAsset), false);
        includeSubfolders = EditorGUILayout.Toggle("Include Subfolders", includeSubfolders);
        hashField = EditorGUILayout.TextField("String Field Name", hashField);
        EditorGUILayout.HelpBox(
            "Creates <clip name>.asset using the existing HashDataSO type. " +
            "Sets its serialized string field to the clip name. " +
            "Existing files and duplicate names are skipped. See Console for details.",
            MessageType.Info);

        using (new EditorGUI.DisabledScope(!IsAssetsFolder(sourceFolder) ||
                                          !IsAssetsFolder(destinationFolder)))
        {
            if (GUILayout.Button("Create HashDataSO Assets", GUILayout.Height(32)))
            {
                try { Generate(); }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                    EditorUtility.DisplayDialog("Generation failed", exception.Message, "OK");
                }
            }
        }
    }

    private static bool IsAssetsFolder(DefaultAsset folder)
    {
        string path = AssetDatabase.GetAssetPath(folder);
        return (path == "Assets" || path.StartsWith("Assets/", StringComparison.Ordinal))
               && AssetDatabase.IsValidFolder(path);
    }

    private static SerializedProperty FindString(SerializedObject serialized, string name)
    {
        // Also supports: [field: SerializeField] public string Hash { get; private set; }
        var property = serialized.FindProperty(name)
                       ?? serialized.FindProperty("<" + name + ">k__BackingField");
        return property != null && property.propertyType == SerializedPropertyType.String
            ? property : null;
    }

    private void Generate()
    {
        var types = TypeCache.GetTypesDerivedFrom<ScriptableObject>()
            .Where(t => t.Name == "HashDataSO" && !t.IsAbstract && !t.ContainsGenericParameters)
            .ToArray();
        if (types.Length != 1)
            throw new InvalidOperationException(
                "Expected exactly one concrete ScriptableObject class named HashDataSO. " +
                "Found: " + types.Length + ". Check that the project compiles.");
        if (string.IsNullOrWhiteSpace(hashField))
            throw new InvalidOperationException("Enter the serialized string field name.");

        // Validate the data structure before creating any files.
        var probe = CreateInstance(types[0]);
        try
        {
            using (var serialized = new SerializedObject(probe))
            {
                if (FindString(serialized, hashField) == null)
                    throw new InvalidOperationException(
                        "HashDataSO has no serialized string field named '" + hashField +
                        "'. Enter its actual field name (for example hash or _hash). " +
                        "A private field requires [SerializeField].");
            }
        }
        finally { DestroyImmediate(probe); }

        string source = AssetDatabase.GetAssetPath(sourceFolder);
        string output = AssetDatabase.GetAssetPath(destinationFolder);
        var clips = AssetDatabase.FindAssets("t:AnimationClip", new[] { source })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Distinct()
            .Where(path => includeSubfolders ||
                path.Substring(0, path.LastIndexOf('/')) == source)
            .OrderBy(path => path, StringComparer.Ordinal)
            .SelectMany(path => AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>())
            .Where(clip => !clip.name.StartsWith("__preview__", StringComparison.Ordinal))
            .Distinct()
            .OrderBy(clip => clip.name, StringComparer.Ordinal)
            .ToArray();

        int created = 0;
        int skipped = 0;
        int failed = 0;
        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Create animation HashDataSO assets");
        try
        {
            foreach (var clip in clips)
            {
                string name = clip.name;
                // Keep exact names instead of silently replacing invalid filename characters.
                if (string.IsNullOrWhiteSpace(name) || name.IndexOfAny(
                        Path.GetInvalidFileNameChars().Concat("<>:\"/\\|?*".ToCharArray()).ToArray()) >= 0
                    || name.EndsWith(".", StringComparison.Ordinal)
                    || name.EndsWith(" ", StringComparison.Ordinal))
                {
                    Debug.LogWarning("Skipped invalid asset filename: " + name, clip);
                    skipped++;
                    continue;
                }

                string assetPath = output + "/" + name + ".asset";
                if (File.Exists(assetPath) || Directory.Exists(assetPath) || File.Exists(assetPath + ".meta")
                    || !string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(assetPath)))
                {
                    Debug.LogWarning("Skipped existing/duplicate asset: " + assetPath, clip);
                    skipped++;
                    continue;
                }

                ScriptableObject data = null;
                try
                {
                    data = CreateInstance(types[0]);
                    data.name = name;
                    using (var serialized = new SerializedObject(data))
                    {
                        serialized.Update();
                        var property = FindString(serialized, hashField);
                        if (property == null)
                            throw new InvalidOperationException("String field no longer available.");
                        property.stringValue = name;
                        serialized.ApplyModifiedPropertiesWithoutUndo();
                    }
                    AssetDatabase.CreateAsset(data, assetPath);
                    if (!AssetDatabase.Contains(data))
                        throw new InvalidOperationException("Could not create " + assetPath);
                    Undo.RegisterCreatedObjectUndo(data, "Create HashDataSO");
                    EditorUtility.SetDirty(data);
                    created++;
                }
                catch (Exception exception)
                {
                    failed++;
                    Debug.LogError("Failed for clip '" + name + "': " + exception.Message, clip);
                }
                finally
                {
                    if (data != null && !AssetDatabase.Contains(data)) DestroyImmediate(data);
                }
            }
        }
        finally
        {
            AssetDatabase.SaveAssets();
            Undo.CollapseUndoOperations(undoGroup);
        }
        string summary = "Clips: " + clips.Length + "\nCreated: " + created +
                         "\nSkipped: " + skipped + "\nFailed: " + failed;
        Debug.Log("HashDataSO generation\n" + summary, destinationFolder);
        EditorUtility.DisplayDialog("HashDataSO generation", summary, "OK");
    }
}
#endif

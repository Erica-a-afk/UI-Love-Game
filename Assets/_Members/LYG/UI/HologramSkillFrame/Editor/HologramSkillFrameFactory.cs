using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.LYG.UI.Editor
{
        // 플레이어 로직과 분리된 UI 프리팹을 생성합니다.
        public static class HologramSkillFrameFactory
        {
                public const string Root = "Assets/_Members/LYG/UI/HologramSkillFrame";
                public const string PrefabPath = Root + "/Prefabs/HologramSkillFrames.prefab";

                [MenuItem("Assets/LYG/Skill Frame/Create Missing Assets")]
                public static void CreateAssets()
                {
                        Shader shader = AssetDatabase.LoadAssetAtPath<Shader>(Root + "/HologramSkillFrame.shader");
                        if (shader == null)
                                throw new InvalidOperationException("HologramSkillFrame.shader has not been imported.");

                        Directory.CreateDirectory(Root + "/Materials");
                        Directory.CreateDirectory(Root + "/Prefabs");
                        AssetDatabase.Refresh();
                        Material teal = CreateMaterial("Teal", shader, new Color(0.48f, 0.8f, 0.73f, 0.85f));
                        Material lavender = CreateMaterial("Lavender", shader, new Color(0.72f, 0.61f, 0.83f, 0.85f));
                        if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) == null)
                        {
                                GameObject root = new GameObject("HologramSkillFrames", typeof(RectTransform));
                                try
                                {
                                        RectTransform rect = (RectTransform)root.transform;
                                        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1, 0);
                                        rect.anchoredPosition = new Vector2(-32, 32);
                                        rect.sizeDelta = new Vector2(350, 144);
                                        CreateSlot(root.transform, "TealFrame", new Vector2(0, 0), teal);
                                        CreateSlot(root.transform, "LavenderFrame", new Vector2(180, 0), lavender);
                                        PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                                }
                                finally
                                {
                                        UnityEngine.Object.DestroyImmediate(root);
                                }
                        }
                        UpgradePrefab();
                        AssetDatabase.SaveAssets();
                }

                [MenuItem("GameObject/UI/LYG/Hologram Skill Frames", false, 2100)]
                private static void AddToCanvas(MenuCommand command)
                {
                        CreateAssets();
                        GameObject context = command.context as GameObject;
                        Canvas canvas = context != null ? context.GetComponentInParent<Canvas>() : null;
                        if (canvas == null && Selection.activeGameObject != null)
                                canvas = Selection.activeGameObject.GetComponentInParent<Canvas>();
                        if (canvas == null)
                        {
                                GameObject canvasObject = new GameObject("SkillFrameCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
                                Undo.RegisterCreatedObjectUndo(canvasObject, "Create Skill Frame Canvas");
                                canvas = canvasObject.GetComponent<Canvas>();
                                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                                CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
                                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                                scaler.referenceResolution = new Vector2(1920, 1080);
                                scaler.matchWidthOrHeight = 0.5f;
                        }

                        Transform parent = context != null && context.GetComponentInParent<Canvas>() == canvas
                                ? context.transform : canvas.transform;
                        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
                        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
                        Undo.RegisterCreatedObjectUndo(instance, "Add Hologram Skill Frames");
                        Selection.activeGameObject = instance;
                }

                private static void UpgradePrefab()
                {
                        GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
                        try
                        {
                                Transform q = root.transform.Find("TealFrame");
                                Transform e = root.transform.Find("LavenderFrame");
                                if (q == null || e == null)
                                        throw new InvalidOperationException("Expected TealFrame and LavenderFrame in the skill frame prefab.");
                                HologramSkillSlot qSlot = q.GetComponent<HologramSkillSlot>();
                                if (qSlot == null)
                                        qSlot = q.gameObject.AddComponent<HologramSkillSlot>();
                                HologramSkillSlot eSlot = e.GetComponent<HologramSkillSlot>();
                                if (eSlot == null)
                                        eSlot = e.gameObject.AddComponent<HologramSkillSlot>();
                                ConfigureIcon(qSlot);
                                ConfigureIcon(eSlot);
                                HologramSkillHUD hud = root.GetComponent<HologramSkillHUD>();
                                if (hud == null)
                                        hud = root.AddComponent<HologramSkillHUD>();
                                SerializedObject serialized = new SerializedObject(hud);
                                serialized.FindProperty("qSlot").objectReferenceValue = qSlot;
                                serialized.FindProperty("eSlot").objectReferenceValue = eSlot;
                                serialized.ApplyModifiedPropertiesWithoutUndo();
                                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                        }
                        finally
                        {
                                PrefabUtility.UnloadPrefabContents(root);
                        }
                }

                private static void ConfigureIcon(HologramSkillSlot slot)
                {
                        SerializedObject serialized = new SerializedObject(slot);
                        CanvasGroup content = serialized.FindProperty("hologramContent").objectReferenceValue as CanvasGroup;
                        if (content == null)
                        {
                                Transform existing = slot.transform.Find("HologramContent");
                                if (existing == null)
                                {
                                        GameObject group = new GameObject("HologramContent", typeof(RectTransform), typeof(CanvasGroup));
                                        RectTransform rect = (RectTransform)group.transform;
                                        rect.SetParent(slot.transform, false);
                                        rect.anchorMin = Vector2.zero;
                                        rect.anchorMax = Vector2.one;
                                        rect.offsetMin = rect.offsetMax = Vector2.zero;
                                        content = group.GetComponent<CanvasGroup>();
                                }
                                else
                                {
                                        content = existing.GetComponent<CanvasGroup>();
                                        if (content == null)
                                                content = existing.gameObject.AddComponent<CanvasGroup>();
                                }
                                serialized.FindProperty("hologramContent").objectReferenceValue = content;
                        }

                        UnityEngine.UI.Image icon = serialized.FindProperty("skillIcon").objectReferenceValue as UnityEngine.UI.Image;
                        if (icon == null)
                        {
                                Transform existing = content.transform.Find("SkillIcon");
                                if (existing == null)
                                {
                                        GameObject iconObject = new GameObject("SkillIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(UnityEngine.UI.Image));
                                        RectTransform rect = (RectTransform)iconObject.transform;
                                        rect.SetParent(content.transform, false);
                                        rect.anchorMin = rect.anchorMax = new Vector2(0.49f, 0.75f);
                                        rect.pivot = Vector2.one * 0.5f;
                                        rect.anchoredPosition = Vector2.zero;
                                        rect.sizeDelta = new Vector2(66, 38);
                                        icon = iconObject.GetComponent<UnityEngine.UI.Image>();
                                        icon.preserveAspect = true;
                                        icon.raycastTarget = false;
                                        icon.enabled = false;
                                }
                                else
                                {
                                        icon = existing.GetComponent<UnityEngine.UI.Image>();
                                        if (icon == null)
                                                throw new InvalidOperationException("SkillIcon must have a uGUI Image component.");
                                }
                                serialized.FindProperty("skillIcon").objectReferenceValue = icon;
                        }
                        serialized.ApplyModifiedPropertiesWithoutUndo();
                        ConfigureIconGlitch(icon);
                }

                private static void ConfigureIconGlitch(UnityEngine.UI.Image icon)
                {
                        string path = Root + "/Materials/SkillIconGlitch.mat";
                        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
                        if (material == null)
                        {
                                Shader shader = AssetDatabase.LoadAssetAtPath<Shader>(Root + "/HologramSkillIconGlitch.shader");
                                if (shader == null)
                                        throw new InvalidOperationException("HologramSkillIconGlitch.shader has not been imported.");

                                material = new Material(shader) { name = "SkillIconGlitch" };
                                AssetDatabase.CreateAsset(material, path);
                        }

                        HologramIconGlitch glitch = icon.GetComponent<HologramIconGlitch>();
                        if (glitch == null)
                                glitch = icon.gameObject.AddComponent<HologramIconGlitch>();

                        SerializedObject serialized = new SerializedObject(glitch);
                        if (serialized.FindProperty("glitchMaterial").objectReferenceValue == null)
                        {
                                serialized.FindProperty("glitchMaterial").objectReferenceValue = material;
                                serialized.ApplyModifiedPropertiesWithoutUndo();
                        }
                }

                private static Material CreateMaterial(string name, Shader shader, Color frame)
                {
                        string path = Root + "/Materials/SkillFrame_" + name + ".mat";
                        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
                        if (existing != null)
                                return existing;

                        Material material = new Material(shader) { name = "SkillFrame_" + name };
                        material.SetColor("_FrameColor", frame);
                        material.SetColor("_FillColor", new Color(frame.r * 0.6f, frame.g * 0.6f, frame.b * 0.6f, 0.015f));
                        material.SetColor("_ScanColor", new Color(frame.r, frame.g, frame.b, 0.065f));
                        material.SetColor("_BaseColor", new Color(0.06f, 0.07f, 0.08f, 0.65f));
                        material.SetColor("_BaseEdgeColor", new Color(frame.r, frame.g, frame.b, 0.6f));
                        material.SetColor("_BottomColor", new Color(frame.r, frame.g, frame.b, 0.45f));
                        material.SetColor("_ChargeColor", new Color(frame.r, frame.g, frame.b, 0.5f));
                        AssetDatabase.CreateAsset(material, path);
                        return material;
                }

                private static void CreateSlot(Transform parent, string name, Vector2 position, Material material)
                {
                        GameObject slot = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(UnityEngine.UI.Image));
                        RectTransform rect = (RectTransform)slot.transform;
                        rect.SetParent(parent, false);
                        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.zero;
                        rect.anchoredPosition = position;
                        rect.sizeDelta = new Vector2(170, 144);
                        UnityEngine.UI.Image image = slot.GetComponent<UnityEngine.UI.Image>();
                        image.material = material;
                        image.color = Color.white;
                        image.raycastTarget = false;
                }
        }
}

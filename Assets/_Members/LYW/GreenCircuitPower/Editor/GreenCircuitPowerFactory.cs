#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace _Members.LYW.GreenCircuitPower
{
    public static class GreenCircuitPowerFactory
    {
        private const string Folder = "Assets/_Members/LYW/GreenCircuitPower";

        [MenuItem("Tools/LYW/Green Circuit Power/Create Prefab and Add to Scene")]
        public static void Create()
        {
            if (Application.isPlaying)
            {
                Debug.LogWarning("Stop Play mode before adding GreenCircuitPower.");
                return;
            }

            string prefabPath = Folder + "/GreenCircuitPower.prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Shader shader = Shader.Find("LYW/Effects/Green Circuit Power");
                if (shader == null || ShaderUtil.ShaderHasError(shader))
                    throw new InvalidOperationException("GreenCircuitPower shader is missing or has a compilation error.");

                string materialPath = Folder + "/GreenCircuitPower.mat";
                Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
                if (material == null)
                {
                    material = new Material(shader) { name = "GreenCircuitPower" };
                    AssetDatabase.CreateAsset(material, materialPath);
                }

                GameObject root = new GameObject("GreenCircuitPower");
                try
                {
                    BuildLines(root, material);
                    prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(root);
                }
            }

            // The root belongs at the tree's bottom center. No scene code is changed.
            GameObject tree = GameObject.Find("Wood");
            Vector3 origin = Vector3.zero;
            if (tree != null)
            {
                SpriteRenderer[] sprites = tree.GetComponentsInChildren<SpriteRenderer>();
                if (sprites.Length > 0)
                {
                    Bounds bounds = sprites[0].bounds;
                    foreach (SpriteRenderer sprite in sprites) bounds.Encapsulate(sprite.bounds);
                    origin = new Vector3(bounds.center.x, bounds.min.y + 0.04f, tree.transform.position.z - 0.05f);
                }
            }

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            Undo.RegisterCreatedObjectUndo(instance, "Add Green Circuit Power");
            instance.transform.position = origin;
            ApplySceneOrders();
            Selection.activeGameObject = instance;
            EditorSceneManager.MarkSceneDirty(instance.scene);
            AssetDatabase.SaveAssets();
            Debug.Log("GreenCircuitPower ready: six circuit lines flowing towards the tree. Adjust line points and the shared material in LYW/GreenCircuitPower.", instance);
        }

        [MenuItem("Tools/LYW/Green Circuit Power/Update Layout and Occlusion")]
        public static void UpdateLayout()
        {
            if (Application.isPlaying) return;
            string path = Folder + "/GreenCircuitPower.prefab";
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                Material material = AssetDatabase.LoadAssetAtPath<Material>(Folder + "/GreenCircuitPower.mat");
                if (material == null || ShaderUtil.ShaderHasError(material.shader))
                    throw new InvalidOperationException("GreenCircuitPower material/shader is not ready.");
                BuildLines(root, material);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            AssetDatabase.SaveAssets();
            ApplySceneOrders();
            Debug.Log("GreenCircuitPower updated: Ground -30, circuits -20, tree -10; six 45-degree routes ending at the first visible tree pixel; independent power intervals.");
        }

        private static Vector3 P(float x, float y) => new Vector3(x, y, 0);

        // Endpoints are fitted to the visible Wood pixels in House, including its existing transform overrides.
        private static void BuildLines(GameObject root, Material material)
        {
            AddLine(root, material, "Left_Upper", P(-500.000000000f, 0.800000000f), P(-8.800000000f, 0.800000000f), P(-8.500000000f, 1.100000000f), P(-4.067000000f, 1.100000000f));
            AddLine(root, material, "Left_Middle", P(-500.000000000f, 0.250000000f), P(-6.800000000f, 0.250000000f), P(-6.500000000f, 0.550000000f), P(-4.520000000f, 0.550000000f));
            AddLine(root, material, "Left_Lower", P(-500.000000000f, -0.300000000f), P(-9.800000000f, -0.300000000f), P(-9.500000000f, 0.000000000f), P(-4.700000000f, 0.000000000f), P(-4.520394878f, 0.179605122f));
            AddLine(root, material, "Right_Upper", P(500.000000000f, 0.800000000f), P(7.800000000f, 0.800000000f), P(7.500000000f, 1.100000000f), P(2.176000000f, 1.100000000f));
            AddLine(root, material, "Right_Middle", P(500.000000000f, 0.250000000f), P(9.300000000f, 0.250000000f), P(9.000000000f, 0.550000000f), P(0.770000000f, 0.550000000f));
            AddLine(root, material, "Right_Lower", P(500.000000000f, -0.300000000f), P(6.200000000f, -0.300000000f), P(5.900000000f, 0.000000000f), P(1.200000000f, 0.000000000f), P(0.692297331f, 0.507702669f));
        }

        private static void AddLine(GameObject root, Material material, string name, params Vector3[] points)
        {
            string path = Folder + "/" + name + "_Timing.mat";
            Material timedMaterial = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (timedMaterial == null)
            {
                timedMaterial = new Material(material) { name = name + "_Timing" };
                timedMaterial.parent = material;
                timedMaterial.RevertAllPropertyOverrides();
                AssetDatabase.CreateAsset(timedMaterial, path);
            }
            float phase = name switch
            {
                "Left_Upper" => 0f,
                "Left_Middle" => 0.71f,
                "Left_Lower" => 1.63f,
                "Right_Upper" => 0.37f,
                "Right_Middle" => 1.19f,
                "Right_Lower" => 2.41f,
                _ => 0f
            };
            timedMaterial.SetFloat("_PhaseOffset", phase);
            float spacing = name switch
            {
                "Left_Upper" => 8.52f,
                "Left_Middle" => 12.28f,
                "Left_Lower" => 16.76f,
                "Right_Upper" => 10.84f,
                "Right_Middle" => 14.44f,
                "Right_Lower" => 19.32f,
                _ => 8.52f
            };
            timedMaterial.SetFloat("_Spacing", spacing);
            EditorUtility.SetDirty(timedMaterial);
            LineRenderer line = GetLine(root.transform, name);
            ConfigureLine(line, timedMaterial, points, -20);
        }

        private static void ApplySceneOrders()
        {
            SetOrder(GameObject.Find("Ground"), -30);
            SetOrder(GameObject.Find("Wood"), -10);
        }

        private static void SetOrder(GameObject item, int order)
        {
            if (item == null) return;
            foreach (SpriteRenderer sprite in item.GetComponentsInChildren<SpriteRenderer>())
            {
                Undo.RecordObject(sprite, "Set Circuit Display Order");
                sprite.sortingOrder = order;
            }
            EditorSceneManager.MarkSceneDirty(item.scene);
        }

        private static LineRenderer GetLine(Transform parent, string name)
        {
            Transform child = parent.Find(name);
            if (child != null) return child.GetComponent<LineRenderer>();
            var item = new GameObject(name);
            item.transform.SetParent(parent, false);
            return item.AddComponent<LineRenderer>();
        }

        private static void ConfigureLine(LineRenderer line, Material material, Vector3[] points, int order)
        {
            line.sharedMaterial = material;
            line.useWorldSpace = false;
            line.positionCount = points.Length;
            line.SetPositions(points);
            line.widthMultiplier = 0.4f;
            line.startColor = line.endColor = Color.white;
            line.textureMode = LineTextureMode.Tile;
            line.alignment = LineAlignment.View;
            line.numCornerVertices = 0;
            line.numCapVertices = 0;
            line.sortingOrder = order;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.lightProbeUsage = LightProbeUsage.Off;
            line.reflectionProbeUsage = ReflectionProbeUsage.Off;
        }
    }
}
#endif

using CrowdGates.Crowds;
using CrowdGates.Track;
using CrowdGates.UI;
using CrowdGates.View;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace CrowdGates.EditorSetup
{
    /// <summary>
    /// One-shot scene wiring and look development for the portfolio build.
    /// Run via menu or: Unity -batchmode -quit -executeMethod CrowdGates.EditorSetup.PortfolioSetup.Apply
    /// Idempotent: components are added only when missing.
    /// </summary>
    public static class PortfolioSetup
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";

        [MenuItem("CrowdGates/Apply Portfolio Setup")]
        public static void Apply()
        {
            System.IO.Directory.CreateDirectory("Assets/Art/Meshes");
            System.IO.Directory.CreateDirectory("Assets/Art/Materials");
            System.IO.Directory.CreateDirectory("Assets/Art/Prefabs");
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.OpenScene(ScenePath);

            var camera = GameObject.Find("Main Camera");
            var playerCrowd = GameObject.Find("Player Crowd");
            var counter = GameObject.Find("Player Counter");
            var playable = GameObject.Find("Playable");
            var endCard = Object.FindObjectOfType<EndCardView>();
            var saw = Object.FindObjectOfType<Saw>();
            var rows = Object.FindObjectsOfType<GateRow>();
            var gate = Object.FindObjectOfType<Gate>();
            var runner = playerCrowd.GetComponent<CrowdRunner>();
            var crowdCounter = counter.GetComponent<CrowdCounter>();

            WireCameraFeel(camera, runner, rows, saw);
            WireCounterPop(counter, crowdCounter);
            WireGateBurst(playable, rows, gate);
            WireEndCardPanel(endCard);
            ApplyLook(camera);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("Portfolio setup applied: juice components wired, look updated.");
        }

        private static void WireCameraFeel(GameObject camera, CrowdRunner runner, GateRow[] rows, Saw saw)
        {
            var feel = camera.GetComponent<CameraFeel>();
            if (feel == null)
                feel = camera.AddComponent<CameraFeel>();

            var so = new SerializedObject(feel);
            so.FindProperty("runner").objectReferenceValue = runner;
            so.FindProperty("saw").objectReferenceValue = saw;
            SetArray(so.FindProperty("rows"), rows);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void WireCounterPop(GameObject counter, CrowdCounter crowdCounter)
        {
            var pop = counter.GetComponent<CounterPop>();
            if (pop == null)
                pop = counter.AddComponent<CounterPop>();

            var source = new SerializedObject(crowdCounter);
            var so = new SerializedObject(pop);
            so.FindProperty("crowd").objectReferenceValue = source.FindProperty("crowd").objectReferenceValue;
            so.FindProperty("label").objectReferenceValue = source.FindProperty("label").objectReferenceValue;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void WireGateBurst(GameObject playable, GateRow[] rows, Gate gate)
        {
            var burst = playable.GetComponent<GateBurst>();
            if (burst == null)
                burst = playable.AddComponent<GateBurst>();

            var source = new SerializedObject(gate);
            var helpful = source.FindProperty("helpfulMaterial").objectReferenceValue as Material;
            var harmful = source.FindProperty("harmfulMaterial").objectReferenceValue as Material;

            var ringMesh = LoadOrCreateRingMesh();
            var helpfulRing = LoadOrCreateMaterial("Assets/Art/Materials/GateRingHelpful.mat", helpful);
            var harmfulRing = LoadOrCreateMaterial("Assets/Art/Materials/GateRingHarmful.mat", harmful);
            var shardPrefab = LoadOrCreateShardPrefab(helpful);
            var ring = FindOrCreateRing(ringMesh, helpfulRing);

            var so = new SerializedObject(burst);
            SetArray(so.FindProperty("rows"), rows);
            so.FindProperty("ring").objectReferenceValue = ring;
            so.FindProperty("ringRenderer").objectReferenceValue = ring.GetComponent<MeshRenderer>();
            so.FindProperty("helpfulRingMaterial").objectReferenceValue = helpfulRing;
            so.FindProperty("harmfulRingMaterial").objectReferenceValue = harmfulRing;
            so.FindProperty("shardPrefab").objectReferenceValue = shardPrefab;
            so.FindProperty("helpfulMaterial").objectReferenceValue = helpful;
            so.FindProperty("harmfulMaterial").objectReferenceValue = harmful;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Mesh LoadOrCreateRingMesh()
        {
            const string path = "Assets/Art/Meshes/GateRing.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh != null)
                return mesh;

            const int segments = 32;
            var vertices = new Vector3[(segments + 1) * 2];
            var normals = new Vector3[vertices.Length];
            var uv = new Vector2[vertices.Length];
            var triangles = new int[segments * 6];

            for (var i = 0; i <= segments; i++)
            {
                var angle = (float)i / segments * Mathf.PI * 2f;
                var direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                vertices[i * 2] = direction * 0.75f;
                vertices[i * 2 + 1] = direction;
                normals[i * 2] = Vector3.up;
                normals[i * 2 + 1] = Vector3.up;

                if (i == segments)
                    continue;

                var t = i * 6;
                var v = i * 2;
                triangles[t] = v;
                triangles[t + 1] = v + 1;
                triangles[t + 2] = v + 2;
                triangles[t + 3] = v + 1;
                triangles[t + 4] = v + 3;
                triangles[t + 5] = v + 2;
            }

            mesh = new Mesh { name = "GateRing" };
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.normals = normals;
            mesh.uv = uv;
            mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        private static Material LoadOrCreateMaterial(string path, Material template)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
                return material;

            material = new Material(template) { name = System.IO.Path.GetFileNameWithoutExtension(path) };
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static GameObject LoadOrCreateShardPrefab(Material material)
        {
            const string path = "Assets/Art/Prefabs/GateShard.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab != null)
                return prefab;

            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "GateShard";
            Object.DestroyImmediate(cube.GetComponent<Collider>());
            cube.GetComponent<MeshRenderer>().sharedMaterial = material;
            prefab = PrefabUtility.SaveAsPrefabAsset(cube, path);
            Object.DestroyImmediate(cube);
            return prefab;
        }

        private static GameObject FindOrCreateRing(Mesh mesh, Material material)
        {
            foreach (var root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
                if (root.name == "Gate Ring")
                    return root;

            var ring = new GameObject("Gate Ring");
            ring.AddComponent<MeshFilter>().sharedMesh = mesh;
            ring.AddComponent<MeshRenderer>().sharedMaterial = material;
            ring.SetActive(false);
            return ring;
        }

        private static void WireEndCardPanel(EndCardView endCard)
        {
            var panel = endCard.transform.Find("Card") as RectTransform;
            if (panel == null)
                panel = (RectTransform)endCard.transform.GetChild(0);

            var so = new SerializedObject(endCard);
            so.FindProperty("panel").objectReferenceValue = panel;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ApplyLook(GameObject camera)
        {
            SetColor("Assets/Materials/Grass.mat", new Color(0.42f, 0.78f, 0.55f));
            SetColor("Assets/Materials/Rail.mat", new Color(0.24f, 0.31f, 0.60f));
            SetColor("Assets/Materials/Ground.mat", new Color(0.96f, 0.97f, 0.99f));
            SetColor("Assets/Materials/GateHarmful.mat", new Color(0.93f, 0.33f, 0.38f, 0.75f));
            SetColor("Assets/Materials/Finish.mat", new Color(1f, 0.78f, 0.25f));

            RenderSettings.fog = false;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.48f, 0.55f);

            var sun = GameObject.Find("Sun").GetComponent<Light>();
            sun.color = new Color(1f, 0.97f, 0.9f);
            sun.intensity = 1.15f;
        }

        private static void SetColor(string path, Color color)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            material.color = color;
            EditorUtility.SetDirty(material);
        }

        private static void SetArray(SerializedProperty property, Object[] values)
        {
            property.arraySize = values.Length;
            for (var i = 0; i < values.Length; i++)
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }
    }
}
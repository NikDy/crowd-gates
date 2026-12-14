using UnityEditor;
using UnityEngine;

namespace CrowdGates.EditorSetup
{
    public static class SceneDump
    {
        [MenuItem("CrowdGates/Dump Transforms")]
        public static void Dump()
        {
            var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
            foreach (var root in scene.GetRootGameObjects())
                DumpNode(root.transform, 0);
            EditorApplication.Exit(0);
        }

        private static void DumpNode(Transform t, int depth)
        {
            var p = t.localPosition;
            var s = t.localScale;
            var w = t.position;
            Debug.Log(new string(' ', depth * 2) + t.name
                + " localPos=" + p.x.ToString("F2") + "," + p.y.ToString("F2") + "," + p.z.ToString("F2")
                + " localScale=" + s.x.ToString("F2") + "," + s.y.ToString("F2") + "," + s.z.ToString("F2")
                + " worldPos=" + w.x.ToString("F2") + "," + w.y.ToString("F2") + "," + w.z.ToString("F2")
                + " active=" + t.gameObject.activeSelf);
            for (var i = 0; i < t.childCount; i++)
                DumpNode(t.GetChild(i), depth + 1);
        }
    }
}
using System.IO;
using System.Reflection;
using CrowdGates.Crowds;
using UnityEditor;
using UnityEngine;

namespace CrowdGates.EditorSetup
{
    /// <summary>
    /// Records the current source visuals straight from the camera into a
    /// RenderTexture (no Game view / compositor involved): enters play mode,
    /// drives the runner deterministically and writes portrait PNG frames
    /// for offline video assembly.
    /// Run: Unity -executeMethod CrowdGates.EditorSetup.VisualsCapture.Capture
    /// Subscriptions live in an InitializeOnLoad hook because entering play
    /// mode reloads assemblies and drops plain static delegates.
    /// </summary>
    [InitializeOnLoad]
    public static class VisualsCapture
    {
        private const string OutDir = @"C:\Users\User\Desktop\Resume\.qwen\tmp\unity_shots";
        private const string ArmedKey = "CrowdGates.VisualsCapture.Armed";
        private const float Duration = 16f;
        private const float FrameInterval = 0.1f;

        private static float start;
        private static float nextShot;
        private static int index;
        private static FieldInfo targetXField;
        private static CrowdRunner runner;
        private static RenderTexture rt;
        private static Texture2D tex;
        private static Camera cam;

        static VisualsCapture()
        {
            EditorApplication.playModeStateChanged += OnPlayMode;
            EditorApplication.update += Tick;
        }

        [MenuItem("CrowdGates/Capture Visuals")]
        public static void Capture()
        {
            Directory.CreateDirectory(OutDir);
            SessionState.SetBool(ArmedKey, true);
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
            EditorApplication.isPlaying = true;
        }

        private static void OnPlayMode(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(ArmedKey, false))
                return;

            runner = Object.FindFirstObjectByType<CrowdRunner>();
            targetXField = typeof(CrowdRunner).GetField("targetX", BindingFlags.NonPublic | BindingFlags.Instance);
            cam = Camera.main;
            rt = new RenderTexture(540, 960, 24);
            tex = new Texture2D(540, 960, TextureFormat.RGB24, false);
            cam.targetTexture = rt;
            runner.Run();
            start = Time.realtimeSinceStartup;
            nextShot = 0f;
            index = 0;
        }

        private static void Tick()
        {
            if (!SessionState.GetBool(ArmedKey, false) || runner == null || !EditorApplication.isPlaying)
                return;

            var t = Time.realtimeSinceStartup - start;

            if (t >= Duration)
            {
                SessionState.SetBool(ArmedKey, false);
                runner = null;
                cam.targetTexture = null;
                rt.Release();
                Object.DestroyImmediate(rt);
                Object.DestroyImmediate(tex);
                EditorApplication.isPlaying = false;
                EditorApplication.Exit(0);
                return;
            }

            var steer = 0f;
            if (t >= 2f && t < 4f) steer = -2.5f;
            else if (t >= 4f && t < 6f) steer = 2.5f;
            else if (t >= 6f && t < 8f) steer = -2f;
            else if (t >= 8f && t < 10f) steer = 2f;
            targetXField.SetValue(runner, steer);

            if (t >= nextShot)
            {
                nextShot = t + FrameInterval;
                cam.Render();
                var prev = RenderTexture.active;
                RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0, 0, 540, 960), 0, 0);
                tex.Apply();
                RenderTexture.active = prev;
                File.WriteAllBytes(Path.Combine(OutDir, "shot_" + index.ToString("D4") + ".png"), tex.EncodeToPNG());
                index++;
            }
        }
    }
}
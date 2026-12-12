// BodyCamera (port TRL, modded-V2) — item 002. Builds the AssetBundle with the one-pass lens shader.
// Menu: BodyCam > Build Lens Bundle. The "Editor" folder keeps this file inside Unity only (it never ships).
// Same model as TRL-ImmersiveCombatMedicine/unity-shader-project (BuildIcmBundle.cs).
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

namespace BodyCam.EditorTools
{
    public static class BuildBodyCamBundle
    {
        private const string BundleName = "bodycam_lens.bundle";
        private const string ShaderPath = "Assets/BodyCam/Shaders/BodyCamLensOnePass.shader";

        [MenuItem("BodyCam/Build Lens Bundle")]
        public static void Build()
        {
            Run(interactive: true);
        }

        // Command line (editor CLOSED):
        //   Unity.exe -batchmode -nographics -quit -projectPath "<project folder>"
        //             -executeMethod BodyCam.EditorTools.BuildBodyCamBundle.BuildBatch -logFile <file>
        public static void BuildBatch()
        {
            try { Run(interactive: false); }
            catch (Exception ex)
            {
                Debug.LogError("[BodyCam] " + ex);
                EditorApplication.Exit(1);
            }
        }

        private static void Run(bool interactive)
        {
            // Application.dataPath = .../unity-shader-project/My project/Assets -> ../../.. = mods/BodyCamera
            string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../builds/shaders"));
            Directory.CreateDirectory(outDir);

            // EFT runs on Direct3D 11: compile only for it (fewer variants, smaller bundle).
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { GraphicsDeviceType.Direct3D11 });

            AssetDatabase.ImportAsset(ShaderPath, ImportAssetOptions.ForceUpdate);
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(ShaderPath);
            if (shader == null)
                throw new FileNotFoundException("Shader not found: " + ShaderPath);

            var messages = ShaderUtil.GetShaderMessages(shader);
            foreach (var m in messages)
            {
                if (m.severity == ShaderCompilerMessageSeverity.Error)
                    throw new Exception("Shader error: " + m.message + " (line " + m.line + ", " + m.platform + ")");
            }

            var build = new AssetBundleBuild { assetBundleName = BundleName, assetNames = new[] { ShaderPath } };
            var manifest = BuildPipeline.BuildAssetBundles(
                outDir,
                new[] { build },
                BuildAssetBundleOptions.ChunkBasedCompression | BuildAssetBundleOptions.ForceRebuildAssetBundle,
                BuildTarget.StandaloneWindows64);
            if (manifest == null)
                throw new Exception("BuildAssetBundles returned null - see the shader errors in the Console.");

            string file = Path.Combine(outDir, BundleName);
            if (!File.Exists(file) || new FileInfo(file).Length == 0)
                throw new Exception("The bundle was not written: " + file);

            long bytes = new FileInfo(file).Length;
            Debug.Log("[BodyCam] Bundle written: " + file + " (" + bytes + " bytes)");
            if (interactive)
            {
                EditorUtility.RevealInFinder(file);
                EditorUtility.DisplayDialog("BodyCam",
                    "Bundle written to:\n" + file + "\n\nCopy ONLY bodycam_lens.bundle next to BodyCamera.dll.", "OK");
            }
        }
    }
}

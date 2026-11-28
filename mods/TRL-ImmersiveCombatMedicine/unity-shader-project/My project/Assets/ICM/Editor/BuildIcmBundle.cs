// Autor: Umbigo Preto — TRL-ImmersiveCombatMedicine
// ICM — gera o AssetBundle do shader de concussão (item 030).
// Menu: ICM > Build Shader Bundle. A pasta "Editor" faz este arquivo existir só dentro do Unity (não entra no jogo).
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace ICM.EditorTools
{
    public static class BuildIcmBundle
    {
        private const string BundleName = "icm_concussion.bundle";
        private const string ShaderPath = "Assets/ICM/Shaders/ICM_Concussion.shader";
        private const string LidsPath = "Assets/ICM/Shaders/ICM_Lids.shader"; // v1.24.0: pálpebras próprias da concussão (no mesmo bundle)

        [MenuItem("ICM/Build Shader Bundle")]
        public static void Build()
        {
            Run(interactive: true);
        }

        // Linha de comando (com o editor FECHADO):
        //   Unity.exe -batchmode -nographics -quit -projectPath "<pasta do projeto>"
        //             -executeMethod ICM.EditorTools.BuildIcmBundle.BuildBatch -logFile -
        public static void BuildBatch()
        {
            try { Run(interactive: false); }
            catch (Exception ex)
            {
                Debug.LogError("[ICM] " + ex);
                EditorApplication.Exit(1);
            }
        }

        private static void Run(bool interactive)
        {
            // Application.dataPath = .../unity-shader-project/My project/Assets  ->  ../../.. = pasta do mod ICM
            string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../builds/shaders"));
            Directory.CreateDirectory(outDir);

            // O EFT roda em Direct3D 11: compila o shader só para ele (menos variantes, bundle menor).
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { GraphicsDeviceType.Direct3D11 });

            AssetDatabase.ImportAsset(ShaderPath, ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset(LidsPath, ImportAssetOptions.ForceUpdate);
            if (AssetImporter.GetAtPath(ShaderPath) == null)
                throw new FileNotFoundException("Shader não encontrado: " + ShaderPath);

            var build = new AssetBundleBuild { assetBundleName = BundleName, assetNames = new[] { ShaderPath, LidsPath } };
            var manifest = BuildPipeline.BuildAssetBundles(
                outDir,
                new[] { build },
                BuildAssetBundleOptions.ChunkBasedCompression | BuildAssetBundleOptions.ForceRebuildAssetBundle,
                BuildTarget.StandaloneWindows64);
            if (manifest == null)
                throw new Exception("BuildAssetBundles devolveu null - veja os erros de shader no Console.");

            string file = Path.Combine(outDir, BundleName);
            if (!File.Exists(file) || new FileInfo(file).Length == 0)
                throw new Exception("O bundle não foi gerado: " + file);

            long kb = new FileInfo(file).Length / 1024;
            Debug.Log("[ICM] Bundle gerado: " + file + " (" + kb + " KB)");
            if (interactive)
            {
                EditorUtility.RevealInFinder(file); // nome da API do Unity; no Windows abre o Explorer
                EditorUtility.DisplayDialog("ICM",
                    "Bundle gerado em:\n" + file + "\n\nCopie SÓ o arquivo icm_concussion.bundle para a pasta do plugin.", "OK");
            }
        }
    }
}

using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.XR.Management;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Rendering;
using UnityEngine;

namespace MagicEscape.EditorTools
{
    public static class WarehousePlayerBuilder
    {
        public static void BuildWindows()
        {
            const string scene = "Assets/Scenes/Warehouse.unity";
            if (!File.Exists(scene)) throw new InvalidOperationException("Generate Warehouse before building");
            if (EditorBuildSettings.scenes.Length == 0 || EditorBuildSettings.scenes[0].path != scene || !EditorBuildSettings.scenes[0].enabled)
                throw new InvalidOperationException("Warehouse must be the enabled first scene");
            string output = Environment.GetEnvironmentVariable("MAGICESCAPE_BUILD_PATH");
            if (string.IsNullOrEmpty(output)) output = Path.GetFullPath("../Builds/Windows/MagicEscape.exe");
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            // Classroom is an Editor regression fixture, never a player scene.
            var options = new BuildPlayerOptions {
                scenes = new[] { scene }, locationPathName = output,
                target = BuildTarget.StandaloneWindows64, options = BuildOptions.Development
            };
            bool background = PlayerSettings.runInBackground, native = PlayerSettings.defaultIsNativeResolution;
            int width = PlayerSettings.defaultScreenWidth, height = PlayerSettings.defaultScreenHeight;
            var fullscreen = PlayerSettings.fullScreenMode;
            string company = PlayerSettings.companyName, product = PlayerSettings.productName;
            var xr = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Standalone).Manager;
            var originalLoaders = xr.activeLoaders.ToList();
            const string loaderPath = "Assets/S11TemporaryOpenXRLoader.asset";
            if (AssetDatabase.LoadMainAssetAtPath(loaderPath) != null) throw new InvalidOperationException("Temporary loader asset already exists");
            var loader = ScriptableObject.CreateInstance<OpenXRLoaderNoPreInit>();
            AssetDatabase.CreateAsset(loader, loaderPath);
            var apis = PlayerSettings.GetGraphicsAPIs(BuildTarget.StandaloneWindows64);
            bool defaultApis = PlayerSettings.GetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64);
            try
            {
                // The standard loader preinitializes native XR before RigSelector can detect a missing runtime.
                // The package's NoPreInit loader keeps manual, runtime-gated XR initialization available.
                if (!xr.TrySetLoaders(new List<XRLoader> { loader })) throw new InvalidOperationException("Cannot configure manual OpenXR loader");
                EditorUtility.SetDirty(xr); AssetDatabase.SaveAssets();
                PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false);
                PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { GraphicsDeviceType.Direct3D11 });
                PlayerSettings.runInBackground = true;
                PlayerSettings.defaultIsNativeResolution = false;
                PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 720;
                PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
                PlayerSettings.companyName = "NoNamad5196"; PlayerSettings.productName = "MagicEscape";
                var report = BuildPipeline.BuildPlayer(options);
                Debug.Log("S11_BUILD result=" + report.summary.result + " bytes=" + report.summary.totalSize
                    + " errors=" + report.summary.totalErrors + " warnings=" + report.summary.totalWarnings
                    + " scenes=" + string.Join(",", options.scenes) + " output=" + output);
                if (report.summary.result != BuildResult.Succeeded || report.summary.totalErrors != 0)
                    throw new InvalidOperationException("Windows player build failed");
            }
            finally
            {
                xr.TrySetLoaders(originalLoaders); EditorUtility.SetDirty(xr);
                AssetDatabase.DeleteAsset(loaderPath);
                PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, apis);
                PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, defaultApis);
                PlayerSettings.runInBackground = background; PlayerSettings.defaultIsNativeResolution = native;
                PlayerSettings.defaultScreenWidth = width; PlayerSettings.defaultScreenHeight = height;
                PlayerSettings.fullScreenMode = fullscreen;
                PlayerSettings.companyName = company; PlayerSettings.productName = product;
                AssetDatabase.SaveAssets();
            }
        }
    }
}

using System;
using System.IO;
using MagicEscape;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public class WarehousePlayerBuildTests
{
    [TestCase(null)] [TestCase("")] [TestCase(" ")]
    [TestCase("missing-openxr-runtime.json")]
    public void MissingManifestDoesNotProbeNativeLoader(string path)
    {
        Assert.False(RigSelector.RuntimeManifestExists(path));
    }
    [Test] public void ExplicitMissingRuntimeOverrideSelectsDesktopProbePath()
    {
        string previous = Environment.GetEnvironmentVariable("XR_RUNTIME_JSON");
        try {
            Environment.SetEnvironmentVariable("XR_RUNTIME_JSON", "missing-openxr-runtime.json");
            Assert.False(RigSelector.HasOpenXRRuntime());
        } finally { Environment.SetEnvironmentVariable("XR_RUNTIME_JSON", previous); }
    }
    [Test] public void WarehouseIsFirstAndUsesAutomaticRig()
    {
        Assert.That(EditorBuildSettings.scenes[0].path, Is.EqualTo("Assets/Scenes/Warehouse.unity"));
        Assert.True(EditorBuildSettings.scenes[0].enabled);
        EditorSceneManager.OpenScene("Assets/Scenes/Warehouse.unity");
        Assert.That(UnityEngine.Object.FindFirstObjectByType<RigSelector>().mode, Is.EqualTo(RigMode.Automatic));
    }
}

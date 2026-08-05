using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildSettingsConfigurator
{
    [MenuItem("Build/Ensure Bootstrap and MainMenu in Build Settings")]
    public static void EnsureScenes()
    {
        // Find Bootstrap.unity and MainMenu.unity in project
        var bootstrapPath = FindScenePath("Bootstrap.unity");
        var mainMenuPath = FindScenePath("MainMenu.unity");

        if (string.IsNullOrEmpty(bootstrapPath) || string.IsNullOrEmpty(mainMenuPath))
        {
            EditorUtility.DisplayDialog("Build Settings", "Bootstrap or MainMenu scene not found. Ensure scenes exist in Assets/Scenes or similar.", "OK");
            return;
        }

        var scenes = new[] { new EditorBuildSettingsScene(bootstrapPath, true), new EditorBuildSettingsScene(mainMenuPath, true) };
        EditorBuildSettings.scenes = scenes;
        EditorUtility.DisplayDialog("Build Settings", "Bootstrap and MainMenu set in Build Settings (Bootstrap first).", "OK");
    }

    private static string FindScenePath(string name)
    {
        var guids = AssetDatabase.FindAssets("t:Scene " + name);
        // AssetDatabase.FindAssets doesn't support direct name search reliably; fallback to searching all scenes
        var all = AssetDatabase.FindAssets("t:Scene");
        foreach (var g in all)
        {
            var path = AssetDatabase.GUIDToAssetPath(g);
            if (path.EndsWith(name, StringComparison.OrdinalIgnoreCase)) return path;
        }
        return string.Empty;
    }
}

using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildPlayer
{
    private static readonly string AndroidOutputDir = "Builds/Android";
    private static readonly string WindowsOutputDir = "Builds/Windows";

    [MenuItem("Build/Build Android Development APK")]
    public static void BuildAndroidDevelopment()
    {
        ConfigureAndroidDefaults(development: true, enableScriptDebugging: true);
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        var outPath = System.IO.Path.Combine(AndroidOutputDir, "project-eclipse-dev.apk");
        BuildPipeline.BuildPlayer(scenes, outPath, BuildTarget.Android, BuildOptions.Development | BuildOptions.AllowDebugging);
        EditorUtility.DisplayDialog("Build", "Android Development APK build finished.", "OK");
    }

    [MenuItem("Build/Build Android Release APK (Unsigned)")]
    public static void BuildAndroidRelease()
    {
        ConfigureAndroidDefaults(development: false, enableScriptDebugging: false);
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        var outPath = System.IO.Path.Combine(AndroidOutputDir, "project-eclipse-release.apk");
        BuildPipeline.BuildPlayer(scenes, outPath, BuildTarget.Android, BuildOptions.None);
        EditorUtility.DisplayDialog("Build", "Android Release APK build finished.", "OK");
    }

    [MenuItem("Build/Build Windows Development")]
    public static void BuildWindowsDevelopment()
    {
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        var outPath = System.IO.Path.Combine(WindowsOutputDir, "ProjectEclipse.exe");
        BuildPipeline.BuildPlayer(scenes, outPath, BuildTarget.StandaloneWindows64, BuildOptions.Development | BuildOptions.AllowDebugging);
        EditorUtility.DisplayDialog("Build", "Windows Development build finished.", "OK");
    }

    private static void ConfigureAndroidDefaults(bool development, bool enableScriptDebugging)
    {
        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.connectProfiler = development;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        // Graphics APIs: include Vulkan and OpenGLES3
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        var apis = new[] { UnityEngine.Rendering.GraphicsDeviceType.Vulkan, UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 };
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, apis);

        EditorUserBuildSettings.development = development;
        EditorUserBuildSettings.allowDebugging = enableScriptDebugging;
    }
}

using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;

public class BuildScript
{
    private static string BuildPath = "Builds";
    
    [MenuItem("Build/Build All")]
    public static void BuildAll()
    {
        Debug.Log("Starting build process...");
        
        // Создаем папку для билдов если её нет
        if (!Directory.Exists(BuildPath))
        {
            Directory.CreateDirectory(BuildPath);
        }
        
        // Билд для PC
        BuildPC();
        
        // Билд для Android
        BuildAndroid();
        
        Debug.Log("All builds completed!");
    }
    
    [MenuItem("Build/Build PC")]
    public static void BuildPC()
    {
        Debug.Log("Building for PC...");
        
        string buildPath = Path.Combine(BuildPath, "PC", "Game.exe");
        string buildFolder = Path.GetDirectoryName(buildPath);
        
        if (!Directory.Exists(buildFolder))
        {
            Directory.CreateDirectory(buildFolder);
        }
        
        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions
        {
            scenes = GetEnabledScenes(),
            locationPathName = buildPath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };
        
        BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        BuildSummary summary = report.summary;
        
        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"PC build succeeded: {summary.totalSize} bytes");
        }
        else if (summary.result == BuildResult.Failed)
        {
            Debug.LogError("PC build failed!");
        }
    }
    
    [MenuItem("Build/Build Android")]
    public static void BuildAndroid()
    {
        Debug.Log("Building for Android...");
        
        // Устанавливаем Android как активную платформу
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        
        string buildPath = Path.Combine(BuildPath, "Android", "Game.apk");
        string buildFolder = Path.GetDirectoryName(buildPath);
        
        if (!Directory.Exists(buildFolder))
        {
            Directory.CreateDirectory(buildFolder);
        }
        
        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions
        {
            scenes = GetEnabledScenes(),
            locationPathName = buildPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };
        
        BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        BuildSummary summary = report.summary;
        
        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"Android build succeeded: {summary.totalSize} bytes");
        }
        else if (summary.result == BuildResult.Failed)
        {
            Debug.LogError("Android build failed!");
        }
    }
    
    [MenuItem("Build/Build WebGL")]
    public static void BuildWebGL()
    {
        Debug.Log("Building for WebGL...");
        
        // Устанавливаем WebGL как активную платформу
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);
        
        string buildPath = Path.Combine(BuildPath, "WebGL");
        
        if (!Directory.Exists(buildPath))
        {
            Directory.CreateDirectory(buildPath);
        }
        
        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions
        {
            scenes = GetEnabledScenes(),
            locationPathName = buildPath,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };
        
        BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
        BuildSummary summary = report.summary;
        
        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"WebGL build succeeded: {summary.totalSize} bytes");
        }
        else if (summary.result == BuildResult.Failed)
        {
            Debug.LogError("WebGL build failed!");
        }
    }
    
    private static string[] GetEnabledScenes()
    {
        var list = new System.Collections.Generic.List<string>();
        foreach (var scene in EditorBuildSettings.scenes)
        {
            if (scene.enabled && !string.IsNullOrEmpty(scene.path))
                list.Add(scene.path);
        }
        if (list.Count == 0)
        {
            Debug.LogWarning("BuildScript: no scenes in Build Settings. Add scenes via File → Build Settings.");
            return new string[0];
        }
        return list.ToArray();
    }
}

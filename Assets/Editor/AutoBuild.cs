using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class AutoBuild
{
    public static void BuildAndroid()
    {
        // Ensure scenes folder exists
        if (!Directory.Exists("Assets/Scenes"))
            Directory.CreateDirectory("Assets/Scenes");

        // Create Menu scene
        Scene menuScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EditorSceneManager.SaveScene(menuScene, "Assets/Scenes/Menu.unity");

        // Create Game scene
        Scene gameScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EditorSceneManager.SaveScene(gameScene, "Assets/Scenes/Game.unity");

        // Set build settings scenes
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/Menu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Game.unity", true)
        };

        // Player settings
        PlayerSettings.productName = "Kids Racing Adventure 3D";
        PlayerSettings.companyName = "KidsGamesStudio";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.kidsgames.kidsracingadventure");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;

        // Build
        string outputDir = "build";
        if (!Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        string apkPath = Path.Combine(outputDir, "KidsRacingAdventure.apk");

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[]
            {
                "Assets/Scenes/Menu.unity",
                "Assets/Scenes/Game.unity"
            },
            locationPathName = apkPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new System.Exception("Android Build Failed: " + report.summary.result);
    }
}

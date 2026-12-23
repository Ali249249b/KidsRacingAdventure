
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class AutoBuild
{
    public static void BuildAndroid()
    {
        Directory.CreateDirectory("Assets/Scenes");

        Scene menu = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single
        );

        EditorSceneManager.SaveScene(
            menu, "Assets/Scenes/Menu.unity"
        );

        Scene game = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single
        );

        EditorSceneManager.SaveScene(
            game, "Assets/Scenes/Game.unity"
        );

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(
                "Assets/Scenes/Menu.unity", true
            ),
            new EditorBuildSettingsScene(
                "Assets/Scenes/Game.unity", true
            )
        };

        PlayerSettings.productName = "Kids Racing Adventure 3D";
        PlayerSettings.companyName = "KidsGamesStudio";

        PlayerSettings.SetApplicationIdentifier(
            BuildTargetGroup.Android,
            "com.kidsgames.kidsracingadventure"
        );

        PlayerSettings.defaultInterfaceOrientation =
            UIOrientation.LandscapeLeft;

        PlayerSettings.SetScriptingBackend(
            BuildTargetGroup.Android,
            ScriptingImplementation.IL2CPP
        );

        PlayerSettings.Android.targetArchitectures =
            AndroidArchitecture.ARM64;

        EditorUserBuildSettings.buildAppBundle = false;

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[]
            {
                "Assets/Scenes/Menu.unity",
                "Assets/Scenes/Game.unity"
            },
            locationPathName =
                "build/Android/KidsRacingAdventure.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        Directory.CreateDirectory("build/Android");

        BuildReport report = BuildPipeline.BuildPlayer(options);

        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new System.Exception(
                "Android Build Failed: " +
                report.summary.totalErrors
            );
        }

        Debug.Log("ANDROID APK BUILD SUCCESSFUL!");
    }
}

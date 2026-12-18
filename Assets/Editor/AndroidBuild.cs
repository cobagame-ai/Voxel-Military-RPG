#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Build;
using UnityEngine;

namespace VoxelMilitaryRPG.EditorTools
{
    public static class AndroidBuild
    {
        public static void PerformBuild()
        {
            const string output = "Build/Android/VoxelMilitaryRPG.apk";
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var scenes = new[]
            {
                "Assets/Scenes/Boot.unity",
                "Assets/Scenes/Hangar.unity",
                "Assets/Scenes/BaseOverview.unity",
                "Assets/Scenes/Gameplay.unity"
            };
            foreach (var scene in scenes)
            {
                if (!File.Exists(scene))
                {
                    Debug.LogError("Missing build scene: " + scene);
                    EditorApplication.Exit(2);
                    return;
                }
            }

            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            PlayerSettings.companyName = "CobaGame AI";
            PlayerSettings.productName = "Voxel Military RPG";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.cobagame.voxelmilitaryrpg");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.stripEngineCode = true;

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = output,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"ANDROID_BUILD_RESULT={report.summary.result}; SIZE={report.summary.totalSize}; OUTPUT={output}");
            EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }
}
#endif
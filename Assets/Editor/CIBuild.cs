using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Entry point for headless builds on Codemagic (or any CI).
// Usage: Unity -batchmode -quit -projectPath . -buildTarget iOS -executeMethod CIBuild.BuildIOS
// Reads APP_VERSION, IOS_BUILD_NUMBER and IOS_BUILD_PATH from the environment so the
// version never has to be hand-edited in ProjectSettings.asset before a release.
public static class CIBuild
{
    public static void BuildIOS()
    {
        string version = Env("APP_VERSION", PlayerSettings.bundleVersion);
        string buildNumber = Env("IOS_BUILD_NUMBER", PlayerSettings.iOS.buildNumber);
        string outputPath = Env("IOS_BUILD_PATH", "ios_build");

        PlayerSettings.bundleVersion = version;
        PlayerSettings.iOS.buildNumber = buildNumber;

        string teamId = Env("APPLE_TEAM_ID", "");
        if (!string.IsNullOrEmpty(teamId))
        {
            PlayerSettings.iOS.appleDeveloperTeamID = teamId;
        }

        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        Debug.Log($"[CIBuild] iOS {version} ({buildNumber}) -> {outputPath}, {scenes.Length} scenes");

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outputPath,
            target = BuildTarget.iOS,
            options = BuildOptions.None
        });

        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError($"[CIBuild] Build failed: {report.summary.result}, {report.summary.totalErrors} errors");
            EditorApplication.Exit(1);
        }
    }

    static string Env(string name, string fallback)
    {
        string value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrEmpty(value) ? fallback : value;
    }
}

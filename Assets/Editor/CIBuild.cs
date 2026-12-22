using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// iOS release flow. Unity Personal can't be activated on CI, so Unity doesn't run on Codemagic:
//   1. Tools > iOS > Export Xcode Project for Codemagic   (writes build/ios-xcode on this PC)
//   2. Tools > iOS > Release Export to Codemagic          (runs tools/ios-release.ps1)
// The script uploads the export as a GitHub release and pushes an ios-export-* tag, which starts
// codemagic.yaml: pods, signing, .ipa and TestFlight run there.
// The version (CFBundleShortVersionString) is Player Settings > Version; Codemagic sets the build number.
public static class CIBuild
{
    public const string IosExportPath = "build/ios-xcode";

    [MenuItem("Tools/iOS/Export Xcode Project for Codemagic")]
    static void ExportIosForCodemagic()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS &&
            !EditorUtility.DisplayDialog("Export iOS",
                "This switches the editor to iOS, which reimports assets the first time. Continue?",
                "Switch and export", "Cancel"))
            return;

        if (BuildIos(IosExportPath) &&
            EditorUtility.DisplayDialog("Export iOS",
                $"Exported version {PlayerSettings.bundleVersion} to {IosExportPath}.\n\n" +
                "Upload it to Codemagic now to start the TestFlight build?",
                "Release to Codemagic", "Later"))
            ReleaseIosToCodemagic();
    }

    // Runs tools/ios-release.ps1 in its own PowerShell window, so its upload progress and any
    // error ("commit isn't pushed yet") stay readable. The window stays open when it finishes.
    [MenuItem("Tools/iOS/Release Export to Codemagic")]
    static void ReleaseIosToCodemagic()
    {
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        if (!Directory.Exists(Path.Combine(projectRoot, IosExportPath, "Unity-iPhone.xcodeproj")))
        {
            EditorUtility.DisplayDialog("Release iOS",
                $"There's no export in {IosExportPath}. Run Tools > iOS > Export Xcode Project for Codemagic first.", "OK");
            return;
        }

        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = "-NoExit -ExecutionPolicy Bypass -File tools\\ios-release.ps1",
            WorkingDirectory = projectRoot,
            UseShellExecute = true,
        });
    }

    static bool BuildIos(string outPath)
    {
        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            Debug.LogError("[CIBuild] No enabled scenes in Build Settings - nothing to build.");
            return false;
        }

        Debug.Log($"[CIBuild] iOS {PlayerSettings.bundleVersion} -> {outPath}, {scenes.Length} scenes");

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outPath,
            target = BuildTarget.iOS,
            targetGroup = BuildTargetGroup.iOS,
            options = BuildOptions.None,
        });

        foreach (var step in report.steps)
            foreach (var msg in step.messages)
                if (msg.type == LogType.Error || msg.type == LogType.Exception)
                    Debug.LogError($"[CIBuild] {step.name}: {msg.content}");

        if (report.summary.result != BuildResult.Succeeded)
        {
            Debug.LogError($"[CIBuild] iOS build did not succeed: {report.summary.result}");
            EditorUtility.DisplayDialog("Export iOS", $"The iOS export failed ({report.summary.result}). See the Console.", "OK");
            return false;
        }

        // PostBuildStep adds these. Without the tracking text, iOS closes the app when it asks to track.
        string plist = File.ReadAllText(Path.Combine(outPath, "Info.plist"));
        foreach (string key in new[] { "NSUserTrackingUsageDescription", "ITSAppUsesNonExemptEncryption" })
        {
            if (plist.Contains(key)) continue;
            Debug.LogError($"[CIBuild] {key} is missing from the exported Info.plist. PostBuildStep did not run.");
            EditorUtility.DisplayDialog("Export iOS", $"The export is missing {key}. Do not release it. See the Console.", "OK");
            return false;
        }
        return true;
    }
}

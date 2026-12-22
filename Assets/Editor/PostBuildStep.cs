using UnityEditor;
using UnityEditor.Callbacks;
using System.IO;
// No #if UNITY_IOS here: an export started while the editor is on Android would then run without
// this script, and the build would silently miss these Info.plist values.
using UnityEditor.iOS.Xcode;
 
public class PostBuildStep {
    // Set the IDFA request description:
    const string k_TrackingDescription = "Hey there! We just wanted to let you know that we use some 3rd party services that may track some of your unidentifiable information. We don\'t use any of it, but they do it to make a better experience while you\'re playing. The information collected is used for personalized ads and game services such as leaderboards and achievements.";
 
    [PostProcessBuild(0)]
    public static void OnPostProcessBuild(BuildTarget buildTarget, string pathToXcode) {
        if (buildTarget == BuildTarget.iOS) {
            AddPListValues(pathToXcode);
        }
    }
 
    // Implement a function to read and write values to the plist file:
    static void AddPListValues(string pathToXcode) {
        // Retrieve the plist file from the Xcode project directory:
        string plistPath = pathToXcode + "/Info.plist";
        PlistDocument plistObj = new PlistDocument();
 
 
        // Read the values from the plist file:
        plistObj.ReadFromString(File.ReadAllText(plistPath));
 
        // Set values from the root object:
        PlistElementDict plistRoot = plistObj.root;
 
        // Set the description key-value in the plist:
        plistRoot.SetString("NSUserTrackingUsageDescription", k_TrackingDescription);

        // The game only uses standard HTTPS (exempt), so TestFlight stops asking the
        // export-compliance question on every build.
        plistRoot.SetBoolean("ITSAppUsesNonExemptEncryption", false);
 
        // Save changes to the plist:
        File.WriteAllText(plistPath, plistObj.WriteToString());
    }
}

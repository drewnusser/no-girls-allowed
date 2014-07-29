#if UNITY_ANDROID || UNITY_IPHONE
using UnityEngine;

// Example script showing how you can easily call into the AdMobPlugin.
public class AdMobPluginDemoScript : MonoBehaviour {
	int currentScene;
	int unlockedPremium;

    void Start()
    {
		unlockedPremium = PlayerPrefs.GetInt("unlockedPremium");
		if(unlockedPremium == 0){
			print("Started");
			AdMobPlugin.CreateBannerView("a152c618e1008c0",
	                                     AdMobPlugin.AdSize.Banner,
	                                     true);
	        print("Created Banner View");
	        AdMobPlugin.RequestBannerAd(true);
	        print("Requested Banner Ad");
		}
    }
    void OnEnable()
    {
		print("Registering for AdMob Events");
        AdMobPlugin.ReceivedAd += HandleReceivedAd;
        AdMobPlugin.FailedToReceiveAd += HandleFailedToReceiveAd;
        AdMobPlugin.ShowingOverlay += HandleShowingOverlay;
        AdMobPlugin.DismissedOverlay += HandleDismissedOverlay;
        AdMobPlugin.LeavingApplication += HandleLeavingApplication;
    }

    void OnDisable()
    {
        print("Unregistering for AdMob Events");
		AdMobPlugin.ReceivedAd -= HandleReceivedAd;
        AdMobPlugin.FailedToReceiveAd -= HandleFailedToReceiveAd;
        AdMobPlugin.ShowingOverlay -= HandleShowingOverlay;
        AdMobPlugin.DismissedOverlay -= HandleDismissedOverlay;
		AdMobPlugin.LeavingApplication -= HandleLeavingApplication;
		AdMobPlugin.HideBannerView();
    }

    public void HandleReceivedAd()
    {
        print("HandleReceivedAd event received");
    }

    public void HandleFailedToReceiveAd(string message)
    {
        print("HandleFailedToReceiveAd event received with message:");
        print(message);
    }

    public void HandleShowingOverlay()
    {
        print("HandleShowingOverlay event received");
    }

    public void HandleDismissedOverlay()
    {
        print("HandleDismissedOverlay event received");
    }

    public void HandleLeavingApplication()
    {
        print("HandleLeavingApplication event received");
    }
}
#endif
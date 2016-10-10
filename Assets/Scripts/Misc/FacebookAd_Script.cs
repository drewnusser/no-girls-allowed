using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using AudienceNetwork;

public class FacebookAd_Script : MonoBehaviour {

	private AdView adView;

	// Use this for initialization
	void Awake () {
		AdSettings.AddTestDevice ("99b7debfca3e854a16042bc7750a933d");
		AdSettings.AddTestDevice ("c3dee76fa3500f353cabb55b6ada1d7b");
		AdSettings.AddTestDevice ("780c5dab8098852ff8d01e5a29d71beb");
		AdSettings.AddTestDevice ("c4aaf5059fabe5c8f1e2f29cc5f55633");
		AdSettings.AddTestDevice ("e79ce72e45eaae1050ae45d28534a66f");

		if(PlayerPrefs.GetInt("unlockedPremium") != 1){
			AdView adView = new AdView("690489157640684_1192409317448663", AdSize.BANNER_HEIGHT_50);
			this.adView = adView;this.adView = adView;
			this.adView.Register (this.gameObject);

			// Set delegates to get notified on changes or when the user interacts with the ad.
			this.adView.AdViewDidLoad = (delegate() {
				Debug.Log("Ad view loaded.");
				this.adView.Show ((AudienceNetwork.Utility.AdUtility.width() / 2) - 140, 0, 280, 50);
			});
			adView.AdViewDidFailWithError = (delegate(string error) {
				Debug.Log("Ad view failed to load with error: " + error);
			});
			adView.AdViewWillLogImpression = (delegate() {
				Debug.Log("Ad view logged impression.");
			});
			adView.AdViewDidClick = (delegate() {
				Debug.Log("Ad view clicked.");
			});

			// Initiate a request to load an ad.
			adView.LoadAd ();
		}
	}

	void OnDestroy () {
		// Dispose of banner ad when the scene is destroyed
		if (this.adView) {
			this.adView.Dispose ();
		}
		Debug.Log("AdViewTest was destroyed!");
	}
}
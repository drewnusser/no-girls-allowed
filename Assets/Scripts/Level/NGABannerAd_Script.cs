using UnityEngine;
using System.Collections;
using GoogleMobileAds.Api;

public class NGABannerAd_Script : MonoBehaviour {
    BannerView bannerView;
    public static NGABannerAd_Script instance;

	// Use this for initialization
	void Start () {
        if (PlayerPrefs.GetInt("unlockedPremium") == 0)
        {
            // Create a 320x50 banner at the top of the screen.
            bannerView = new BannerView("ca-app-pub-5120877277499010/5072872917", AdSize.Banner, AdPosition.Top);
            // Create an empty ad request.
            AdRequest request = new AdRequest.Builder().Build();
            // Load the banner with the request.
            bannerView.LoadAd(request);
        }
        else {
            Destroy(gameObject);
        }
	}

    void Awake()
    {
        if (instance)
            DestroyImmediate(gameObject);
        else
        {
            DontDestroyOnLoad(gameObject);
            instance = this;
        }
    }

    void OnLevelWasLoaded(int level)
    {
        if (level != 2)
        {
            Debug.Log("Level: " + level + ", so ad should be gone.");
            bannerView.Destroy();
            Destroy(gameObject);
        }
        else
        {
            Debug.Log("Level: " + level + ".");
        }
    }
	
	// Update is called once per frame
	void Update () {
	
	}
}

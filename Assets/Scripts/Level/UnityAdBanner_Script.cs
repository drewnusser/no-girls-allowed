using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Advertisements;

public class UnityAdBanner_Script : MonoBehaviour, IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
{
    string _gameId;
    public string _adUnitId = "TopBanner";
    [SerializeField] string _androidGameId;
    [SerializeField] string _iosGameId;
    [SerializeField] bool _testMode = true;

    void Awake () {
        if(Application.platform == RuntimePlatform.Android){
            _gameId = "17461";
        }else{
            _gameId = "2273289";
        }
        Advertisement.Banner.SetPosition (BannerPosition.TOP_CENTER);
        Advertisement.Initialize (_gameId, _testMode);        
    }
    public void LoadAd()
    {
        Debug.Log("Loading Ad: " + _adUnitId);
        Advertisement.Load(_adUnitId, this);
    }

    public void ShowAd()
    {
        // The ad is shown in the OnUnityAdsLoaded callback
        Advertisement.Show(_adUnitId, this);
    }
    public void OnInitializationComplete()
    {
        Debug.Log("Initialization complete. Loading Ad.");
        LoadAd();
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.Log($"Initialization Failed: {error.ToString()} - {message}");
    }

    public void OnUnityAdsAdLoaded(string adUnitId)
    {
        Debug.Log("Ad Loaded: " + adUnitId);
        // Now you can call ShowAd() or set a flag here
        ShowAd(); 
    }
    public void OnUnityAdsFailedToLoad(string adUnitId, UnityAdsLoadError error, string message)
    {
        Debug.Log($"Error loading Ad Unit {adUnitId}: {error.ToString()} - {message}");
    }

    public void OnUnityAdsShowFailure(string adUnitId, UnityAdsShowError error, string message)
    {
        Debug.Log($"Error showing Ad Unit {adUnitId}: {error.ToString()} - {message}");
    }

    public void OnUnityAdsShowStart(string adUnitId) { }
    public void OnUnityAdsShowClick(string adUnitId) { }
    public void OnUnityAdsShowComplete(string adUnitId, UnityAdsShowCompletionState showCompletionState) { }

    public void HideBanner(){
        Advertisement.Banner.Hide();
    }
}

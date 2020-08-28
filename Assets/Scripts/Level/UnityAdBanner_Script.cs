using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Advertisements;

public class UnityAdBanner_Script : MonoBehaviour
{
    string gameId;
    public string placementId = "TopBanner";
    bool testMode = true;

    void Start () {
        if(Application.platform == RuntimePlatform.Android){
            gameId = "17461";
        }else{
            gameId = "2273289";
        }
        Advertisement.Banner.SetPosition (BannerPosition.TOP_CENTER);
        Advertisement.Initialize (gameId, testMode);        
    }

    IEnumerator ShowBannerWhenReady () {
        while (!Advertisement.IsReady (placementId)) {
            yield return new WaitForSeconds (0.5f);
        }
        Advertisement.Banner.Show (placementId);
    }
    public void HideBanner(){
        Advertisement.Banner.Hide();
    }
    void OnSceneLoaded(Scene scene, LoadSceneMode mode){
        if(scene.name != "Main"){
            HideBanner();
        }else{
            if(PlayerPrefs.GetInt("unlockedPremium") == 0){
                StartCoroutine (ShowBannerWhenReady ());
            }
        }
    }
    void OnEnable () {
		SceneManager.sceneLoaded += OnSceneLoaded;
    }

	void OnDisable(){
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}
}

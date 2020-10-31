using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RestorePurchasesButton_Script : MonoBehaviour
{
    InAppPurchasesScene_Script iapScript;
    // Start is called before the first frame update
    
	void OnEnable () {
		SceneManager.sceneLoaded += OnSceneLoaded;
    }

	void OnDisable(){
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}
	// Use this for initialization
	void OnSceneLoaded (Scene scene, LoadSceneMode mode) {
        if (Application.platform != RuntimePlatform.IPhonePlayer && 
			Application.platform != RuntimePlatform.OSXPlayer && 
            Application.platform != RuntimePlatform.tvOS)
		{
            Destroy(gameObject);
        }
        iapScript = GameObject.Find("IAPObject").GetComponent<InAppPurchasesScene_Script>();
    }

    // Update is called once per frame
    public void RestorePurchases()
    {
        iapScript.RestorePurchases();
    }
}

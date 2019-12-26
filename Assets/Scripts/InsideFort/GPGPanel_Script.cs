using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GPGPanel_Script : MonoBehaviour
{	
    public Sprite gpgLogin;
	public Sprite gpgLogout;
	public Sprite gpgPostBlue;
	public Sprite gpgPostGrey;
	public bool checkingLogin;
	GPGHandler_Script gpgScript;
    // Start is called before the first frame update

    void OnEnable(){
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	void OnDisable(){
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}
    void OnSceneLoaded (Scene scene, LoadSceneMode mode) {
		if(GameObject.Find("GPGHandler") != null){
			gpgScript = GameObject.Find("GPGHandler").GetComponent<GPGHandler_Script>();
		}
		UpdatePanel();
	}

	void StartCheckingLogin(){
		InvokeRepeating("UpdatePanel", 1.0f, 2.0f);
	}

	public void HandleClick(){
        gpgScript.TryLogin();

		StartCheckingLogin();
	}

    public void UpdatePanel(){
		// if(FB.IsLoggedIn){
		// 	if(SceneManager.GetActiveScene().name == "Main"){
		// 		transform.Find("GPGText").GetComponent<Text>().text = "Let your friends know. Go ahead - brag about it.";
		// 		if(!fbScript.fbPosted){
		// 			transform.Find("GPGButton").GetComponent<Image>().sprite = fbPostBlue;
		// 		}else{
		// 			transform.Find("GPGButton").GetComponent<Image>().sprite = fbPostGrey;
		// 		}
		// 	}else{
		// 		transform.Find("GPGText").GetComponent<Text>().text = "Sign out of Google Play Games.";
		// 		transform.Find("GPGButton").GetComponent<Image>().sprite = gpgLogout;
		// 	}
		// }else{
		// 	transform.Find("GPGText").GetComponent<Text>().text = "Sign in to Google Play Games.";
		// 	transform.Find("GPGButton").GetComponent<Image>().sprite = gpgLogin;
		// }
	}
}

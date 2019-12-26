using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Facebook.Unity;
using UnityEngine.SceneManagement;

public class FacebookPanel_Script : MonoBehaviour {
	public Sprite fbLogin;
	public Sprite fbLogout;
	public Sprite fbPostBlue;
	public Sprite fbPostGrey;
	public bool checkingLogin;
	InteractiveConsole fbScript;

	// Use this for initialization
	void Start () {
	}


	void OnEnable(){
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	void OnDisable(){
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}
	// Use this for initialization
	void OnSceneLoaded (Scene scene, LoadSceneMode mode) {
		if(GameObject.FindGameObjectWithTag("FacebookConsole") != null){
			fbScript = GameObject.FindGameObjectWithTag("FacebookConsole").GetComponent<InteractiveConsole>();
		}
		UpdatePanel();
	}

	void StartCheckingLogin(){
		InvokeRepeating("UpdatePanel", 1.0f, 2.0f);
	}

	public void HandleClick(){
		if(FB.IsLoggedIn){
			if(SceneManager.GetActiveScene().name == "Main"){
				if(!fbScript.fbPosted){
					fbScript.BragAboutLevel(PlayerPrefs.GetInt("currentlevel").ToString());
				}
			}else{
				fbScript.CallFBLogout();
			}
		}else{
			fbScript.CallFBLogin();
		}
		StartCheckingLogin();
	}

	public void UpdatePanel(){
		if(FB.IsLoggedIn){
			if(SceneManager.GetActiveScene().name == "Main"){
				gameObject.transform.Find("FacebookText").GetComponent<Text>().text = "Let your friends know. Go ahead - brag about it.";
				if(!fbScript.fbPosted){
					gameObject.transform.Find("FacebookButton").GetComponent<Image>().sprite = fbPostBlue;
				}else{
					gameObject.transform.Find("FacebookButton").GetComponent<Image>().sprite = fbPostGrey;
				}
			}else{
				gameObject.transform.Find("FacebookText").GetComponent<Text>().text = "Sign out of Facebook.";
				gameObject.transform.Find("FacebookButton").GetComponent<Image>().sprite = fbLogout;
			}
		}else{
			transform.Find("FacebookText").gameObject.GetComponent<Text>().text = "Sign in to Facebook.";
			gameObject.transform.Find("FacebookButton").GetComponent<Image>().sprite = fbLogin;
		}
	}
}

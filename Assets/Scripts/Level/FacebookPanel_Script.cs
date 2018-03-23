using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Facebook.Unity;
using UnityEngine.SceneManagement;

public class FacebookPanel_Script : MonoBehaviour {
	public Sprite fbLogin;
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
	
	// Update is called once per frame
	void Update () {
		
	}

	void StartCheckingLogin(){
		InvokeRepeating("UpdatePanel", 1.0f, 2.0f);
	}

	public void HandleClick(){
		if(FB.IsLoggedIn){
			if(!fbScript.fbPosted){
				fbScript.bonusMoney = (PlayerPrefs.GetInt("currentlevel") * 100);
				fbScript.BragAboutLevel(PlayerPrefs.GetInt("currentlevel").ToString());
			}
		}else{
			fbScript.CallFBLogin();
		}
		StartCheckingLogin();
	}

	public void UpdatePanel(){
		if(FB.IsLoggedIn){
			transform.Find("FacebookText").GetComponent<Text>().text = "Want an easy $" + (PlayerPrefs.GetInt("currentlevel") * 100).ToString() + "? Brag about it.";
			if(!fbScript.fbPosted){
				transform.Find("FacebookButton").GetComponent<Image>().sprite = fbPostBlue;
			}else{
				transform.Find("FacebookButton").GetComponent<Image>().sprite = fbPostGrey;
			}
		}else{
			transform.Find("FacebookText").GetComponent<Text>().text = "Want some easy money? Sign in to Facebook.";
			transform.Find("FacebookButton").GetComponent<Image>().sprite = fbLogin;
		}
	}
}

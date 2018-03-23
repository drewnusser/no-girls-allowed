using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BoyButton_Script : MonoBehaviour {
	float currentRatio;
	public int thisBoy;
	int highestBoy;
	public int requiredPopPoints = 100;
	bool buttonReady = false;
	public Sprite readyImage;
	public Sprite waitImage;
	MainHandler_Script mainHandler;
	public GameObject boy;
	GameObject newBoy;
	public AudioClip audioClick;
	PopBar_Script popBarScript;
	GameObject reqPopBar;
	bool setGameObjects;



	void OnEnable(){
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	void OnDisable(){
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}

	// Use this for initialization
	void OnSceneLoaded (Scene scene, LoadSceneMode mode) {
		if(scene.name == "Main"){
			SetGameObjects();
		}
	}
	
	// Update is called once per frame
	void Update () {
		if(setGameObjects){
			if(!mainHandler.isPaused){
				currentRatio = popBarScript.popPoints/requiredPopPoints;
				if(currentRatio >= 1.0f){
					currentRatio = 1.0f;
				}
				reqPopBar.GetComponent<RectTransform>().sizeDelta = new Vector2(currentRatio * 126, 6f);
				SetButton();
			}
		}
	}
	
	void SetGameObjects(){
		if(!setGameObjects){
			reqPopBar = transform.Find("TimerBG").Find("Image").gameObject;
			popBarScript = GameObject.Find("PopPoints").GetComponent<PopBar_Script>();
			GetComponent<Image>().sprite = waitImage;
			mainHandler = Camera.main.GetComponent<MainHandler_Script>();
			highestBoy = PlayerPrefs.GetInt("highestUnit");
			if(PlayerPrefs.GetInt("currentlevel") == 0){
				highestBoy = 0;
			}
			if(thisBoy > highestBoy){
				gameObject.SetActive(false);
			}
			setGameObjects = true;
		}
	}
	
	public void SetButton(){
		if(currentRatio >= 1.0f){
			buttonReady = true;
			GetComponent<Image>().sprite = readyImage;
			GetComponent<Button>().interactable = true;
		}else{
			buttonReady = false;
			GetComponent<Image>().sprite = waitImage;
			GetComponent<Button>().interactable = false;
		}
	}

	public void SendBoy(){
		if(buttonReady){
			PlayerPrefs.SetInt("CurrentRequiredPopPoints", requiredPopPoints);
			PlayerPrefs.SetString("BoyString", gameObject.name.Replace("Button", ""));
			if(!mainHandler.isPaused && !mainHandler.won && !mainHandler.lost && !mainHandler.sentTutorialBoy){
				GetComponent<AudioSource>().PlayOneShot(audioClick);
				popBarScript.popPoints -= requiredPopPoints;
			}
		}
	}
}

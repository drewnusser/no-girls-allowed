using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SoundIcon_Script : MonoBehaviour {
	int muted;
	Image imageComponent;
	public Sprite soundIcon;
	public Sprite muteIcon;
	// Use this for initialization
	void Start () {
		imageComponent = GetComponent<Image>();
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	void Awake(){
		//transform.parent.GetComponent<Canvas>().worldCamera = Camera.main;
		imageComponent = GetComponent<Image>();
		muted = PlayerPrefs.GetInt("muted");
		if(muted == 1){
			AudioListener.volume = 0.0f;
			Mute();
		}
	}

	void OnEnable(){
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	void OnDisable(){
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}
	// Use this for initialization
	void OnSceneLoaded (Scene scene, LoadSceneMode mode) {
		if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "SplashScreen"){
			transform.parent.transform.localRotation = new Quaternion(0, 180f, 0, 0);
		}
	}

	void OnPointerDown(){
		if(muted == 1){
			UnMute();
		}
		else{
			Mute();
		}
	}


	void OnMouseDown(){
		Debug.Log("click mute");
		if(muted == 1){
			UnMute();
		}
		else{
			Mute();
		}
	}

	public void MuteUnMute(){
		if(muted == 1){
			UnMute();
		}
		else{
			Mute();
		}
		
	}

	void Mute(){
		imageComponent.sprite = muteIcon;
		AudioListener.volume = 0.0f;
		muted = 1;
		PlayerPrefs.SetInt("muted", 1);
	}

	void UnMute(){
		imageComponent.sprite = soundIcon;
		AudioListener.volume = 10.0f;
		muted = 0;
		PlayerPrefs.SetInt("muted", 0);
	}

}

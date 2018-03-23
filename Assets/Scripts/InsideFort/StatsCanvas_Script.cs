using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StatsCanvas_Script : MonoBehaviour {
	GameObject moneyObject;
	GameObject popBar;
	GameObject healthBar;
	GameObject time;
	int popPointsLevel;
	int startingFortHealth;
	int fortHealth;
	bool setGameObjects = false;


	void Awake () {
		if(SceneManager.GetActiveScene().name == "MainScreen" || SceneManager.GetActiveScene().name == "SplashScreen"){
			GetComponent<Canvas>().enabled = false;
		}else{
			GetComponent<Canvas>().enabled = true;
		}
		if(!setGameObjects){
			SetGameObjects();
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
		if(SceneManager.GetActiveScene().name == "MainScreen" || SceneManager.GetActiveScene().name == "SplashScreen"){
			GetComponent<Canvas>().enabled = false;
		}else{
			GetComponent<Canvas>().enabled = true;
		}
		if(!setGameObjects){
			SetGameObjects();
		}
		if(SceneManager.GetActiveScene().name == "Main"){
			time.GetComponent<Text>().enabled = true;
			healthBar.GetComponent<Image>().enabled = true;
			healthBar.transform.Find("Health").GetComponent<Image>().enabled = true;
			popBar.GetComponent<Image>().enabled = true;
			popBar.transform.Find("PopPoints").GetComponent<Image>().enabled = true;
			startingFortHealth = PlayerPrefs.GetInt("MaxHealth");
			fortHealth = startingFortHealth;

		}else{
			time.GetComponent<Text>().enabled = false;
			healthBar.GetComponent<Image>().enabled = false;
			healthBar.transform.Find("Health").GetComponent<Image>().enabled = false;
			popBar.GetComponent<Image>().enabled = false;
			popBar.transform.Find("PopPoints").GetComponent<Image>().enabled = false;
		}
	}

	void SetGameObjects(){
		transform.Find("Username").gameObject.GetComponent<Text>().text = PlayerPrefs.GetString("username");
		moneyObject = transform.Find("Money").gameObject;
		popBar = transform.Find("PopBar").gameObject;
		healthBar = transform.Find("HealthBar").gameObject;
		time = transform.Find("Time").gameObject;
		popPointsLevel = PlayerPrefs.GetInt("popPointsLevel");
		setGameObjects = true;
	}
	
	// Update is called once per frame
	void Update () {
		moneyObject.GetComponent<Text>().text = "$" + PlayerPrefs.GetInt("money");
	}
}

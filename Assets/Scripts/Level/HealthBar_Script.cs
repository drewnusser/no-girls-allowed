using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HealthBar_Script : MonoBehaviour {
	public float health;
	public float startHealth;
	bool inLevel;

	void OnEnable(){
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	void OnDisable(){
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}
	// Use this for initialization
	void OnSceneLoaded (Scene scene, LoadSceneMode mode) {
		if(SceneManager.GetActiveScene().name == "Main"){
			inLevel = true;
			startHealth = PlayerPrefs.GetInt("MaxHealth");
			health = startHealth;
			PlayerPrefs.SetInt("FortHealth", PlayerPrefs.GetInt("MaxHealth"));
			GetComponent<RectTransform>().sizeDelta = new Vector2(health / 4f, 16f);
			transform.parent.GetComponent<RectTransform>().sizeDelta = new Vector2((startHealth / 4f) + 4f, 20f);
		}
	}
	
	// Update is called once per frame
	void Update () {
		health = PlayerPrefs.GetInt("FortHealth");
		if(health/startHealth > 0.67f){
			GetComponent<Image>().color = Color.green;
		}
		else if (health/startHealth > 0.33f){
			GetComponent<Image>().color = Color.yellow;
		}
		else{
			GetComponent<Image>().color = Color.red;
		}
		transform.parent.GetComponent<RectTransform>().sizeDelta = new Vector2((startHealth / 4f) + 4f, 20f);
		GetComponent<RectTransform>().sizeDelta = new Vector2(health / 4f, 16f);
	}
}

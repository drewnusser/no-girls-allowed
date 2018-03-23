using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PopBar_Script : MonoBehaviour {
	Card_Script popCardScript;
	public float popPoints;
	int popPointsLevel;
	float maxPopPoints;
	float nextPointTime;
	bool inLevel;
	MainHandler_Script mainHandler;


	void OnEnable(){
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	void OnDisable(){
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}
	// Use this for initialization
	void OnSceneLoaded (Scene scene, LoadSceneMode mode) {
		if(SceneManager.GetActiveScene().name == "Main"){
			mainHandler = Camera.main.GetComponent<MainHandler_Script>();
			popPoints = 0f;
			inLevel = true;
			popCardScript = GameObject.Find("PopCard").GetComponent<Card_Script>();
			popPointsLevel = PlayerPrefs.GetInt("popPointsLevel");
			if(popPointsLevel == 0){
				maxPopPoints = 500f;
			}
			if(popPointsLevel == 1){
				maxPopPoints = 750f;
			}
			if(popPointsLevel == 2){
				maxPopPoints = 1000f;
			}
			transform.parent.GetComponent<RectTransform>().sizeDelta = new Vector2((maxPopPoints / 4) + 4, 14f);
		}
	}
	
	// Update is called once per frame
	void Update () {
		if(inLevel && !mainHandler.isPaused){
			if(Time.time > nextPointTime && popPoints < maxPopPoints){
				if(popCardScript.cardActive){
					popPoints += 2f;
				}
				else{
					popPoints += 1f;
				}
				nextPointTime = Time.time + .1f;
			}
			GetComponent<RectTransform>().sizeDelta = new Vector2(popPoints / 4f, 10f);
		}
	}
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TimeCard_Script : MonoBehaviour {
	Camera_ScriptCS cameraScript;
	// Use this for initialization
	void Start () {
		cameraScript = Camera.main.GetComponent<Camera_ScriptCS>();
		UpdateTimedOutPanel();
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	public void UpdateTimedOutPanel(){
		GameObject.Find("NumTimeCards").GetComponent<Text>().text = "x" + PlayerPrefs.GetInt("TimeCard");
		if(PlayerPrefs.GetInt("TimeCard") > 0){
			GameObject.Find("TimedOutHeader").GetComponent<Text>().text = "You ran out of time...\nUse a time card?";
			GameObject.Find("TimeCardButton").GetComponent<RectTransform>().localScale = new Vector3(1f,1f,1f);
			GameObject.Find("MoreTimeCardsButton").GetComponent<RectTransform>().localScale = new Vector3(0,0,0);
		}
		else{
			GameObject.Find("TimedOutHeader").GetComponent<Text>().text = "You're out of time cards\nBuy more?";
			GameObject.Find("TimeCardButton").GetComponent<RectTransform>().localScale = new Vector3(0,0,0);
			GameObject.Find("MoreTimeCardsButton").GetComponent<RectTransform>().localScale = new Vector3(1f,1f,1f);
		}
	}

	public void LoadIAP(){
		SceneManager.LoadScene("IAP");
	}

	public void UseTimeCard(){
		PlayerPrefs.SetInt("TimeCard", PlayerPrefs.GetInt("TimeCard") - 1);
		GameObject.Find("TimeCard").transform.Find("Text").GetComponent<Text>().text = "x" + PlayerPrefs.GetInt("TimeCard");
		cameraScript.minutes += 2;
	}

	public void PauseGame(){
		if(cameraScript.timedOut){
			cameraScript.PauseGame();
		}
	}
	public void UnPauseGame(){
		cameraScript.UnPauseGame();
	}
}

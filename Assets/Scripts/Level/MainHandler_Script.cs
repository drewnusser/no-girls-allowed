using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainHandler_Script : MonoBehaviour {
	public AudioClip audioBuzzer;
	public bool isPaused;
	float savedTimeScale;
	Card_Script cardScript;
	public int popPoints;
	public bool sentTutorialBoy;
	public bool won;
	public bool lost;
	public AudioClip audioPopUp;
	public AudioClip audioCrash1;
	public AudioClip audioBoysFalling1;
	public AudioClip audioCrash2;
	public AudioClip audioBoysFalling2;
	public AudioClip audioWahOh;
	public AudioClip audioTruce;

	// Use this for initialization
	void Start () {
		GameObject.Find("PauseBG").GetComponent<Image>().enabled = false;
	}
	
	// Update is called once per frame
	void Update () {
		
	}


	void OnApplicationFocus(bool focusStatus) {
		if(focusStatus == false){
			//PauseGame();
		}
	}

	void PauseGame() {
		isPaused = true;
		savedTimeScale = Time.timeScale;
		Time.timeScale = 0;
	}

	void UnPauseGame() {
		//Debug.Log("Unpause");
		//GameObject.Find("PausePanel").GetComponent<Animator>().SetTrigger("SlideOut");
		isPaused = false;
		Time.timeScale = 1;
	}

}

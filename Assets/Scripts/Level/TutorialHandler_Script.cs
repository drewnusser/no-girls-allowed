using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorialHandler_Script : MonoBehaviour {
	float savedTimeScale;
	// Use this for initialization
	void Start () {
		if(PlayerPrefs.GetInt("currentlevel") != 0){
			GameObject.Find("TutorialTappy").SetActive(false);
			GameObject.Find("TutorialRotate").SetActive(false);
			GameObject.Find("ArrowHolderHouse").SetActive(false);
			GameObject.Find("ArrowHolderBoy").SetActive(false);
			GameObject.Find("ArrowHolderWeapon").SetActive(false);
			GameObject.Find("ArrowHolderTarget").SetActive(false);
			gameObject.SetActive(false);
		}
	}
	
	// Update is called once per frame
	void Update () {
	}

	void ReturnIdle(){
		GetComponent<Animator>().SetTrigger("Idle");
	}

	void PauseGame() {
		GameObject.Find("PauseBG").GetComponent<Image>().enabled = true;
		savedTimeScale = Time.timeScale;
		Time.timeScale = 0;
	}
}

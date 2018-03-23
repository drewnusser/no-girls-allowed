using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PausePanel_Script : MonoBehaviour {
	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	public void UnPauseGame(){
		GameObject.Find("PausePanel").GetComponent<Animator>().SetTrigger("SlideOut");
		GameObject.Find("PauseBG").GetComponent<Image>().enabled = false;
		Time.timeScale = 1f;
	}

	public void PauseGame(){
		GameObject.Find("PauseBG").GetComponent<Image>().enabled = true;
		Time.timeScale = 0f;
	}
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseButton_Script : MonoBehaviour {
	// Use this for initialization
	void Start () {
		// hide pause button if it's the tutorial
		if(Camera.main.GetComponent<Camera_ScriptCS>().currentLevel == 0){
			gameObject.SetActive(false);
		}
	}
	
	// Update is called once per frame
	void Update () {
		
	}


}

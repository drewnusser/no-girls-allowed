using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PausePanel_Script : MonoBehaviour {
	public void UnPauseGame(){
		Camera.main.GetComponent<Camera_ScriptCS>().UnPauseGame();
	}

	public void PauseGame(){
		Camera.main.GetComponent<Camera_ScriptCS>().PauseGame();
	}
}

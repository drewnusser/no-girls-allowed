using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuitButton_Script : MonoBehaviour {

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	public void HandleClick () {
		GetComponent<Animator>().SetTrigger("Click");
	}

	public void QuitGame(){
		Application.Quit();
	}
}

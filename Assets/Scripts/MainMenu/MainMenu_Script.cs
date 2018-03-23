using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenu_Script : MonoBehaviour {

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		if(Input.GetKeyDown(KeyCode.Escape) || Input.GetButtonDown("Cancel")) {
			//Debug.Log(GameObject.Find("AboutPanel").GetComponent<RectTransform>().localPosition.x);
			if(GameObject.Find("AboutPanel").GetComponent<RectTransform>().localPosition.x > -1000){
				GameObject.Find("AboutButton").GetComponent<Animator>().SetTrigger("ReturnIdle");
				GameObject.Find("AboutPanel").GetComponent<Animator>().SetTrigger("SlideOut");
			}
			else{
				Application.Quit();
			}
		}
	}
}

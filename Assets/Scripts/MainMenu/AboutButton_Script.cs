using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AboutButton_Script : MonoBehaviour {

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	public void HandleClick(){
		GetComponent<Animator>().SetTrigger("Click");
	}

	void SlideAboutPanelIn(){
		GameObject.Find("AboutPanel").GetComponent<Animator>().SetTrigger("SlideIn");
	}
}

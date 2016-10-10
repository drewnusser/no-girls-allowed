using UnityEngine;
using System.Collections;

public class Button_Script : MonoBehaviour {
	public Texture thisButton;

	// Use this for initialization
	void Start () {
		SetButtonTexture(thisButton);
	}

	void SetButtonTexture (Texture button) {
		if(button != null){
			GetComponent<Renderer>().material.mainTexture = button;
		}
	}
}

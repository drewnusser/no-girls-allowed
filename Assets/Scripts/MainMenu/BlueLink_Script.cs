using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlueLink_Script : MonoBehaviour {
	public AudioClip audioClick;
	// Update is called once per frame
	public void HandleClick () {
		GetComponent<AudioSource>().PlayOneShot(audioClick);
		Application.OpenURL("http://trickbow.com");
	}
}

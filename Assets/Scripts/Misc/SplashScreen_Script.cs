using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SplashScreen_Script : MonoBehaviour {
	public AudioClip introAudio;
	// Use this for initialization
	void Awake() {
		Application.targetFrameRate = 60;
	}

	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	void StartGame(){		
		UnityEngine.SceneManagement.SceneManager.LoadScene("MainScreen");
	}

	void PlayIntroSound(){
		GetComponent<AudioSource>().PlayOneShot(introAudio);
	}

}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayButton_Script : MonoBehaviour {

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	public void Click(){
		GetComponent<Animator>().SetTrigger("Click");
	}

	void LoadInsideFort(){
		SceneManager.LoadScene("InsideFort");
	}
}

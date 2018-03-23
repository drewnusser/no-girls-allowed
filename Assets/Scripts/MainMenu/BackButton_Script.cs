using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackButton_Script : MonoBehaviour {

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	public void HandleClick () {
		if(SceneManager.GetActiveScene().name == "MainScreen"){
			GameObject.Find("AboutPanel").GetComponent<Animator>().SetTrigger("SlideOut");
			GameObject.Find("AboutButton").GetComponent<Animator>().SetTrigger("ReturnIdle");
		}
		if(SceneManager.GetActiveScene().name == "LemonadeStand" || SceneManager.GetActiveScene().name == "LeaderBoard"){
			SceneManager.LoadScene("InsideFort");
		}
		if(SceneManager.GetActiveScene().name == "InsideFort"){
			SceneManager.LoadScene("MainScreen");
		}
		if(SceneManager.GetActiveScene().name == "IAP"){
			SceneManager.LoadScene("LemonadeStand");
		}
	}
}

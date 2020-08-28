using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GPGPanel_Script : MonoBehaviour
{	
    public Sprite gpgLogin;
	public Sprite gpgLogout;
	public Sprite gpgPostBlue;
	public Sprite gpgPostGrey;
	public bool checkingLogin;
	GPGHandler_Script gpgScript;
    // Start is called before the first frame update

    void OnEnable(){
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	void OnDisable(){
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}
    void OnSceneLoaded (Scene scene, LoadSceneMode mode) {
		if(GameObject.Find("GPGHandler") != null){
			gpgScript = GameObject.Find("GPGHandler").GetComponent<GPGHandler_Script>();
		}
	}
}

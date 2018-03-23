using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class Snow_Script : MonoBehaviour {

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void OnEnable(){
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	void OnDisable(){
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}
	// Use this for initialization
	void OnSceneLoaded (Scene scene, LoadSceneMode mode) {
        DontDestroyOnLoad(gameObject);
    }
}

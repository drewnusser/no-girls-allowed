using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicHolder_Script : MonoBehaviour
{
    bool isPlaying = false;
    void Start(){
        if(GameObject.FindGameObjectsWithTag("MusicHolder").Length > 1){
            Destroy(gameObject);
        }
    }
    // Update is called once per frame
	void OnSceneLoaded (Scene scene, LoadSceneMode mode) {
		if(scene.name == "Main"){
			GetComponent<AudioSource>().Stop();
            isPlaying = false;
		}
        else{
            if(!isPlaying){
                GetComponent<AudioSource>().Play();
                isPlaying = true;
            }
        }
	}
    void OnEnable(){
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	void OnDisable(){
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}
}

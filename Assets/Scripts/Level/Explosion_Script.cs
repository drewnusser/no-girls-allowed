using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion_Script : MonoBehaviour
{
    int i;
    public AudioClip audioExplosion;
    Girl_Script girlScript;
    Camera_ScriptCS cameraScript;
    // Start is called before the first frame update
    void Start()
    {        
        cameraScript = Camera.main.GetComponent<Camera_ScriptCS>();
        GetComponent<AudioSource>().PlayOneShot(audioExplosion);
    }

    // Update is called once per frame
    void Update()
    {
        if(!cameraScript.isPaused){
		if(i < 20){
            transform.localScale = new Vector3(transform.localScale.x + .1f, transform.localScale.y + .1f, transform.localScale.z);
			i++;
		}
		else{
			Destroy(gameObject);
		}
	}
    }
}

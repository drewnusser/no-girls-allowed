using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TickTock_Script : MonoBehaviour
{
    Camera_ScriptCS cameraScript;
    // Start is called before the first frame update
    void Start()
    {
        cameraScript = Camera.main.GetComponent<Camera_ScriptCS>();
    }

    // Update is called once per frame
    void Update()
    {
        if(cameraScript.minutes == 0 && cameraScript.seconds <= 10 && !cameraScript.isPaused){
            if(!GetComponent<AudioSource>().isPlaying){
                GetComponent<AudioSource>().Play();
            }
        }
        if(cameraScript.isPaused || cameraScript.minutes > 0 || cameraScript.seconds > 10){
            if(GetComponent<AudioSource>().isPlaying){
                GetComponent<AudioSource>().Stop();
            }
        }
    }
}

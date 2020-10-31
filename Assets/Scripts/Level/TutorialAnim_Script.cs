using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialAnim_Script : MonoBehaviour
{
    [SerializeField] GameObject doubleClicker;
    DoubleClicker_Script doubleClickerScript;
    float animationSpeed = .04f;
    float nextFrameTime;
    float yFrameOffset;
    float xFrameOffset;
    int i;
    float[] xFrameOffsetArray = new float[]{0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f};
    float[] yFrameOffsetArray = new float[]{0.75f,0.75f,0.75f,0.75f,0.5f,0.5f,0.5f,0.5f,0.25f,0.25f,0.25f,0.25f,0.0f,0.0f,0.0f,0.0f};
    Camera mainCamera;
    Camera_ScriptCS cameraScript;
    // Start is called before the first frame update
    void Start()
    {
        mainCamera = Camera.main;
	    cameraScript = mainCamera.GetComponent<Camera_ScriptCS>();
        doubleClickerScript = doubleClicker.GetComponent<DoubleClicker_Script>();
        Debug.Log(gameObject.name);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = mainCamera.transform.position;
        if(i <= 15 && Time.time > nextFrameTime){
            xFrameOffset = xFrameOffsetArray[i];
            yFrameOffset = yFrameOffsetArray[i];
            i++;
            if(i >= 15){
                i = 0;
            }
            nextFrameTime = Time.time + animationSpeed;
            GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
        }
        if(doubleClickerScript.dblClkZoomOut == true){
            gameObject.SetActive(false);
        }
    }
}

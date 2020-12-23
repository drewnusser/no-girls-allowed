using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DoubleClicker_Script : MonoBehaviour
{
    Camera_ScriptCS cameraScript;
    int currentLevel;
	public bool dblClkZoomIn;
	public bool dblClkZoomOut;
	float dblClkStart;
    int tap;
    float interval = 0.3f;
    float zoomPosition;

    // Start is called before the first frame update
    void Start()
    {
        cameraScript = Camera.main.GetComponent<Camera_ScriptCS>();
        currentLevel = cameraScript.currentLevel;
    }

    public void OnClick(){

        //double tap/click to zoom
        if(cameraScript.currentLevel != 0 || cameraScript.tutorialSequence > 3){
            if((Time.time - dblClkStart) < interval){
                if(Input.mousePosition.x/Screen.width < 0.3f){
                    zoomPosition = 8f;
                }
                else if(Input.mousePosition.x/Screen.width > 0.55f){
                    zoomPosition = -8f;
                }else{
                    zoomPosition = 0;
                }
                
                OnDoubleClick();
                dblClkStart = -1;
            }else{
                dblClkStart = Time.time;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {		
        if(Camera.main.orthographicSize > 16.8f){
            Camera.main.orthographicSize = 16.8f;
            dblClkZoomOut = false;
        }
        if(Camera.main.orthographicSize < 7.2f){
            if(!cameraScript.won){
                Camera.main.orthographicSize = 7.2f;
            }
            dblClkZoomIn = false;
            if(!cameraScript.won && !cameraScript.lost){
                Camera.main.transform.position = new Vector3 (zoomPosition, 0f, transform.position.z);
            }
        }
    }

	void OnDoubleClick(){
		if(cameraScript.currentLevel != 0 || cameraScript.tutorialSequence == 5 || cameraScript.tutorialFinished){
			if(Camera.main.orthographicSize == 16.8f){
				dblClkZoomIn = true;
			}
			if(Camera.main.orthographicSize == 7.2f){
				dblClkZoomOut = true;
				if(cameraScript.currentLevel == 0){
					cameraScript.ContinueTutorial();
				}
			}
		}
	}
}

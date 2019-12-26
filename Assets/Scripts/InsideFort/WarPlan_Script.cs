using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WarPlan_Script : MonoBehaviour
{
float nextFrameTime;
float nextLoopTime;
float yFrameOffset;
float xFrameOffset;
int i;
bool animating;
public bool zoomingIn;
public bool zoomingOut;
public bool zoomedIn;
InsideFort_Script insideFortScript;
public GameObject[] levelNumberArray;
int index;
InteractiveConsole FBScript;
int highLevel;
float zoomSize = 0.4f;

Texture backButtonTex;
public GameObject higherLevelButton;
public GameObject lowerLevelButton;
public GameObject selectedLevelButton;
    // Start is called before the first frame update
    void Start()
    {        
        if(GameObject.FindGameObjectWithTag("FacebookConsole") != null){
            FBScript = GameObject.FindGameObjectWithTag("FacebookConsole").GetComponent<InteractiveConsole>();
        }
        insideFortScript = Camera.main.GetComponent<InsideFort_Script>();
        levelNumberArray = GameObject.FindGameObjectsWithTag("LevelNumber");
        for(index = 0; index < levelNumberArray.Length; index++){
            levelNumberArray[index].GetComponent<TextMesh>().GetComponent<Renderer>().material.color = Color.black;
            levelNumberArray[index].transform.parent.gameObject.SetActive(false);
            /*if(parseInt(levelNumberArray[index].GetComponent(TextMesh).text) <= insideFortScript.maxLevel){
                levelNumberArray[index].transform.parent.gameObject.SetActive(true);
                if(parseInt(levelNumberArray[index].GetComponent(TextMesh).text) == insideFortScript.maxLevel){
                    levelNumberArray[index].transform.parent.gameObject.GetComponent<LevelHolder_Script>().Select();
                    selectedLevelButton = levelNumberArray[index].transform.parent.gameObject;
                    higherLevelButton = levelNumberArray[index + 1].transform.parent.gameObject;
                    lowerLevelButton = levelNumberArray[index - 1].transform.parent.gameObject;
                }
            }*/
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
	

    }

    public void StopWaving(){
        GetComponent<Animator>().SetBool("Waving", false);
    }

    public void StartWaving(){
        GetComponent<Animator>().SetBool("Waving", true);
    }

    public void ShowLevels(){
        for(index = 0; index < levelNumberArray.Length; index++){
            if(int.Parse(levelNumberArray[index].GetComponent<TextMesh>().text) <= insideFortScript.maxLevel){
                levelNumberArray[index].GetComponent<Text>().text = levelNumberArray[index].GetComponent<TextMesh>().text;
                levelNumberArray[index].transform.parent.gameObject.SetActive(true);
                Debug.Log(index + " " + insideFortScript.maxLevel);
            }
        }
    }

    public void HandleClick(){
        GetComponent<Animator>().SetTrigger("ZoomIn");
        if(FBScript != null){
            if(FBScript.fbActive == false /* && gpgScript.gpgActive == false*/){
                if(insideFortScript.overlayActive == false){
                    if(zoomedIn == false){
                        Camera.main.GetComponent<Animator>().SetTrigger("ZoomToWarplan");
                    }
                }
            }
        }
    }
}

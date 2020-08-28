using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class WarPlan_Script : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
int i;
bool animating;
public bool zoomedIn;
float lastPos;
float currentPos;
InsideFort_Script insideFortScript;
public GameObject[] levelNumberArray;
int maxLevel;
Texture backButtonTex;
public GameObject higherLevelButton;
public GameObject lowerLevelButton;
public GameObject selectedLevelButton;
private bool dragging;
bool touched = false;
float pivotY = 0.5f;
float lastPivotY = 0.5f;
    // Start is called before the first frame update
    void Start()
    {
        maxLevel = PlayerPrefs.GetInt("level");
        insideFortScript = Camera.main.GetComponent<InsideFort_Script>();
        levelNumberArray = GameObject.FindGameObjectsWithTag("LevelHolder");
        foreach(GameObject obj in levelNumberArray){
            int levelNumber = int.Parse(obj.GetComponentInChildren<TextMesh>().text);
            if(levelNumber > PlayerPrefs.GetInt("level")){
                obj.SetActive(false);
            }
        }
        HideLevels();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(zoomedIn){
            if(dragging){
                currentPos = Input.mousePosition.y;
                float yMovement = (lastPos - currentPos)/1000;
                if(Application.platform == RuntimePlatform.Android){
                    yMovement = (lastPos - currentPos)/3000;
                }
                GetComponent<RectTransform>().pivot = new Vector2(0.5f, lastPivotY + yMovement);
                //GetComponent<RectTransform>().position = new Vector3(-284f, -100f, 0.05f);
            }else{
                if(!touched){
                    GetComponent<RectTransform>().pivot = Vector2.Lerp(GetComponent<RectTransform>().pivot, new Vector2(0.5f, pivotY), Time.deltaTime * 5f);
                }
            }
        }
    }

    public void ShowLevels(){
        foreach(GameObject obj in levelNumberArray){
            int levelNumber = int.Parse(obj.GetComponentInChildren<TextMesh>().text);
            if(levelNumber <= PlayerPrefs.GetInt("level")){
                obj.GetComponent<Image>().enabled = true;
                obj.GetComponent<Button>().enabled = true;
            }
        }
    }
    public void HideLevels(){
        touched = false;
        foreach(GameObject obj in levelNumberArray){
            obj.GetComponent<Image>().enabled = false;
            obj.GetComponent<Button>().enabled = false;
        }
    }

    public void StopWaving(){
        GetComponent<Animator>().SetBool("Waving", false);
    }

    public void StartWaving(){
        GetComponent<Animator>().SetBool("Waving", true);
    }

    public void HandleClick(){
        if(!zoomedIn){
            GetComponent<Animator>().SetTrigger("ZoomIn");
            if(maxLevel < 30){
                pivotY = 0.35f;
            }
            else if(maxLevel < 70){
                pivotY = 0.5f;
            }
            else{
                pivotY = 0.65f;
            }
            zoomedIn = true;
        }
    }

    public void OnPointerDown(PointerEventData eventData) {
        if(zoomedIn){
            touched = true;
            lastPos = Input.mousePosition.y;
            dragging = true;
        }
    }

    public void OnPointerUp(PointerEventData eventData) {
        if(zoomedIn){
            dragging = false;
            if(GetComponent<RectTransform>().pivot.y > 0.65f){
                GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0.65f);
            }
            if(GetComponent<RectTransform>().pivot.y < 0.35f){
                GetComponent<RectTransform>().pivot = new Vector2(0.5f, 0.35f);
            }
            lastPivotY = GetComponent<RectTransform>().pivot.y;
        }
    }
}

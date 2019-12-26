using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class InsideFort_Script : MonoBehaviour{
    string username;
    public int maxLevel;
    int money;
    int currentLevel;
    GUISkin mySkin;
    public bool hasUsername;
    string nameToEdit;
    Texture pauseOverlayTexture;
    Texture chooseNameTexture;
    Texture doneTexture;
    Texture backTexture;
    Texture yesTexture;
    Texture noTexture;
    bool badUsername;
    public bool overlayActive;
    bool offerTutorial;
    bool slidingLoadScreen;
    float loadY = -1280.0f;
    Sprite loadScreenTexture;
    GUIStyle bigTextStyle;
    WarPlan_Script warPlanScript;
    //SelectableButton_Script buttonScript;

    Texture aButtonTex;
    Texture bButtonTex;

    //Pinch to zoom
    int zoomSpeed = 1;
    float MINSCALE = .4F;
    float MAXSCALE = 1.6F;
    float minPinchSpeed = 1.0F;
    float varianceInDistances = 1.0F;
    float touchDelta = 0.0F;
    Vector2 prevDist = new Vector2(0,0);
    Vector2 curDist = new Vector2(0,0);
    float speedTouch0 = 0.0F;
    float speedTouch1 = 0.0F;
    Vector2 startingDistance = new Vector2(0,0);
    public bool positionSet;
    Vector2 startPosition;

    //Double-Click
    bool dblClkZoomIn;
    bool dblClkZoomOut;
    float dblClkStart;

    Regex rgx;
    GUIStyle usernameGUIStyle;
    GUIStyle nicknameGUIStyle;

    GUIStyle myGUIStyle;

    string loadScreenString;

    bool GUIStuff;
    bool GUIZoomin;
    bool GUIZoomout;

            
    float panSpeed;
    bool pinching;
    bool panning;

    float nicknameY;

    GameObject warPlanButton;
    GameObject facebookButton;
    GameObject leaderboardButton;
    GameObject tutorialButton;
    GameObject shopButton;
    GameObject rateButton;
    GameObject quitButton;
    GameObject[] buttonArray;
    //public SelectableButton_Script[] selectableButtonScripts;

    public GameObject[] levelButtonArray;
                
    Vector2 targetPosition;
    Vector2 deltaPosition;
    Vector2 lastPosition;

    int selectedLevel = 0;
    bool loadingLevel;
    // Start is called before the first frame update
    void Start() {
        username = PlayerPrefs.GetString("username");
        maxLevel = PlayerPrefs.GetInt("level");
        money = PlayerPrefs.GetInt("money");
        
        warPlanScript = GameObject.Find("WarPlan").GetComponent<WarPlan_Script>();
        
        
        SetupClickableButtons();
        StartCoroutine(SetupTextures());
        StartCoroutine(HandleFirstLogin());
        
        
        nameToEdit = username;
        
        //bigTextStyle.fontSize = 50;
        //bigTextStyle.alignment = TextAnchor.UpperCenter;
        //nicknameGUIStyle.fontSize = 80;
        //nicknameGUIStyle.alignment = TextAnchor.UpperCenter;
        
        //usernameGUIStyle.fontSize = 34;

        //Set up stuff for controller
        /*buttonArray = [warPlanButton, facebookButton, leaderboardButton, tutorialButton, shopButton, rateButton, quitButton];
        
        selectableButtonScripts = new SelectableButton_Script[buttonArray.Length];
        for(var ii = 0; ii < buttonArray.Length; ii++){
            var thisScript = buttonArray[ii].GetComponent("SelectableButton_Script");
            selectableButtonScripts[ii] = thisScript;
        }

        if(Input.GetJoystickNames().Length > 0){
            buttonArray[0].GetComponent<SelectableButton_Script>().Select();
        }*/
    }

    // Update is called once per frame
    void Update() {//Pinch to zoom
        if(warPlanScript.zoomedIn == true && warPlanScript.zoomingOut == false){		
            //double tap/click to zoom    
            if(Input.GetMouseButtonUp(0) && dblClkZoomIn == false && dblClkZoomOut == false){
                if((Time.time - dblClkStart) < 0.3f){
                    OnDoubleClick();
                    dblClkStart = -1;
                }else{
                    dblClkStart = Time.time;
                }
            }
            if(Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Stationary && dblClkZoomIn == false && dblClkZoomOut == false){
                if(Input.GetTouch(0).tapCount == 2){
                    if((Time.time - dblClkStart) < 0.3f){
                        OnDoubleClick();
                        dblClkStart = -1;
                    }else{
                        dblClkStart = Time.time;
                    }
                }
            }
            
            if(dblClkZoomIn == true && GetComponent<Camera>().orthographicSize > 0.4f){
                GetComponent<Camera>().orthographicSize -= 0.1f;
            }
            if(GetComponent<Camera>().orthographicSize < 0.4f){
                GetComponent<Camera>().orthographicSize = 0.4f;
                dblClkZoomIn = false;
            }
            if(dblClkZoomOut == true && GetComponent<Camera>().orthographicSize < 1.6f){
                GetComponent<Camera>().orthographicSize += 0.1f;
            }
            if(GetComponent<Camera>().orthographicSize > 1.6f){
                GetComponent<Camera>().orthographicSize = 1.6f;
                dblClkZoomOut = false;
            }
        
            if(Input.touchCount == 0 && !Input.GetMouseButton(0) && !dblClkZoomIn && !dblClkZoomOut){
                panning = false;
                positionSet = false;
                pinching = false;	
                //Snap to positions & sizes
                if(GetComponent<Camera>().orthographicSize > 1.2f){
                    GetComponent<Camera>().orthographicSize = 1.6f;
                    transform.position = new Vector3(2, -1, 4);
                }
                if(GetComponent<Camera>().orthographicSize <= 1.2f && GetComponent<Camera>().orthographicSize > 0.8f){
                    GetComponent<Camera>().orthographicSize = 1.2f;
                    transform.position = new Vector3(2.0f, transform.position.y, transform.position.z);
                    if(transform.position.y < -1.2f){ 
                        transform.position = new Vector3(transform.position.x, -1.2f, transform.position.z);
                    }
                    if(transform.position.y > -0.8f){ 
                        transform.position = new Vector3(transform.position.x, -0.8f, transform.position.z);
                    }
                    transform.position = new Vector3(2.0f, transform.position.y, transform.position.z);
                }
                if(GetComponent<Camera>().orthographicSize <= 0.8f && GetComponent<Camera>().orthographicSize > 0.6f){
                    GetComponent<Camera>().orthographicSize = 0.8f;
                    if(transform.position.y < -1.6f){ 
                        transform.position = new Vector3(transform.position.x, -1.6f, transform.position.z);
                    }
                    if(transform.position.y > -0.4f){ 
                        transform.position = new Vector3(transform.position.x, -0.4f, transform.position.z);
                    }
                        transform.position = new Vector3(2.0f, transform.position.y, transform.position.z);
                }
                if(GetComponent<Camera>().orthographicSize <= 0.6f){
                    GetComponent<Camera>().orthographicSize = 0.4f;
                    if(transform.position.y < -2.0f){ 
                        transform.position = new Vector3(transform.position.x, -2.0f, transform.position.z);
                    }
                    if(transform.position.y > 0.0f){ 
                        transform.position = new Vector3(transform.position.x, 0.0f, transform.position.z);
                    }
                    if(transform.position.x < 1.3f){
                        transform.position = new Vector3(1.3f, transform.position.y, transform.position.z);
                    }
                    if(transform.position.x > 2.7f){
                        transform.position = new Vector3(2.7f, transform.position.y, transform.position.z);
                    }
                }
            }
            
            if(Input.touchCount == 1 || Input.GetMouseButton(0)){
                if(dblClkZoomIn == false && dblClkZoomOut == false){
                if(GetComponent<Camera>().orthographicSize == 1.6f){
                    panSpeed = 0.0f;
                }			
                if(GetComponent<Camera>().orthographicSize == 1.2f){
                    panSpeed = 0.0012f;
                }
                if(GetComponent<Camera>().orthographicSize == 0.8f){
                    panSpeed = 0.0008f;
                }
                if(GetComponent<Camera>().orthographicSize <= 0.6f){
                    panSpeed = 0.0006f;
                }
                    if(Input.touchCount == 1){
                        if(Input.GetTouch(0).phase == TouchPhase.Moved){
                            targetPosition = Input.GetTouch(0).position;
                        }
                    }
                    if(Input.GetMouseButton(0)){
                        targetPosition = Input.mousePosition;
                    }
                    if(!positionSet){
                        startPosition = targetPosition;
                        lastPosition = targetPosition;
                        positionSet = true;
                    }
                    
                    deltaPosition = targetPosition - lastPosition;
                    //Debug.Log("Delta: " + (targetPosition + " - " + lastPosition) + " = " + deltaPosition);
                    lastPosition = new Vector2(targetPosition.x, targetPosition.y);
                    
                    if(startPosition.x - targetPosition.x > 20.0 || startPosition.x - targetPosition.x < -20.0 && panning == false){
                        panning = true;
                    }					
                    
                    if(startPosition.y - targetPosition.y > 20.0 || startPosition.y - targetPosition.y < -20.0 && panning == false){
                        panning = true;
                    }
                                    
                    if(GetComponent<Camera>().orthographicSize == 0.4 && panning){
                        transform.Translate(-deltaPosition.x * panSpeed, -deltaPosition.y * panSpeed, 0);
                    }
                    else if(GetComponent<Camera>().orthographicSize < 1.6){
                        transform.Translate(0, -deltaPosition.y * panSpeed, 0);
                    }

                    
                }
                if(Input.touchCount == 2 && dblClkZoomIn == false && dblClkZoomOut == false){
                    pinching = true;
                    if (Input.touchCount == 2 && Input.GetTouch(0).phase == TouchPhase.Moved && Input.GetTouch(1).phase == TouchPhase.Moved){
                        curDist = Input.GetTouch(0).position - Input.GetTouch(1).position; //current distance between finger touches
                        prevDist = ((Input.GetTouch(0).position - Input.GetTouch(0).deltaPosition) - (Input.GetTouch(1).position - Input.GetTouch(1).deltaPosition)); //difference in previous locations using delta positions
                        touchDelta = curDist.magnitude - prevDist.magnitude;
                        speedTouch0 = Input.GetTouch(0).deltaPosition.magnitude / Input.GetTouch(0).deltaTime;
                        speedTouch1 = Input.GetTouch(1).deltaPosition.magnitude / Input.GetTouch(1).deltaTime;	 
                
                        if ((touchDelta + varianceInDistances <= 1) && (speedTouch0 > minPinchSpeed) && (speedTouch1 > minPinchSpeed)){	
                        GetComponent<Camera>().orthographicSize = Mathf.Clamp(GetComponent<Camera>().orthographicSize + (.03f * zoomSpeed),MINSCALE,MAXSCALE);
                        }
                        if ((touchDelta +varianceInDistances > 1) && (speedTouch0 > minPinchSpeed) && (speedTouch1 > minPinchSpeed)){
                        GetComponent<Camera>().orthographicSize = Mathf.Clamp(GetComponent<Camera>().orthographicSize - (.03f * zoomSpeed),MINSCALE,MAXSCALE);
                        }		 
                    }
                }
            }
        }
    }
        
    void SetupClickableButtons(){
        warPlanButton = GameObject.Find("WarPlan");
        facebookButton = GameObject.Find("FacebookButton");
        leaderboardButton = GameObject.Find("LeaderboardButton");
        tutorialButton = GameObject.Find("TutorialButton");
        shopButton = GameObject.Find("ShopButton");
        rateButton = GameObject.Find("RateButton");
        quitButton = GameObject.Find("QuitButton");
    }

    IEnumerator HandleFirstLogin(){
        if(username == "" || username == null){//First login
            username = "Nickname";
            PlayerPrefs.SetInt ("PowerCard", 1);
            PlayerPrefs.SetInt ("PopCard", 1);
            PlayerPrefs.SetInt ("HealthCard", 1);
            PlayerPrefs.SetInt ("SlowCard", 1);
            PlayerPrefs.SetInt ("SpreadCard", 1);
            PlayerPrefs.SetInt ("TimeCard", 1);
            hasUsername = false;
        }else{
            hasUsername = true;
            overlayActive = false;
        }
        yield return null;
    }

    IEnumerator SetupTextures(){
        doneTexture = Resources.Load("images/InsideFort/Done") as Texture;
        backTexture = Resources.Load("images/InsideFort/Back") as Texture;
        yesTexture = Resources.Load("images/InsideFort/Yes") as Texture;
        noTexture = Resources.Load("images/InsideFort/No") as Texture;
        chooseNameTexture = Resources.Load("images/buttons/BottomBoard") as Texture;
        yield return null;
    }


    // void OnGUI(){
    //     GUI.skin = mySkin;
        
    //     if(hasUsername == false && maxLevel == 0){
    //         rgx = new Regex("[^a-zA-Z0-9 ]");
    //         overlayActive = true;
    //         GUI.DrawTexture(new Rect(0, 0, 1280, 720), pauseOverlayTexture, ScaleMode.ScaleToFit, true, 1.78f);
    //         if(TouchScreenKeyboard.visible){
    //             GUI.DrawTexture(new Rect(100, 0, 1100, 400), chooseNameTexture, ScaleMode.ScaleToFit, true, 3.5f);
    //             GUI.Label(new Rect(510, 80, 280, 20), "Choose a Nickname", bigTextStyle);
    //             nameToEdit = GUI.TextField(new Rect(150, 130, 1000, 120), nameToEdit, 12, nicknameGUIStyle);
    //         }else{
    //             GUI.DrawTexture(new Rect(100, 140, 1100, 400), chooseNameTexture, ScaleMode.ScaleToFit, true, 3.5f);
    //             GUI.Label(new Rect(510, 220, 300, 20), "Choose a Nickname", bigTextStyle);
    //             nameToEdit = GUI.TextField(new Rect(150, 270, 1000, 120), nameToEdit, 12, nicknameGUIStyle);
    //         }
    //         nameToEdit = Regex.Replace(nameToEdit, "[^a-zA-Z0-9 ]", "");
    //         if(badUsername == false){
    //             if(TouchScreenKeyboard.visible){
    //                 if (GUI.Button(new Rect(550, 240, 300, 100), doneTexture)){
    //                     SubmitUsername(nameToEdit);
    //                     if(maxLevel == 0){
    //                         OfferTutorial();
    //                     }
    //                 }
    //             }else{
    //                 if (GUI.Button(new Rect(550, 380, 300, 100), doneTexture)){
    //                     SubmitUsername(nameToEdit);
    //                     if(maxLevel == 0){
    //                         OfferTutorial();
    //                     }
    //                 }
    //             }
    //             if(Event.current.isKey && Event.current.keyCode == KeyCode.Return){
    //                 if(maxLevel == 0){
    //                     OfferTutorial();
    //                 }
    //             }
    //         }
    //     }
    //     if(badUsername == true){
    //         overlayActive = true;
    //         GUI.DrawTexture(new Rect(0, 0, 1280, 720), pauseOverlayTexture, ScaleMode.ScaleToFit, true, 1.78f);
    //         GUI.DrawTexture(new Rect(100, 140, 1100, 400), chooseNameTexture, ScaleMode.ScaleToFit, true, 3.5f);
    //         GUI.Label(new Rect(160, 240, 1000, 20), "Uh...You need to choose a User Name.", bigTextStyle);
    //         if(GUI.Button(new Rect(550, 380, 300, 100), backTexture)){
    //             badUsername = false;
    //         }
    //         if(Event.current.isKey && Event.current.keyCode == KeyCode.Return){
    //             badUsername = false;
    //         }
    //     }
    //     if(offerTutorial == true && hasUsername == true){
    //         overlayActive = true;
    //         GUI.DrawTexture(new Rect(0, 0, 1280, 720), pauseOverlayTexture, ScaleMode.ScaleToFit, true, 1.78f);
    //         GUI.DrawTexture(new Rect(100, 140, 1100, 400), chooseNameTexture, ScaleMode.ScaleToFit, true, 3.5f);
    //         GUI.Label(new Rect(180, 240, 1000, 20), "Do you want to play the tutorial?", bigTextStyle);
    //         if(GUI.Button(new Rect(350, 380, 300, 100), yesTexture)){
    //             PlayerPrefs.SetInt("currentlevel",0);
    //             if(PlayerPrefs.GetInt("level") == 0){
    //                 PlayerPrefs.SetInt("level", 1);
    //             }
    //             GameObject.Find("LoadingImage").GetComponent<Animator>().SetTrigger("SlideIn");
    //         }
    //         if(GUI.Button(new Rect(750, 380, 300, 100), noTexture)){
    //             overlayActive = false;
    //             DismissTutorial();
    //         }
    //         /*if(Input.GetJoystickNames().Length > 0){
    //             GUI.DrawTexture(Rect(375, 385, 20, 20), aButtonTex, ScaleMode.ScaleToFit, true, 1.0f);
    //             GUI.DrawTexture(Rect(775, 385, 20, 20), bButtonTex, ScaleMode.ScaleToFit, true, 1.0f);
    //         }*/
    //     }	
    // }

    void OnDoubleClick(){
        if(GetComponent<Camera>().orthographicSize <= 0.4){
            dblClkZoomOut = true;
        }
        if(GetComponent<Camera>().orthographicSize > 0.4){
            dblClkZoomIn = true;
        }
    }


    void OfferTutorial(){
        offerTutorial = true;
    }

    void RunTutorial(){
        PlayerPrefs.SetInt("currentlevel",0);
        GameObject.Find("LoadingImage").GetComponent<Animator>().SetTrigger("SlideIn");
        SceneManager.LoadScene("Main");
    }

    void SubmitUsername(string newUsername){
        if(newUsername == "" || newUsername == null || newUsername == "Nickname"){
            badUsername = true;
        }else{
            overlayActive = false;
            hasUsername = true;
            GameObject.Find("Username").GetComponent<Text>().text = newUsername;
            PlayerPrefs.SetString("username", newUsername);
            username = newUsername;		
        }	
    }

    void DismissTutorial(){
        maxLevel = 1;
        offerTutorial = false;
        PlayerPrefs.SetInt("level", maxLevel);
    }


    public void SlideLoadScreenIn(){
        slidingLoadScreen = true;
        GameObject.Find("LoadingImage").GetComponent<Animator>().SetTrigger("SlideIn");
    }



    void PressEnter(){
    /*
        for(var ii = 0; ii < buttonArray.Length; ii++){
            buttonScript = buttonArray[ii].GetComponent("MainScreenButton_Script");
            if(buttonScript.selected == true){
                buttonScript.Clickeroo();
            }
        }*/
    }

}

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
    public bool hasUsername;
    string nameToEdit;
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
    float panSpeed;
    bool pinching;
    bool panning;
    public int selectedLevel;

    GameObject warPlanButton;
    GameObject facebookButton;
    GameObject leaderboardButton;
    GameObject tutorialButton;
    GameObject shopButton;
    GameObject rateButton;
    GameObject quitButton;
    GameObject[] buttonArray;
    //public SelectableButton_Script[] selectableButtonScripts;
    GameObject usernamePanel;
    GameObject badUsernamePanel;
    GameObject tutorialPanel;
    GameObject pauseBg;                
    Vector2 targetPosition;
    Vector2 deltaPosition;
    Vector2 lastPosition;
    public GameObject gpgHandler;
    GameObject thisGpgHandler;
    public GameObject iOSGameHandler;

    // Start is called before the first frame update
    void Start() {
        username = PlayerPrefs.GetString("username");
        maxLevel = PlayerPrefs.GetInt("level");
        money = PlayerPrefs.GetInt("money");        
        warPlanScript = GameObject.Find("WarPlan").GetComponent<WarPlan_Script>();
        usernamePanel = GameObject.Find("UsernamePanel");
        badUsernamePanel = GameObject.Find("BadUsernamePanel");
        tutorialPanel = GameObject.Find("TutorialPanel");
        pauseBg = GameObject.Find("PauseBG");

        if(Application.platform == RuntimePlatform.IPhonePlayer ||
            Application.platform == RuntimePlatform.OSXPlayer ||
            Application.platform == RuntimePlatform.tvOS)
            {
            //Instantiate iPhone Game Handler
            }
        if (Application.platform == RuntimePlatform.Android){
            if(!GameObject.Find("GPGHandler")){
                thisGpgHandler = Instantiate(gpgHandler, new Vector3(0f,0f,0f), Quaternion.identity);
                thisGpgHandler.name = "GPGHandler";
            }
        }

        
        
        // SetupClickableButtons();
        StartCoroutine(HandleFirstLogin());        
        
        nameToEdit = username;

        //Set up stuff for controller
        /*buttonArray = [warPlanButton, facebookButton, leaderboardButton, tutorialButton, shopButton, rateButton, quitButton];
        
        selectableButtonScripts = new SelectableButton_Script[buttonArray.Length];
        for(var ii = 0; ii < buttonArray.Length; ii++){
            var thisScript = buttonArray[ii].GetComponent<SelectableButton_Script>();
            selectableButtonScripts[ii] = thisScript;
        }

        if(Input.GetJoystickNames().Length > 0){
            buttonArray[0].GetComponent<SelectableButton_Script>().Select();
        }*/
    }

    // Update is called once per frame
    void Update() {//Pinch to zoom
        // if(warPlanScript.zoomedIn == true && warPlanScript.zoomingOut == false){		
        //     //double tap/click to zoom    
        //     if(Input.GetMouseButtonUp(0) && dblClkZoomIn == false && dblClkZoomOut == false){
        //         if((Time.time - dblClkStart) < 0.3f){
        //             OnDoubleClick();
        //             dblClkStart = -1;
        //         }else{
        //             dblClkStart = Time.time;
        //         }
        //     }
        //     if(Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Stationary && dblClkZoomIn == false && dblClkZoomOut == false){
        //         if(Input.GetTouch(0).tapCount == 2){
        //             if((Time.time - dblClkStart) < 0.3f){
        //                 OnDoubleClick();
        //                 dblClkStart = -1;
        //             }else{
        //                 dblClkStart = Time.time;
        //             }
        //         }
        //     }
            
        //     if(dblClkZoomIn == true && GetComponent<Camera>().orthographicSize > 0.4f){
        //         GetComponent<Camera>().orthographicSize -= 0.1f;
        //     }
        //     if(GetComponent<Camera>().orthographicSize < 0.4f){
        //         GetComponent<Camera>().orthographicSize = 0.4f;
        //         dblClkZoomIn = false;
        //     }
        //     if(dblClkZoomOut == true && GetComponent<Camera>().orthographicSize < 1.6f){
        //         GetComponent<Camera>().orthographicSize += 0.1f;
        //     }
        //     if(GetComponent<Camera>().orthographicSize > 1.6f){
        //         GetComponent<Camera>().orthographicSize = 1.6f;
        //         dblClkZoomOut = false;
        //     }
        
        //     if(Input.touchCount == 0 && !Input.GetMouseButton(0) && !dblClkZoomIn && !dblClkZoomOut){
        //         panning = false;
        //         positionSet = false;
        //         pinching = false;	
        //         //Snap to positions & sizes
        //         if(GetComponent<Camera>().orthographicSize > 1.2f){
        //             GetComponent<Camera>().orthographicSize = 1.6f;
        //             transform.position = new Vector3(2, -1, 4);
        //         }
        //         if(GetComponent<Camera>().orthographicSize <= 1.2f && GetComponent<Camera>().orthographicSize > 0.8f){
        //             GetComponent<Camera>().orthographicSize = 1.2f;
        //             transform.position = new Vector3(2.0f, transform.position.y, transform.position.z);
        //             if(transform.position.y < -1.2f){ 
        //                 transform.position = new Vector3(transform.position.x, -1.2f, transform.position.z);
        //             }
        //             if(transform.position.y > -0.8f){ 
        //                 transform.position = new Vector3(transform.position.x, -0.8f, transform.position.z);
        //             }
        //             transform.position = new Vector3(2.0f, transform.position.y, transform.position.z);
        //         }
        //         if(GetComponent<Camera>().orthographicSize <= 0.8f && GetComponent<Camera>().orthographicSize > 0.6f){
        //             GetComponent<Camera>().orthographicSize = 0.8f;
        //             if(transform.position.y < -1.6f){ 
        //                 transform.position = new Vector3(transform.position.x, -1.6f, transform.position.z);
        //             }
        //             if(transform.position.y > -0.4f){ 
        //                 transform.position = new Vector3(transform.position.x, -0.4f, transform.position.z);
        //             }
        //                 transform.position = new Vector3(2.0f, transform.position.y, transform.position.z);
        //         }
        //         if(GetComponent<Camera>().orthographicSize <= 0.6f){
        //             GetComponent<Camera>().orthographicSize = 0.4f;
        //             if(transform.position.y < -2.0f){ 
        //                 transform.position = new Vector3(transform.position.x, -2.0f, transform.position.z);
        //             }
        //             if(transform.position.y > 0.0f){ 
        //                 transform.position = new Vector3(transform.position.x, 0.0f, transform.position.z);
        //             }
        //             if(transform.position.x < 1.3f){
        //                 transform.position = new Vector3(1.3f, transform.position.y, transform.position.z);
        //             }
        //             if(transform.position.x > 2.7f){
        //                 transform.position = new Vector3(2.7f, transform.position.y, transform.position.z);
        //             }
        //         }
        //     }
            
        //     if(Input.touchCount == 1 || Input.GetMouseButton(0)){
        //         if(dblClkZoomIn == false && dblClkZoomOut == false){
        //         if(GetComponent<Camera>().orthographicSize == 1.6f){
        //             panSpeed = 0.0f;
        //         }			
        //         if(GetComponent<Camera>().orthographicSize == 1.2f){
        //             panSpeed = 0.0012f;
        //         }
        //         if(GetComponent<Camera>().orthographicSize == 0.8f){
        //             panSpeed = 0.0008f;
        //         }
        //         if(GetComponent<Camera>().orthographicSize <= 0.6f){
        //             panSpeed = 0.0006f;
        //         }
        //             if(Input.touchCount == 1){
        //                 if(Input.GetTouch(0).phase == TouchPhase.Moved){
        //                     targetPosition = Input.GetTouch(0).position;
        //                 }
        //             }
        //             if(Input.GetMouseButton(0)){
        //                 targetPosition = Input.mousePosition;
        //             }
        //             if(!positionSet){
        //                 startPosition = targetPosition;
        //                 lastPosition = targetPosition;
        //                 positionSet = true;
        //             }
                    
        //             deltaPosition = targetPosition - lastPosition;
        //             //Debug.Log("Delta: " + (targetPosition + " - " + lastPosition) + " = " + deltaPosition);
        //             lastPosition = new Vector2(targetPosition.x, targetPosition.y);
                    
        //             if(startPosition.x - targetPosition.x > 20.0 || startPosition.x - targetPosition.x < -20.0 && panning == false){
        //                 panning = true;
        //             }					
                    
        //             if(startPosition.y - targetPosition.y > 20.0 || startPosition.y - targetPosition.y < -20.0 && panning == false){
        //                 panning = true;
        //             }
                                    
        //             if(GetComponent<Camera>().orthographicSize == 0.4 && panning){
        //                 transform.Translate(-deltaPosition.x * panSpeed, -deltaPosition.y * panSpeed, 0);
        //             }
        //             else if(GetComponent<Camera>().orthographicSize < 1.6){
        //                 transform.Translate(0, -deltaPosition.y * panSpeed, 0);
        //             }

                    
        //         }
        //         if(Input.touchCount == 2 && dblClkZoomIn == false && dblClkZoomOut == false){
        //             pinching = true;
        //             if (Input.touchCount == 2 && Input.GetTouch(0).phase == TouchPhase.Moved && Input.GetTouch(1).phase == TouchPhase.Moved){
        //                 curDist = Input.GetTouch(0).position - Input.GetTouch(1).position; //current distance between finger touches
        //                 prevDist = ((Input.GetTouch(0).position - Input.GetTouch(0).deltaPosition) - (Input.GetTouch(1).position - Input.GetTouch(1).deltaPosition)); //difference in previous locations using delta positions
        //                 touchDelta = curDist.magnitude - prevDist.magnitude;
        //                 speedTouch0 = Input.GetTouch(0).deltaPosition.magnitude / Input.GetTouch(0).deltaTime;
        //                 speedTouch1 = Input.GetTouch(1).deltaPosition.magnitude / Input.GetTouch(1).deltaTime;	 
                
        //                 if ((touchDelta + varianceInDistances <= 1) && (speedTouch0 > minPinchSpeed) && (speedTouch1 > minPinchSpeed)){	
        //                 GetComponent<Camera>().orthographicSize = Mathf.Clamp(GetComponent<Camera>().orthographicSize + (.03f * zoomSpeed),MINSCALE,MAXSCALE);
        //                 }
        //                 if ((touchDelta +varianceInDistances > 1) && (speedTouch0 > minPinchSpeed) && (speedTouch1 > minPinchSpeed)){
        //                 GetComponent<Camera>().orthographicSize = Mathf.Clamp(GetComponent<Camera>().orthographicSize - (.03f * zoomSpeed),MINSCALE,MAXSCALE);
        //                 }		 
        //             }
        //         }
        //     }
        // }
    }
        
    // void SetupClickableButtons(){
    //     warPlanButton = GameObject.Find("WarPlan");
    //     facebookButton = GameObject.Find("FacebookButton");
    //     leaderboardButton = GameObject.Find("LeaderboardButton");
    //     tutorialButton = GameObject.Find("TutorialButton");
    //     shopButton = GameObject.Find("ShopButton");
    //     rateButton = GameObject.Find("RateButton");
    //     quitButton = GameObject.Find("QuitButton");
    // }

    IEnumerator HandleFirstLogin(){
        if(username == "" || username == null){//First login
            username = "Nickname";
            PlayerPrefs.SetInt ("PowerCard", 1);
            PlayerPrefs.SetInt ("PopCard", 1);
            PlayerPrefs.SetInt ("HealthCard", 1);
            PlayerPrefs.SetInt ("SlowCard", 1);
            PlayerPrefs.SetInt ("SpreadCard", 1);
            PlayerPrefs.SetInt ("TimeCard", 1);
            if(PlayerPrefs.GetInt ("level") == 0 || PlayerPrefs.GetInt ("level") == null){
                PlayerPrefs.SetInt ("level", 1);
            }
            hasUsername = false;
        }else{
            usernamePanel.SetActive(false);
            tutorialPanel.SetActive(false);
            badUsernamePanel.SetActive(false);
            pauseBg.SetActive(false);
        }
        yield return null;
    }

    void OnDoubleClick(){
        if(GetComponent<Camera>().orthographicSize <= 0.4){
            dblClkZoomOut = true;
        }
        if(GetComponent<Camera>().orthographicSize > 0.4){
            dblClkZoomIn = true;
        }
    }

    public void RunTutorial(){
        PlayerPrefs.SetInt("currentlevel",0);
        if(GameObject.Find("LoadingImage")){
            GameObject.Find("LoadingImage").GetComponent<Animator>().SetTrigger("SlideIn");
        }else{
            SceneManager.LoadScene("Main");
        }
    }

    public void SubmitUsername(){
        string newUsername = GameObject.Find("UsernameText").GetComponent<Text>().text;
        Debug.Log(newUsername);
        if(newUsername == "" || newUsername == null || newUsername == "Nickname"){
            badUsernamePanel.SetActive(true);
            usernamePanel.SetActive(false);
        }else{
            badUsernamePanel.SetActive(false);
            pauseBg.SetActive(true);
            usernamePanel.SetActive(false);
            tutorialPanel.SetActive(true);
            GameObject.Find("Username").GetComponent<Text>().text = newUsername;
            PlayerPrefs.SetString("username", newUsername);
            maxLevel = 1;
            PlayerPrefs.SetInt("level", maxLevel);
        }
    }

    public void SlideLoadScreenIn(){
        GameObject.Find("LoadingImage").GetComponent<Animator>().SetTrigger("SlideIn");
    }
}

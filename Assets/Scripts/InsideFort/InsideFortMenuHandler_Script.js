#pragma strict
import UnityEngine.SceneManagement;
var insideFortScript : InsideFort_Script;
var warPlanScript : WarPlan_Script;
var selectedButton : GameObject;
var buttonArray : GameObject[];
var buttonScript : SelectableButton_Script;
public var changedSelection : boolean;
public var speed : float = 10.0F;
public var rotationSpeed : float = 100.0F;
var FBScript : InteractiveConsole;
var selectedButtons : int;


function Start () {
    warPlanScript = GameObject.Find("WarPlan").GetComponent.<WarPlan_Script>();
    insideFortScript = Camera.main.GetComponent.<InsideFort_Script>();
    if(FBScript == null){
        FBScript = GameObject.FindGameObjectWithTag("FacebookConsole").GetComponent("InteractiveConsole");
    }
}

function Update () {
    selectedButtons = 0;
    if(Input.GetKeyDown(KeyCode.Escape) || Input.GetButtonDown("Cancel")) {
        if(warPlanScript.zoomedIn == true){
            warPlanScript.ZoomOut();
            insideFortScript.warPlanButton.GetComponent.<SelectableButton_Script>().Select();
        }
        else if(FBScript.fbActive){
            FBScript.fbActive = false;
            insideFortScript.facebookButton.GetComponent.<SelectableButton_Script>().Select();
        }
        else{
            SceneManager.LoadScene("MainScreen");
        }
    }

    if(warPlanScript.zoomedIn){ //handle level changer if warplan is zoomed in

        if(Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0){ //Joystick or D-Pad pressed
            
            var x : float = Input.GetAxis("Horizontal");
            var y : float = Input.GetAxis("Vertical");
            if (x != 0.0 || y != 0.0) {
                var angle : float = Mathf.Atan2(y, x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.AngleAxis(90.0 - angle, Vector3.up);
            }

            warPlanScript.ChangeSelection(angle);
        }
    }
    else{ //handle menu outside warplan
        if(Input.GetAxis("Horizontal") > 0){ //Going Right
            if(GetSelectedButton() == "WarPlan"){
                if(!changedSelection){
                    insideFortScript.facebookButton.GetComponent.<SelectableButton_Script>().Select();
                    changedSelection = true;
                }
            }
            if(GetSelectedButton() == "FacebookButton"){
                if(!changedSelection){
                    insideFortScript.leaderboardButton.GetComponent.<SelectableButton_Script>().Select();
                    changedSelection = true;
                }
            }
            if(GetSelectedButton() == "LeaderboardButton"){
                if(!changedSelection){
                    insideFortScript.tutorialButton.GetComponent.<SelectableButton_Script>().Select();
                    changedSelection = true;
                }
            }
        }
        if(Input.GetAxis("Horizontal") < 0){ //Going Left
            if(GetSelectedButton() == "TutorialButton" || GetSelectedButton() == "RateButton" || GetSelectedButton() == "ShopButton" || GetSelectedButton() == "QuitButton"){
                if(!changedSelection){
                    insideFortScript.leaderboardButton.GetComponent.<SelectableButton_Script>().Select();
                    changedSelection = true;
                }
            }
            if(GetSelectedButton() == "FacebookButton"){
                if(!changedSelection){
                    insideFortScript.warPlanButton.GetComponent.<SelectableButton_Script>().Select();
                    changedSelection = true;
                }
            }
            if(GetSelectedButton() == "LeaderboardButton"){
                if(!changedSelection){
                    insideFortScript.facebookButton.GetComponent.<SelectableButton_Script>().Select();
                    changedSelection = true;
                }
            }
        }
        if(Input.GetAxis("Vertical") > 0){ //Going Up            
            if(GetSelectedButton() == "TutorialButton"){
                if(!changedSelection){
                    insideFortScript.quitButton.GetComponent.<SelectableButton_Script>().Select();
                    changedSelection = true;
                }
            }        
            if(GetSelectedButton() == "ShopButton"){
                if(!changedSelection){
                    insideFortScript.tutorialButton.GetComponent.<SelectableButton_Script>().Select();
                    changedSelection = true;
                }
            }        
            if(GetSelectedButton() == "RateButton"){
                if(!changedSelection){
                    insideFortScript.shopButton.GetComponent.<SelectableButton_Script>().Select();
                    changedSelection = true;
                }
            }        
            if(GetSelectedButton() == "QuitButton"){
                if(!changedSelection){
                    insideFortScript.rateButton.GetComponent.<SelectableButton_Script>().Select();
                    changedSelection = true;
                }
            }
        }
        if(Input.GetAxis("Vertical") < 0){ //Going Down           
            if(GetSelectedButton() == "TutorialButton"){
                if(!changedSelection){
                    insideFortScript.shopButton.GetComponent.<SelectableButton_Script>().Select();
                    changedSelection = true;
                }
            }        
            if(GetSelectedButton() == "ShopButton"){
                if(!changedSelection){
                    insideFortScript.rateButton.GetComponent.<SelectableButton_Script>().Select();
                    changedSelection = true;
                }
            }        
            if(GetSelectedButton() == "RateButton"){
                if(!changedSelection){
                    insideFortScript.quitButton.GetComponent.<SelectableButton_Script>().Select();
                    changedSelection = true;
                }
            }        
            if(GetSelectedButton() == "QuitButton"){
                if(!changedSelection){
                    insideFortScript.tutorialButton.GetComponent.<SelectableButton_Script>().Select();
                    changedSelection = true;
                }
            }
        }        
    }
    if(Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.JoystickButton0) || Input.GetKeyDown(KeyCode.Menu)/* || OuyaExampleCommon.GetButton(OuyaSDK.KeyEnum.BUTTON_O, OuyaSDK.OuyaPlayer.player1)*/){
        PressEnter();
    }

    if(Input.GetAxis("Vertical") < 0.001f && Input.GetAxis("Vertical") > -0.001f && Input.GetAxis("Horizontal") < 0.001f && Input.GetAxis("Horizontal") > -0.001f){
        changedSelection = false;
    }
    for(var ii = 0; ii < buttonArray.Length; ii++){
        buttonScript = buttonArray[ii].GetComponent("SelectableButton_Script");
        if(buttonScript.selected){
            selectedButtons++;
        }
    }
    if(selectedButtons == 0){
        insideFortScript.warPlanButton.GetComponent.<SelectableButton_Script>().Select();
    }
}

function GetSelectedButton(){
    buttonArray = insideFortScript.buttonArray;
    for (var i = 0; i <buttonArray.Length; i++){
        buttonScript = buttonArray[i].GetComponent.<SelectableButton_Script>();
        if(buttonScript.selected){
            return buttonArray[i].name;
        }
    }    
}

function PressEnter(){
    if(warPlanScript.zoomedIn){ //handle level changer if warplan is zoomed in
        for(var i = 0; i < warPlanScript.levelNumberArray.Length; i++){
            var levelHolderScript : LevelHolder_Script = warPlanScript.levelNumberArray[i].GetComponent.<LevelHolder_Script>();
            if(levelHolderScript.selected){
                levelHolderScript.OnMouseUp();
            }
        }
    } 
    else if(FBScript.fbActive){
        FBScript.CallFBLogin();
    }
    else{
        for(var ii = 0; ii < buttonArray.Length; ii++){
            buttonScript = buttonArray[ii].GetComponent("SelectableButton_Script");
            if(buttonScript.selected){
                buttonScript.Clickeroo();
            }
        }
    }
}
#pragma strict
import System.Text.RegularExpressions;

var native_width : float = 1280;
var native_height : float = 720;
var rx : float;
var ry : float;
var dimSet : boolean;

var username : String;
var maxLevel : int;
var money : int;
var currentLevel : int;
var mySkin : GUISkin;
public var hasUsername : boolean;
var nameToEdit : String;
var pauseOverlayTexture : Texture;
var chooseNameTexture : Texture;
var doneTexture : Texture;
var donePressedTexture : Texture;
var backTexture : Texture;
var backPressedTexture : Texture;
var yesTexture : Texture;
var yesPressedTexture : Texture;
var noTexture : Texture;
var noPressedTexture : Texture;
var badUsername : boolean;
var overlayActive : boolean;
var offerTutorial : boolean;
var slidingLoadScreen : boolean;
var loadY : float = -1280.0;
var loadScreenTexture : Texture;
var bigTextStyle : GUIStyle;
var warPlanScript : WarPlan_Script;
var buttonScript : SelectableButton_Script;

var aButtonTex : Texture;
var bButtonTex : Texture;

//Pinch to zoom
var zoomSpeed : int = 1;
var MINSCALE : float = .4F;
var MAXSCALE : float = 1.6F;
var minPinchSpeed : float = 1.0F;
var varianceInDistances : float = 1.0F;
var touchDelta : float = 0.0F;
var prevDist : Vector2 = new Vector2(0,0);
var curDist : Vector2 = new Vector2(0,0);
var speedTouch0 : float = 0.0F;
var speedTouch1 : float = 0.0F;
var startingDistance : Vector2 = new Vector2(0,0);
public var positionSet : boolean;
var startPosition: Vector2;

//Double-Click
var dblClkZoomIn : boolean;
var dblClkZoomOut : boolean;
var dblClkStart : float;

var rgx : Regex;
var usernameGUIStyle : GUIStyle;
var nicknameGUIStyle : GUIStyle;

var muted : int;
var soundTex : Texture;
var muteTex : Texture;
var myGUIStyle : GUIStyle;

var loadScreenString : String;

var GUIStuff : boolean;
var GUIZoomin : boolean;
var GUIZoomout : boolean;

		
var panSpeed : float;
var pinching : boolean;
var panning : boolean;

var nicknameY : float;

var warPlanButton : GameObject;
var facebookButton : GameObject;
var leaderboardButton : GameObject;
var tutorialButton : GameObject;
var shopButton : GameObject;
var rateButton : GameObject;
var quitButton : GameObject;
public var buttonArray : GameObject[];
public var selectableButtonScripts : SelectableButton_Script[];

public var levelButtonArray : GameObject[];
			
var targetPosition : Vector2;
var deltaPosition : Vector2;
var lastPosition : Vector2;

public var selectedLevel : int = 0;

function Start () {
	muted = PlayerPrefs.GetInt("muted");
	if(muted == 1){
		AudioListener.volume = 0.0f;
		Mute();
	}
	
	username = PlayerPrefs.GetString("username");
	maxLevel = PlayerPrefs.GetInt("level");
	money = PlayerPrefs.GetInt("money");
	
	warPlanScript = GameObject.FindGameObjectWithTag("WarPlan").GetComponent("WarPlan_Script");
	
	
	SetupClickableButtons();
	yield SetupTextures();
	yield HandleFirstLogin();
	
	
	nameToEdit = username;
	
	bigTextStyle.fontSize = 50;
	bigTextStyle.alignment = TextAnchor.UpperCenter;
	nicknameGUIStyle.fontSize = 80;
	nicknameGUIStyle.alignment = TextAnchor.UpperCenter;
	
	usernameGUIStyle.fontSize = 34;
	
	SetLoadingScreen();
	//Set up stuff for controller
	/*buttonArray = [warPlanButton, facebookButton, leaderboardButton, tutorialButton, shopButton, rateButton, quitButton];
	
	selectableButtonScripts = new SelectableButton_Script[buttonArray.Length];
	for(var ii = 0; ii < buttonArray.Length; ii++){
		var thisScript = buttonArray[ii].GetComponent("SelectableButton_Script");
		selectableButtonScripts[ii] = thisScript;
	}

	if(Input.GetJoystickNames().Length > 0){
		buttonArray[0].GetComponent.<SelectableButton_Script>().Select();
	}*/
	
}

function SetupClickableButtons(){
    warPlanButton = GameObject.Find("WarPlan");
    facebookButton = GameObject.Find("FacebookButton");
    leaderboardButton = GameObject.Find("LeaderboardButton");
    tutorialButton = GameObject.Find("TutorialButton");
    shopButton = GameObject.Find("ShopButton");
    rateButton = GameObject.Find("RateButton");
    quitButton = GameObject.Find("QuitButton");
}

function HandleFirstLogin(){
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
	yield;
}

function SetupTextures(){
	doneTexture = Resources.Load("images/InsideFort/Done");
	donePressedTexture = Resources.Load("images/InsideFort/DonePressed");
	backTexture = Resources.Load("images/InsideFort/Back");
	backPressedTexture = Resources.Load("images/InsideFort/BackPressed");
	yesTexture = Resources.Load("images/InsideFort/Yes");
	yesPressedTexture = Resources.Load("images/InsideFort/YesPressed");
	noTexture = Resources.Load("images/InsideFort/No");
	noPressedTexture = Resources.Load("images/InsideFort/NoPressed");
	chooseNameTexture = Resources.Load("images/buttons/BottomBoard");
	soundTex = Resources.Load("images/buttons/SoundIcon");
	muteTex = Resources.Load("images/buttons/MuteIcon");
	yield;
}

function Update () {	
	//Pinch to zoom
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
		
		if(dblClkZoomIn == true && GetComponent.<Camera>().orthographicSize > 0.4){
			GetComponent.<Camera>().orthographicSize -= 0.1;
		}
		if(GetComponent.<Camera>().orthographicSize < 0.4){
			GetComponent.<Camera>().orthographicSize = 0.4;
			dblClkZoomIn = false;
		}
		if(dblClkZoomOut == true && GetComponent.<Camera>().orthographicSize < 1.6){
			GetComponent.<Camera>().orthographicSize += 0.1;
		}
		if(GetComponent.<Camera>().orthographicSize > 1.6){
			GetComponent.<Camera>().orthographicSize = 1.6;
			dblClkZoomOut = false;
		}
	
		if(Input.touchCount == 0 && !Input.GetMouseButton(0) && !dblClkZoomIn && !dblClkZoomOut){
			panning = false;
			positionSet = false;
			pinching = false;	
			//Snap to positions & sizes
			if(GetComponent.<Camera>().orthographicSize > 1.2){
				GetComponent.<Camera>().orthographicSize = 1.6;
				transform.position = Vector3(2, -1, 4);
			}
			if(GetComponent.<Camera>().orthographicSize <= 1.2 && GetComponent.<Camera>().orthographicSize > 0.8){
				GetComponent.<Camera>().orthographicSize = 1.2;
				transform.position.x = 2;
				if(transform.position.y < -1.2){ 
					transform.position.y = -1.2;
				}
				if(transform.position.y > -0.8){ 
					transform.position.y = -0.8;
				}
				transform.position.x = 2.0;
			}
			if(GetComponent.<Camera>().orthographicSize <= 0.8 && GetComponent.<Camera>().orthographicSize > 0.6){
				GetComponent.<Camera>().orthographicSize = 0.8;
				if(transform.position.y < -1.6){ 
					transform.position.y = -1.6;
				}
				if(transform.position.y > -0.4){ 
					transform.position.y = -0.4;
				}
				transform.position.x = 2.0;
			}
			if(GetComponent.<Camera>().orthographicSize <= 0.6){
				GetComponent.<Camera>().orthographicSize = 0.4;
				if(transform.position.y < -2.0){ 
					transform.position.y = -2.0;
				}
				if(transform.position.y > 0.0){ 
					transform.position.y = 0.0;
				}
				if(transform.position.x < 1.3){
					transform.position.x = 1.3;
				}
				if(transform.position.x > 2.7){
					transform.position.x = 2.7;
				}
			}
		}
		
		if(Input.touchCount == 1 || Input.GetMouseButton(0)){
			if(dblClkZoomIn == false && dblClkZoomOut == false){
			if(GetComponent.<Camera>().orthographicSize == 1.6){
				panSpeed = 0.0;
			}			
			if(GetComponent.<Camera>().orthographicSize == 1.2){
				panSpeed = 0.0012;
			}
			if(GetComponent.<Camera>().orthographicSize == 0.8){
				panSpeed = 0.0008;
			}
			if(GetComponent.<Camera>().orthographicSize <= 0.6){
				panSpeed = 0.0006;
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
								
				if(GetComponent.<Camera>().orthographicSize == 0.4 && panning){
					transform.Translate(-deltaPosition.x * panSpeed, -deltaPosition.y * panSpeed, 0);
				}
				else if(GetComponent.<Camera>().orthographicSize < 1.6){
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
		            GetComponent.<Camera>().orthographicSize = Mathf.Clamp(GetComponent.<Camera>().orthographicSize + (.03 * zoomSpeed),MINSCALE,MAXSCALE);
			        }
			        if ((touchDelta +varianceInDistances > 1) && (speedTouch0 > minPinchSpeed) && (speedTouch1 > minPinchSpeed)){
		            GetComponent.<Camera>().orthographicSize = Mathf.Clamp(GetComponent.<Camera>().orthographicSize - (.03 * zoomSpeed),MINSCALE,MAXSCALE);
			        }		 
			    }
			}
		}
	}
}

function OnGUI(){
	GUI.skin = mySkin;
	//scale to fit all screens
	if(dimSet == false){
		rx = Screen.width / native_width;
		ry = Screen.height / native_height;
		dimSet = true;
	}
	GUI.matrix = Matrix4x4.TRS(Vector3(0,0,0), Quaternion.identity, Vector3(rx,ry,1));
	
	/*
	if(GUIStuff == true){
		GUI.Label(Rect(20, 300, 200, 45), "DOING IT!");
	}
	
	if(GUIZoomin == true){
		GUI.Label(Rect(20, 350, 200, 45), "Zooming In!");
	}
	if(GUIZoomout == true){
		GUI.Label(Rect(20, 400, 200, 45), "Zooming Out!");
	}
	//testing touches/pinching
	
	GUI.Box(Rect(20, 80, 200, 200),"Touches: " + Input.touchCount +"\n"
													+"Zoomed In: " + warPlanScript.zoomedIn + "\n"
													+"Panning: " + panning + "\n"
													+"Camera Size: " + GetComponent.<Camera>().orthographicSize + "\n"
													+"Current Distance: " + curDist + "\n"
													+"Start Distance: " + prevDist + "\n"
													+"Delta & Variance: " + (touchDelta + varianceInDistances) + "%");	
	*/
	DrawOutline(Rect (20, 6, 50, 25), username, usernameGUIStyle, Color.black, Color.white);
	DrawOutline(Rect (20, 35, 50, 25), "$" + money.ToString(), usernameGUIStyle, Color.black, Color.white);
		
	//mute button	
	if(muted == 0){
		if(GUI.Button(Rect(1190, 43, 65, 65), soundTex, myGUIStyle)){
			Mute();
		}
	}
	if(muted == 1){
		if(GUI.Button(Rect(1190, 43, 65, 65), muteTex, myGUIStyle)){
			UnMute();
		}
	}
	
	if(hasUsername == false && maxLevel == 0){
		rgx = new Regex("[^a-zA-Z0-9 ]");
		overlayActive = true;
		GUI.DrawTexture(Rect(0, 0, 1280, 720), pauseOverlayTexture, ScaleMode.ScaleToFit, true, 1.78f);
		if(TouchScreenKeyboard.visible){
			GUI.DrawTexture(Rect(100, 0, 1100, 400), chooseNameTexture, ScaleMode.ScaleToFit, true, 3.5f);
			GUI.Label(Rect(510, 80, 280, 20), "Choose a Nickname", bigTextStyle);
			nameToEdit = GUI.TextField(Rect(150, 130, 1000, 120), nameToEdit, 12, nicknameGUIStyle);
		}else{
			GUI.DrawTexture(Rect(100, 140, 1100, 400), chooseNameTexture, ScaleMode.ScaleToFit, true, 3.5f);
			GUI.Label(Rect(510, 220, 300, 20), "Choose a Nickname", bigTextStyle);
			nameToEdit = GUI.TextField(Rect(150, 270, 1000, 120), nameToEdit, 12, nicknameGUIStyle);
		}
		nameToEdit = Regex.Replace(nameToEdit, "[^a-zA-Z0-9 ]", "");
		if(badUsername == false){
			if(TouchScreenKeyboard.visible){
				if (GUI.Button(Rect(550, 240, 300, 100), doneTexture)){
					SubmitUsername(nameToEdit);
					if(maxLevel == 0){
						OfferTutorial();
					}
				}
			}else{
				if (GUI.Button(Rect(550, 380, 300, 100), doneTexture)){
					SubmitUsername(nameToEdit);
					if(maxLevel == 0){
						OfferTutorial();
					}
				}
			}
			if(Event.current.isKey && Event.current.keyCode == KeyCode.Return){
				if(maxLevel == 0){
					OfferTutorial();
				}
			}
		}
	}
	if(badUsername == true){
		overlayActive = true;
		GUI.DrawTexture(Rect(0, 0, 1280, 720), pauseOverlayTexture, ScaleMode.ScaleToFit, true, 1.78f);
		GUI.DrawTexture(Rect(100, 140, 1100, 400), chooseNameTexture, ScaleMode.ScaleToFit, true, 3.5f);
		GUI.Label(Rect(160, 240, 1000, 20), "Uh...You need to choose a User Name.", bigTextStyle);
		if(GUI.Button(Rect(550, 380, 300, 100), backTexture)){
			badUsername = false;
		}
		if(Event.current.isKey && Event.current.keyCode == KeyCode.Return){
			badUsername = false;
		}
	}
	if(offerTutorial == true && hasUsername == true){
		overlayActive = true;
		GUI.DrawTexture(Rect(0, 0, 1280, 720), pauseOverlayTexture, ScaleMode.ScaleToFit, true, 1.78f);
		GUI.DrawTexture(Rect(100, 140, 1100, 400), chooseNameTexture, ScaleMode.ScaleToFit, true, 3.5f);
		GUI.Label(Rect(180, 240, 1000, 20), "Do you want to play the tutorial?", bigTextStyle);
		if(GUI.Button(Rect(350, 380, 300, 100), yesTexture)){
			PlayerPrefs.SetInt("currentlevel",0);
			if(PlayerPrefs.GetInt("level") == 0){
				PlayerPrefs.SetInt("level", 1);
			}
			SlideLoadScreenIn();
		}
		if(GUI.Button(Rect(750, 380, 300, 100), noTexture)){
			overlayActive = false;
			DismissTutorial();
		}
		/*if(Input.GetJoystickNames().Length > 0){
			GUI.DrawTexture(Rect(375, 385, 20, 20), aButtonTex, ScaleMode.ScaleToFit, true, 1.0f);
			GUI.DrawTexture(Rect(775, 385, 20, 20), bButtonTex, ScaleMode.ScaleToFit, true, 1.0f);
		}*/
	}
	
	if(slidingLoadScreen){
		if(loadY <= 0.0){
			GUI.DrawTexture(Rect(0,loadY,1280,720), loadScreenTexture, ScaleMode.ScaleToFit, true, 1.78f);
			loadY += 10;
		}else{
			GUI.DrawTexture(Rect(0,0,1280,720), loadScreenTexture, ScaleMode.ScaleToFit, true, 1.78f);
			Application.LoadLevel("Main");
		}
	}
	
}

function SetLoadingScreen(){
	var randomLoad : float;
	randomLoad = Random.Range(0.0, 8.0);
	if(randomLoad <= 1.0){
		loadScreenString = "images/LoadingImages/LoadingBiggerView";
	}
	else if(randomLoad <= 2.0){
		loadScreenString = "images/LoadingImages/LoadingBinoculars";
	}
	else if(randomLoad <= 3.0){
		loadScreenString = "images/LoadingImages/LoadingCards";
	}
	else if(randomLoad <= 4.0){
		loadScreenString = "images/LoadingImages/LoadingCouch";
	}
	else if(randomLoad <= 5.0){
		loadScreenString = "images/LoadingImages/LoadingLemonadeStand";
	}
	else if(randomLoad <= 6.0){
		loadScreenString = "images/LoadingImages/LoadingMoney";
	}
	else if(randomLoad <= 7.0){
		loadScreenString = "images/LoadingImages/LoadingPremium";
	}
	else{
		loadScreenString = "images/LoadingImages/LoadingRosebush";
	}
	loadScreenTexture = Resources.Load(loadScreenString);
	PlayerPrefs.SetString("LoadingImage", loadScreenString);
}

function Mute(){
	AudioListener.volume = 0.0;
	muted = 1;
	PlayerPrefs.SetInt("muted", 1);
}

function UnMute(){
	AudioListener.volume = 10.0;
	muted = 0;
	PlayerPrefs.SetInt("muted", 0);
}

function OnDoubleClick(){
	if(GetComponent.<Camera>().orthographicSize <= 0.4){
		dblClkZoomOut = true;
	}
	if(GetComponent.<Camera>().orthographicSize > 0.4){
		dblClkZoomIn = true;
	}
}


function OfferTutorial(){
	offerTutorial = true;
}

function RunTutorial(){
	PlayerPrefs.SetInt("currentlevel",0);
	SlideLoadScreenIn();
	Application.LoadLevel("Main");
}

function SubmitUsername(newUsername : String){
	if(newUsername == "" || newUsername == null || newUsername == "Nickname"){
		badUsername = true;
	}else{
		overlayActive = false;
		hasUsername = true;
		PlayerPrefs.SetString("username", newUsername);
		username = newUsername;	
		
	}	
}

function DismissTutorial(){
	maxLevel = 1;
	offerTutorial = false;
	PlayerPrefs.SetInt("level", maxLevel);
}


function SlideLoadScreenIn(){
	slidingLoadScreen = true;
}



function PressEnter(){
/*
	for(var ii = 0; ii < buttonArray.Length; ii++){
		buttonScript = buttonArray[ii].GetComponent("MainScreenButton_Script");
		if(buttonScript.selected == true){
			buttonScript.Clickeroo();
		}
	}*/
}

var backupStyle : GUIStyle;
//draw text of a specified color, with a specified outline color
public function DrawOutline(position : Rect, text : String, style : GUIStyle, outColor : Color, inColor : Color){
    backupStyle = style;
    style.normal.textColor = outColor;
    position.x--;
    GUI.Label(position, text, style);
    position.x +=2;
    GUI.Label(position, text, style);
    position.x--;
    position.y--;
    GUI.Label(position, text, style);
    position.y +=2;
    GUI.Label(position, text, style);
    position.y--;
    style.normal.textColor = inColor;
    GUI.Label(position, text, style);
    style = backupStyle;
}
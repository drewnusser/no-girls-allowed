#pragma strict
#pragma implicit
#pragma downcast

var native_width : float = 1280;
var native_height : float = 720;
var rx : float;
var ry : float;
var dimSet : boolean;

var mySkin : GUISkin;
var slotsLoaded : boolean;
var slotHolder : GameObject;
var slotsActive : boolean;
var backButtonTex : Texture;

var aboutHolder : GameObject;
var slidingIn : boolean;
var slidingOut : boolean;
var myGUIStyle : GUIStyle;

var aboutActive : boolean;
var slidingAboutIn : boolean;
var slidingAboutOut : boolean;

var playButton : GameObject;
var aboutButton : GameObject;
public var menuButtonScripts : MainScreenButton_Script[];

var xmlExists : boolean;
var xmlContent : String;

var filePath : String;
var www;

var muted : int;
var soundTex : Texture;
var muteTex : Texture;
public var buttonArray : GameObject[];
var backButton : Transform;
var selectedButton : int;
var buttonScript : MainScreenButton_Script;
var changedSelection : boolean;
var aboutActiveButtonArray : GameObject[];

function Start () {
	muted = PlayerPrefs.GetInt("muted");
	if(muted == 1){
		AudioListener.volume = 0.0f;
		Mute();
	}
	playButton = GameObject.FindGameObjectWithTag("PlayButton");
	quitButton = GameObject.FindGameObjectWithTag("QuitButton");
	aboutButton = GameObject.FindGameObjectWithTag("AboutButton");
	aboutHolder = GameObject.FindGameObjectWithTag("AboutHolder");
	Time.timeScale = 1.0;
	backButton = aboutHolder.transform.Find("BackButton");
	buttonArray = [playButton, aboutButton, quitButton];
	menuButtonScripts = new MainScreenButton_Script[buttonArray.Length];
	for(var ii = 0; ii < buttonArray.Length; ii++){
		var thisScript = buttonArray[ii].GetComponent("MainScreenButton_Script");
		menuButtonScripts[ii] = thisScript;
	}
	//menuButtonScripts = [playButton.GetComponent("MainScreenButton_Script"), aboutButton.GetComponent("MainScreenButton_Script"), quitButton.GetComponent("MainScreenButton_Script")];
	
	
	//if(Input.GetJoystickNames().Length > 0){
		//Select(buttonArray[0].name);
	//}
}

function Update () {
	// Code for OnMouseDown for touches
	var hit : RaycastHit;
	for (var i = 0; i < Input.touchCount; ++i) {
		if (Input.GetTouch(i).phase == TouchPhase.Began) {
			// Construct a ray from the current touch coordinates
			var ray = GetComponent.<Camera>().ScreenPointToRay (Input.GetTouch(i).position);
			if (Physics.Raycast (ray,hit)) {
			hit.transform.gameObject.SendMessage("OnMouseDown");
	      	}
	   	}
   	}
   	
	//sliding about screen
	if(aboutHolder.transform.position.y >= -0.1){
   		slidingAboutIn = false;
   		aboutActive = true;
	}	
	if(aboutHolder.transform.position.y <= -7.9){
   		slidingAboutOut = false;
   		aboutActive = false;
	}
	
	if(slidingAboutIn == true && aboutActive == false){	
		aboutHolder.transform.position = Vector3.Lerp(aboutHolder.transform.position, Vector3(0, 0, 0.8), Time.deltaTime * 10.0);
	}
	
	if(slidingAboutOut == true && aboutActive == true){	
		aboutHolder.transform.position = Vector3.Lerp(aboutHolder.transform.position, Vector3(0, -8, 0.8), Time.deltaTime * 10.0);
	}
	
	/*if(Input.GetJoystickNames().Length > 0){
		if(!aboutActive){
			if(Input.GetAxis("Vertical") < 0 && changedSelection == false){

				changedSelection = true;
				if(selectedButton != (buttonArray.Length - 1)){
					selectedButton++;
				}
				else{
					selectedButton = 0;
				}
				Select (buttonArray[selectedButton].name);
			}
			if(Input.GetAxis("Vertical") > 0 && changedSelection == false){
				changedSelection = true;
				if(selectedButton != 0){
					selectedButton--;
				}
				else{
					selectedButton = buttonArray.Length - 1;
				}
				Select (buttonArray[selectedButton].name);
			}
			if(Input.GetAxis("Vertical") < 0.001f && Input.GetAxis("Vertical") > -0.001f){
				changedSelection = false;
			}
			if(Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetButtonDown("Jump") || Input.GetKey(KeyCode.JoystickButton0) || Input.GetKey(KeyCode.Menu)){
				PressEnter();
			}
			if(Input.GetKeyDown(KeyCode.JoystickButton1) || Input.GetKeyDown(KeyCode.Escape)) {			
				Application.Quit();
			}
		}
		else{ //aboutActive
			if(Input.GetKeyDown(KeyCode.JoystickButton1) || Input.GetKeyDown(KeyCode.Escape)) {
				SlideAboutOut();
				for(var ii = 0; ii < menuButtonScripts.Length; ii++){
					menuButtonScripts[ii].ResetButton();
				}
			}
			if(Input.GetKeyDown(KeyCode.Joystick4Button4)){
				Application.OpenURL("https://www.facebook.com/TrickBow");
			}
			if(Input.GetKeyDown(KeyCode.Joystick4Button8)){
				Application.OpenURL("https://plus.google.com/+TrickbowProductions/posts");
			}
			if(Input.GetKeyDown(KeyCode.Joystick4Button5)){
				Application.OpenURL("https://twitter.com/TrickBowGames");
			}
			if(Input.GetKeyDown(KeyCode.Joystick4Button9)){
				Application.OpenURL("mailto:support@trickbow.com?subject=From No Girls Allowed&body=Dear Trick-Bow fellas:\n\n");
			}
		}	
	}*/
}

function PressEnter(){
	for(var ii = 0; ii < buttonArray.Length; ii++){
		buttonScript = buttonArray[ii].GetComponent("MainScreenButton_Script");
		if(buttonScript.selected == true){
			buttonScript.Clickeroo();
		}
	}
}

function Select(buttonName : String){
	for (var ii = 0; ii < buttonArray.Length; ii++){
		buttonScript = buttonArray[ii].GetComponent("MainScreenButton_Script");
		if(buttonArray[ii].name == buttonName){
			buttonScript.selected = true;
			buttonScript.SetGamepadButton(true);
			buttonScript.transform.position.z = 0.65;
		}
		else{
			buttonScript.selected = false;
			buttonScript.SetGamepadButton(false);
			buttonScript.transform.position.z = 0.6;
			buttonScript.transform.localScale = new Vector3(3.0, 3.0, 0.0001);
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

function SlideAboutIn(){
	slidingAboutIn = true;
	slidingAboutOut = false;
}

function SlideAboutOut(){
	slidingAboutIn = false;
	slidingAboutOut = true;
	//Select(buttonArray[1].name);
}

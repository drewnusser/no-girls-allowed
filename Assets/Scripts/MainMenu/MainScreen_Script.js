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
var playButtonScript : MainScreenButton_Script;
var aboutButtonScript : MainScreenButton_Script;

var xmlExists : boolean;
var xmlContent : String;

var filePath : String;
var www;

var muted : int;
var soundTex : Texture;
var muteTex : Texture;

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
	playButtonScript = playButton.GetComponent("MainScreenButton_Script");
	aboutButtonScript = aboutButton.GetComponent("MainScreenButton_Script");
}

function Update () {
	// Code for OnMouseDown for touches
	var hit : RaycastHit;
	for (var i = 0; i < Input.touchCount; ++i) {
		if (Input.GetTouch(i).phase == TouchPhase.Began) {
			// Construct a ray from the current touch coordinates
			var ray = camera.ScreenPointToRay (Input.GetTouch(i).position);
			if (Physics.Raycast (ray,hit)) {
			hit.transform.gameObject.SendMessage("OnMouseDown");
	      	}
	   	}
   	}
   	
	//sliding about screne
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
	
	if (Input.GetKeyDown(KeyCode.Escape)) {
		if(aboutActive == true){
			SlideAboutOut();
			aboutButtonScript.ResetButton();
		}else{
			Application.Quit();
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
}

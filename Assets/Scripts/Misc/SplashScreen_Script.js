#pragma strict
//Variables for GUI
var native_width : float = 1280;
var native_height : float = 720;
var rx : float;
var ry : float;
var dimSet : boolean;

var i : int;
var animationSpeed : float = .5;
var nextFrameTime : float;
var levelFileCreated : boolean;
var weaponFileCreated : boolean;
var boyFileCreated : boolean;
var girlFileCreated : boolean;
var fortFileCreated : boolean;
var upgradeFileCreated : boolean;
var statusFileCreated : boolean;
var tutorialFileCreated : boolean;
var cardFileCreated : boolean;
var audioIntro : AudioClip;
var audioPlayed : boolean;

var myGUIStyle : GUIStyle;

var muted : int;
var soundTex : Texture;
var muteTex : Texture;

function Start () {
	Screen.sleepTimeout = SleepTimeout.NeverSleep;
	muted = PlayerPrefs.GetInt("muted");
	if(muted == 1){
		AudioListener.volume = 0.0f;
		Mute();
	}
	//yield CreateStatusFile(Application.persistentDataPath);
	//yield CreateCardFile(Application.persistentDataPath);
}


function Update () {
	if(i < 5 && Time.time > nextFrameTime){
		i++;
		nextFrameTime = Time.time + animationSpeed;
	}
	if(i == 2 && audioPlayed == false){
		GetComponent.<AudioSource>().PlayOneShot(audioIntro);
		audioPlayed = true;
	}
	if(i >= 5){
		StartGame();
	}
}

function OnGUI(){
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

function StartGame(){
	Application.LoadLevel("MainScreen");
}
/*
function CreateStatusFile(persistentXmlPath : String){
	var oldXmlFile : TextAsset;
	var oldXmlString : String;
	var newXmlFile;

	if (!System.IO.File.Exists(persistentXmlPath + "/Status.xml")){
		oldXmlFile = Resources.Load("Data/Status");
		oldXmlString = oldXmlFile.text;
		System.IO.File.WriteAllText(persistentXmlPath + "/Status.xml", oldXmlString);
		statusFileCreated = true;
	}
	else{
		statusFileCreated = true;
	}
	yield;
}

function CreateCardFile(persistentXmlPath : String){
	var oldXmlFile : TextAsset;
	var oldXmlString : String;
	var newXmlFile;

	if (!System.IO.File.Exists(persistentXmlPath + "/Cards.xml")){
		oldXmlFile = Resources.Load("Data/Cards");
		oldXmlString = oldXmlFile.text;
		System.IO.File.WriteAllText(persistentXmlPath + "/Cards.xml", oldXmlString);
		cardFileCreated = true;
	}
	else{
		cardFileCreated = true;
	}
	yield;
}

function CreateInitialXmlFiles(persistentXmlPath : String){
var oldXmlFile : TextAsset;
var oldXmlString : String;
var newXmlFile;

	if (!System.IO.File.Exists(persistentXmlPath + "/Status.xml")){
		oldXmlFile = Resources.Load("Data/Status");
		oldXmlString = oldXmlFile.text;
		System.IO.File.WriteAllText(persistentXmlPath + "/Status.xml", oldXmlString);
		statusFileCreated = true;
	}
	else{
		statusFileCreated = true;
	}
	if (!System.IO.File.Exists(persistentXmlPath + "/Cards.xml")){
		oldXmlFile = Resources.Load("Data/Cards");
		oldXmlString = oldXmlFile.text;
		System.IO.File.WriteAllText(persistentXmlPath + "/Cards.xml", oldXmlString);
		cardFileCreated = true;
	}
	else{
		cardFileCreated = true;
	}
	
	yield;
	//Use this as a template to add lines to an XML file
	//AddBinocularsToXml();
}
/*
function AddBinocularsToXml(){
	var xmlText = System.IO.File.ReadAllText(Application.persistentDataPath + "/Status.xml");
	var reader = TinyXmlReader(xmlText);
	var lines = new Array();
	lines = xmlText.Split("\n"[0]);
	Debug.Log("Lines: " + lines.length);
	if(lines.length == 17){
		for(var i = 0; i < lines.length; i++){
			if(lines[i] == "		<unlockedRosebush>0</unlockedRosebush>"){
				var myLine : String = lines[i].ToString();
				Debug.Log("Found Rosebush");
				myLine = myLine.Replace(myLine, myLine + "\n		<unlockedBinoculars>0</unlockedBinoculars>");
				lines[i] = myLine;
			}
		}
		var newXmlText = lines.Join("\n");
		Debug.Log(newXmlText);
		System.IO.File.WriteAllText(Application.persistentDataPath + "/Status.xml", newXmlText);
	}
}*/
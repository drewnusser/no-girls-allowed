#pragma strict
var native_width : float = 1280;
var native_height : float = 720;
var rx : float;
var ry : float;
var dimSet : boolean;
var mySkin : GUISkin;
var username : String;
var money : int;
var highUnit : int;
var highThrower : int;
var highShooter : int;

var backButtonTexture : Texture;

var slidingWeaponsIn : boolean;
var slidingWeaponsOut : boolean;
var slidingRecruitsIn : boolean;
var slidingRecruitsOut : boolean;
var slidingInfoIn : boolean;
var slidingInfoOut : boolean;
var slidingFortIn : boolean;
var slidingFortOut : boolean;
var weaponsActive : boolean;
var recruitsActive : boolean;
var infoActive : boolean;
var fortActive : boolean;

var weaponsHolder : GameObject;
var recruitsHolder : GameObject;
var infoHolder : GameObject;
var fortHolder : GameObject;

var zoomIntoPosition : Vector3;
var zoomedIn : boolean;
var zoomedOut : boolean;
var zoomingIn : boolean;
var zoomingOut : boolean;
var myGUIStyle : GUIStyle;
var smallGUIStyle : GUIStyle;

var recruitsButtonScript : LemonadeButton_Script;
var weaponsButtonScript : LemonadeButton_Script;
var infoButtonScript : LemonadeButton_Script;
var fortButtonScript : LemonadeButton_Script;

var recruitButtonArray : GameObject[];
var weaponButtonArray : GameObject[];
var upgradeButtonArray : GameObject[];
var zoomButtonScript : LemonadeZoomButton_Script;

var bragBGTex : Texture;
var facebookLoginTex : Texture;
var facebookShareTex : Texture;
var facebookShareGrayTex : Texture;
var googleShareTex : Texture;
var googleShareGrayTex : Texture;
var twitterShareTex : Texture;
var twitterShareGrayTex : Texture;
var overlayActive : boolean;

var FBConsole : GameObject;
var FBScript : InteractiveConsole;
var sharingActive : boolean;
var closeBtnTex : Texture;
var overlayTex : Texture;
var itemString : String;
var bonusMoney : int;
var usernameGUIStyle : GUIStyle;

var muted : int;
var soundTex : Texture;
var muteTex : Texture;

var weaponXmlText : String;
var weaponXmlFile : TextAsset;
var recruitXmlText : String;
var recruitXmlFile : TextAsset;
var upgradeXmlText : String;
var upgradeXmlFile : TextAsset;

var oldHighestUnit : int;
var oldHighestShooter : int;
var oldHighestThrower : int;

var audioChaChing : AudioClip;

function Start () {
	muted = PlayerPrefs.GetInt("muted");
	if(muted == 1){
		AudioListener.volume = 0.0f;
		Mute();
	}
	usernameGUIStyle.fontSize = 34;
	myGUIStyle.alignment = TextAnchor.UpperCenter;
	myGUIStyle.fontSize = 30;
	smallGUIStyle.alignment = TextAnchor.UpperCenter;
	smallGUIStyle.fontSize = 22;
	
	FBConsole = GameObject.FindGameObjectWithTag("FacebookConsole");
	FBScript = FBConsole.GetComponent("InteractiveConsole");
	
	username = PlayerPrefs.GetString("username");
	money = PlayerPrefs.GetInt("money");
	highUnit = PlayerPrefs.GetInt("highestUnit");
	highThrower = PlayerPrefs.GetInt("highestThrower");
	highShooter = PlayerPrefs.GetInt("highestShooter");
	
	LoadXmlFiles();
	
	weaponsHolder = GameObject.FindGameObjectWithTag("WeaponBG");
	recruitsHolder = GameObject.FindGameObjectWithTag("RecruitBG");
	infoHolder = GameObject.FindGameObjectWithTag("InfoBG");
	fortHolder = GameObject.FindGameObjectWithTag("FortBG");
	
	recruitsButtonScript = GameObject.FindGameObjectWithTag("RecruitsButton").GetComponent("LemonadeButton_Script");
	weaponsButtonScript = GameObject.FindGameObjectWithTag("WeaponsButton").GetComponent("LemonadeButton_Script");
	infoButtonScript = GameObject.FindGameObjectWithTag("InfoButton").GetComponent("LemonadeButton_Script");
	fortButtonScript = GameObject.FindGameObjectWithTag("FortButton").GetComponent("LemonadeButton_Script");
	
}

function Update () {
	//sliding weapons
	if(weaponsHolder.transform.position.x >= -0.1){
   		slidingWeaponsIn = false;
   		weaponsActive = true;
   	}
   	if(weaponsHolder.transform.position.x <= -12.9){
   		slidingWeaponsOut = false;
   		weaponsActive = false;
   	}
   	
	if(slidingWeaponsIn == true && weaponsActive == false){	
		weaponsHolder.transform.position = Vector3.Lerp(weaponsHolder.transform.position, Vector3(0, 0, 0.9), Time.deltaTime * 10.0);
	}
	
	if(slidingWeaponsOut == true && weaponsActive == true){	
		weaponsHolder.transform.position = Vector3.Lerp(weaponsHolder.transform.position, Vector3(-13, 0, 0.9), Time.deltaTime * 10.0);
	}
	
	//sliding recruits
	if(recruitsHolder.transform.position.x <= 0.1){
   		slidingRecruitsIn = false;
   		recruitsActive = true;
	}	
	if(recruitsHolder.transform.position.x >= 12.9){
   		slidingRecruitsOut = false;
   		recruitsActive = false;
	}
	
	if(slidingRecruitsIn == true && recruitsActive == false){	
		recruitsHolder.transform.position = Vector3.Lerp(recruitsHolder.transform.position, Vector3(0, 0, 0.9), Time.deltaTime * 10.0);
	}
	
	if(slidingRecruitsOut == true && recruitsActive == true){	
		recruitsHolder.transform.position = Vector3.Lerp(recruitsHolder.transform.position, Vector3(13, 0, 0.9), Time.deltaTime * 10.0);
	}
	
	//sliding info
	if(infoHolder.transform.position.y <= 0.1){
   		slidingInfoIn = false;
   		infoActive = true;
	}	
	if(infoHolder.transform.position.y >= 7.9){
   		slidingInfoOut = false;
   		infoActive = false;
	}
	
	if(slidingInfoIn == true && infoActive == false){
		infoHolder.transform.position = Vector3.Lerp(infoHolder.transform.position, Vector3(0, 0, 0.9), Time.deltaTime * 10.0);
	}
	
	if(slidingInfoOut == true && infoActive == true){	
		infoHolder.transform.position = Vector3.Lerp(infoHolder.transform.position, Vector3(0, 8, 0.9), Time.deltaTime * 10.0);
	}
	
	//sliding info
	if(fortHolder.transform.position.y >= -0.1){
   		slidingFortIn = false;
   		fortActive = true;
	}	
	if(fortHolder.transform.position.y <= -7.9){
   		slidingFortOut = false;
   		fortActive = false;
	}
	
	if(slidingFortIn == true && fortActive == false){
		fortHolder.transform.position = Vector3.Lerp(fortHolder.transform.position, Vector3(0, 0, 0.9), Time.deltaTime * 10.0);
	}
	
	if(slidingFortOut == true && fortActive == true){	
		fortHolder.transform.position = Vector3.Lerp(fortHolder.transform.position, Vector3(0, -8, 0.9), Time.deltaTime * 10.0);
	}
	
	if(!overlayActive){
		if(Input.GetKeyDown(KeyCode.Escape)) {
			Debug.Log("Zoomed: " + zoomedIn + "Active: " + weaponsActive);
			if(zoomedIn == false){
				if(weaponsActive == true){
					SlideWeaponsOut();
				}else if(recruitsActive == true){
					SlideRecruitsOut();
				}else if(infoActive == true){
					SlideInfoOut();
				}else if(fortActive == true){
					SlideFortOut();
				}else{
					Application.LoadLevel("InsideFort");
				}
			}else{
				if(sharingActive == true){
					sharingActive = false;
				}else{
					ZoomOut();
				}
			}
		}
	}
	
	if(GetComponent.<Camera>().orthographicSize <= 1.2){
		zoomingIn = false;
		zoomedIn = true;
	}
	
	if(GetComponent.<Camera>().orthographicSize >= 3.4){
		zoomingOut = false;
		zoomedOut = true;
		zoomedIn = false;
	}
	
	if(zoomingIn){
		transform.position = Vector3.Lerp(transform.position, zoomIntoPosition, Time.deltaTime * 10.0);
		if(GetComponent.<Camera>().orthographicSize > 1.2){
    		GetComponent.<Camera>().orthographicSize -= .1;
		}
	}
	if(zoomingOut){
		transform.position = Vector3.Lerp(transform.position, Vector3(0,0,1), Time.deltaTime * 10.0);
		if(GetComponent.<Camera>().orthographicSize < 3.5){
    		GetComponent.<Camera>().orthographicSize += .1;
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
	
	DrawOutline(Rect (20, 6, 50, 25), username, usernameGUIStyle, Color.black, Color.white);
	DrawOutline(Rect (20, 35, 50, 25), "$" + PlayerPrefs.GetInt("money").ToString(), usernameGUIStyle, Color.black, Color.white);

	if(zoomedIn && zoomingOut == false){
		if(GUI.Button(Rect(20, 100, 80, 80), backButtonTexture, myGUIStyle)){
			if(!overlayActive){	
					ZoomOut();
			}
		};
	}
	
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
	
	if(sharingActive){
		overlayActive = true;
		GUI.DrawTexture(new Rect(0, 0, 1280, 720), overlayTex, ScaleMode.ScaleToFit, true, 1.78f);
		GUI.DrawTexture(Rect((native_width/2 - 475), 150, 950, 475), bragBGTex, ScaleMode.ScaleToFit, true, 2.0f);
		GUI.Label(Rect((native_width/2 - 230), 180, 460, 80), "Congrats, you've unlocked " + itemString + "!", myGUIStyle);
		if(GUI.Button (new Rect(((native_width/2)- 465), 140, 50, 50), closeBtnTex, myGUIStyle)){
			overlayActive = false;
			sharingActive = false;
		}
		
		FBScript.CheckLoginState();
		//FB Share Button
		if(FBScript.fbLoggedIn == false){
			GUI.Label(Rect((native_width/2 - 230), 215, 460, 80), "Want some easy money? Sign in to Facebook.", myGUIStyle);
			if(GUI.Button(Rect((native_width/2 - 200), 355, 400, 100), facebookLoginTex, myGUIStyle)){
				FBScript.CallFBLogin();
			};		
		}else{		
		if(FBScript.fbLoggedIn == true && FBScript.fbPosted == false){
			GUI.Label(Rect((native_width/2 - 230), 215, 460, 80), "Want 10% back? Get $" + (bonusMoney / 10) +" by bragging about it:", smallGUIStyle);
			if(GUI.Button(Rect((native_width/2) - 200, 355, 400, 100), facebookShareTex, myGUIStyle)){
				FBScript.bonusMoney = bonusMoney;
				FBScript.BragAboutItem(itemString);
			};
		}else{
			GUI.Label(Rect((native_width/2 - 230), 215, 460, 80), "Congrats, you've shared it with your friends.", smallGUIStyle);
			GUI.DrawTexture(Rect((native_width/2) - 200, 355, 400, 100), facebookShareGrayTex, ScaleMode.ScaleToFit);
		}
		/*
		if(GUI.Button(Rect(480, 375, 300, 75), twitterShareTex, myGUIStyle)){
			Debug.Log("Twitter");
		};
		if(GUI.Button(Rect(760, 375, 300, 75), googleShareTex, myGUIStyle)){
			Debug.Log("G+");
		};*/
		}
	}
}

function LoadXmlFiles(){
	weaponXmlFile = Resources.Load("Data/Weapons");
	weaponXmlText = weaponXmlFile.text;
	recruitXmlFile = Resources.Load("Data/Boys");
	recruitXmlText = recruitXmlFile.text;
	upgradeXmlFile = Resources.Load("Data/Upgrades");
	upgradeXmlText = upgradeXmlFile.text;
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

function SlideWeaponsIn(){
	slidingWeaponsIn = true;
	slidingWeaponsOut = false;
}
function SlideWeaponsOut(){
	slidingWeaponsIn = false;
	slidingWeaponsOut = true;
	weaponsActive = false;
}
function SlideRecruitsIn(){
	slidingRecruitsIn = true;
	slidingRecruitsOut = false;
}
function SlideRecruitsOut(){
	slidingRecruitsIn = false;
	slidingRecruitsOut = true;
	recruitsActive = false;
}
function SlideInfoIn(){
	slidingInfoIn = true;
	slidingInfoOut = false;
}
function SlideInfoOut(){
	slidingInfoIn = false;
	slidingInfoOut = true;
	infoActive = false;
}
function SlideFortIn(){
	slidingFortIn = true;
	slidingFortOut = false;
}
function SlideFortOut(){
	slidingFortIn = false;
	slidingFortOut = true;
	fortActive = false;
}

function ZoomToRecruitOrWeapon(recruitPosition : Vector3){
	//FBScript.fbPosted = false;
	zoomIntoPosition = recruitPosition;
	zoomingIn = true;
	
}

function ZoomOut(){
	var i = 0;
	zoomingOut = true;
	zoomedIn = false;
	
	if(weaponsActive == true){		
		for(i = 0; i < weaponButtonArray.length; i++){
			zoomButtonScript = weaponButtonArray[i].GetComponent("LemonadeZoomButton_Script");
			zoomButtonScript.ResetPosition();
			zoomButtonScript.DeactivateItems();
		}	
	}
	if(recruitsActive == true){		
		for(i = 0; i < recruitButtonArray.length; i++){
			zoomButtonScript = recruitButtonArray[i].GetComponent("LemonadeZoomButton_Script");
			zoomButtonScript.ResetPosition();
			zoomButtonScript.DeactivateItems();
		}	
	}
	if(fortActive == true){		
		for(i = 0; i < upgradeButtonArray.length; i++){
			zoomButtonScript = upgradeButtonArray[i].GetComponent("LemonadeZoomButton_Script");
			zoomButtonScript.ResetPosition();
			zoomButtonScript.DeactivateItems();
		}	
	}	
}

function GetMaxWeaponsAndRecruit(){
	oldHighestUnit = PlayerPrefs.GetInt("highestUnit");
	oldHighestShooter = PlayerPrefs.GetInt("highestShooter");
	oldHighestThrower = PlayerPrefs.GetInt("highestThrower");
}

function ShowSharingScreen(itemName : String, cost : int){
	FBScript.CheckLoginState();
	sharingActive = true;
	itemString = itemName;
	bonusMoney = (cost/10);
	GetComponent.<AudioSource>().PlayOneShot(audioChaChing);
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
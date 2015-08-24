#pragma strict
var mainCamera : GameObject;
var mainCameraScript : InsideFort_Script;
var audioClick : AudioClip;
var audioBuzzer : AudioClip;

var xFrameOffset : float;
var yFrameOffset : float;
var xFrameOffsetArray = [0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75];
var yFrameOffsetArray = [0.5,0.5,0.5,0.5,0.0,0.0,0.0,0.0];
var nextFrameTime : float;
var animationSpeed : float = 0.1;
var i : int;
var FBConsole : GameObject;
var FBScript : InteractiveConsole;
var popUpBGTex : Texture;
var fbLogout : boolean;
var loggedIn : boolean;

var maxLevel : int;
var money : int;

var pressedTex : Texture;

var startTex : Texture;

function Start () {
	mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
	mainCameraScript = mainCamera.GetComponent("InsideFort_Script");
	if(FBScript == null){
		FBScript = GameObject.FindGameObjectWithTag("FacebookConsole").GetComponent("InteractiveConsole");
	}
	
	maxLevel = PlayerPrefs.GetInt("maxLevel");
	money = PlayerPrefs.GetInt("money");
	SetPressedTexture();
	startTex = renderer.material.mainTexture;
}

function Update () {

	yFrameOffset = renderer.material.mainTextureOffset.y;
	xFrameOffset = renderer.material.mainTextureOffset.x;

	if(gameObject.CompareTag("FacebookButton") || gameObject.CompareTag("GoogleButton") || gameObject.CompareTag("TwitterButton")){
		if(i <= 7 && Time.time > nextFrameTime){
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 7){
				i = 0;		
			}
			nextFrameTime = Time.time + animationSpeed;
			renderer.material.mainTextureOffset.y = yFrameOffset;
			renderer.material.mainTextureOffset.x = xFrameOffset;
		}
	}
}

function OnApplicationFocus(focusStatus : boolean) {
    if(focusStatus){
        ResetButton();
    }
}

function ResetButton(){
    renderer.material.mainTexture = startTex;
}

function OnMouseDown(){
    if(FBScript.fbActive == false && mainCameraScript.hasUsername == true /* && gpgScript.gpgActive == false*/){
        audio.PlayOneShot(audioClick);
        renderer.material.mainTexture = pressedTex;
        if(gameObject.CompareTag("Shop")){
            Application.LoadLevel("LemonadeStand");
        }
        if(gameObject.CompareTag("Quit")){
            Application.LoadLevel("MainScreen");
        }
        if(gameObject.CompareTag("FacebookButton")){
            FBScript.ToggleLogin();
        }
        if(gameObject.CompareTag("TwitterButton")){
            Application.LoadLevel("demo");
        }
        if(gameObject.CompareTag("GoogleButton")){		
            FBScript.InitLeaderBoard();
        }
        if(gameObject.CompareTag("Tutorial")){
            PlayerPrefs.SetInt("currentlevel",0);
            mainCameraScript.SlideLoadScreenIn();
        }		
        if(gameObject.CompareTag("Rate")){
            //Application.OpenURL("https://play.google.com/store/apps/details?id=com.TrickBow.NoGirlsAllowed");
            Application.OpenURL("amzn://apps/android?p=com.TrickBow.NoGirlsAllowed");
        }		
    }
}
function SetPressedTexture(){
    if(gameObject.CompareTag("Quit")){
        pressedTex = Resources.Load("images/InsideFort/QuitPressed");
    }
    if(gameObject.CompareTag("Tutorial")){
        pressedTex = Resources.Load("images/InsideFort/TutorialPressed");
    }		
    if(gameObject.CompareTag("Rate")){
        pressedTex = Resources.Load("images/InsideFort/RatePressed");
    }
    if(gameObject.CompareTag("Shop")){
        pressedTex = Resources.Load("images/InsideFort/ShopPressed");
    }
    if(gameObject.CompareTag("FacebookButton")){
        pressedTex = Resources.Load("images/buttons/facebookPressed");
    }
    if(gameObject.CompareTag("GoogleButton")){	
        pressedTex = Resources.Load("images/buttons/GrayLBPressed");
    }
}
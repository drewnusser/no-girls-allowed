#pragma strict
import UnityEngine.SceneManagement;

var mainCamera : GameObject;
var mainCameraScript : InsideFort_Script;
var audioClick : AudioClip;
var audioBuzzer : AudioClip;

var nextFrameTime : float;
var animationSpeed : float = 0.1;
var i : int;
var FBConsole : GameObject;
var FBScript : InteractiveConsole;
var popUpBGTex : Texture;
var fbLogout : boolean;
var loggedIn : boolean;

var ButtonArray : GameObject[];

var maxLevel : int;
var money : int;

var startTex : Texture;

function Start () {
	mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
	mainCameraScript = mainCamera.GetComponent("InsideFort_Script");
	if(GameObject.FindGameObjectWithTag("FacebookConsole") != null){
		FBScript = GameObject.FindGameObjectWithTag("FacebookConsole").GetComponent("InteractiveConsole");
	}
	
	maxLevel = PlayerPrefs.GetInt("maxLevel");
	money = PlayerPrefs.GetInt("money");
	startTex = GetComponent.<Renderer>().material.mainTexture;
}

function Update () {
}

function OnMouseDown(){
    if(!FBScript.fbActive && mainCameraScript.hasUsername /* && gpgScript.gpgActive == false*/){
        GetComponent.<AudioSource>().PlayOneShot(audioClick);
        if(gameObject.CompareTag("Shop")){
            SceneManager.LoadScene("LemonadeStand");
        }
        if(gameObject.CompareTag("Quit")){
            SceneManager.LoadScene("MainScreen");
        }
        if(gameObject.CompareTag("FacebookButton")){
            FBScript.ToggleLogin();
        }
        if(gameObject.CompareTag("TwitterButton")){
            SceneManager.LoadScene("demo");
        }
        if(gameObject.CompareTag("LeaderboardButton")){		
            FBScript.InitLeaderBoard();
        }
        if(gameObject.CompareTag("Tutorial")){
            PlayerPrefs.SetInt("currentlevel",0);
            mainCameraScript.SlideLoadScreenIn();
        }		
        if(gameObject.CompareTag("Rate")){
            Application.OpenURL("https://play.google.com/store/apps/details?id=com.TrickBow.NoGirlsAllowed");
            //Application.OpenURL("amzn://apps/android?p=com.TrickBow.NoGirlsAllowed");
        }		
    }
}
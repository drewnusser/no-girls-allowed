#pragma strict
import UnityEngine.SceneManagement;

public static var instance : MusicSingleton;
public var musicMainMenu : AudioClip;
public var musicLevel1 : AudioClip;
public var lastScene : int;

function Awake(){
	//AudioListener.pause = false;
   
   if ( instance != null && instance != this ) 
       {
         Destroy( this.gameObject );
         return;
       } 
       else 
       {
         instance = this;
       }
   
   DontDestroyOnLoad(this.gameObject);
}


function OnEnable(){
	SceneManager.sceneLoaded += OnSceneLoaded;
}

function OnDisable(){
	SceneManager.sceneLoaded -= OnSceneLoaded;
}
// Use this for initialization
function OnSceneLoaded (scene : Scene, mode: LoadSceneMode) {
	Time.timeScale = 1;
	lastScene = PlayerPrefs.GetInt("lastScene");
	
	if(lastScene == 2){
		if(scene.name != "Main"){
			AudioListener.pause = false;
			GetComponent.<AudioSource>().clip = musicMainMenu;
			GetComponent.<AudioSource>().Play();
		}
	}
	GetComponent.<AudioSource>().loop = true;
	
	if(scene.name == "Main"){
		AudioListener.pause = false;
		GetComponent.<AudioSource>().Stop();
	}
	
	if(scene.name != "Main"){	
		var admobObject = GameObject.FindGameObjectWithTag("Admob");
		Destroy(admobObject);
	}
	PlayerPrefs.SetInt("lastScene", scene.buildIndex);
}

function Update(){
	transform.position = Camera.main.transform.position;
}
#pragma strict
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

function OnLevelWasLoaded(level : int){
	Time.timeScale = 1;
	lastScene = PlayerPrefs.GetInt("lastScene");
	
	if(lastScene == 2){
		if(level != 2){
			AudioListener.pause = false;
			GetComponent.<AudioSource>().clip = musicMainMenu;
			GetComponent.<AudioSource>().Play();
		}
	}
	GetComponent.<AudioSource>().loop = true;
	
	if(level == 2){
		AudioListener.pause = false;
		GetComponent.<AudioSource>().Stop();
	}
	
	if(level != 2){	
		var admobObject = GameObject.FindGameObjectWithTag("Admob");
		Destroy(admobObject);
	}
	PlayerPrefs.SetInt("lastScene", level);
	/*
	switch(level)
    {
       case 0 :
         this.GetComponent.<AudioSource>().Stop();
       break;
 
       case 1 :
         //GetComponent.<AudioSource>().clip = musicMainMenu;
       break;
 
       case 2 :
       	GetComponent.<AudioSource>().Stop();
         GetComponent.<AudioSource>().clip = musicLevel1;
         GetComponent.<AudioSource>().Play();
       break;
       
       case 3 :
         //GetComponent.<AudioSource>().clip = musicMainMenu;
       break;
       
       case 4 :
         //GetComponent.<AudioSource>().clip = musicMainMenu;
       break;
 
    }*/
}

function Update(){
}
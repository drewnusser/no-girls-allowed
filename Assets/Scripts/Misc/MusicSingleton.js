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
			audio.clip = musicMainMenu;
			audio.Play();
		}
	}
	audio.loop = true;
	
	if(level == 2){
		AudioListener.pause = false;
		audio.Stop();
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
         this.audio.Stop();
       break;
 
       case 1 :
         //audio.clip = musicMainMenu;
       break;
 
       case 2 :
       	audio.Stop();
         audio.clip = musicLevel1;
         audio.Play();
       break;
       
       case 3 :
         //audio.clip = musicMainMenu;
       break;
       
       case 4 :
         //audio.clip = musicMainMenu;
       break;
 
    }*/
}

function Update(){
}
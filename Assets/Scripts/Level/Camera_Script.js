#pragma strict
import UnityEngine.UI;
import UnityEngine.SceneManagement;

var speed : int = 10;
var collidedWith : GameObject;

public var audioChaChing : AudioClip;
public var audioCelebrate : AudioClip;
public var audioClick : AudioClip;
public var audioTimeOut : AudioClip;
public var audioBuzzer : AudioClip;
public var playedCelebration : boolean;

//Girl/Boy Audio
var audioStick : AudioClip;
var audioSlap : AudioClip;
var audioLick : AudioClip;
var audioBerthaFighting : AudioClip;
var audioBerthaCrying : AudioClip;
var audioWitchCackle : AudioClip;
var audioGirlFall : AudioClip;
var audioBerthaFall : AudioClip;
var audioPaintball : AudioClip;
var audioEllieFall : AudioClip;
var audioMikeyWalk : AudioClip;
var audioMikeyAttack : AudioClip;
var audioFall : AudioClip;
var audioElectrocute : AudioClip;
var audioDogAttack : AudioClip;
var audioDogFall : AudioClip;
var audioCannon : AudioClip;

//Fort Audio
var audioCrash1 : AudioClip;
var audioBoysFalling1 : AudioClip;
var audioCrash2 : AudioClip;
var audioBoysFalling2 : AudioClip;
var audioPopUp : AudioClip;
var audioWahOh : AudioClip;
var audioTruce : AudioClip;
var audioSplat : AudioClip;

//Fort Boy Audio
var audioGoGetEm : AudioClip;
var audioGoGoGo : AudioClip;
var audioFire : AudioClip;
var audioSlingShot : AudioClip;
var audioPaintballGun : AudioClip;
var audioSpitWad : AudioClip;

//Variables for GUI
var timedOut : boolean;
var showedTimedOutPanel : boolean;

//Cards
var oldPowerCards : int;
var oldHealthCards : int;
var oldTimeCards : int;
var oldPopCards : int;
var oldSpreadCards : int;
var oldSlowCards : int;

var slowCardActive : boolean;
var slowTimeStarted : boolean;
var slowStartTime : float;
var powerCardActive : boolean;
var powerTimeStarted : boolean;
var powerStartTime : float;
var spreadCardActive : boolean;
var spreadTimeStarted : boolean;
var spreadStartTime : float;
var popCardActive : boolean;
var popTimeStarted : boolean;
var popStartTime : float;

var thrownObjectHitTex : Texture;
var appleTex : Texture;
var acornTex : Texture;
var spitWadTex : Texture;
var balloonTex : Texture;
var paintballTex : Texture;
var diaperTex : Texture;
var isPaused : boolean = false;
var savedTimeScale : float;
var fortBoy1 : GameObject;
var fortBoy2 : GameObject;
var start : GameObject;
private var startTime = 0.1;
var powerSlider : float = 0.0;
var mySkin : GUISkin;
var maxPowerFloat : float;
var selectedItemClass : String = "shotObject";
var loadScreenTexture : Sprite;
var girl : GameObject;

//Variables for Button Clicks
var boy : GameObject;
var newBoy : GameObject;
var couch : GameObject;
var newCouch : GameObject;
var boyScript : Boy_Script;
var fortBoyScript : FortBoy_Script;
var fortBoyScript2 : FortBoy_Script;
var selectedItem : String = "Acorn";
var selectedItemString : String;
var preview : GameObject;
var houseScript : Roof_Script;
var house : GameObject;
var hills : GameObject;
var hills2 : GameObject;
var grassHolder : GameObject;
var mountains : GameObject;
var trail : GameObject;
var bush : GameObject;
var fort : GameObject;
var fortScript : Fort_Script;
public var zooming : boolean;
var lostPoint : Vector3;
var wonPoint : Vector3;
var cameraZoomSpeed : float = 0.1;
var nextFrameTime : float;
var nextZoomFrameTime : float;
var won : boolean;
var lost : boolean;
var statusUpdated : boolean;

//Pinch to zoom
var zoomSpeed : int = 1;
var MINSCALE : float = 7.2F;
var MAXSCALE : float = 16.8F;
var minPinchSpeed : float = 5.0F;
var varianceInDistances : float = 5.0F;
var touchDelta : float = 0.0F;
var prevDist : Vector2 = new Vector2(0,0);
var curDist : Vector2 = new Vector2(0,0);
var speedTouch0 : float = 0.0F;
var speedTouch1 : float = 0.0F;
var startingDistance : Vector2 = new Vector2(0,0);
var dblClkZoomIn : boolean;
var dblClkZoomOut : boolean;
var dblClkStart : float;

//Tutorial
var tutorialSequence : int;
var tutorialStarted : boolean;
var tutorialActive : boolean;
var sentTutorialBoy : boolean;
var timeForBoy : float;
var waitingForAction : boolean;
var tutorialFinished : boolean;
var sliderCountStart : float;
public var tutorialRotate : Sprite;
public var tutorialTap : Sprite;

//Stats board
var popPoints : float;
var startingFortHealth : float;
var totalPoints : int;
var fortLevel : int;

var myTime : float;
var nextPointTime : float;

//Player Prefs
var username : String;
var maxLevel : int;
var money : int;
var maxPopPoints : float;
var popPointsLevel : int;
var highUnit : int;
var highShooter : int;
var highThrower : int;
var currentLevel : int;
var unlockedRosebush : int;
var unlockedCouch : int;
var oldMoney : int;
var thisUnit : String;
var thisWeapon : String;

var fortBoyCaller : GameObject;
var fortBoyCallerScript : FortBoy_Script;

var healthBarWidthMultiplier : float;
var popBarWidthMultiplier : float;
var girlGenerator : GameObject;
var girlGeneratorScript : GirlGenerator_Script;

var threwCouch : boolean;

var newFBConsole : GameObject;
var FBConsole : GameObject;
var FBScript : InteractiveConsole;
var fbActive : boolean;

//Timer stufffloat minutes = 5;
var minutes : float = 5;
var seconds : float = 0;
var miliseconds : float = 0;

var slidingTimeIn : boolean;
var slidingLostIn : boolean;
var slidingWonIn : boolean;
var lastLevel : int;
var doneLoadingTextures : boolean;
var loadScreenString : String;

//Card Textures;
public var powerCard : Sprite;
public var popCard : Sprite;
public var slowCard : Sprite;
public var spreadCard : Sprite;

function Start () {
	if(GameObject.Find("MusicHolder") != null){
		lastLevel = GameObject.Find("MusicHolder").GetComponent(MusicSingleton).lastScene;
	}

	Time.timeScale = 1.0;

	if(PlayerPrefs.GetInt("currentlevel") == 0){
		tutorialSequence = 1;
	}

	PlayerPrefs.SetString("SelectedWeapon", "Acorn");
	PlayerPrefs.SetString("SelectedWeaponType", "shotObject");
	
	//Set up coroutines to help with memory issues
	yield SetGameObjects();
	yield SetPlayerPrefs();
    yield BuildTrajectory("shotObject");
	yield LoadGirlAndBoyAudioFiles();
	yield LoadFortAudioFiles();
	yield LoadFortBoyAudioFiles();
	yield LoadGUITextures();
	yield SetPopPoints();
	yield LoadGirlGenerator();

	if(unlockedRosebush == 1 && currentLevel != 0){
		SpawnRosebush();
	}	
    
	fbActive = true;
	lostPoint = Vector3(-14.5, -2, 4);
	wonPoint = Vector3(-12.3, 2.2, 4);
	statusUpdated = false;
	
	oldMoney = money;
	startingFortHealth = fortScript.startHealth;
	
	popPoints = 1;
	healthBarWidthMultiplier = startingFortHealth / 4;
	popBarWidthMultiplier = maxPopPoints / 4;

	GameObject.Find("LoadingImage").GetComponent.<Animator>().SetTrigger("SlideOut");
}

public function RestartLevel(){
	Time.timeScale = 1.0f;
	GameObject.Find("LoadingImage").GetComponent.<Animator>().SetTrigger("SlideIn");
	//SceneManager.LoadScene("Main");
}

public function NextLevel(){
	PlayerPrefs.SetInt("currentlevel", currentLevel + 1);
	Time.timeScale = 1.0f;
	GameObject.Find("LoadingImage").GetComponent.<Animator>().SetTrigger("SlideIn");
}

public function QuitLevel(){
	SceneManager.LoadScene("InsideFort");
}

public function LemonadeStand(){
	SceneManager.LoadScene("LemonadeStand");
}

function SetPlayerPrefs(){
	username = PlayerPrefs.GetString("username");
	maxLevel = PlayerPrefs.GetInt("level");
	currentLevel = PlayerPrefs.GetInt("currentlevel");
	money = PlayerPrefs.GetInt("money");
	popPointsLevel = PlayerPrefs.GetInt("popPointsLevel");
	highUnit = PlayerPrefs.GetInt("highestUnit");
	highShooter = PlayerPrefs.GetInt("highestShooter");
	highThrower = PlayerPrefs.GetInt("highestThrower");
	unlockedRosebush = PlayerPrefs.GetInt("unlockedRosebush");
	unlockedCouch = PlayerPrefs.GetInt("unlockedCouch");
	fortLevel = PlayerPrefs.GetInt("fortLevel");
	yield;
}

function SetGameObjects(){
	if(GameObject.FindGameObjectWithTag("FacebookConsole") != null){
		FBConsole = GameObject.FindGameObjectWithTag("FacebookConsole");
		FBScript = FBConsole.GetComponent("InteractiveConsole");
	}
	fortBoyCaller = GameObject.FindGameObjectWithTag("Caller");
	fortBoyCallerScript = fortBoyCaller.GetComponent("FortBoy_Script");
	fortBoy1 = GameObject.FindGameObjectWithTag("FortBoy1");
	fortBoy2 = GameObject.FindGameObjectWithTag("FortBoy2");
	house = GameObject.FindGameObjectWithTag("Roof");
	houseScript = house.GetComponent("Roof_Script");
	mountains = GameObject.FindGameObjectWithTag("Mountains");
	hills = GameObject.FindGameObjectWithTag("Hills");
	hills2 = GameObject.FindGameObjectWithTag("Hills2");
	fort = GameObject.FindGameObjectWithTag("Fort");
	fortScript = fort.GetComponent("Fort_Script");
	bush = GameObject.FindGameObjectWithTag("Bush");
	yield;
}

function LoadGirlGenerator(){
	girlGenerator = GameObject.FindGameObjectWithTag("GirlGenerator");
	girlGeneratorScript = girlGenerator.GetComponent(GirlGenerator_Script);
	doneLoadingTextures = true;
	yield;
}

function Update () {
	hills.transform.position.x = transform.position.x * (.1);
	hills2.transform.position.x = transform.position.x * (.3);
	mountains.transform.position.x = transform.position.x * (.4);
	bush.transform.position.x = transform.position.x * (-.1);
	
	if(Input.GetKeyDown(KeyCode.Escape)) {
		if(!isPaused){
			SlidePauseIn();
		}else{
			UnPauseGame();
		}
	}

	if(minutes > 0 || seconds > 0){
		if(won == false && lost == false)
		//Timer
		if(miliseconds <= 0){
			if(seconds <= 0){
				minutes--;
				seconds = 59;
			}
			else if(seconds >= 0){
				seconds--;
			}
			miliseconds = 100;
		}
		miliseconds -= Time.deltaTime * 100;
	}
	if(minutes == 0 && seconds == 0){
		if(timedOut == false){
			TimeOut();
		}
	}
	
	if(popCardActive == true && popTimeStarted == false){
		popTimeStarted = true;
		popStartTime = Time.time;
	}
	if(popCardActive){
		if(Time.time - popStartTime >= 20){
			popCardActive = false;
			popTimeStarted = false;
			GameObject.Find("PopCard").transform.Find("TimerBG").GetComponent.<RectTransform>().localScale = new Vector3(0,0,0);
			GameObject.Find("PopCard").GetComponent.<Image>().sprite = popCard;
		}else{
			GameObject.Find("PopCard").transform.Find("TimerBG").transform.Find("Timer").GetComponent.<RectTransform>().sizeDelta = new Vector3(160f - (Time.time - popStartTime) * 8f, 8f, 1f);
			if(GameObject.Find("PopCard").transform.Find("TimerBG").GetComponent.<RectTransform>().localScale.x == 0){
				GameObject.Find("PopCard").transform.Find("TimerBG").GetComponent.<RectTransform>().localScale = new Vector3(1f,1f,1f);
			}	
		}
	}
	if(slowCardActive == true && slowTimeStarted == false){
		slowTimeStarted = true;
		slowStartTime = Time.time;
	}
	if(slowCardActive){
		if(Time.time - slowStartTime >= 20){
			slowCardActive = false;
			slowTimeStarted = false;
			GameObject.Find("SlowCard").transform.Find("TimerBG").GetComponent.<RectTransform>().localScale = new Vector3(0,0,0);
			GameObject.Find("SlowCard").GetComponent.<Image>().sprite = slowCard;
		}else{
			GameObject.Find("SlowCard").transform.Find("TimerBG").transform.Find("Timer").GetComponent.<RectTransform>().sizeDelta = new Vector3(160f - (Time.time - slowStartTime) * 8f, 8f, 1f);
			if(GameObject.Find("SlowCard").transform.Find("TimerBG").GetComponent.<RectTransform>().localScale.x == 0){
				GameObject.Find("SlowCard").transform.Find("TimerBG").GetComponent.<RectTransform>().localScale = new Vector3(1f,1f,1f);
			}	
		}
	}
	if(powerCardActive == true && powerTimeStarted == false){
		powerTimeStarted = true;
		powerStartTime = Time.time;
	}
	if(powerCardActive){
		if(Time.time - powerStartTime >= 20){
			powerCardActive = false;
			powerTimeStarted = false;
			GameObject.Find("PowerCard").transform.Find("TimerBG").GetComponent.<RectTransform>().localScale = new Vector3(0,0,0);
			GameObject.Find("PowerCard").GetComponent.<Image>().sprite = powerCard;
			//GameObject.Find("PowerCard")
		}else{
			GameObject.Find("PowerCard").transform.Find("TimerBG").transform.Find("Timer").GetComponent.<RectTransform>().sizeDelta = new Vector3(160f - (Time.time - powerStartTime) * 8f, 8f, 1f);
			if(GameObject.Find("PowerCard").transform.Find("TimerBG").GetComponent.<RectTransform>().localScale.x == 0){
				GameObject.Find("PowerCard").transform.Find("TimerBG").GetComponent.<RectTransform>().localScale = new Vector3(1f,1f,1f);
			}	
		}
	}
	if(spreadCardActive == true && spreadTimeStarted == false){
		spreadTimeStarted = true;
		spreadStartTime = Time.time;
	}
	if(spreadCardActive){
		if(Time.time - spreadStartTime >= 20){
			spreadCardActive = false;
			spreadTimeStarted = false;
			GameObject.Find("SpreadCard").transform.Find("TimerBG").GetComponent.<RectTransform>().localScale = new Vector3(0,0,0);
			GameObject.Find("SpreadCard").GetComponent.<Image>().sprite = spreadCard;
		}else{
			GameObject.Find("SpreadCard").transform.Find("TimerBG").transform.Find("Timer").GetComponent.<RectTransform>().sizeDelta = new Vector3(160f - (Time.time - spreadStartTime) * 8f, 8f, 1f);
			if(GameObject.Find("SpreadCard").transform.Find("TimerBG").GetComponent.<RectTransform>().localScale.x == 0){
				GameObject.Find("SpreadCard").transform.Find("TimerBG").GetComponent.<RectTransform>().localScale = new Vector3(1f,1f,1f);
			}	
		}
	}
	
	if(!isPaused && !lost && !won){
	
		//Adding popularity points
		if(Time.time > nextPointTime && popPoints < maxPopPoints){
			if(popCardActive){
				popPoints += 2;
			}
			else{
				popPoints += 1;
			}
			nextPointTime = Time.time + .1;
		}
	
	    //double tap/click to zoom    
		if(Input.GetMouseButtonUp(0)){
			if(Input.mousePosition.x < 900 && Input.mousePosition.y > 200){
				if((Time.time - dblClkStart) < 0.3f){
					OnDoubleClick();
					dblClkStart = -1;
				}else{
					dblClkStart = Time.time;
				}
			}
		}
		if(Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Stationary){
			if(Input.GetTouch(0).position.x < (Screen.width * .85) && Input.GetTouch(0).position.y > (Screen.height * .15) && Input.GetTouch(0).tapCount == 2){
				if((Time.time - dblClkStart) < 0.3f){
					OnDoubleClick();
					dblClkStart = -1;
				}else{
					dblClkStart = Time.time;
				}
			}
		}
	
		if(GetComponent.<Camera>().orthographicSize > 16.8){
			GetComponent.<Camera>().orthographicSize = 16.8;
			dblClkZoomOut = false;
		}
		if(GetComponent.<Camera>().orthographicSize < 7.2){
			GetComponent.<Camera>().orthographicSize = 7.2;
			dblClkZoomIn = false;
			transform.position.y = 0;
		}
        
        //Set up movement when no touch/click events are happening
	    if(dblClkZoomIn == false && dblClkZoomOut == false){
	        if(GetComponent.<Camera>().orthographicSize > 7.2 && GetComponent.<Camera>().orthographicSize <= 11.1999999){
    			GetComponent.<Camera>().orthographicSize -= .4;
    		}
    		if(GetComponent.<Camera>().orthographicSize < 16.8 && GetComponent.<Camera>().orthographicSize >= 11.2){
    			GetComponent.<Camera>().orthographicSize += .4;
    		}
    		if(GetComponent.<Camera>().orthographicSize == 16.8){
    			transform.position.x = -2;
    			transform.position.y = 6;
    		}
			
			//allow scrolling if camera is sized at 7.2
			if(GetComponent.<Camera>().orthographicSize == 7.2){
				if(Input.GetAxis("Horizontal") > 0){
					if(collidedWith != null && collidedWith.CompareTag("Right Border")){
						return;
					}
					transform.Translate(Vector3(1 * speed * Time.deltaTime, 0, 0));
				}
				
				if(Input.GetAxis("Horizontal") < 0){
					if(collidedWith != null && collidedWith.CompareTag("Left Border")){
						return;
					}
					transform.Translate(Vector3(-1 * speed * Time.deltaTime, 0, 0));
				}
				
				//accelerometer stuff
				var dir : Vector3 = Vector3.zero;
			    dir.x = Input.acceleration.x;
			    if(transform.position.x > 10.0 || transform.position.x < -10.0){
			    	dir *= Time.deltaTime * (.5);
			    }
				else if(transform.position.x > 5.0 || transform.position.x < -5.0){
			    	dir *= Time.deltaTime * (1.5);
			    }else{
			    	dir *= Time.deltaTime * (3);    	
			    }
			    if(transform.position.x > 11){
			    	transform.position.x = 11;
			    }
			    if(transform.position.x < -11){
			    	transform.position.x = -11;
			    }
			    if(transform.position.x <= 11 && transform.position.x >= -11){
			    	transform.Translate (dir * speed);
			    }
		    }
		}
    }
    
	if(timedOut == true && slidingTimeIn == false){
		SlideTimeIn();
	}

    if(lost == false && won == false && dblClkZoomOut == true){
		transform.position = Vector3.Lerp(transform.position, Vector3(-2, 6, 4), Time.deltaTime * 5.0);
        transform.position.y = (GetComponent.<Camera>().orthographicSize - 7.2) * .75;
    	if(GetComponent.<Camera>().orthographicSize < 16.8){
    		GetComponent.<Camera>().orthographicSize += .4;
    		//nextZoomFrameTime += cameraZoomSpeed;
    	}
    }
    if(lost == false && won == false && dblClkZoomIn == true){
		transform.position = Vector3.Lerp(transform.position, Vector3(0, 0, 4), Time.deltaTime * 5.0);
        transform.position.y = (GetComponent.<Camera>().orthographicSize - 7.2) * .75;
    	if(GetComponent.<Camera>().orthographicSize > 7.2){
    		GetComponent.<Camera>().orthographicSize -= .4;
    		//nextZoomFrameTime += cameraZoomSpeed;
    	}
    }
    
    
    if(lost == true && zooming == true && Time.time > nextFrameTime){
		transform.position = Vector3.Lerp(transform.position, lostPoint, Time.deltaTime * 5.0);
    	if(GetComponent.<Camera>().orthographicSize > 3.5){
    		GetComponent.<Camera>().orthographicSize -= .1;
    		nextFrameTime += cameraZoomSpeed;
    	}
    }
    if(won == true && zooming == true && Time.time > nextFrameTime){
		transform.position = Vector3.Lerp(transform.position, wonPoint, Time.deltaTime * 5.0);
    	if(GetComponent.<Camera>().orthographicSize > 3.5){
    		GetComponent.<Camera>().orthographicSize -= .1;
    		nextFrameTime += cameraZoomSpeed;
    	}
    }
}

function OnDoubleClick(){
	if(currentLevel != 0 || tutorialSequence == 3 || tutorialFinished){
		if(GetComponent.<Camera>().orthographicSize == 16.8){
			dblClkZoomIn = true;
		}
		if(GetComponent.<Camera>().orthographicSize == 7.2){
			dblClkZoomOut = true;
		}
	}
}

function OnCollisionEnter(col : Collision){
	collidedWith = col.gameObject;
}

function OnCollisionExit(col : Collision){
	collidedWith = null;
}

function LoadFortAudioFiles(){
	audioCrash1 = Resources.Load("Audio/fortcrash1");
	audioBoysFalling1 = Resources.Load("Audio/boysfalling1");
	audioCrash2 = Resources.Load("Audio/fortcrash2");
	audioBoysFalling2 = Resources.Load("Audio/boysfalling2");;
	audioPopUp = Resources.Load("Audio/boyspopup");
	audioWahOh = Resources.Load("Audio/wahoh");
	audioTruce = Resources.Load("Audio/truce");
	audioSplat = Resources.Load("Audio/splat");
	yield;
}

function LoadFortBoyAudioFiles(){
	audioGoGetEm = Resources.Load("Audio/gogetem");
	audioGoGoGo = Resources.Load("Audio/gogogo");
	audioFire = Resources.Load("Audio/fire");
	audioPaintballGun = Resources.Load("Audio/paintball");;
	audioSpitWad = Resources.Load("Audio/spitwad");
	audioSlingShot = Resources.Load("Audio/slingshot");
	yield;
}

function LoadGirlAndBoyAudioFiles(){
	audioStick = Resources.Load("Audio/stickhit");
	audioSlap = Resources.Load("Audio/slap");
	audioLick = Resources.Load("Audio/lick");
	audioBerthaFighting = Resources.Load("Audio/berthafighting");
	audioBerthaCrying = Resources.Load("Audio/berthacrying");
	audioWitchCackle = Resources.Load("Audio/WitchCackle");
	audioGirlFall = Resources.Load("Audio/girlfall");
	audioBerthaFall = Resources.Load("Audio/boyfall");
	audioPaintball = Resources.Load("Audio/paintball");
	audioEllieFall = Resources.Load("Audio/elephantfalling");
	audioMikeyWalk = Resources.Load("Audio/mikeywalk");
	audioMikeyAttack = Resources.Load("Audio/mikeyattack");
	audioFall = Resources.Load("Audio/boyfall");
	audioElectrocute = Resources.Load("Audio/electrocute");
	audioDogAttack = Resources.Load("Audio/dogattack");
	audioDogFall = Resources.Load("Audio/dogfall");
	audioCannon = Resources.Load("Audio/cannon");	
	yield;
}

function LoadGUITextures(){
	thrownObjectHitTex = Resources.Load("images/spritesheets/rangedobjects/hit");
	yield;
}


var boyIndex : int;
var shooterIndex : int;
var throwerIndex : int;
var levelString : String;

function OnGUI(){

	UpdateTimer();

	powerSlider = GameObject.Find("TargetSlider").GetComponent.<Slider>().value;

	if(isPaused == false && won == false && lost == false){
		if(powerSlider >= 1){
			if(PlayerPrefs.GetString("SelectedWeaponType") == "thrownObject"){
				ShowTrajectory(powerSlider, -14.0, "thrownObject");
			}
			if(PlayerPrefs.GetString("SelectedWeaponType") == "shotObject" || PlayerPrefs.GetString("SelectedWeaponType") == "couch"){
				ShowTrajectory(powerSlider, -12.0, PlayerPrefs.GetString("SelectedWeaponType"));
			}
		}
	}
	
	if(isPaused == true && won == false && lost == false && timedOut == false){
		if(GameObject.Find("TargetSlider").GetComponent.<Slider>().value != 0){
			GameObject.Find("TargetSlider").GetComponent.<Slider>().value = 0;
		}
	}
	
	if(doneLoadingTextures){
		//Tutorial Stuff
		if(currentLevel == 0){
			if(sliderCountStart > 0.0 && Time.time - sliderCountStart >= 3 && tutorialSequence == 9){			
				waitingForAction = false;
				tutorialSequence = 10;
				ShowTutorial();
			}
			if(GetComponent.<Camera>().orthographicSize > 16.8){
				if(tutorialSequence == 3){
					waitingForAction = false;
					tutorialSequence = 4;
					ShowTutorial();
				}
			}
			if(sentTutorialBoy && tutorialSequence == 8){
				if(Time.time - timeForBoy > 4.0 && GameObject.Find("TutorialPanel").GetComponent.<RectTransform>().sizeDelta.x < 100f){
					waitingForAction = false;
					tutorialSequence = 9;
					ShowTutorial();
				}
			}
		}
	}
}

public function FireWeapon(){
	if(PlayerPrefs.GetString("SelectedWeaponType") == "couch"){
		HideTrajectory(-12.0);
		
		if(powerSlider > 0.0){
			if(won == false && lost == false){
				fortBoyScript2 = fortBoy2.GetComponent("FortBoy_Script");
				fortBoyScript = fortBoy1.GetComponent("FortBoy_Script");
				fortBoyScript.PushCouch();
				fortBoyScript2.PushCouch();
				fortBoyCallerScript.PushCouch();
				fortBoyCallerScript.PlayCouchAudio();
				SpawnCouch();
				GameObject.Find("TargetSlider").GetComponent.<Slider>().value = 0.0;
				threwCouch = true;
				PlayerPrefs.SetString("SelectedWeaponType", "shotObject");
				PlayerPrefs.SetString("SelectedWeapon", "Acorn");
			}else{				
				GameObject.Find("TargetSlider").GetComponent.<Slider>().value = 0.0;
			}
			if(tutorialStarted && tutorialSequence == 9){
				sliderCountStart = Time.time;
			}
		}
	}
	else{
		if(PlayerPrefs.GetString("SelectedWeaponType") == "thrownObject"){
			HideTrajectory(-14.0);
		}
		if(PlayerPrefs.GetString("SelectedWeaponType") == "shotObject"){
			HideTrajectory(-12.0);
		}	
		if(powerSlider > 0.0){
			if(PlayerPrefs.GetString("SelectedWeaponType") == "thrownObject"){
				fortBoyScript = fortBoy2.GetComponent("FortBoy_Script");
			}
			if(PlayerPrefs.GetString("SelectedWeaponType") == "shotObject"){
				fortBoyScript = fortBoy1.GetComponent("FortBoy_Script");
			}
			if(won == false && lost == false && fortBoyScript.hiding == false){
				if(currentLevel != 0){
					fortBoyScript.Fire(PlayerPrefs.GetString("SelectedWeapon"), PlayerPrefs.GetString("SelectedWeaponType"), powerSlider);
					fortBoyCallerScript.PlayFire();
					fortBoyScript.PlayWeaponAudio();
					GameObject.Find("TargetSlider").GetComponent.<Slider>().value = 0.0;
				}else{ //if it is the tutorial & sequence is 9, fire & start timer
					if(tutorialSequence == 9){
						sliderCountStart = Time.time;
						fortBoyScript.Fire(PlayerPrefs.GetString("SelectedWeapon"), PlayerPrefs.GetString("SelectedWeaponType"), powerSlider);
						fortBoyCallerScript.PlayFire();
						fortBoyScript.PlayWeaponAudio();
					}
					GameObject.Find("TargetSlider").GetComponent.<Slider>().value = 0.0;			
				}
			}else{				
				GameObject.Find("TargetSlider").GetComponent.<Slider>().value = 0.0;
			}
		}
	}
}

public function SendNewBoy(){
	if(isPaused == false && won == false && lost == false && sentTutorialBoy == false){
		GetComponent.<AudioSource>().PlayOneShot(audioClick);
		newBoy = Instantiate(boy, Vector3(-18.5, -3, 3.3), Quaternion.identity);
		boyScript = newBoy.GetComponent("Boy_Script");
		boyScript.SetBoy(PlayerPrefs.GetString("BoyString"));
		//popPoints -= PlayerPrefs.GetInt("CurrentRequiredPopPoints");
		fortBoyCallerScript.PlayGoGoGo();
		if(tutorialStarted == true && tutorialSequence == 8){
			sentTutorialBoy = true;
			timeForBoy = Time.time;
		}
	}
}

public function ClickTimeCard(){
	slidingTimeIn = false;
	if(timedOut){
		timedOut = false;
		GameObject.Find("TimedOutPanel").GetComponent.<Animator>().SetTrigger("SlideOut");
	}
	if(PlayerPrefs.GetInt("TimeCard") > 0){
		PlayerPrefs.SetInt("TimeCard", PlayerPrefs.GetInt("TimeCard") - 1);
	}
	else{
		GetComponent.<AudioSource>().PlayOneShot(audioBuzzer);
	}
	minutes += 2;
	if(isPaused){
		UnPauseGame();
	}
}

public function ClickSlowCard(){
	if(PlayerPrefs.GetInt("SlowCard") > 0){
		PlayerPrefs.SetInt("SlowCard", PlayerPrefs.GetInt("SlowCard") -1);
		slowCardActive = true;
	}
	else{
		GetComponent.<AudioSource>().PlayOneShot(audioBuzzer);
	}
}

public function ClickPopCard(){
	if(PlayerPrefs.GetInt("PopCard") > 0){
		PlayerPrefs.SetInt("PopCard", PlayerPrefs.GetInt("PopCard") -1);
		popCardActive = true;
	}
	else{
		GetComponent.<AudioSource>().PlayOneShot(audioBuzzer);
	}
}

public function ClickHealthCard(){
	if(PlayerPrefs.GetInt("HealthCard") > 0){
		PlayerPrefs.SetInt("HealthCard", PlayerPrefs.GetInt("HealthCard") -1);
		fortScript.health += (startingFortHealth * .5);
	}
	else{
		GetComponent.<AudioSource>().PlayOneShot(audioBuzzer);
	}
}

public function ClickSpreadCard(){
	if(PlayerPrefs.GetInt("SpreadCard") > 0){
		PlayerPrefs.SetInt("SpreadCard", PlayerPrefs.GetInt("SpreadCard") -1);
		spreadCardActive = true;
	}
	else{
		GetComponent.<AudioSource>().PlayOneShot(audioBuzzer);
	}
}

public function ClickPowerCard(){
	if(PlayerPrefs.GetInt("PowerCard") > 0){
		PlayerPrefs.SetInt("PowerCard", PlayerPrefs.GetInt("PowerCard") -1);
		powerCardActive = true;
	}
	else{
		GetComponent.<AudioSource>().PlayOneShot(audioBuzzer);
	}
}

function HandleTutorialOKPress(){
	if(tutorialSequence == 1){
		GameObject.Find("TutorialText").GetComponent.<Text>().text = "To scroll, simply tilt the screen left and right. Hit OK to try it out.";
		GameObject.Find("TutorialImage").GetComponent.<Image>().sprite = tutorialRotate;
		GameObject.Find("TutorialImage").GetComponent.<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
	}
	else if(tutorialSequence == 2){
		GameObject.Find("TutorialRotate").GetComponent.<Image>().enabled = true;
		GameObject.Find("TutorialText").GetComponent.<Text>().text = "Good job!\nNow if you want a wider view of the level, just double tap anywhere on the screen. Press OK to give it a shot.";
		GameObject.Find("TutorialImage").GetComponent.<RectTransform>().localScale = new Vector3(0, 0, 0);
		WaitForAction("tilt");
		UnPauseGame();
	}
	else if(tutorialSequence == 3){
		GameObject.Find("TutorialText").GetComponent.<Text>().text = "You're a natural!\nNow that you can see what's going on, take a gander at that playhouse over there.";
		GameObject.Find("TutorialRotate").GetComponent.<Image>().enabled = false;
		GameObject.Find("TutorialTappy").GetComponent.<Image>().enabled = true;
		GameObject.Find("TutorialImage").GetComponent.<RectTransform>().localScale = new Vector3(0, 0, 0);
		WaitForAction("doubleclick");
		UnPauseGame();
	}
	else if(tutorialSequence == 4){
		GameObject.Find("TutorialText").GetComponent.<Text>().text = "The goal is to take down that house before the girls destroy your tree fort.";
		GameObject.Find("TutorialTappy").GetComponent.<Image>().enabled = false;
	}
	else if(tutorialSequence == 5){
		GameObject.Find("TutorialText").GetComponent.<Text>().text = "Speaking of girls, here comes a little brat right now - and man does she look mean!";
		GameObject.Find("ArrowHolderHouse").GetComponent.<RectTransform>().localScale = new Vector3(0, 0, 0);
		girlGeneratorScript.randomGirl = "Elmyra";
		girlGeneratorScript.GenerateGirl();
	}
	else if(tutorialSequence == 6){
		GameObject.Find("TutorialText").GetComponent.<Text>().text = "You have 2 ways to deal with these little troublemakers - weapons and recruits.";
	}
	else if(tutorialSequence == 7){
		GameObject.Find("TutorialText").GetComponent.<Text>().text = "To send out a recruit, you're gonna need enough popularity points - these are shown in the blue bar beneath your health.  When you have enough, just click on the button.  Click OK when you're ready to try.";
		GameObject.Find("ArrowHolderBoy").GetComponent.<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
	}
	else if(tutorialSequence == 8){
		GameObject.Find("TutorialText").GetComponent.<Text>().text = "He looks like he's ready to kick some butt. Now, to use your weapons, click the button to select it, and then pull back on the target on the bottom to choose the distance. Click OK when you're ready to try it out.";
		WaitForAction("boy");
		UnPauseGame();
	}
	else if(tutorialSequence == 9){
		GameObject.Find("TutorialText").GetComponent.<Text>().text = "And that's all there is to it!\nI think you're ready for the real thing. You can always come back and run the tutorial from the fort menu if you want to.";
		GameObject.Find("ArrowHolderWeapon").GetComponent.<RectTransform>().localScale = new Vector3(0, 0, 0);
		GameObject.Find("ArrowHolderTarget").GetComponent.<RectTransform>().localScale = new Vector3(0, 0, 0);
		WaitForAction("fire");
		UnPauseGame();
	}
	else if(tutorialSequence == 10){

		if(maxLevel == 0){
			maxLevel = 1;
			PlayerPrefs.SetInt("level",maxLevel);
		}
		Application.LoadLevel("InsideFort");
	}
	if(!waitingForAction){
		tutorialSequence++;
	}
}

function ShowTutorial(){
	tutorialStarted = true;
	tutorialActive = true;
	GameObject.Find("TutorialPanel").GetComponent.<Animator>().SetTrigger("Show");
	GameObject.Find("TutorialOK").GetComponent.<Button>().interactable = true;
	GameObject.Find("TutorialText").GetComponent.<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
	if(tutorialSequence == 3){
		GameObject.Find("TutorialImage").GetComponent.<Image>().sprite = tutorialTap;
		GameObject.Find("TutorialImage").GetComponent.<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
	}
	if(tutorialSequence == 4){
		GameObject.Find("ArrowHolderHouse").GetComponent.<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
	}
	if(tutorialSequence == 9){
		GameObject.Find("ArrowHolderBoy").GetComponent.<RectTransform>().localScale = new Vector3(0, 0, 0);
		GameObject.Find("ArrowHolderWeapon").GetComponent.<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
		GameObject.Find("ArrowHolderTarget").GetComponent.<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
	}
	if(tutorialSequence == 10){
		GameObject.Find("ArrowHolderWeapon").GetComponent.<RectTransform>().localScale = new Vector3(0, 0, 0);
		GameObject.Find("ArrowHolderTarget").GetComponent.<RectTransform>().localScale = new Vector3(0, 0, 0);
	}
}

function WaitForAction(action : String){
	GameObject.Find("TutorialOK").GetComponent.<Button>().interactable = false;
	GameObject.Find("TutorialText").GetComponent.<RectTransform>().localScale = new Vector3(0, 0, 0);
	GameObject.Find("TutorialPanel").GetComponent.<Animator>().SetTrigger("Hide");
	waitingForAction = true;
	if(action == "tilt"){
		yield MyWaitFunction(5);
		tutorialSequence = 3;
		waitingForAction = false;
		ShowTutorial();
	}
	if(action == "finish"){
		tutorialSequence = 11;
		won = true;
		SlideWonIn();
	}
}

function MyWaitFunction (delay : float) {
    var timer = Time.time + delay;
    while (Time.time < timer) {
        yield;
    }
}

function ShowVictoryMenu(){
	isPaused = true;
	savedTimeScale = Time.timeScale;
	Time.timeScale = 0;
	
}

function SlideWonIn(){
	if(!slidingWonIn){
		var rangeObjects : GameObject[] = GameObject.FindGameObjectsWithTag("RangeObject");
		for(var rangeI : int = 0; rangeI < rangeObjects.length; rangeI++){
			Destroy(rangeObjects[rangeI]);
		}
		if(currentLevel == 0){
			levelString = "the tutorial";
		}else{
			levelString = "level " + currentLevel.ToString();
		}
		GameObject.Find("PauseBG").GetComponent.<Image>().enabled = true;
		GameObject.Find("WonHeader").GetComponent.<Text>().text = GameObject.Find("WonHeader").GetComponent.<Text>().text.Replace("...", currentLevel.ToString());
		GameObject.Find("StartMoney").GetComponent.<Text>().text = "$" + oldMoney.ToString();;
		GameObject.Find("InLevelMoney").GetComponent.<Text>().text = "$" + (money - oldMoney).ToString();
		GameObject.Find("TotalMoney").GetComponent.<Text>().text = "$" + money.ToString();
		GameObject.Find("TargetSlider").GetComponent.<Slider>().value = 0;
		GameObject.Find("WonPanel").GetComponent.<Animator>().SetTrigger("SlideIn");
		GameObject.Find("FacebookPanel").GetComponent.<Animator>().SetTrigger("SlideIn");

		PlayerPrefs.SetInt("money", money);
		GetComponent.<AudioSource>().PlayOneShot(audioChaChing);

		if(currentLevel == maxLevel){
			var oldMaxLevel = maxLevel.ToString();
			var newMaxLevel : String = (parseInt(oldMaxLevel) + 1).ToString();
			PlayerPrefs.SetInt("level", parseInt(newMaxLevel));
		}

		slidingWonIn = true;
	}
}

function ZoomLost(){
	zooming = true;
	lost = true;
}

function ZoomWon(){
	zooming = true;
	won = true;
	if(playedCelebration == false){
		GetComponent.<AudioSource>().PlayOneShot(audioCelebrate);
		playedCelebration = true;
	}
}

function SlidePauseIn(){
	if(isPaused == false &&lost == false && won == false){
		GetComponent.<AudioSource>().PlayOneShot(audioTimeOut);
	}
	isPaused = true;
	GameObject.Find("PauseBG").GetComponent.<Image>().enabled = true;
	GameObject.Find("PausePanel").GetComponent.<Animator>().SetTrigger("SlideIn");

}

function SlideTimeIn(){
	Time.timeScale = 0;
	slidingTimeIn = true;
}

function SlideLostIn(){
	var rangeObjects : GameObject[] = GameObject.FindGameObjectsWithTag("RangeObject");
	for(var rangeI : int = 0; rangeI < rangeObjects.length; rangeI++){
		Destroy(rangeObjects[rangeI]);
	}
	GameObject.Find("TargetSlider").GetComponent.<Slider>().value = 0;
	GameObject.Find("LostPanel").GetComponent.<Animator>().SetTrigger("SlideIn");
}

function UpdateTimer(){
	if(seconds < 10){
		GameObject.Find("Time").GetComponent.<Text>().text = minutes.ToString() + ":0" + seconds.ToString();
	}else{
		GameObject.Find("Time").GetComponent.<Text>().text = minutes.ToString() + ":" + seconds.ToString();
	}
	if(minutes >= 1){
		GameObject.Find("Time").GetComponent.<Text>().color = Color.white;
	}else{
		GameObject.Find("Time").GetComponent.<Text>().color = Color.red;
	}
}


function QuickPause() {
	isPaused = true;
	GameObject.Find("PausePanel").GetComponent.<RectTransform>().localPosition = new Vector2(0, 0);
	GameObject.Find("PauseBG").GetComponent.<Image>().enabled = true;
	savedTimeScale = Time.timeScale;
	Time.timeScale = 0;
}

function PauseGame() {
	GameObject.Find("PauseBG").GetComponent.<Image>().enabled = true;
	isPaused = true;
	savedTimeScale = Time.timeScale;
	Time.timeScale = 0;
}

function LoadIAP(){
	SceneManager.LoadScene("IAP");
}

public function UnPauseGame() {
	Time.timeScale = 1;
	if(showedTimedOutPanel){
		showedTimedOutPanel = false;
	}
	if(timedOut){
		timedOut = false;
	}
	isPaused = false;
	if(!tutorialStarted || waitingForAction){
		GameObject.Find("PausePanel").GetComponent.<Animator>().SetTrigger("SlideOut");
	}
	GameObject.Find("PauseBG").GetComponent.<Image>().enabled = false;
}

function ShowTrajectory(power : float, startPoint : float, itemClass : String){	
	var gameObjects : GameObject[];
    gameObjects =  GameObject.FindGameObjectsWithTag("WeaponPreview");
    var pntStart = startPoint;
    var pntEnd = Vector3((pntStart + power), -3.0, 3.0);
 
    for(var i = 0 ; i < gameObjects.length ; i++){
		gameObjects[i].transform.GetComponent.<Renderer>().enabled = true;
		if(itemClass == "thrownObject" || itemClass == "couch"){
    		gameObjects[i].transform.position.x = (0.2*i*power) + (startPoint + .2);
    	}
		if(itemClass == "shotObject"){
    		gameObjects[i].transform.position.x = (0.15*i*power) + (startPoint + .2);
    	}
	}
	
	
	//Set up Y position for thrown vs. shot objects
	if(fortScript.health > 0){
		if(itemClass == "thrownObject" || itemClass == "couch"){
			gameObjects[0].transform.position.y = 4.3;
			gameObjects[1].transform.position.y = 4.8;
			gameObjects[2].transform.position.y = 5.3;
			gameObjects[3].transform.position.y = 5.5;
			gameObjects[4].transform.position.y = 5.3;
			gameObjects[5].transform.position.y = 4.8;
			gameObjects[6].transform.position.y = 3.8;
			gameObjects[7].transform.position.y = 2.2;
			gameObjects[8].transform.position.y = 0.3;
			gameObjects[9].transform.position.y = -1.7;
		}
		if(itemClass == "shotObject"){
			gameObjects[0].GetComponent.<Renderer>().enabled = false;
			if(fortScript.halved == false){
				gameObjects[0].transform.position.y = 4.0;
				gameObjects[1].transform.position.y = 3.7;
				gameObjects[2].transform.position.y = 3.2;
				gameObjects[3].transform.position.y = 2.5;
				gameObjects[4].transform.position.y = 1.7;
				gameObjects[5].transform.position.y = 0.8;
				gameObjects[6].transform.position.y = -0.1;
				gameObjects[7].transform.position.y = -1.0;
				gameObjects[8].transform.position.y = -1.9;
				gameObjects[9].transform.position.y = -2.8;
			}
			if(fortScript.halved == true){
				gameObjects[0].transform.position.y = 2.0;
				gameObjects[1].transform.position.y = 1.8;
				gameObjects[2].transform.position.y = 1.5;
				gameObjects[3].transform.position.y = 1.1;
				gameObjects[4].transform.position.y = 0.6;
				gameObjects[5].transform.position.y = 0.4;
				gameObjects[6].transform.position.y = -0.2;
				gameObjects[7].transform.position.y = -0.8;
				gameObjects[8].transform.position.y = -1.9;
				gameObjects[9].transform.position.y = -2.8;
			}
		}
	}
}

function HideTrajectory(startPoint : float){
	var gameObjects : GameObject[];
    gameObjects =  GameObject.FindGameObjectsWithTag("WeaponPreview");    
    for(var i = 0 ; i < gameObjects.length ; i ++){
		gameObjects[i].transform.position.x = startPoint;
		gameObjects[i].transform.GetComponent.<Renderer>().enabled = false;
	}
}

function BuildTrajectory(weaponClass : String){
	var pntStart : Vector3;
	if(weaponClass == "shotObject"){
		pntStart = Vector3(-12.0, 4.0, 3.5);
  	}
  	if(weaponClass == "thrownObject"){
  		pntStart = Vector3(-14.0, 4.3, 3.5);
  	}
	
	var pntEnd = Vector3(pntStart.x, -3.0, 3.5);
	
	for(var i : int = 0; i < 10; i++){
		Instantiate(preview, Vector3(-20, -10.0, 3.5), Quaternion.identity);
	}
	var gameObjects =  GameObject.FindGameObjectsWithTag ("WeaponPreview");
 
    for(var ii = 0 ; ii < gameObjects.length ; ii++){
		gameObjects[ii].transform.GetComponent.<Renderer>().enabled = false;
	}
	yield;
}

function OnApplicationFocus(focusStatus: boolean) {
    if(focusStatus == false){
    	SlidePauseIn();
    }
}

function AddPointsAndMoney(points : int){
	money += points;
	PlayerPrefs.SetInt("money", money);
}

function SetPopPoints(){
	if(popPointsLevel == 0){
		maxPopPoints = 500;
	}
	if(popPointsLevel == 1){
		maxPopPoints = 750;
	}
	if(popPointsLevel == 2){
		maxPopPoints = 1000;
	}
	yield;
}

function SpawnRosebush(){
	newBoy = Instantiate(boy, Vector3(-6.5, -3, 3.3), Quaternion.identity);
	boyScript = newBoy.GetComponent("Boy_Script");
	boyScript.SetBoy("Rosebush");
}

function SpawnCouch(){
	newCouch = Instantiate(couch, Vector3(-11, 2.5, 3.1), Quaternion.identity);
}

function TimeOut(){
	timedOut = true;
	GameObject.Find("TimedOutPanel").GetComponent.<Animator>().SetTrigger("SlideIn");
	isPaused = true;
	GameObject.Find("PauseBG").GetComponent.<Image>().enabled = true;
	showedTimedOutPanel = true;
	Time.timeScale = 0f;
}
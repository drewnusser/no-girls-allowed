#pragma strict
var speed : int = 10;
var collidedWith : GameObject;

var audioChaChing : AudioClip;
var audioCelebrate : AudioClip;
var audioClick : AudioClip;
var audioTimeOut : AudioClip;
var audioBuzzer : AudioClip;
var playedCelebration : boolean;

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
var native_width : float = 1280;
var native_height : float = 720;
var rx : float;
var ry : float;
var dimSet : boolean;
var rightBoardTexture : Texture;
var bottomBoardTexture : Texture;
var weaponsBoardTexture : Texture;
var checkMarkTexture : Texture;
var checkX : float;
var checkY : float;
var timedOut : boolean;

//Cards
var cardsIconTex : Texture;
var cardBGtex : Texture;
var cardX : float;
var slidingCardsOut : boolean;
var slidingCardsIn : boolean;
var powerCardTex : Texture;
var healthCardTex : Texture;
var timeCardGetMoreTex : Texture;
var timeCardTex : Texture;
var popCardTex : Texture;
var spreadCardTex : Texture;
var slowCardTex : Texture;
var powerCardGrayTex : Texture;
var healthCardGrayTex : Texture;
var timeCardGrayTex : Texture;
var popCardGrayTex : Texture;
var spreadCardGrayTex : Texture;
var slowCardGrayTex : Texture;
var numPowerCards : int;
var numHealthCards : int;
var numTimeCards : int;
var numPopCards : int;
var numSpreadCards : int;
var numSlowCards : int;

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

var slidingPauseOut : boolean;
var slidingPauseIn : boolean;
var pauseY : float = -700;
var appleButtonTexture : Texture;
var slingButtonTexture : Texture;
var spitWadButtonTexture : Texture;
var balloonButtonTexture : Texture;
var diaperButtonTexture : Texture;
var paintballButtonTexture : Texture;
var pauseButtonTexture : Texture;
var pauseBackBoardTexture : Texture;
var pauseResumeTexture : Texture;
var pauseRestartTexture : Texture;
var pauseQuitTexture : Texture;
var pauseNextLevelTexture : Texture;
var pauseBackToFortTexture : Texture;
var pauseShopTexture : Texture;
var pauseResumePressedTexture : Texture;
var pauseRestartPressedTexture : Texture;
var pauseQuitPressedTexture : Texture;
var pauseNextLevelPressedTexture : Texture;
var pauseBackToFortPressedTexture : Texture;
var pauseShopPressedTexture : Texture;
var pauseOverlayTexture : Texture;
var targetTexture : Texture;
var targetSlideTexture : Texture;
var thrownObjectHitTex : Texture;
var appleTex : Texture;
var acornTex : Texture;
var spitWadTex : Texture;
var balloonTex : Texture;
var paintballTex : Texture;
var diaperTex : Texture;
var myGUIStyle : GUIStyle;
var smallGUIStyle : GUIStyle;
var healthGUIStyle : GUIStyle;
var popGUIStyle : GUIStyle;
var alignLeftGUIStyle : GUIStyle;
var usernameGUIStyle : GUIStyle;
var alignRightGUIStyle : GUIStyle;
var isPaused : boolean = false;
var savedTimeScale : float;
var pauseFilter;
var fortBoy1 : GameObject;
var fortBoy2 : GameObject;
var start : GameObject;
private var startTime = 0.1;
var powerSlider : float = 0.0;
var mySkin : GUISkin;
var maxPowerFloat : float;
var selectedItemClass : String = "shotObject";
var loadScreenTexture : Texture;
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
var backupStyle : GUIStyle;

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

//Tutorial Textures
var tutorialOKTex : Texture;
var tutorialBGTex : Texture;
var tutorialTiltTex : Texture;
var tutorialArrowTex : Texture;
var tutorialArrowBTex : Texture;
var tutorialSequence : int;
var tutorialStarted : boolean;
var sentTutorialBoy : boolean;

var waitingForAction : boolean;
var cameraChanged : boolean;
var rising : boolean = true;
var lowering : boolean;
var risingB : boolean = true;
var loweringB : boolean;
var arrowY : float = 250.0;
var arrowBY : float = 250.0;
var tutorialFinished : boolean;
var sliderCountStart : float;

//Stats board
var sunglassesTex : Texture;
var healthKitTex : Texture;
var popPointsBarTexture : Texture; 
var popPoints : float;
var startingFortHealth : float;
var totalPoints : int;
var fortLevel : int;
var barBGTexture : Texture;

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
var boyArray : String[] = ["Knight","Ninja","Mikey","Baseball","Cowboy","Sumo","HangGlider","Dog","Cannon"];
var shooterArray : String[] = ["Acorn","SpitWad","Paintball"];
var throwerArray : String[] = ["Apple","Balloon","Diaper"];
var shooterTextureArray : Texture[];
var throwerTextureArray : Texture[];

var couchButtonTexture : Texture;
var couchButtonGrayTexture : Texture;

var buttonXArray : int[];
var popPointsArray : int[];
var boyStringArray : String[];
var currentTextureArray : Texture[];
var currentGrayTextureArray : Texture[];

var shooterButtonYArray : int[];
var shooterStringArray : String[];
var currentShooterTextureArray : Texture[];
var throwerButtonYArray : int[];
var throwerStringArray : String[];
var currentThrowerTextureArray : Texture[];

var loadY : float = 0.0;

var fortBoyCaller : GameObject;
var fortBoyCallerScript : FortBoy_Script;

var healthBarWidthMultiplier : float;
var popBarWidthMultiplier : float;
var girlGenerator : GameObject;
var girlGeneratorScript : GirlGenerator_Script;

var headerGUIStyle : GUIStyle;
var bragBGTex : Texture;
var facebookLoginTex : Texture;
var facebookShareTex : Texture;
var facebookShareGrayTex : Texture;
var googleShareTex : Texture;
var googleShareGrayTex : Texture;
var twitterShareTex : Texture;
var twitterShareGrayTex : Texture;

var threwCouch : boolean;

var newFBConsole : GameObject;
var FBConsole : GameObject;
var FBScript : InteractiveConsole;
var fbActive : boolean;

//Timer stufffloat minutes = 5;
var minutes : float = 5;
var seconds : float = 0;
var miliseconds : float = 0;
var clockTex : Texture;

var muted : int;
var soundTex : Texture;
var muteTex : Texture;

var currentRatio : float;

var slidingTimeIn : boolean;
var slidingLostIn : boolean;
var slidingWonIn : boolean;
var lastLevel : int;

public var boyXmlFile : TextAsset;
public var boyXmlText : String;
var doneLoadingTextures : boolean;
var loadScreenString : String;

var tutorialRotate : GameObject;
var tutorialTap : GameObject;

function Start () {
	loadScreenTexture = Resources.Load(PlayerPrefs.GetString("LoadingImage"));
	lastLevel = GameObject.FindGameObjectWithTag("MusicHolder").GetComponent(MusicSingleton).lastScene;
	rx = Screen.width / native_width;
	ry = Screen.height / native_height;
	
	muted = PlayerPrefs.GetInt("muted");
	if(muted == 1){
		AudioListener.volume = 0.0f;
		Mute();
	}
	
	cardX = -23.0;
	
	//Set up coroutines to help with memory issues
	yield SetGameObjects();
	yield LoadBoyXML();	
	yield SetGUIStyles();	
	yield SetPlayerPrefs();
    yield BuildTrajectory("shotObject");
	yield GetCards();
	yield LoadAudioFiles();
	yield LoadGirlAndBoyAudioFiles();
	yield LoadFortAudioFiles();
	yield LoadFortBoyAudioFiles();
	yield LoadGUITextures();
	yield LoadPauseTextures();
	yield LoadCardTextures();
	yield LoadWeaponTextures();
	yield SetPopPoints();
	yield SetUpArrays();
	yield LoadGirlGenerator();
	
	if(unlockedRosebush == 1){
		SpawnRosebush();
	}	
	
	if(currentLevel == 0){
		yield LoadTutorialImages();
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
	
	
    UnPauseGame();
	Time.timeScale = 1.0;
}

function SetUpArrays(){
	shooterTextureArray = [slingButtonTexture, spitWadButtonTexture, paintballButtonTexture];
	throwerTextureArray = [appleButtonTexture, balloonButtonTexture, diaperButtonTexture];
	
	buttonXArray = new int[highUnit + 1];
	popPointsArray = new int[highUnit + 1];
	boyStringArray = new String[highUnit + 1];
	currentTextureArray = new Texture[highUnit + 1];
	currentGrayTextureArray = new Texture[highUnit + 1];
	
	for(var boyInt : int = 0; boyInt < boyArray.length; boyInt++){
		SetUpBoyButtons(boyArray[boyInt]);
	}
	
	shooterButtonYArray = new int[highShooter + 1];
	shooterStringArray = new String[highShooter + 1];
	currentShooterTextureArray = new Texture[highShooter + 1];
	
	
	throwerButtonYArray = new int[highThrower + 1];
	throwerStringArray = new String[highThrower + 1];
	currentThrowerTextureArray = new Texture[highThrower + 1];
	
	for(var shooterInt : int = 0; shooterInt < shooterArray.length; shooterInt++){
		SetUpWeaponButtons(shooterArray[shooterInt], shooterTextureArray[shooterInt]);
	}
	for(var throwerInt : int = 0; throwerInt < throwerArray.length; throwerInt++){
		SetUpWeaponButtons(throwerArray[throwerInt], throwerTextureArray[throwerInt]);
	}
	yield;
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
	yield;
}

function SetGUIStyles(){
	healthGUIStyle.normal.textColor = Color.white;
	popGUIStyle.fontSize = 16;
	popGUIStyle.normal.textColor = Color.white;
	myGUIStyle.alignment = TextAnchor.UpperCenter;
	myGUIStyle.fontSize = 36;
	myGUIStyle.wordWrap = true;
	headerGUIStyle.alignment = TextAnchor.UpperCenter;
	headerGUIStyle.fontSize = 60;
	smallGUIStyle.alignment = TextAnchor.UpperCenter;
	smallGUIStyle.fontSize = 26;
	healthGUIStyle.fontSize = 26;
	alignRightGUIStyle.fontSize = 38;
	alignRightGUIStyle.alignment = TextAnchor.UpperRight;
	alignLeftGUIStyle.fontSize = 38;
	usernameGUIStyle.fontSize = 34;
	
	yield;
}

function SetGameObjects(){
	FBConsole = GameObject.FindGameObjectWithTag("FacebookConsole");
	FBScript = FBConsole.GetComponent("InteractiveConsole");
	unlockedRosebush = PlayerPrefs.GetInt("unlockedRosebush");
	unlockedCouch = PlayerPrefs.GetInt("unlockedCouch");
	fortLevel = PlayerPrefs.GetInt("fortLevel");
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
	if(Time.time - popStartTime >= 20){
		popCardActive = false;
		popTimeStarted = false;
	}
	if(slowCardActive == true && slowTimeStarted == false){
		slowTimeStarted = true;
		slowStartTime = Time.time;		
	}
	if(Time.time - slowStartTime >= 20){
		slowCardActive = false;
		slowTimeStarted = false;
	}
	if(powerCardActive == true && powerTimeStarted == false){
		powerTimeStarted = true;
		powerStartTime = Time.time;		
	}
	if(Time.time - powerStartTime >= 20){
		powerCardActive = false;
		powerTimeStarted = false;
	}
	if(spreadCardActive == true && spreadTimeStarted == false){
		spreadTimeStarted = true;
		spreadStartTime = Time.time;		
	}
	if(Time.time - spreadStartTime >= 20){
		spreadCardActive = false;
		spreadTimeStarted = false;
	}
	
	//Debug.Log(string.Format("{0}:{1}:{2}", minutes, seconds, (int)miliseconds));
	//timer.text = string.Format("{0}:{1}:{2}", minutes, seconds, (int)miliseconds);
	//End Timer
	
	if(isPaused == false && lost == false && won == false){
	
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

function LoadAudioFiles(){
	
	audioChaChing = Resources.Load("Audio/chaching");
	audioCelebrate = Resources.Load("Audio/celebration");
	audioClick = Resources.Load("Audio/click");
	audioTimeOut = Resources.Load("Audio/TimeOut");
	audioBuzzer = Resources.Load("Audio/buzzer");
	yield;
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
	rightBoardTexture = Resources.Load("images/buttons/GamemenuBG");
	bottomBoardTexture = Resources.Load("images/buttons/BottomBoard");
	weaponsBoardTexture = Resources.Load("images/buttons/weapons");
	checkMarkTexture = Resources.Load("images/buttons/CheckMark");
	targetTexture = Resources.Load("images/buttons/Target");
	targetSlideTexture = Resources.Load("images/buttons/targetslider");
	thrownObjectHitTex = Resources.Load("images/spritesheets/rangedobjects/hit");
	yield;
}

function LoadPauseTextures(){
	pauseButtonTexture = Resources.Load("images/buttons/Pause");
	pauseBackBoardTexture = Resources.Load("images/pause_menu/PauseBackBoard");
	pauseResumeTexture = Resources.Load("images/pause_menu/ContinueGameMenu");
	pauseRestartTexture = Resources.Load("images/pause_menu/RestartGameMenu");
	pauseQuitTexture = Resources.Load("images/pause_menu/QuitGameMenu");
	pauseNextLevelTexture = Resources.Load("images/pause_menu/NextLevel");
	pauseBackToFortTexture = Resources.Load("images/pause_menu/BackToFort");
	pauseShopTexture = Resources.Load("images/pause_menu/Upgrades");
	pauseResumePressedTexture = Resources.Load("images/pause_menu/ContinueGameMenuPressed");
	pauseRestartPressedTexture = Resources.Load("images/pause_menu/RestartGameMenuPressed");
	pauseQuitPressedTexture = Resources.Load("images/pause_menu/QuitPressed");
	pauseNextLevelPressedTexture = Resources.Load("images/pause_menu/NextLevelPressed");
	pauseBackToFortPressedTexture = Resources.Load("images/pause_menu/BackToFortPressed");
	pauseShopPressedTexture = Resources.Load("images/pause_menu/UpgradesPressed");
	pauseOverlayTexture = Resources.Load("images/pause_menu/PauseBack");
	yield;
}

function LoadCardTextures(){
	cardsIconTex = Resources.Load("images/cards/CardsIcon");
	cardBGtex = Resources.Load("images/cards/CardsTab");
	powerCardTex = Resources.Load("images/cards/PowerCard");
	healthCardTex = Resources.Load("images/cards/HealthCard");
	timeCardGetMoreTex = Resources.Load("images/cards/TimeCardBuyMore");
	timeCardTex = Resources.Load("images/cards/TimeCard");
	popCardTex = Resources.Load("images/cards/PopularityCard");
	spreadCardTex = Resources.Load("images/cards/SpreadCard");
	slowCardTex = Resources.Load("images/cards/SlowCard");
	powerCardGrayTex = Resources.Load("images/cards/PowerCardGray");
	healthCardGrayTex = Resources.Load("images/cards/HealthCardGray");
	timeCardGrayTex = Resources.Load("images/cards/TimeCardGray");
	popCardGrayTex = Resources.Load("images/cards/PopularityCardGray");
	spreadCardGrayTex = Resources.Load("images/cards/SpreadCardGray");
	slowCardGrayTex = Resources.Load("images/cards/SlowCardGray");
	yield;
}

function LoadWeaponTextures(){
	appleButtonTexture = Resources.Load("images/buttons/AppleButtonReady");
	slingButtonTexture = Resources.Load("images/buttons/SlingButtonReady");
	spitWadButtonTexture = Resources.Load("images/buttons/SpitWadButtonReady");
	balloonButtonTexture = Resources.Load("images/buttons/BalloonButtonReady");
	diaperButtonTexture = Resources.Load("images/buttons/DiaperButtonReady");
	paintballButtonTexture = Resources.Load("images/buttons/PaintballButtonReady");
	appleTex = Resources.Load("images/spritesheets/weapons/Apple");
	acornTex = Resources.Load("images/spritesheets/weapons/Acorn");
	balloonTex = Resources.Load("images/spritesheets/weapons/WaterBalloon");
	diaperTex = Resources.Load("images/spritesheets/weapons/Diaper");
	spitWadTex = Resources.Load("images/spritesheets/weapons/SpitWad");
	paintballTex = Resources.Load("images/spritesheets/weapons/Paintball");
	//Debug.Log("Loaded Weapon Textures");
	yield;
}

var boyIndex : int;
var shooterIndex : int;
var throwerIndex : int;
var levelString : String;

function OnGUI(){
	if(!dimSet){
	GUI.skin = mySkin;
	//scale to fit all screens
	GUI.matrix = Matrix4x4.TRS(Vector3(0,0,0), Quaternion.identity, Vector3(rx,ry,1));
	}
	/*
	//Memory Leak Testing
	GUILayout.Label("All " + Resources.FindObjectsOfTypeAll(typeof(UnityEngine.Object)).Length);
	GUILayout.Label("Textures " + Resources.FindObjectsOfTypeAll(typeof(Texture)).Length);
	GUILayout.Label("AudioClips " + Resources.FindObjectsOfTypeAll(typeof(AudioClip)).Length);
	GUILayout.Label("Meshes " + Resources.FindObjectsOfTypeAll(typeof(Mesh)).Length);
	GUILayout.Label("Materials " + Resources.FindObjectsOfTypeAll(typeof(Material)).Length);
	GUILayout.Label("GameObjects " + Resources.FindObjectsOfTypeAll(typeof(GameObject)).Length);
	GUILayout.Label("Components " + Resources.FindObjectsOfTypeAll(typeof(Component)).Length);
	*/
    //set up menu background boards
	GUI.DrawTexture(Rect(990, 0, 300, 720), rightBoardTexture, ScaleMode.ScaleToFit, true, 0.4f);
	GUI.DrawTexture(Rect(0, 600, 1010, 130), bottomBoardTexture, ScaleMode.ScaleToFit, true, 9.5f);
	GUI.DrawTexture(Rect(975, 110, 300, 90), weaponsBoardTexture, ScaleMode.ScaleToFit, true, 3.0f);	
	
	if(minutes >= 1){
		if(seconds < 10){
			DrawOutline(Rect (60, 68, 50, 25), minutes.ToString() + ":0" + seconds.ToString(), usernameGUIStyle, Color.black, Color.white);
		}else{
			DrawOutline(Rect (60, 68, 50, 25), minutes.ToString() + ":" + seconds.ToString(), usernameGUIStyle, Color.black, Color.white);		
		}
	}else{
		if(seconds < 10){
			DrawOutline(Rect (60, 68, 50, 25), minutes.ToString() + ":0" + seconds.ToString(), usernameGUIStyle, Color.black, Color.red);
		}else{
			DrawOutline(Rect (60, 68, 50, 25), minutes.ToString() + ":" + seconds.ToString(), usernameGUIStyle, Color.black, Color.red);		
		}
	}
	
	//stats
	DrawOutline(Rect (20, 6, 50, 25), username, usernameGUIStyle, Color.black, Color.white);
	if(won == false){
		DrawOutline(Rect (20, 35, 50, 25), "$" + money.ToString(), usernameGUIStyle, Color.black, Color.white);
	}else{
		if(isPaused){
			DrawOutline(Rect(20, 35, 200, 45), "$" + PlayerPrefs.GetInt("money").ToString(), usernameGUIStyle, Color.black, Color.white);
		}else{
			DrawOutline(Rect(20, 35, 200, 45), "$" + money.ToString(), usernameGUIStyle, Color.black, Color.white);
		}
	}
	GUI.Box(Rect(56, 109, healthBarWidthMultiplier + 8, 29), "", "barbg");
	GUI.Box(Rect(56, 145, popBarWidthMultiplier + 8, 19), "", "barbg");
	
	if(fortScript.health >= (.67*startingFortHealth)){
		GUI.Box(Rect(60, 111, healthBarWidthMultiplier / (startingFortHealth/fortScript.health), 25), "", "lifebargreen");	
	}
	if(fortScript.health < (.67*startingFortHealth) && fortScript.health >= (.33*startingFortHealth)){
		GUI.Box(Rect(60, 111, healthBarWidthMultiplier / (startingFortHealth/fortScript.health), 25), "", "lifebaryellow");	
	}
	if(fortScript.health < (.33*startingFortHealth) && fortScript.health >= 1){
		GUI.Box(Rect(60, 111, healthBarWidthMultiplier / (startingFortHealth/fortScript.health), 25), "", "lifebarred");	
	}
	GUI.Label(Rect(62, 109, 150, 18), fortScript.health + "/" + startingFortHealth, healthGUIStyle);
	
	GUI.Box(Rect(60, 147, (popPoints/maxPopPoints) * popBarWidthMultiplier, 15), "", "popbar");
	GUI.Label(Rect(62, 144, 150, 18), popPoints + "/" + maxPopPoints, popGUIStyle);
	
	GUI.DrawTexture(Rect(14, 74, 30, 30), clockTex, ScaleMode.ScaleToFit, true, 1.0f);
	GUI.DrawTexture(Rect(14, 109, 25, 25), healthKitTex, ScaleMode.ScaleToFit, true, 1.0f);
	GUI.DrawTexture(Rect(10, 139, 35, 35), sunglassesTex, ScaleMode.ScaleToFit, true, 1.0f);

	//set up right board buttons
	if(GUI.Button(Rect(1095, 43, 65, 65), pauseButtonTexture, myGUIStyle)){
		if(isPaused == false && won == false && lost == false){
			SlidePauseIn();
		}
	}
	
	//Set Up Check Mark Positions
	if(selectedItemClass == "shotObject" && checkX != 1080){
		checkX = 1080;
	}
	if(selectedItemClass == "thrownObject" && checkX != 1190){
		checkX = 1190;
	}
	if(selectedItemClass == "couch" && checkX != 1135){
		checkX = 1135;
		checkY = 520;
	}
	
	if(selectedItem == "Apple" || selectedItem == "Acorn"){
		if(checkY != 220){
			checkY = 220;
		}
	}
	if(selectedItem == "Balloon" || selectedItem == "SpitWad"){
		if(checkY != 320){
			checkY = 320;
		}
	}
	if(selectedItem == "Diaper" || selectedItem == "Paintball"){
		if(checkY != 420){
			checkY = 420;
		}
	}	
	
	if(selectedItemClass == "thrownObject" && maxPowerFloat != 10){
		maxPowerFloat = 10;
	}
	if(selectedItemClass == "shotObject" && maxPowerFloat != 25){
		maxPowerFloat = 25;
	}
	if(selectedItemClass == "couch" && maxPowerFloat != 3){
		maxPowerFloat = 3;
	}
	
	if(unlockedCouch == 1){
		CreateCouchButton();
	}
	
	for(boyIndex = 0; boyIndex < boyStringArray.length; boyIndex++){
		CreateBoyButton(buttonXArray[boyIndex], currentTextureArray[boyIndex], currentGrayTextureArray[boyIndex], popPointsArray[boyIndex], boyStringArray[boyIndex]);
	}
	
	for(shooterIndex = 0; shooterIndex < shooterStringArray.length; shooterIndex++){
		CreateWeaponButton(shooterButtonYArray[shooterIndex], currentShooterTextureArray[shooterIndex], shooterStringArray[shooterIndex], "Shooter");
	}
	
	for(throwerIndex = 0; throwerIndex < throwerStringArray.length; throwerIndex++){
		CreateWeaponButton(throwerButtonYArray[throwerIndex], currentThrowerTextureArray[throwerIndex], throwerStringArray[throwerIndex], "Thrower");
	}
	
	powerSlider = GUI.HorizontalSlider(Rect(1050,600,150,100), powerSlider, 0, maxPowerFloat);
	
	GUI.DrawTexture(Rect(checkX, checkY, 60, 60), checkMarkTexture, ScaleMode.ScaleToFit, true, 1.0f);
	
	if(isPaused == false && won == false && lost == false){
		if(powerSlider >= 1){
			if(selectedItemClass == "thrownObject"){
				ShowTrajectory(powerSlider, -14.0, selectedItemClass);
			}
			if(selectedItemClass == "shotObject" || selectedItemClass == "couch"){
				ShowTrajectory(powerSlider, -12.0, selectedItemClass);
			}
		}
	}
	
	if(Input.GetMouseButtonUp(0)){
		if(selectedItemClass == "couch"){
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
					powerSlider = 0.0;
					threwCouch = true;
					selectedItemClass = "shotObject";
					selectedItem = "Acorn";
				}else{				
					powerSlider = 0.0;
				}
				if(tutorialStarted == true && tutorialSequence == 9){
					sliderCountStart = Time.time;
				}
			}
		}
		else{
			if(selectedItemClass == "thrownObject"){
				HideTrajectory(-14.0);
			}
			if(selectedItemClass == "shotObject"){
				HideTrajectory(-12.0);
			}	
			if(powerSlider > 0.0){
				if(selectedItemClass == "thrownObject"){
					fortBoyScript = fortBoy2.GetComponent("FortBoy_Script");
				}
				if(selectedItemClass == "shotObject"){
					fortBoyScript = fortBoy1.GetComponent("FortBoy_Script");
				}
				if(won == false && lost == false && fortBoyScript.hiding == false){
					if(currentLevel != 0){
						fortBoyScript.Fire(selectedItem, selectedItemClass, powerSlider);
						fortBoyCallerScript.PlayFire();
						fortBoyScript.PlayWeaponAudio();
						powerSlider = 0.0;
					}else{ //if it is the tutorial & sequence is 9, fire & start timer
						if(tutorialSequence == 9){
							sliderCountStart = Time.time;
							fortBoyScript.Fire(selectedItem, selectedItemClass, powerSlider);
							fortBoyCallerScript.PlayFire();
							fortBoyScript.PlayWeaponAudio();
						}
						powerSlider = 0.0;			
					}
				}else{				
					powerSlider = 0.0;
				}
			}
		}
	}
	
	if(isPaused == true && won == false && lost == false && timedOut == false){
		if(powerSlider != 0){
			powerSlider = 0;
		}
		GUI.DrawTexture(Rect(0, 0, 1280, 720), pauseOverlayTexture, ScaleMode.ScaleToFit, true, 1.78f);
		GUI.DrawTexture(Rect(450, 135, 300, 350), pauseBackBoardTexture, ScaleMode.ScaleToFit, true, 0.6f);
		if(GUI.Button(Rect(490, pauseY + 40, 224, 99), pauseResumeTexture, myGUIStyle)){
		    UnPauseGame();
		};
		if(GUI.Button(Rect(490, pauseY + 140, 224, 99), pauseRestartTexture, myGUIStyle)){
		    pauseRestartTexture = pauseRestartPressedTexture;
			SetLoadingScreen();
			loadY = 0;
			Application.LoadLevel(Application.loadedLevel);
		};
		if(GUI.Button(Rect(490, pauseY + 240, 224, 99), pauseQuitTexture, myGUIStyle)){
		    pauseQuitTexture = pauseQuitPressedTexture;
		    Application.LoadLevel("InsideFort");
		};
	}
			
	//sliding pause screen	
	if(slidingPauseIn && isPaused == false){
		GUI.DrawTexture(Rect(0, 0, 1280, 720), pauseOverlayTexture, ScaleMode.ScaleToFit, true, 1.78f);
		if(pauseY <= 135){			
			GUI.DrawTexture(Rect(450, pauseY, 300, 350), pauseBackBoardTexture, ScaleMode.ScaleToFit, true, 0.6f);
			if(GUI.Button(Rect(490, pauseY + 40, 224, 99), pauseResumeTexture, myGUIStyle)){
			    UnPauseGame();
			};
			if(GUI.Button(Rect(490, pauseY + 140, 224, 99), pauseRestartTexture, myGUIStyle)){
			    pauseRestartTexture = pauseRestartPressedTexture;
				SetLoadingScreen();
				loadY = 0;
				Application.LoadLevel(Application.loadedLevel);
			};
			if(GUI.Button(Rect(490, pauseY + 240, 224, 99), pauseQuitTexture, myGUIStyle)){
			    pauseQuitTexture = pauseQuitPressedTexture;
			    Application.LoadLevel("InsideFort");
			};
			pauseY += 20;
		}else{
			PauseGame();
		}
	}
	
	if(currentLevel != 0){
		GUI.DrawTexture(Rect((cardX - 500), 140, 610, 520), cardBGtex, ScaleMode.ScaleToFit, true, 1.3f);
		if(currentLevel > 0){
			if(GUI.Button(Rect(cardX, 360, 80, 80), cardsIconTex, myGUIStyle)){
				if(won == false && lost == false && timedOut == false){
					if(cardX <= -3.0){		
						SlideCardsIn();
					}else{
						SlideCardsOut();
					}
				}
			};
			//sliding cards screen	
			if(slidingCardsIn){
				if(cardX <= 380){
					cardX += 20;
				}else{
					slidingCardsIn = false;
				}
			}
			if(slidingCardsOut){
				if(cardX >= -3.0){
					cardX -= 20;
				}else{
					slidingCardsOut = false;
				}
			}		
			
			DrawOutline(Rect (cardX - 355, 194, 25, 25), "x" + numPowerCards, usernameGUIStyle, Color.black, Color.white);
			if(numPowerCards > 0 || powerCardActive){
				if(powerCardActive){
					GUI.DrawTexture(Rect((cardX-420), 230, 160, 160), powerCardGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
					GUI.DrawTexture(Rect((cardX-385), 365, 90, 16), popPointsBarTexture, ScaleMode.ScaleToFit, true, 10.0f);
					GUI.Box(Rect(cardX - 383, 371, ((powerStartTime + 20 - Time.time) / 20) * 86, 6), "", "popbar");
				}else{
					if(GUI.Button(Rect((cardX - 420), 230, 160, 160), powerCardTex, myGUIStyle)){
						ClickPowerCard();
						SlideCardsOut();		
					}
				}
			}else{
				GUI.DrawTexture(Rect((cardX-420), 230, 160, 160), powerCardGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
			}
			
			DrawOutline(Rect (cardX - 220, 194, 25, 25), "x" + numHealthCards, usernameGUIStyle, Color.black, Color.white);
			if(numHealthCards > 0){
				if(GUI.Button(Rect((cardX - 285), 230, 160, 160), healthCardTex, myGUIStyle)){
					ClickHealthCard();
					SlideCardsOut();		
				}
			}else{
				GUI.DrawTexture(Rect((cardX-285), 230, 160, 160), healthCardGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
			}
			
			DrawOutline(Rect (cardX - 85, 194, 25, 25), "x" + numPopCards, usernameGUIStyle, Color.black, Color.white);
			if(numPopCards > 0 || popCardActive){
				if(popCardActive){
					GUI.DrawTexture(Rect((cardX-150), 230, 160, 160), popCardGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
					GUI.DrawTexture(Rect((cardX-115), 365, 90, 16), popPointsBarTexture, ScaleMode.ScaleToFit, true, 10.0f);
					GUI.Box(Rect(cardX - 113, 371, ((popStartTime + 20 - Time.time) / 20) * 86, 6), "", "popbar");
				}else{
					if(GUI.Button(Rect((cardX - 150), 230, 160, 160), popCardTex, myGUIStyle)){
						ClickPopCard();
						SlideCardsOut();		
					}
				}
			}else{
				GUI.DrawTexture(Rect((cardX-150), 230, 160, 160), popCardGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
			}
			
			DrawOutline(Rect (cardX - 355, 399, 25, 25), "x" + numSpreadCards, usernameGUIStyle, Color.black, Color.white);
			if(numSpreadCards > 0 || spreadCardActive){
				if(spreadCardActive){
					GUI.DrawTexture(Rect((cardX-420), 435, 160, 160), spreadCardGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
					GUI.DrawTexture(Rect((cardX-385), 570, 90, 16), popPointsBarTexture, ScaleMode.ScaleToFit, true, 10.0f);
					GUI.Box(Rect(cardX - 383, 576, ((spreadStartTime + 20 - Time.time) / 20) * 86, 6), "", "popbar");
				}else{
					if(GUI.Button(Rect((cardX - 420), 435, 160, 160), spreadCardTex, myGUIStyle)){
						ClickSpreadCard();
						SlideCardsOut();				
					}
				}
			}else{
				GUI.DrawTexture(Rect((cardX-420), 435, 160, 160), spreadCardGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
			}
			
			DrawOutline(Rect (cardX - 220, 399, 25, 25), "x" + numSlowCards, usernameGUIStyle, Color.black, Color.white);
			if(numSlowCards > 0 || slowCardActive){
				if(slowCardActive){
					GUI.DrawTexture(Rect((cardX-285), 435, 160, 160), slowCardGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
					GUI.DrawTexture(Rect((cardX-250), 570, 90, 16), popPointsBarTexture, ScaleMode.ScaleToFit, true, 10.0f);
					GUI.Box(Rect(cardX - 248, 576, ((slowStartTime + 20 - Time.time) / 20) * 86, 6), "", "popbar");
				}else{
					if(GUI.Button(Rect((cardX - 285), 435, 160, 160), slowCardTex, myGUIStyle)){
						ClickSlowCard();
						SlideCardsOut();		
					}
				}
			}else{
				GUI.DrawTexture(Rect((cardX-285), 435, 160, 160), slowCardGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
			}
			
			DrawOutline(Rect (cardX - 85, 399, 25, 25), "x" + numTimeCards, usernameGUIStyle, Color.black, Color.white);
			if(numPowerCards > 0){
				if(GUI.Button(Rect((cardX - 150), 435, 160, 160), timeCardTex, myGUIStyle)){
					ClickTimeCard();
					SlideCardsOut();				
				}
			}else{
				GUI.DrawTexture(Rect((cardX-150), 435, 160, 160), timeCardGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
			}		
		}
	}
	
	//victory menu
	if(isPaused == true && won == true){
		GUI.DrawTexture(Rect(0, 0, 1280, 720), pauseOverlayTexture, ScaleMode.ScaleToFit, true, 1.78f);
		GUI.DrawTexture(Rect((native_width/2)-230, 118, 460, 420), pauseBackBoardTexture, ScaleMode.ScaleToFit, true, 0.95f);

		
		DrawOutline(Rect((native_width/2) - 200, 65, 400, 30), "You Beat Level " + currentLevel.ToString() + "!", headerGUIStyle, Color.black, Color.white);
		GUI.Label(Rect(460, 130, 200, 110), "Start: \nIn-Level: \nTotal: ", alignLeftGUIStyle);
		GUI.Label(Rect(600, 130, 200, 110), "$" + oldMoney.ToString() + "\n" + "$" + (money - oldMoney).ToString() + "\n" + "$" + money.ToString(), alignRightGUIStyle);
		
		if(GUI.Button(Rect(460, 260, 350, 95), pauseNextLevelTexture, myGUIStyle)){
			UnPauseGame();
			SetLoadingScreen();
			loadY = 0;
			PlayerPrefs.SetInt("currentlevel", currentLevel + 1);
			Application.LoadLevel(Application.loadedLevel);
		};
		if(GUI.Button(Rect(460, 350, 350, 95), pauseShopTexture, myGUIStyle)){
			Application.LoadLevel("LemonadeStand");
		};
		if(GUI.Button(Rect(460, 440, 350, 95), pauseBackToFortTexture, myGUIStyle)){
			Application.LoadLevel("InsideFort");
		};
		
		GUI.DrawTexture(Rect((native_width/2 - 315), 535, 640, 190), bragBGTex, ScaleMode.ScaleToFit, true, 3.3f);
		
		FBScript.CheckLoginState();
		//FB Share Button
		if(FBScript.fbLoggedIn == false){
			GUI.Label(Rect((native_width/2 - 230), 555, 460, 80), "Want some easy money? Sign in to Facebook.", smallGUIStyle);
			if(GUI.Button(Rect((native_width/2 - 200), 595, 400, 100), facebookLoginTex, myGUIStyle)){
				FBScript.CallFBLogin();
			};		
		}else{
			if(FBScript.fbPosted == false){
				GUI.Label(Rect((native_width/2 - 230), 555, 460, 80), "Want an easy $" + (currentLevel * 10) + "? Brag about it:", myGUIStyle);
				if(GUI.Button(Rect((native_width/2 - 200), 595, 400, 100), facebookShareTex, myGUIStyle)){
					FBScript.bonusMoney = (currentLevel * 10);
					FBScript.BragAboutLevel(levelString);
				};
			}else{
				GUI.Label(Rect((native_width/2 - 230), 555, 460, 80), "Congrats, you've shared it with your friends.", smallGUIStyle);
				GUI.DrawTexture(Rect((native_width/2 - 200), 595, 400, 100), facebookShareGrayTex);
			}
		}
		/*
		if(GUI.Button(Rect(545, 575, 200, 50), twitterShareTex, myGUIStyle)){
			Debug.Log("Twitter");
		};
		if(GUI.Button(Rect(735, 575, 200, 50), googleShareTex, myGUIStyle)){
			Debug.Log("G+");
		};*/
	}	
	
	//sliding time out screen	
	if(slidingTimeIn && isPaused == false){
		GUI.DrawTexture(Rect(0, 0, 1280, 720), pauseOverlayTexture, ScaleMode.ScaleToFit, true, 1.78f);
		if(pauseY <= 80){
			GUI.DrawTexture(Rect(405, pauseY, 400, 500), pauseBackBoardTexture, ScaleMode.ScaleToFit, true, 0.55f);
			DrawOutline(Rect (586, pauseY - 26, 25, 25), "x" + numTimeCards, usernameGUIStyle, Color.black, Color.white);
			if(numTimeCards > 0){
				if(GUI.Button(Rect(490, pauseY + 10, 220, 220), timeCardTex, myGUIStyle)){
					ClickTimeCard();
				};
			}else{
				if(GUI.Button(Rect(490, pauseY + 10, 220, 220), timeCardGetMoreTex, myGUIStyle)){
					Application.LoadLevel("unibill");
				};
			}
			
			if(GUI.Button(Rect(450, pauseY + 140, 300, 90), pauseRestartTexture, myGUIStyle)){
				SetLoadingScreen();
				loadY = 0;
				Application.LoadLevel(Application.loadedLevel);
			};
			if(GUI.Button(Rect(450, pauseY + 240, 300, 90), pauseQuitTexture, myGUIStyle)){
				Application.LoadLevel("InsideFort");
			};
			pauseY += 20;
		}else{
			PauseGame();
		}
	}
	
	if(slidingLostIn && isPaused == false){
		GUI.DrawTexture(Rect(0, 0, 1280, 720), pauseOverlayTexture, ScaleMode.ScaleToFit, true, 1.78f);
		if(pauseY <= 135){			
			GUI.DrawTexture(Rect(450, pauseY, 300, 350), pauseBackBoardTexture, ScaleMode.ScaleToFit, true, 0.6f);
			if(GUI.Button(Rect(480, pauseY + 40, 240, 90), pauseShopTexture, myGUIStyle)){
				Application.LoadLevel("LemonadeStand");
			};
			if(GUI.Button(Rect(450, pauseY + 140, 300, 90), pauseRestartTexture, myGUIStyle)){
				SetLoadingScreen();
				loadY = 0;
				Application.LoadLevel(Application.loadedLevel);
			};
			if(GUI.Button(Rect(450, pauseY + 240, 300, 90), pauseQuitTexture, myGUIStyle)){
				Application.LoadLevel("InsideFort");
			};
			pauseY += 20;
		}else{
			PauseGame();
		}
	}
	
	if(slidingWonIn && isPaused == false){
		GUI.DrawTexture(Rect(0, 0, 1280, 720), pauseOverlayTexture, ScaleMode.ScaleToFit, true, 1.78f);
		if(pauseY <= 135){			
			GUI.DrawTexture(Rect(0, 0, 1280, 720), pauseOverlayTexture, ScaleMode.ScaleToFit, true, 1.78f);
			GUI.DrawTexture(Rect((native_width/2)-230, pauseY - 17, 460, 420), pauseBackBoardTexture, ScaleMode.ScaleToFit, true, 0.95f);
			
			
			DrawOutline(Rect((native_width/2) - 200, pauseY - 70, 400, 30), "You Beat Level " + currentLevel.ToString() + "!", headerGUIStyle, Color.black, Color.white);
			GUI.Label(Rect(460, pauseY - 5, 200, 110), "Start: \nIn-Level: \nTotal: ", alignLeftGUIStyle);
			GUI.Label(Rect(600, pauseY - 5, 200, 110), "$" + oldMoney.ToString() + "\n" + "$" + (money - oldMoney).ToString() + "\n" + "$" + money.ToString(), alignRightGUIStyle);
			
			if(GUI.Button(Rect(460, pauseY + 125, 350, 95), pauseNextLevelTexture, myGUIStyle)){
				PlayerPrefs.SetInt("currentlevel", currentLevel + 1);
				SetLoadingScreen();
				loadY = 0;
				Application.LoadLevel(Application.loadedLevel);
			};
			if(GUI.Button(Rect(460, pauseY + 215, 350, 95), pauseShopTexture, myGUIStyle)){
				Application.LoadLevel("LemonadeStand");
			};
			if(GUI.Button(Rect(460, pauseY + 305, 350, 95), pauseBackToFortTexture, myGUIStyle)){
				Application.LoadLevel("InsideFort");
			};
			
			GUI.DrawTexture(Rect((native_width/2 - 315), pauseY + 400, 640, 190), bragBGTex, ScaleMode.ScaleToFit, true, 3.3f);
			
			FBScript.CheckLoginState();
			//FB Share Button
			if(FBScript.fbLoggedIn == false){
				GUI.Label(Rect((native_width/2 - 230), pauseY + 420, 460, 80), "Want some easy money? Sign in to Facebook.", smallGUIStyle);
				if(GUI.Button(Rect((native_width/2 - 200), pauseY + 470, 400, 100), facebookLoginTex, myGUIStyle)){
					FBScript.CallFBLogin();
				};		
			}else{
				if(FBScript.fbPosted == false){
					GUI.Label(Rect((native_width/2 - 230), pauseY + 420, 460, 80), "Want an easy $" + (currentLevel * 10) + "? Brag about it:", myGUIStyle);
					if(GUI.Button(Rect((native_width/2 - 200), pauseY + 470, 400, 100), facebookShareTex, myGUIStyle)){
						FBScript.bonusMoney = (currentLevel * 10);
						FBScript.BragAboutLevel(levelString);
					};
				}else{
					GUI.Label(Rect((native_width/2 - 230), pauseY + 420, 460, 80), "Congrats, you've shared it with your friends.", smallGUIStyle);
					GUI.DrawTexture(Rect((native_width/2 - 200), pauseY + 470, 400, 100), facebookShareGrayTex);
				}
			}
			/*
			if(GUI.Button(Rect(545, 575, 200, 50), twitterShareTex, myGUIStyle)){
				Debug.Log("Twitter");
			};
			if(GUI.Button(Rect(735, 575, 200, 50), googleShareTex, myGUIStyle)){
				Debug.Log("G+");
			};*/
			pauseY += 20;
		}else{
			ShowVictoryMenu();
		}
	}
	
	//timed out menu
	if(isPaused == true && timedOut == true){
		GUI.DrawTexture(Rect(0, 0, 1280, 720), pauseOverlayTexture, ScaleMode.ScaleToFit, true, 1.78f);
		GUI.DrawTexture(Rect(405, 80, 400, 500), pauseBackBoardTexture, ScaleMode.ScaleToFit, true, 0.55f);
		DrawOutline(Rect (586, pauseY - 26, 25, 25), "x" + numTimeCards, usernameGUIStyle, Color.black, Color.white);
		if(numTimeCards > 0){
			if(GUI.Button(Rect(490, pauseY + 10, 220, 220), timeCardTex, myGUIStyle)){
				ClickTimeCard();
			};
		}else{
			if(GUI.Button(Rect(490, pauseY + 10, 220, 220), timeCardGetMoreTex, myGUIStyle)){
				Application.LoadLevel("IAP");
			};
		}
		
		if(GUI.Button(Rect(450, pauseY + 240, 300, 90), pauseRestartTexture, myGUIStyle)){
			SetLoadingScreen();
			loadY = 0;
			Application.LoadLevel(Application.loadedLevel);
		};
		if(GUI.Button(Rect(450, pauseY + 340, 300, 90), pauseQuitTexture, myGUIStyle)){
			Application.LoadLevel("InsideFort");
			};
	}
	
	
	//defeated menu
	if(isPaused == true && lost == true){
		GUI.DrawTexture(Rect(0, 0, 1280, 720), pauseOverlayTexture, ScaleMode.ScaleToFit, true, 1.78f);
		GUI.DrawTexture(Rect(450, 135, 300, 350), pauseBackBoardTexture, ScaleMode.ScaleToFit, true, 0.6f);
		
		if(GUI.Button(Rect(480, pauseY + 40, 240, 90), pauseShopTexture, myGUIStyle)){
			Application.LoadLevel("LemonadeStand");
		};
		if(GUI.Button(Rect(450, pauseY + 140, 300, 90), pauseRestartTexture, myGUIStyle)){
			SetLoadingScreen();
			loadY = 0;
			Application.LoadLevel(Application.loadedLevel);
		};
		if(GUI.Button(Rect(450, pauseY + 240, 300, 90), pauseQuitTexture, myGUIStyle)){
			Application.LoadLevel("InsideFort");
		};
	}
	
	if(!doneLoadingTextures){
		GUI.DrawTexture(Rect(0,loadY,1280,720), loadScreenTexture, ScaleMode.ScaleToFit, true, 1.78f);
	}
	if(doneLoadingTextures){
		if(loadY >= -720){
			GUI.DrawTexture(Rect(0,loadY,1280,720), loadScreenTexture, ScaleMode.ScaleToFit, true, 1.78f);
			if(currentLevel == 0){
				loadY -= 5;
			}else{
				if(girlGeneratorScript.girlsLoaded == true){
					loadY -= 5;
				}
			}
		}else{
			//Tutorial Stuff
			if(currentLevel == 0){
				if(sliderCountStart > 0.0 && Time.time - sliderCountStart >= 3 && tutorialSequence == 9){			
					waitingForAction = false;
					tutorialSequence = 10;
					ShowTutorial();
				}
				//LoadTutorial();
				if(waitingForAction == false){
					ShowTutorial();
				}
				if(tutorialSequence == 2){
					tutorialRotate.SetActive(true);
				}
				if(tutorialSequence == 3){
					tutorialTap.SetActive(true);
				}
				if(GetComponent.<Camera>().orthographicSize > 16.8){
					if(tutorialSequence == 3){
						tutorialTap.SetActive(true);
						waitingForAction = false;
						tutorialSequence = 4;
						ShowTutorial();
					}
				}
				if(tutorialSequence == 4 || tutorialSequence == 5){
					GUI.DrawTexture(Rect(40, arrowY, 160, 160), tutorialArrowTex, ScaleMode.ScaleToFit, true, 1.0f);
					//Raising/Lowering Arrow
					if(arrowY < 300 && rising == true){
						arrowY += 1;
					}
					if(arrowY >= 300){
						rising = false;
						lowering = true;
					}
					if(arrowY > 250 && lowering == true){
						arrowY -= 1;
					}
					if(arrowY <= 250){
						rising = true;
						lowering = false;
					}
				}
				if(tutorialSequence == 8 && sentTutorialBoy == false){					
					GUI.DrawTexture(Rect(0, arrowY, 160, 160), tutorialArrowTex, ScaleMode.ScaleToFit, true, 1.0f);
					//Raising/Lowering Arrow
					if(arrowY < 470 && rising == true){
						arrowY += 1;
					}
					if(arrowY >= 470){
						rising = false;
						lowering = true;
					}
					if(arrowY > 420 && lowering == true){
						arrowY -= 1;
					}
					if(arrowY <= 420){
						rising = true;
						lowering = false;
					}
				}
				if(tutorialSequence == 9){
					GUI.DrawTexture(Rect(1000, arrowY, 160, 160), tutorialArrowTex, ScaleMode.ScaleToFit, true, 1.0f);
					GUI.DrawTexture(Rect(1000, arrowBY, 160, 160), tutorialArrowBTex, ScaleMode.ScaleToFit, true, 1.0f);
					//Raising/Lowering Arrows
					if(arrowY < 480 && rising == true){
						arrowY += .5;
					}
					if(arrowY >= 480){
						rising = false;
						lowering = true;
					}
					if(arrowY > 450 && lowering == true){
						arrowY -= .5;
					}
					if(arrowY <= 450){
						rising = true;
						lowering = false;
					}
					//Raising/Lowering Arrows
					if(arrowBY < 290 && risingB == true){
						arrowBY += .5;
					}
					if(arrowBY >= 290){
						risingB = false;
						loweringB = true;
					}
					if(arrowBY > 260 && loweringB == true){
						arrowBY -= .5;
					}
					if(arrowBY <= 260){
						risingB = true;
						loweringB = false;
					}
				}
			}
		}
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
}
function LoadBoyXML(){
	boyXmlFile = Resources.Load("Data/Boys");
	boyXmlText = boyXmlFile.text;
	yield;
}

function ClickTimeCard(){
	slidingTimeIn = false;
	timedOut = false;
	if(numTimeCards > 0){
		numTimeCards -= 1;
	}
	else{
		GetComponent.<AudioSource>().PlayOneShot(audioBuzzer);
	}
	minutes += 2;
	if(isPaused){
		UnPauseGame();
	}
}

function ClickSlowCard(){
	if(numSlowCards > 0){
		numSlowCards -= 1;
		slowCardActive = true;
	}
	else{
		GetComponent.<AudioSource>().PlayOneShot(audioBuzzer);
	}
}

function ClickPopCard(){
	if(numPopCards > 0){
		numPopCards -= 1;
		popCardActive = true;
	}
	else{
		GetComponent.<AudioSource>().PlayOneShot(audioBuzzer);
	}
}

function ClickHealthCard(){
	if(numHealthCards > 0){
		numHealthCards -= 1;
		fortScript.health += (startingFortHealth * .5);
	}
	else{
		GetComponent.<AudioSource>().PlayOneShot(audioBuzzer);
	}
}

function ClickSpreadCard(){
	if(numSpreadCards > 0){
		numSpreadCards -= 1;
		spreadCardActive = true;
	}
	else{
		GetComponent.<AudioSource>().PlayOneShot(audioBuzzer);
	}
}

function ClickPowerCard(){
	if(numPowerCards > 0){
		numPowerCards -= 1;
		powerCardActive = true;
	}
	else{
		GetComponent.<AudioSource>().PlayOneShot(audioBuzzer);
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

function LoadTutorialImages(){

	tutorialOKTex = Resources.Load("images/spritesheets/tutorial/OK");
	tutorialBGTex = Resources.Load("images/Social/LoginBG");
	tutorialTiltTex = Resources.Load("images/spritesheets/tutorial/RotateSingle");
	tutorialArrowTex = Resources.Load("images/spritesheets/tutorial/Arrow");
	tutorialArrowBTex = Resources.Load("images/spritesheets/tutorial/ArrowUp");
	tutorialRotate = Instantiate(Resources.Load("Prefabs/TutorialRotate", GameObject), Vector3(0,2.0,3.5), Quaternion.identity);
	tutorialTap = Instantiate(Resources.Load("Prefabs/TutorialTap", GameObject), Vector3(0,2.0,3.5), Quaternion.identity);
	tutorialRotate.SetActive(false);
	tutorialTap.SetActive(false);
	yield;
}

function LoadTutorial(){
/*
	tutorialRotate.SetActive(false);
	tutorialTap.SetActive(false);
	var xmlText : String;
	var xmlFile : TextAsset;
	
	xmlFile = Resources.Load("Data/Tutorial");
	xmlText = xmlFile.text;
	//xmlText = System.IO.File.ReadAllText(Resources.Load("Data/Tutorial"));
	
	var reader = TinyXmlReader(xmlText);
	while (reader.Read()){
		if (reader.tagName == "tutorialimages" && reader.isOpeningTag){
			while(reader.Read("tutorialimages")) // read as long as not encountering the closing tag for Skills
			{ 
				if (reader.isOpeningTag)
				{
					if(reader.tagName == "tutorialTex1"){
						tutorialTex1 = Resources.Load(reader.content);
					}
					if(reader.tagName == "tutorialTex2"){
						tutorialTex2 = Resources.Load(reader.content);
					}
					if(reader.tagName == "tutorialTex3"){
						tutorialTex3 = Resources.Load(reader.content);
					}
					if(reader.tagName == "tutorialTex4"){
						tutorialTex4 = Resources.Load(reader.content);
					}
					if(reader.tagName == "tutorialTex5"){
						tutorialTex5 = Resources.Load(reader.content);
					}
					if(reader.tagName == "tutorialTex6"){
						tutorialTex6 = Resources.Load(reader.content);
					}
					if(reader.tagName == "tutorialTex7"){
						tutorialTex7 = Resources.Load(reader.content);
					}
					if(reader.tagName == "tutorialTex8"){
						tutorialTex8 = Resources.Load(reader.content);
					}
					if(reader.tagName == "tutorialTex9"){
						tutorialTex9 = Resources.Load(reader.content);
					}
					if(reader.tagName == "tutorialTex10"){
						tutorialTex10 = Resources.Load(reader.content);
					}
				}
			}
		}
	}	*/	
}

function ShowTutorial(){
	tutorialRotate.SetActive(false);
	tutorialTap.SetActive(false);
	if(tutorialStarted == false){
		tutorialSequence = 1;
	}
	PauseGame();
	tutorialStarted = true;
	GUI.DrawTexture(Rect(300, 50, 600, 600), tutorialBGTex, ScaleMode.ScaleToFit, true, 1.0f);
	GUI.Label(Rect(300, 100, 600, 600), "Tutorial", headerGUIStyle);
	if(tutorialSequence == 1){
		GUI.Label(Rect(395, 220, 400, 600), "Alrighty, let's go over the basics.", myGUIStyle);
		if(GUI.Button(Rect(540, 520, 150, 150), tutorialOKTex, myGUIStyle)){
			UnPauseGame();
			tutorialSequence = 2;
		}
	}
	if(tutorialSequence == 2){
		GUI.Label(Rect(395, 180, 400, 600), "To scroll, simply tilt the screen left and right. Hit OK to try it out.", myGUIStyle);
		GUI.DrawTexture(Rect(450, 320, 300, 200), tutorialTiltTex, ScaleMode.ScaleToFit, true, 2.0f);
		if(GUI.Button(Rect(540, 520, 150, 150), tutorialOKTex, myGUIStyle)){	
			UnPauseGame();
			WaitForAction("tilt");
		}
	}
	if(tutorialSequence == 3){
		GUI.Label(Rect(395, 200, 400, 600), "Good job!\nNow if you want a wider view of the level, just double tap anywhere on the screen. Press OK to give it a shot.", myGUIStyle);
		if(GUI.Button(Rect(540, 520, 150, 150), tutorialOKTex, myGUIStyle)){
			WaitForAction("doubleclick");
			UnPauseGame();
		}
	}
	if(tutorialSequence == 4){
		GUI.Label(Rect(395, 220, 400, 600), "You're a natural!\nNow that you can see what's going on, take a gander at that playhouse over there.", myGUIStyle);
		GUI.DrawTexture(Rect(40, arrowY, 160, 160), tutorialArrowTex, ScaleMode.ScaleToFit, true, 1.0f);
		if(GUI.Button(Rect(540, 520, 150, 150), tutorialOKTex, myGUIStyle)){
			tutorialSequence = 5;
			UnPauseGame();
		}
	}
	if(tutorialSequence == 5){
		GUI.Label(Rect(395, 220, 400, 600), "The goal is to take down that house before the girls destroy your tree fort.", myGUIStyle);
		GUI.DrawTexture(Rect(40, arrowY, 160, 160), tutorialArrowTex, ScaleMode.ScaleToFit, true, 1.0f);
		if(GUI.Button(Rect(540, 520, 150, 150), tutorialOKTex, myGUIStyle)){
			girlGeneratorScript.randomGirl = "Elmyra";
			girlGeneratorScript.GenerateGirl();
			tutorialSequence = 6;
			UnPauseGame();
		}
	}
	if(tutorialSequence == 6){
		GUI.Label(Rect(395, 220, 400, 600), "Speaking of girls, here comes a little brat right now - and man does she look mean!", myGUIStyle);
		if(GUI.Button(Rect(540, 520, 150, 150), tutorialOKTex, myGUIStyle)){
			tutorialSequence = 7;
			UnPauseGame();
		}
	}
	if(tutorialSequence == 7){
		GUI.Label(Rect(395, 220, 400, 600), "You have 2 ways to deal with these little beasts - weapons and recruits.", myGUIStyle);
		if(GUI.Button(Rect(540, 520, 150, 150), tutorialOKTex, myGUIStyle)){
			arrowY = 420;
			tutorialSequence = 8;
			UnPauseGame();
		}
	}
	if(tutorialSequence == 8){
		GUI.Label(Rect(395, 170, 400, 600), "To send out a recruit, you're gonna need enough popularity points - these are shown in the blue bar beneath your health.  When you have enough, just click on the button.  Click OK when you're ready to try.", myGUIStyle);
		if(GUI.Button(Rect(540, 520, 150, 150), tutorialOKTex, myGUIStyle)){
			arrowY = 480;
			arrowBY = 260;
			WaitForAction("boy");
			UnPauseGame();
		}
	}
	if(tutorialSequence == 9){
		GUI.Label(Rect(395, 180, 400, 600), "To use your weapons, click the button to select it, and then pull back on the target on the bottom to choose the distance. Click OK when you're ready to try it out.", myGUIStyle);
		GUI.DrawTexture(Rect(1000, arrowY, 160, 160), tutorialArrowTex, ScaleMode.ScaleToFit, true, 1.0f);
		GUI.DrawTexture(Rect(1000, arrowBY, 160, 160), tutorialArrowBTex, ScaleMode.ScaleToFit, true, 1.0f);
		if(GUI.Button(Rect(540, 520, 150, 150), tutorialOKTex, myGUIStyle)){
			WaitForAction("fire");
			UnPauseGame();
		}
	}
	if(tutorialSequence == 10){
		GUI.Label(Rect(395, 200, 400, 600), "And that's all there is to it!\nI think you're ready for the real thing. You can always come back and run the tutorial from the fort menu if you want to.", myGUIStyle);
		if(GUI.Button(Rect(540, 520, 150, 150), tutorialOKTex, myGUIStyle)){
			if(maxLevel == 0){
				maxLevel = 1;
				PlayerPrefs.SetInt("level",maxLevel);
			}
			//WaitForAction("finish");
			//UnPauseGame();
			Application.LoadLevel("InsideFort");
		}
	}
}

function WaitForAction(action : String){
	waitingForAction = true;
	if(action == "tilt"){
		yield MyWaitFunction(3);
		tutorialSequence = 3;
		waitingForAction = false;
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

//set up weapon buttons		
function CreateWeaponButton(buttonY : int, buttonTexture : Texture, weaponString : String, weaponBase : String){
	var buttonX : int;
	if(weaponBase == "Shooter"){
		buttonX = 1040;		
		selectedItemString = "shotObject";
	}
	if(weaponBase == "Thrower"){
		buttonX = 1150;				
		selectedItemString = "thrownObject";
	}
	
	if(GUI.Button(Rect(buttonX, buttonY, 80, 80), buttonTexture, myGUIStyle)){	
		if(isPaused == false && won == false && lost == false){	
			GetComponent.<AudioSource>().PlayOneShot(audioClick);	
			selectedItemClass = selectedItemString;
			selectedItem = weaponString;
		}
	}
}

//set up couch buttons		
function CreateCouchButton(){	
	if(threwCouch == false){
		if(GUI.Button(Rect(1095, 500, 80, 80), couchButtonTexture, myGUIStyle)){	
			if(isPaused == false && won == false && lost == false){
				GetComponent.<AudioSource>().PlayOneShot(audioClick);
				selectedItemClass = "couch";
				selectedItem = "couch";
			}
		}
	}
	else{
		GUI.DrawTexture(Rect(1095, 500, 80, 80), couchButtonGrayTexture, ScaleMode.ScaleToFit, true, 1.0f);
	}
}

//set up bottom buttons		
function CreateBoyButton(buttonX : int, buttonTexture : Texture, grayButtonTexture : Texture, requiredPopPoints : int, boyString : String){
	currentRatio = popPoints/requiredPopPoints;
	if(currentRatio >= 1.0){
		currentRatio = 1.0;
	}
	
	if(popPoints >= requiredPopPoints){
		if(GUI.Button(Rect(buttonX, 624, 80, 80), buttonTexture, myGUIStyle)){	
			if(isPaused == false && won == false && lost == false && sentTutorialBoy == false){
				GetComponent.<AudioSource>().PlayOneShot(audioClick);
				newBoy = Instantiate(boy, Vector3(-18.5, -3, 3.3), Quaternion.identity);
				boyScript = newBoy.GetComponent("Boy_Script");
				boyScript.SetBoy(boyString);
				popPoints -= requiredPopPoints;
				fortBoyCallerScript.PlayGoGoGo();
				if(tutorialStarted == true && tutorialSequence == 8){
					sentTutorialBoy = true;
					yield MyWaitFunction(3.0);
					waitingForAction = false;
					tutorialSequence = 9;
					ShowTutorial();
				}
			}
		}
	}else{
		if(GUI.Button(Rect(buttonX, 624, 80, 80), grayButtonTexture, myGUIStyle)){	
			//Debug.Log("Not enough pop points");
		}
	}
	GUI.DrawTexture(Rect((buttonX-2), 701, 90, 16), popPointsBarTexture, ScaleMode.ScaleToFit, true, 10.0f);	
	GUI.Box(Rect(buttonX, 707, currentRatio * 86, 6), "", "popbar");
	
}

function SetUpBoyButtons(currentUnit : String){
	var xmlText : String;
	var xmlFile : TextAsset;
	
	xmlFile = Resources.Load("Data/Boys");
	xmlText = xmlFile.text;
	//xmlText = System.IO.File.ReadAllText(Resources.Load("Data/Boys"));
	
	var reader = TinyXmlReader(xmlText);
	while (reader.Read()){
		if (reader.tagName == "boytype" && reader.isOpeningTag){
			while(reader.Read("boytype")) // read as long as not encountering the closing tag for Skills
			{ 
				if (reader.isOpeningTag)
				{
					if(reader.tagName == "name"){
						thisUnit = reader.content;
					}
					if(thisUnit == currentUnit){
						if(reader.tagName == "buttonX"){
							var buttonX : int = parseInt(reader.content);
						}
						if(reader.tagName == "buttonReadyTex"){
							var boyButtonReadyTex : Texture = Resources.Load(reader.content);
						}
						if(reader.tagName == "buttonWaitTex"){
							var boyButtonWaitTex : Texture = Resources.Load(reader.content);
						}
						if(reader.tagName == "popPoints"){
							var requiredPopPoints : int = parseInt(reader.content);
						}
						if(reader.tagName == "order"){
							var recruitOrder : int = parseInt(reader.content);
							if(recruitOrder <= highUnit){
								buttonXArray[recruitOrder] = buttonX;
								currentTextureArray[recruitOrder] = boyButtonReadyTex;
								currentGrayTextureArray[recruitOrder] = boyButtonWaitTex;
								popPointsArray[recruitOrder] = requiredPopPoints;
								boyStringArray[recruitOrder] = thisUnit;
							}
						}						
					}
				}
			}
		}
	}		
}

function GetCards(){
	numPowerCards = PlayerPrefs.GetInt("PowerCard");
	oldPowerCards = PlayerPrefs.GetInt("PowerCard");
	
	numHealthCards = PlayerPrefs.GetInt("HealthCard");
	oldHealthCards = PlayerPrefs.GetInt("HealthCard");
	
	numPopCards = PlayerPrefs.GetInt("PopCard");
	oldPopCards = PlayerPrefs.GetInt("PopCard");
	
	numTimeCards = PlayerPrefs.GetInt("TimeCard");
	oldTimeCards = PlayerPrefs.GetInt("TimeCard");
	
	numSpreadCards = PlayerPrefs.GetInt("SpreadCard");
	oldSpreadCards = PlayerPrefs.GetInt("SpreadCard");
	
	numSlowCards = PlayerPrefs.GetInt("SlowCard");
	oldSlowCards = PlayerPrefs.GetInt("SlowCard");
	
	yield;
}

function SetUpWeaponButtons(currentWeapon : String, currentTexture : Texture){
	var buttonY : int;
	var weaponBase : String;
	var weaponOrder : int;
	
	var xmlText : String;
	var xmlFile : TextAsset;
	
	xmlFile = Resources.Load("Data/Weapons");
	xmlText = xmlFile.text;
	//xmlText = System.IO.File.ReadAllText(Resources.Load("Data/Weapons"));
	
	var reader = TinyXmlReader(xmlText);
	while (reader.Read()){
		if (reader.tagName == "weapontype" && reader.isOpeningTag){
			while(reader.Read("weapontype"))
			{ 
				if (reader.isOpeningTag)
				{
					if(reader.tagName == "name"){
						thisWeapon = reader.content;
					}
					if(thisWeapon == currentWeapon){
						if(reader.tagName == "base"){
							weaponBase = reader.content;
						}
						if(reader.tagName == "order"){
							weaponOrder = parseInt(reader.content);
						}
						if(reader.tagName == "buttonY"){
							buttonY = parseInt(reader.content);
							if(weaponBase == "Shooter"){
								if(weaponOrder <= highShooter){
									currentShooterTextureArray[weaponOrder] = currentTexture;
									shooterButtonYArray[weaponOrder] = buttonY;
									shooterStringArray[weaponOrder] = thisWeapon;
								}
							}
							if(weaponBase == "Thrower"){
								if(weaponOrder <= highThrower){
									currentThrowerTextureArray[weaponOrder] = currentTexture;
									throwerButtonYArray[weaponOrder] = buttonY;
									throwerStringArray[weaponOrder] = thisWeapon;
								}
							}
						}
					}
				}
			}
		}
	}		
}

function ShowVictoryMenu(){
	isPaused = true;
	savedTimeScale = Time.timeScale;
	Time.timeScale = 0;
	
	if(statusUpdated == false){
		if(currentLevel == maxLevel){
			var oldMaxLevel = maxLevel.ToString();
			var newMaxLevel : String = (parseInt(oldMaxLevel) + 1).ToString();
			PlayerPrefs.SetInt("level", parseInt(newMaxLevel));
		}
		var newMoney : String = money.ToString();
		PlayerPrefs.SetInt("money", parseInt(newMoney));
		GetComponent.<AudioSource>().PlayOneShot(audioChaChing);
		UpdateCards();
		statusUpdated = true;
	}
	
}

function SlideWonIn(){
	var rangeObjects : GameObject[] = GameObject.FindGameObjectsWithTag("RangeObject");
	for(var rangeI : int = 0; rangeI < rangeObjects.length; rangeI++){
		Destroy(rangeObjects[rangeI]);
	}
	if(currentLevel == 0){
		levelString = "the tutorial";
	}else{
		levelString = "level " + currentLevel.ToString();
	}
	powerSlider = 0;
	Time.timeScale = 0;
	slidingWonIn = true;
}

function UpdateCards(){
	PlayerPrefs.SetInt("PowerCard", numPowerCards);
	PlayerPrefs.SetInt("PopCard", numPopCards);
	PlayerPrefs.SetInt("HealthCard", numHealthCards);
	PlayerPrefs.SetInt("TimeCard", numTimeCards);
	PlayerPrefs.SetInt("SlowCard", numSlowCards);
	PlayerPrefs.SetInt("SpreadCard", numSpreadCards);	
}

function ShowDefeatedMenu(){
	isPaused = true;
	savedTimeScale = Time.timeScale;
	Time.timeScale = 0;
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

function SlideCardsIn(){
	slidingCardsIn = true;
}

function SlideCardsOut(){
	slidingCardsOut = true;
}

function SlidePauseIn(){
	Time.timeScale = 0;
	if(lost == false && won == false){
		GetComponent.<AudioSource>().PlayOneShot(audioTimeOut);
	}
	slidingPauseIn = true;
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
	powerSlider = 0;
	Time.timeScale = 0;
	slidingLostIn = true;
}

function PauseGame() {
	isPaused = true;
	savedTimeScale = Time.timeScale;
	Time.timeScale = 0;
	pauseY = 135;
	slidingPauseIn = false;
	slidingTimeIn = false;
	
}

function UnPauseGame() {
	pauseY = -700;
	isPaused = false;
	Time.timeScale = 1;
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
    	PauseGame();
    }
}

function AddPointsAndMoney(points : int){
	money += points;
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
}

function SetLoadingScreen(){
	var randomLoad : float;
	randomLoad = Random.Range(0.0, 8.0);
	if(randomLoad <= 1.0){
		loadScreenString = "images/LoadingImages/LoadingBiggerView";
	}
	else if(randomLoad <= 2.0){
		loadScreenString = "images/LoadingImages/LoadingBinoculars";
	}
	else if(randomLoad <= 3.0){
		loadScreenString = "images/LoadingImages/LoadingCards";
	}
	else if(randomLoad <= 4.0){
		loadScreenString = "images/LoadingImages/LoadingCouch";
	}
	else if(randomLoad <= 5.0){
		loadScreenString = "images/LoadingImages/LoadingLemonadeStand";
	}
	else if(randomLoad <= 6.0){
		loadScreenString = "images/LoadingImages/LoadingMoney";
	}
	else if(randomLoad <= 7.0){
		loadScreenString = "images/LoadingImages/LoadingPremium";
	}
	else{
		loadScreenString = "images/LoadingImages/LoadingRosebush";
	}
	loadScreenTexture = Resources.Load(loadScreenString);
	PlayerPrefs.SetString("LoadingImage", loadScreenString);
}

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
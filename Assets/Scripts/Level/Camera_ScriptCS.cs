using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Camera_ScriptCS : MonoBehaviour {
	int speed = 10;
	GameObject collidedWith;
	public AudioClip audioChaChing;
	public AudioClip audioCelebrate;
	public AudioClip audioClick;
	public AudioClip audioTimeOut;
	public AudioClip audioBuzzer;
	public bool playedCelebration;
	//Girl/Boy Audio
	public AudioClip audioStick;
	public AudioClip audioElectrocute;
	public AudioClip audioSlap;
	public AudioClip audioLick;
	public AudioClip audioBerthaFighting;
	public AudioClip audioBerthaCrying;
	public AudioClip audioWitchCackle;
	public AudioClip audioGirlFall;
	public AudioClip audioBerthaFall;
	public AudioClip audioPaintball;
	public AudioClip audioEllieFall;
	public AudioClip audioFall;
	public AudioClip audioDogFall;
	public AudioClip audioCannon;
	public AudioClip audioMikeyAttack;
	public AudioClip audioMikeyWalk;
	public AudioClip audioDogAttack;

	//Fort Audio
	public AudioClip audioCrash1;
	public AudioClip audioBoysFalling1;
	public AudioClip audioCrash2;
	public AudioClip audioBoysFalling2;
	public AudioClip audioPopUp;
	public AudioClip audioWahOh;
	public AudioClip audioTruce;
	public AudioClip audioSplat;

	//Fort Boy Audio
	public AudioClip audioGoGetEm;
	public AudioClip audioGoGoGo;
	public AudioClip audioFire;
	public AudioClip audioSlingShot;
	public AudioClip audioPaintballGun;
	public AudioClip audioSpitWad;

	//Variables for GUI
	public bool timedOut;
	bool showedTimedOutPanel;
	public Texture thrownObjectHitTex;
	public Texture appleTex;
	public Texture acornTex;
	public Texture spitWadTex;
	public Texture balloonTex;
	public Texture paintballTex;
	public Texture diaperTex;
	public bool isPaused = false;
	float savedTimeScale;
	GameObject fortBoy1;
	GameObject fortBoy2;
	GameObject start;
	private float startTime = 0.1f;
	GameObject powerSlider;
	float maxPowerFloat;
	string selectedItemClass = "shotObject";
	Sprite loadScreenTexture;
	GameObject girl;

	//Variables for Button Clicks
	public GameObject boy;
	GameObject newBoy;
	public GameObject couch;
	GameObject newCouch;
	Boy_Script boyScript;
	FortBoy_Script fortBoyScript;
	FortBoy_Script fortBoyScript2;
	string selectedItem = "Acorn";
	string selectedItemString;
	public GameObject preview;
	Roof_Script houseScript;
	GameObject house;
	GameObject hills;
	GameObject hills2;
	GameObject grassHolder;
	GameObject mountains;
	GameObject trail;
	GameObject bush;
	GameObject fort;
	Fort_ScriptCS fortScript;
	public bool zooming;
	Vector3 lostPoint;
	Vector3 wonPoint;
	float cameraZoomSpeed = 0.1f;
	float nextFrameTime;
	float nextZoomFrameTime;
	public bool won;
	public bool lost;
	bool statusUpdated;
	//Pinch to zoom
	int zoomSpeed = 1;
	float MINSCALE = 7.2f;
	float MAXSCALE = 16.8F;
	float minPinchSpeed = 5.0F;
	float varianceInDistances = 5.0F;
	float touchDelta = 0.0F;
	Vector2 prevDist = new Vector2(0f,0f);
	Vector2 curDist = new Vector2(0f,0f);
	float speedTouch0 = 0.0F;
	float speedTouch1 = 0.0F;
	Vector2 startingDistance = new Vector2(0f,0f);
	public bool dblClkZoomIn;
	public bool dblClkZoomOut;
	float dblClkStart;
	//Tutorial
	public int tutorialSequence;
	bool tutorialStarted;
	bool tutorialActive;
	float timeForBoy;
	bool waitingForAction;
	bool tutorialFinished;
	float sliderCountStart;
	public Sprite tutorialRotate;
	public Sprite tutorialTap;
	//Stats board
	float popPoints;
	float startingFortHealth;
	int totalPoints;
	int fortLevel;

	float myTime;
	float nextPointTime;

	//Player Prefs
	int maxLevel;
	int money;
	float maxPopPoints;
	int popPointsLevel;
	int highUnit;
	int highShooter;
	int highThrower;
	public int currentLevel;
	int unlockedRosebush;
	int unlockedCouch;
	int oldMoney;
	string thisUnit;
	string thisWeapon;
	GameObject fortBoyCaller;
	FortBoy_Script fortBoyCallerScript;
	float healthBarWidthMultiplier;
	float popBarWidthMultiplier;
	GameObject girlGenerator;
	GirlGenerator_Script girlGeneratorScript;
	bool threwCouch;
	//Timer stufffloat minutes = 5;
	public float minutes = 5f;
	public float seconds = 0f;
	public float milliseconds = 0f;
	bool slidingTimeIn;
	bool slidingLostIn;
	bool slidingWonIn;
	bool doneLoadingTextures;
	string loadScreenString;
	//Card Textures;
	public Sprite powerCard;
	public Sprite popCard;
	public Sprite slowCard;
	public Sprite spreadCard;
	string levelString;
	List<GameObject> weaponPreviews = new List<GameObject>();
	TimeCard_Script timeCardScript;
	// Use this for initialization
	void Start () {

		Time.timeScale = 1.0f;

		if(PlayerPrefs.GetInt("currentlevel") == 0){
			tutorialSequence = 1;
		}

		PlayerPrefs.SetString("SelectedWeapon", "Acorn");
		PlayerPrefs.SetString("SelectedWeaponType", "shotObject");
		
		//Set up coroutines to help with memory issues
		StartCoroutine(SetGameObjects());
		StartCoroutine(SetPlayerPrefs());
		StartCoroutine(BuildTrajectory("shotObject"));
		StartCoroutine(LoadGirlAndBoyAudioFiles());
		StartCoroutine(LoadFortAudioFiles());
		StartCoroutine(LoadFortBoyAudioFiles());
		StartCoroutine(LoadGUITextures());
		StartCoroutine(SetPopPoints());
		StartCoroutine(LoadGirlGenerator());

		if(unlockedRosebush == 1 && currentLevel != 0){
			SpawnRosebush();
		}		

		if(GameObject.Find("GPGHandler")){
			if(currentLevel >= 10){
				GameObject.Find("GPGHandler").GetComponent<GPGHandler_Script>().UnlockAchievement(GPGSIds.achievement_is_that_a_castle);
			}
			if(currentLevel >= 20){
				GameObject.Find("GPGHandler").GetComponent<GPGHandler_Script>().UnlockAchievement(GPGSIds.achievement_witchy_woman);
			}
		}
		
		lostPoint = new Vector3(-14.5f, -2f, 4f);
		wonPoint = new Vector3(-12.3f, 2.2f, 4f);
		statusUpdated = false;
		
		oldMoney = money;
		startingFortHealth = fortScript.startHealth;
		
		popPoints = 1;
		healthBarWidthMultiplier = startingFortHealth / 4;
		popBarWidthMultiplier = maxPopPoints / 4;

		if(GameObject.Find("LoadingImage")){
			GameObject.Find("LoadingImage").GetComponent<Animator>().SetTrigger("SlideOut");
		}
	}
	
	// Update is called once per frame
	void Update () {
		hills.transform.position = new Vector3(transform.position.x * (.1f), hills.transform.position.y, hills.transform.position.z);
		hills2.transform.position = new Vector3(transform.position.x * (0.3f), hills2.transform.position.y, hills2.transform.position.z);
		mountains.transform.position = new Vector3(transform.position.x * (.4f), mountains.transform.position.y, mountains.transform.position.z);
		bush.transform.position = new Vector3(bush.transform.position.x * (-.1f), bush.transform.position.y, bush.transform.position.z);
	
		if(Input.GetKeyDown(KeyCode.Escape)) {
			if(!isPaused){
				SlidePauseIn();
			}else{
				UnPauseGame();
			}
		}

		if(minutes > 0 || seconds > 0f){
			if(won == false && lost == false)
			//Timer
			if(milliseconds <= 0f){
				if(seconds <= 0f){
					minutes--;
					seconds = 59f;
				}
				else if(seconds >= 0f){
					seconds--;
				}
				milliseconds = 100f;
			}
			milliseconds -= Time.deltaTime * 100f;
		}
		if(minutes == 0f && seconds == 0f){
			if(timedOut == false){
				SlideTimeIn();
			}
		}
		UpdateTimer();
	
		if(!isPaused && !lost && !won){		
			//Adding popularity points
			if(Time.time > nextPointTime && popPoints < maxPopPoints){
				if(GameObject.Find("PopCard").GetComponent<Card_Script>().cardActive){
					popPoints += 2;
				}
				else{
					popPoints += 1;
				}
				nextPointTime = Time.time + .1f;
			}
		
			//double tap/click to zoom
			if(currentLevel != 0 || tutorialSequence > 3){
				if(Input.GetMouseButtonUp(0)){
					if(Input.mousePosition.x < 800f && Input.mousePosition.y > 100f){
						if((Time.time - dblClkStart) < 0.3f){
							OnDoubleClick();
							dblClkStart = -1;
						}else{
							dblClkStart = Time.time;
						}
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
		
			if(GetComponent<Camera>().orthographicSize > 16.8f){
				GetComponent<Camera>().orthographicSize = 16.8f;
				dblClkZoomOut = false;
			}
			if(GetComponent<Camera>().orthographicSize < 7.2f){
				GetComponent<Camera>().orthographicSize = 7.2f;
				dblClkZoomIn = false;
				transform.position = new Vector3 (transform.position.x, 0f, transform.position.z);
			}
			
			//Set up movement when no touch/click events are happening
			if(dblClkZoomIn == false && dblClkZoomOut == false){
				if(GetComponent<Camera>().orthographicSize > 7.2f && GetComponent<Camera>().orthographicSize <= 11.1999999f){
					GetComponent<Camera>().orthographicSize -= .4f;
				}
				if(GetComponent<Camera>().orthographicSize < 16.8f && GetComponent<Camera>().orthographicSize >= 11.2f){
					GetComponent<Camera>().orthographicSize += .4f;
				}
				if(GetComponent<Camera>().orthographicSize == 16.8f){
					transform.position = new Vector3 (-2f, 6f, transform.position.z);
				}
				
				//allow scrolling if camera is sized at 7.2
				if(GetComponent<Camera>().orthographicSize == 7.2f){
					if(Input.GetAxis("Horizontal") > 0f){
						if(collidedWith != null && collidedWith.CompareTag("Right Border")){
							return;
						}
						transform.Translate(new Vector3(1f * speed * Time.deltaTime, 0f, 0f));
					}
					
					if(Input.GetAxis("Horizontal") < 0f){
						if(collidedWith != null && collidedWith.CompareTag("Left Border")){
							return;
						}
						transform.Translate(new Vector3(-1f * speed * Time.deltaTime, 0f, 0f));
					}
					
					//accelerometer stuff
					Vector3 dir = Vector3.zero;
					dir.x = Input.acceleration.x;
					if(transform.position.x > 10.0f || transform.position.x < -10.0f){
						dir *= Time.deltaTime * (.5f);
					}
					else if(transform.position.x > 5.0f || transform.position.x < -5.0f){
						dir *= Time.deltaTime * (1.5f);
					}else{
						dir *= Time.deltaTime * (3f);    	
					}
					if(transform.position.x > 11f){
						transform.position = new Vector3(11f, transform.position.y, transform.position.z);
					}
					if(transform.position.x < -11f){
						transform.position = new Vector3(-11f, transform.position.y, transform.position.z);
					}
					if(transform.position.x <= 11f && transform.position.x >= -11f){
						transform.Translate (dir * speed);
					}
				}
			}
		}

		if(!lost && !won && dblClkZoomOut){
			transform.position = Vector3.Lerp(transform.position, new Vector3(-2f, 6f, 4f), Time.deltaTime * 5.0f);
			//transform.position.y = (GetComponent<Camera>().orthographicSize - 7.2f) * .75f;
			if(GetComponent<Camera>().orthographicSize < 16.8f){
				GetComponent<Camera>().orthographicSize += .4f;
				//nextZoomFrameTime += cameraZoomSpeed;
			}
		}
		if(lost == false && won == false && dblClkZoomIn == true){
			transform.position = Vector3.Lerp(transform.position, new Vector3(0f, 0f, 4f), Time.deltaTime * 10.0f);
			//transform.position.y = (GetComponent<Camera>().orthographicSize - 7.2f) * .75f;
			if(GetComponent<Camera>().orthographicSize > 7.2f){
				GetComponent<Camera>().orthographicSize -= .4f;
				//nextZoomFrameTime += cameraZoomSpeed;
			}
		}
		
		
		if(lost && zooming && Time.time > nextFrameTime){
			transform.position = Vector3.Lerp(transform.position, lostPoint, Time.deltaTime * 10.0f);
			if(GetComponent<Camera>().orthographicSize > 3.5f){
				GetComponent<Camera>().orthographicSize -= .1f;
				nextFrameTime += cameraZoomSpeed;
			}
		}
		if(won && zooming && Time.time > nextFrameTime){
			transform.position = Vector3.Lerp(transform.position, wonPoint, Time.deltaTime * 10.0f);
			if(GetComponent<Camera>().orthographicSize > 3.5f){
				GetComponent<Camera>().orthographicSize -= .1f;
				nextFrameTime += cameraZoomSpeed;
			}
		}
	}
	public void RestartLevel(){
		Time.timeScale = 1.0f;
		if(GameObject.Find("LoadingImage")){
			GameObject.Find("LoadingImage").GetComponent<Animator>().SetTrigger("SlideIn");
		}else{
			SceneManager.LoadScene("Main");
		}
	}

	public void NextLevel(){
		PlayerPrefs.SetInt("currentlevel", currentLevel + 1);
		Time.timeScale = 1.0f;
		GameObject.Find("LoadingImage").GetComponent<Animator>().SetTrigger("SlideIn");
	}

	public void QuitLevel(){
		Time.timeScale = 1.0f;
		SceneManager.LoadScene("InsideFort");
	}

	public void LemonadeStand(){
		Time.timeScale = 1.0f;
		SceneManager.LoadScene("LemonadeStand");
	}

	IEnumerator SetPlayerPrefs(){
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
		yield return null;
	}

	IEnumerator SetGameObjects(){
		fortBoyCaller = GameObject.FindGameObjectWithTag("Caller");
		fortBoyCallerScript = fortBoyCaller.GetComponent<FortBoy_Script>();
		fortBoy1 = GameObject.FindGameObjectWithTag("FortBoy1");
		fortBoy2 = GameObject.FindGameObjectWithTag("FortBoy2");
		house = GameObject.FindGameObjectWithTag("Roof");
		houseScript = house.GetComponent<Roof_Script>();
		mountains = GameObject.Find("Mountains");
		hills = GameObject.Find("Hills");
		hills2 = GameObject.Find("Hills2");
		fort = GameObject.Find("Fort Front");
		fortScript = fort.GetComponent<Fort_ScriptCS>();
		bush = GameObject.FindGameObjectWithTag("Bush");
		powerSlider = GameObject.Find("TargetSlider");
		timeCardScript = GameObject.Find("TimedOutPanel").GetComponent<TimeCard_Script>();
		yield return null;
	}

	IEnumerator LoadGirlGenerator(){
		girlGenerator = GameObject.FindGameObjectWithTag("GirlGenerator");
		girlGeneratorScript = girlGenerator.GetComponent<GirlGenerator_Script>();
		doneLoadingTextures = true;
		yield return null;
	}
	public void SlideWonIn(){
		if(!slidingWonIn){
			GameObject[] rangeObjects = GameObject.FindGameObjectsWithTag("RangeObject");
			for(int rangeI = 0; rangeI < rangeObjects.Length; rangeI++){
				Destroy(rangeObjects[rangeI]);
			}
			if(currentLevel == 0){
				levelString = "the tutorial";
			}else{
				levelString = "level " + currentLevel.ToString();
			}
			GameObject.Find("PauseBG").GetComponent<Image>().enabled = true;
			GameObject.Find("WonHeader").GetComponent<Text>().text = GameObject.Find("WonHeader").GetComponent<Text>().text.Replace("...", currentLevel.ToString());
			GameObject.Find("StartMoney").GetComponent<Text>().text = "$" + oldMoney.ToString();
			GameObject.Find("InLevelMoney").GetComponent<Text>().text = "$" + (money - oldMoney).ToString();
			GameObject.Find("TotalMoney").GetComponent<Text>().text = "$" + money.ToString();
			powerSlider.GetComponent<Slider>().value = 0;
			GameObject.Find("WonPanel").GetComponent<Animator>().SetTrigger("SlideIn");
			//GameObject.Find("FacebookPanel").GetComponent<Animator>().SetTrigger("SlideIn");
			if(currentLevel == 0 && GameObject.Find("GPGHandler")){
				GameObject.Find("GPGHandler").GetComponent<GPGHandler_Script>().UnlockAchievement(GPGSIds.achievement_finish_the_tutorial);
			}

			PlayerPrefs.SetInt("money", money);
			GetComponent<AudioSource>().PlayOneShot(audioChaChing);

			if(currentLevel == maxLevel){
				PlayerPrefs.SetInt("level", maxLevel + 1);
				if(GameObject.Find("GPGHandler")){
					GameObject.Find("GPGHandler").GetComponent<GPGHandler_Script>().ReportScore(GPGSIds.leaderboard_decorated_officers, currentLevel);
				}
			}

			slidingWonIn = true;
		}
	}

	public void ZoomLost(){
		zooming = true;
		lost = true;
	}

	public void ZoomWon(){
		zooming = true;
		won = true;
		if(playedCelebration == false){
			GetComponent<AudioSource>().PlayOneShot(audioCelebrate);
			playedCelebration = true;
		}
	}

	public void SlidePauseIn(){
		if(!isPaused && !lost && !won){
			GetComponent<AudioSource>().PlayOneShot(audioTimeOut);
		}
		isPaused = true;
		GameObject.Find("PauseBG").GetComponent<Image>().enabled = true;
		GameObject.Find("PausePanel").GetComponent<Animator>().SetTrigger("SlideIn");
	}

	void SlideTimeIn(){	
		timedOut = true;
		isPaused = true;
		GameObject.Find("PauseBG").GetComponent<Image>().enabled = true;
		timeCardScript.UpdateTimedOutPanel();
		GameObject.Find("TimedOutPanel").GetComponent<Animator>().SetTrigger("SlideIn");
	}

	public void SlideLostIn(){
		GameObject[] rangeObjects = GameObject.FindGameObjectsWithTag("RangeObject");
		for(int rangeI = 0; rangeI < rangeObjects.Length; rangeI++){
			Destroy(rangeObjects[rangeI]);
		}
		powerSlider.GetComponent<Slider>().value = 0;
		GameObject.Find("LostPanel").GetComponent<Animator>().SetTrigger("SlideIn");
	}

	public void FireWeapon(){
		if(PlayerPrefs.GetString("SelectedWeaponType") == "couch"){
			HideTrajectory(-12.0f);			
			if(powerSlider.GetComponent<Slider>().value > 0.0){
				if(won == false && lost == false){
					fortBoyScript2 = fortBoy2.GetComponent<FortBoy_Script>();
					fortBoyScript = fortBoy1.GetComponent<FortBoy_Script>();
					fortBoyScript.PushCouch();
					fortBoyScript2.PushCouch();
					fortBoyCallerScript.PushCouch();
					SpawnCouch();
					threwCouch = true;
					GameObject.Find("CouchButton").GetComponent<Button>().interactable = false;
					GameObject.Find("SlingshotButton").GetComponent<WeaponButton_Script>().SetSelectedWeaponType();
				}else{				
					powerSlider.GetComponent<Slider>().value = 0.0f;
				}
			}
		}
		else{
			if(PlayerPrefs.GetString("SelectedWeaponType") == "thrownObject"){
				HideTrajectory(-14.0f);
			}
			if(PlayerPrefs.GetString("SelectedWeaponType") == "shotObject"){
				HideTrajectory(-12.0f);
			}	
			if(powerSlider.GetComponent<Slider>().value > 0.0f){
				if(PlayerPrefs.GetString("SelectedWeaponType") == "thrownObject"){
					fortBoyScript = fortBoy2.GetComponent<FortBoy_Script>();
				}
				if(PlayerPrefs.GetString("SelectedWeaponType") == "shotObject"){
					fortBoyScript = fortBoy1.GetComponent<FortBoy_Script>();
				}
				if(!won && !lost && !fortBoyScript.hiding){
					if(currentLevel != 0){
						fortBoyScript.Fire(PlayerPrefs.GetString("SelectedWeapon"), PlayerPrefs.GetString("SelectedWeaponType"), powerSlider.GetComponent<Slider>().value);
						fortBoyCallerScript.PlayFire();
						fortBoyScript.PlayWeaponAudio();
						powerSlider.GetComponent<Slider>().value = 0.0f;
					}else{ //if it is the tutorial & sequence is 9, fire & start timer
						if(tutorialSequence == 13){
							WaitForAction("afterweapon");
							fortBoyScript.Fire(PlayerPrefs.GetString("SelectedWeapon"), PlayerPrefs.GetString("SelectedWeaponType"), powerSlider.GetComponent<Slider>().value);
							fortBoyCallerScript.PlayFire();
							fortBoyScript.PlayWeaponAudio();
						}
						powerSlider.GetComponent<Slider>().value = 0.0f;			
					}
				}else{				
					powerSlider.GetComponent<Slider>().value = 0.0f;
				}
			}
		}
	}

	void UpdateTimer(){
		if(GameObject.Find("Time")){
			if(seconds < 10){
				GameObject.Find("Time").GetComponent<Text>().text = minutes.ToString() + ":0" + seconds.ToString();
			}else{
				GameObject.Find("Time").GetComponent<Text>().text = minutes.ToString() + ":" + seconds.ToString();
			}
			if(minutes >= 1){
				GameObject.Find("Time").GetComponent<Text>().color = Color.white;
			}else{
				GameObject.Find("Time").GetComponent<Text>().color = Color.red;
			}
		}
	}


	void QuickPause() {
		isPaused = true;
		GameObject.Find("PausePanel").GetComponent<RectTransform>().localPosition = new Vector2(0, 0);
		GameObject.Find("PauseBG").GetComponent<Image>().enabled = true;
		savedTimeScale = Time.timeScale;
		Time.timeScale = 0;
	}

	public void PauseGame() {
		GameObject.Find("PauseBG").GetComponent<Image>().enabled = true;
		isPaused = true;
		savedTimeScale = Time.timeScale;
		Time.timeScale = 0;
	}

	void LoadIAP(){
		SceneManager.LoadScene("IAP");
	}

	public void UnPauseGame() {
		Time.timeScale = 1;
		if(showedTimedOutPanel){
			showedTimedOutPanel = false;
		}
		if(timedOut){
			timedOut = false;
		}
		isPaused = false;
		if(!tutorialStarted || waitingForAction){
			GameObject.Find("PausePanel").GetComponent<Animator>().SetTrigger("SlideOut");
		}
		GameObject.Find("PauseBG").GetComponent<Image>().enabled = false;
	}

	public void WaitForAction(string action){
		GameObject.Find("TutorialText").GetComponent<RectTransform>().localScale = new Vector3(0, 0, 0);
		if(GameObject.Find("TutorialPanel").GetComponent<RectTransform>().sizeDelta.x > 0.1){
			GameObject.Find("TutorialPanel").GetComponent<Animator>().SetTrigger("Hide");
		}
		UnPauseGame();
		waitingForAction = true;
		if(action == "tilt" || action == "afterboy" || action == "afterweapon"){
			StartCoroutine(MyWaitFunction(4f, action));
		}if(action == "finish"){
			StartCoroutine(MyWaitFunction(4f, action));
		}
	}
	IEnumerator MyWaitFunction (float delay, string action) {
		float timer = Time.time + delay;
		while (Time.time < timer) {
			yield return null;
		}
		if(action == "tilt" || action == "afterboy" || action == "afterweapon"){
			waitingForAction = false;
			ContinueTutorial();
		}
		if(action == "finish"){
			waitingForAction = false;
			won = true;
			SlideWonIn();
		}
	}

	public void ContinueTutorial(){
		tutorialSequence++;
		if(tutorialSequence == 3){
			GameObject.Find("TutorialRotate").GetComponent<Image>().enabled = true;
			GameObject.Find("TutorialOK").GetComponent<Button>().enabled = false;
			WaitForAction("tilt");
		}else if(tutorialSequence == 5){
			GameObject.Find("TutorialTappy").GetComponent<Image>().enabled = true;
			GameObject.Find("TutorialImage").GetComponent<Image>().enabled = false;
			GameObject.Find("TutorialOK").GetComponent<Button>().enabled = false;
			WaitForAction("tap");
		}else if(tutorialSequence == 11){	
			GameObject.Find("TutorialOK").GetComponent<Button>().enabled = false;
			WaitForAction("boy");
		}else if(tutorialSequence == 13){
			GameObject.Find("TutorialOK").GetComponent<Button>().enabled = false;
			WaitForAction("fire");
		}else if(tutorialSequence == 15){
			GameObject.Find("TutorialOK").GetComponent<Button>().enabled = false;
			WaitForAction("finish");		
			fortBoy1.GetComponent<FortBoy_Script>().Celebrate();
			fortBoy2.GetComponent<FortBoy_Script>().Celebrate();
			fortBoyCaller.GetComponent<FortBoy_Script>().Celebrate();
			ZoomWon();
		}else{
			ShowTutorial(tutorialSequence);
		}
	}

	public void ShowTutorial(int tutorialSequence){
		tutorialStarted = true;
		tutorialActive = true;
		GameObject.Find("TutorialOK").GetComponent<Button>().enabled = true;
		if(tutorialSequence == 1){
			GameObject.Find("TutorialPanel").GetComponent<Animator>().SetTrigger("Show");
			GameObject.Find("TutorialText").GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
		}
		if(tutorialSequence == 2){
			GameObject.Find("TutorialImage").GetComponent<Image>().sprite = tutorialRotate;
			GameObject.Find("TutorialImage").GetComponent<Image>().enabled = true;
			GameObject.Find("TutorialImage").GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
			GameObject.Find("TutorialText").GetComponent<Text>().text = "To scroll, simply tilt the screen left and right. Hit OK to try it out.";
		}
		if(tutorialSequence == 4){
			GameObject.Find("TutorialRotate").GetComponent<Image>().enabled = false;
			GameObject.Find("TutorialPanel").GetComponent<Animator>().SetTrigger("Show");
			GameObject.Find("TutorialImage").GetComponent<Image>().sprite = tutorialTap;
			GameObject.Find("TutorialImage").GetComponent<RectTransform>().localScale = new Vector3(.5f, 1f, 1f);
			GameObject.Find("TutorialText").GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
			GameObject.Find("TutorialText").GetComponent<Text>().text = "Good job!\nNow if you want a wider view of the level, just double tap anywhere on the screen. Press OK to give it a shot.";
		}
		if(tutorialSequence == 6){
			GameObject.Find("TutorialTappy").GetComponent<Image>().enabled = false;
			GameObject.Find("TutorialImage").GetComponent<Image>().enabled = false;
			GameObject.Find("TutorialImage").GetComponent<RectTransform>().localScale = new Vector3(0, 0, 0);
			GameObject.Find("TutorialPanel").GetComponent<Animator>().SetTrigger("Show");
			GameObject.Find("TutorialText").GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
			GameObject.Find("ArrowHolderHouse").GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
			GameObject.Find("TutorialText").GetComponent<Text>().text = "You're a natural!\nNow that you can see what's going on, take a gander at that playhouse over there.";			
		}
		if(tutorialSequence == 7){
			GameObject.Find("TutorialText").GetComponent<Text>().text = "The goal is to take down that house before the girls destroy your tree fort.";
		}
		if(tutorialSequence == 8){
			GameObject.Find("ArrowHolderHouse").GetComponent<RectTransform>().localScale = new Vector3(0, 0, 0);
			GameObject.Find("TutorialText").GetComponent<Text>().text = "Speaking of girls, here one of them comes now - and man does she look mean!";
			girlGeneratorScript.randomGirl = "Elmyra";
			girlGeneratorScript.GenerateGirl();
		}
		if(tutorialSequence == 9){
			GameObject.Find("TutorialText").GetComponent<Text>().text = "You have 2 ways to deal with these little troublemakers - weapons and recruits.";
		}
		if(tutorialSequence == 10){
			GameObject.Find("TutorialText").GetComponent<Text>().text = "To send out a recruit, you're gonna need enough popularity points - these are shown in the blue bar beneath your health.  When you have enough, just click on the button.  Click OK when you're ready to try.";
			GameObject.Find("ArrowHolderBoy").GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
		}
		if(tutorialSequence == 12){
			GameObject.Find("ArrowHolderBoy").GetComponent<RectTransform>().localScale = new Vector3(0, 0, 0);
			GameObject.Find("ArrowHolderWeapon").GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
			GameObject.Find("ArrowHolderTarget").GetComponent<RectTransform>().localScale = new Vector3(1f, -1f, 1f);
			GameObject.Find("TutorialPanel").GetComponent<Animator>().SetTrigger("Show");
			GameObject.Find("TutorialText").GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
			GameObject.Find("TutorialText").GetComponent<Text>().text = "He looks like he's ready to kick some butt. Now, to use your weapons, click the button to select it, and then pull back on the target on the bottom to choose the distance. Click OK when you're ready to try it out.";
		}
		if(tutorialSequence == 14){
			GameObject.Find("ArrowHolderWeapon").GetComponent<RectTransform>().localScale = new Vector3(0, 0, 0);
			GameObject.Find("ArrowHolderTarget").GetComponent<RectTransform>().localScale = new Vector3(0, 0, 0);
			GameObject.Find("TutorialPanel").GetComponent<Animator>().SetTrigger("Show");
			GameObject.Find("TutorialText").GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
			GameObject.Find("TutorialText").GetComponent<Text>().text = "And that's all there is to it!\nI think you're ready for the real thing. You can always come back and run the tutorial from the fort menu if you want to.";
			GameObject.Find("WonHeader").GetComponent<Text>().text = "You Finished the Tutorial!";
		}
	}

	public void ShowTrajectory(float power, float startPoint, string itemClass){
		float pntStart = startPoint;
		Vector3 pntEnd = new Vector3((pntStart + power), -3.0f, 3.0f);
	
		for(int i = 0 ; i < weaponPreviews.Count ; i++){
			weaponPreviews[i].GetComponent<Renderer>().enabled = true;
			if(itemClass == "thrownObject" || itemClass == "couch"){
				weaponPreviews[i].transform.position = new Vector3((0.2f*i*power) + (startPoint + .2f), weaponPreviews[i].transform.position.y, weaponPreviews[i].transform.position.z);
			}
			if(itemClass == "shotObject"){
				weaponPreviews[i].transform.position = new Vector3((0.15f*i*power) + (startPoint + .2f), weaponPreviews[i].transform.position.y, weaponPreviews[i].transform.position.z);
			}
		}
		
		//Set up Y position for thrown vs. shot objects
		if(fortScript.health > 0){
			if(itemClass == "thrownObject" || itemClass == "couch"){
				weaponPreviews[0].transform.position = new Vector3(weaponPreviews[0].transform.position.x, 4.3f, weaponPreviews[0].transform.position.z);
				weaponPreviews[1].transform.position = new Vector3(weaponPreviews[1].transform.position.x, 4.8f, weaponPreviews[1].transform.position.z);
				weaponPreviews[2].transform.position = new Vector3(weaponPreviews[2].transform.position.x, 5.3f, weaponPreviews[2].transform.position.z);
				weaponPreviews[3].transform.position = new Vector3(weaponPreviews[3].transform.position.x, 5.5f, weaponPreviews[3].transform.position.z);
				weaponPreviews[4].transform.position = new Vector3(weaponPreviews[4].transform.position.x, 5.3f, weaponPreviews[4].transform.position.z);
				weaponPreviews[5].transform.position = new Vector3(weaponPreviews[5].transform.position.x, 4.8f, weaponPreviews[5].transform.position.z);
				weaponPreviews[6].transform.position = new Vector3(weaponPreviews[6].transform.position.x, 3.8f, weaponPreviews[6].transform.position.z);
				weaponPreviews[7].transform.position = new Vector3(weaponPreviews[7].transform.position.x, 2.2f, weaponPreviews[7].transform.position.z);
				weaponPreviews[8].transform.position = new Vector3(weaponPreviews[8].transform.position.x, 0.3f, weaponPreviews[8].transform.position.z);
				weaponPreviews[9].transform.position = new Vector3(weaponPreviews[9].transform.position.x, -1.7f, weaponPreviews[9].transform.position.z);
			}
			if(itemClass == "shotObject"){
				weaponPreviews[0].GetComponent<Renderer>().enabled = false;
				if(fortScript.halved == false){
					weaponPreviews[0].transform.position = new Vector3(weaponPreviews[0].transform.position.x, 4.0f, weaponPreviews[0].transform.position.z);
					weaponPreviews[1].transform.position = new Vector3(weaponPreviews[1].transform.position.x, 3.7f, weaponPreviews[1].transform.position.z);
					weaponPreviews[2].transform.position = new Vector3(weaponPreviews[2].transform.position.x, 3.2f, weaponPreviews[2].transform.position.z);
					weaponPreviews[3].transform.position = new Vector3(weaponPreviews[3].transform.position.x, 2.5f, weaponPreviews[3].transform.position.z);
					weaponPreviews[4].transform.position = new Vector3(weaponPreviews[4].transform.position.x, 1.7f, weaponPreviews[4].transform.position.z);
					weaponPreviews[5].transform.position = new Vector3(weaponPreviews[5].transform.position.x, 0.8f, weaponPreviews[5].transform.position.z);
					weaponPreviews[6].transform.position = new Vector3(weaponPreviews[6].transform.position.x, -.1f, weaponPreviews[6].transform.position.z);
					weaponPreviews[7].transform.position = new Vector3(weaponPreviews[7].transform.position.x, -1f, weaponPreviews[7].transform.position.z);
					weaponPreviews[8].transform.position = new Vector3(weaponPreviews[8].transform.position.x, -1.9f, weaponPreviews[8].transform.position.z);
					weaponPreviews[9].transform.position = new Vector3(weaponPreviews[9].transform.position.x, -2.8f, weaponPreviews[9].transform.position.z);
				}
				if(fortScript.halved == true){					
					weaponPreviews[0].transform.position = new Vector3(weaponPreviews[0].transform.position.x, 2.0f, weaponPreviews[0].transform.position.z);
					weaponPreviews[1].transform.position = new Vector3(weaponPreviews[1].transform.position.x, 1.8f, weaponPreviews[1].transform.position.z);
					weaponPreviews[2].transform.position = new Vector3(weaponPreviews[2].transform.position.x, 1.5f, weaponPreviews[2].transform.position.z);
					weaponPreviews[3].transform.position = new Vector3(weaponPreviews[3].transform.position.x, 1.1f, weaponPreviews[3].transform.position.z);
					weaponPreviews[4].transform.position = new Vector3(weaponPreviews[4].transform.position.x, 0.6f, weaponPreviews[4].transform.position.z);
					weaponPreviews[5].transform.position = new Vector3(weaponPreviews[5].transform.position.x, 0.4f, weaponPreviews[5].transform.position.z);
					weaponPreviews[6].transform.position = new Vector3(weaponPreviews[6].transform.position.x, -.2f, weaponPreviews[6].transform.position.z);
					weaponPreviews[7].transform.position = new Vector3(weaponPreviews[7].transform.position.x, -.8f, weaponPreviews[7].transform.position.z);
					weaponPreviews[8].transform.position = new Vector3(weaponPreviews[8].transform.position.x, -1.9f, weaponPreviews[8].transform.position.z);
					weaponPreviews[9].transform.position = new Vector3(weaponPreviews[9].transform.position.x, -2.8f, weaponPreviews[9].transform.position.z);
				}
			}
		}
	}

	public void HideTrajectory(float startPoint){
		for(int i = 0; i < weaponPreviews.Count; i++){
			weaponPreviews[i].transform.position = new Vector3(startPoint, weaponPreviews[i].transform.position.y, weaponPreviews[i].transform.position.z);
			weaponPreviews[i].GetComponent<Renderer>().enabled = false;
		}
	}

	IEnumerator BuildTrajectory(string weaponClass){
		Vector3 pntStart = new Vector3();
		if(weaponClass == "shotObject"){
			pntStart = new Vector3(-12.0f, 4.0f, 3.5f);
		}
		if(weaponClass == "thrownObject"){
			pntStart = new Vector3(-14.0f, 4.3f, 3.5f);
		}
		
		Vector3 pntEnd = new Vector3(pntStart.x, -3.0f, 3.5f);
		
		for(int i = 0; i < 10; i++){
			weaponPreviews.Add(Instantiate(preview, new Vector3(-20f, -10.0f, 3.5f), Quaternion.identity));
		}
	
		for(int ii = 0 ; ii < weaponPreviews.Count ; ii++){
			weaponPreviews[ii].GetComponent<Renderer>().enabled = false;
		}
		yield return null;
	}

	void OnApplicationFocus(bool focusStatus) {
		if(focusStatus == false){
			if(!won && !lost && !timedOut){
				SlidePauseIn();
			}
		}
	}

	public void AddPointsAndMoney(int points){
		money += points;
		PlayerPrefs.SetInt("money", money);
		if(GameObject.Find("GPGHandler")){
			GameObject.Find("GPGHandler").GetComponent<GPGHandler_Script>().ReportScore(GPGSIds.leaderboard_high_rollers, money);
			if(money >= 100000){
				GameObject.Find("GPGHandler").GetComponent<GPGHandler_Script>().UnlockAchievement(GPGSIds.achievement_high_roller__100000);
			}
		}
	}

	IEnumerator SetPopPoints(){
		if(popPointsLevel == 0){
			maxPopPoints = 500;
		}
		if(popPointsLevel == 1){
			maxPopPoints = 750;
		}
		if(popPointsLevel == 2){
			maxPopPoints = 1000;
		}
		yield return null;
	}

	void SpawnRosebush(){
		newBoy = Instantiate(boy, new Vector3(-6.5f, -3f, 3.3f), Quaternion.identity);
		boyScript = newBoy.GetComponent<Boy_Script>();
		boyScript.SetBoy("Rosebush");
	}

	void SpawnCouch(){
		newCouch = Instantiate(couch, new Vector3(-11f, 2.5f, 3.1f), Quaternion.identity);
	}

	void TimeOut(){
		timedOut = true;
		isPaused = true;
		GameObject.Find("PauseBG").GetComponent<Image>().enabled = true;
		showedTimedOutPanel = true;
	}
	IEnumerator LoadGirlAndBoyAudioFiles(){
		audioStick = Resources.Load("Audio/stickhit") as AudioClip;
		audioSlap = Resources.Load("Audio/slap") as AudioClip;
		audioLick = Resources.Load("Audio/lick") as AudioClip;
		audioBerthaFighting = Resources.Load("Audio/berthafighting") as AudioClip;
		audioBerthaCrying = Resources.Load("Audio/berthacrying") as AudioClip;
		audioWitchCackle = Resources.Load("Audio/WitchCackle") as AudioClip;
		audioGirlFall = Resources.Load("Audio/girlfall") as AudioClip;
		audioBerthaFall = Resources.Load("Audio/boyfall") as AudioClip;
		audioPaintball = Resources.Load("Audio/paintball") as AudioClip;
		audioEllieFall = Resources.Load("Audio/elephantfalling") as AudioClip;
		audioMikeyWalk = Resources.Load("Audio/mikeywalk") as AudioClip;
		audioMikeyAttack = Resources.Load("Audio/mikeyattack") as AudioClip;
		audioFall = Resources.Load("Audio/boyfall") as AudioClip;
		audioElectrocute = Resources.Load("Audio/electrocute") as AudioClip;
		audioDogAttack = Resources.Load("Audio/dogattack") as AudioClip;
		audioDogFall = Resources.Load("Audio/dogfall") as AudioClip;
		audioCannon = Resources.Load("Audio/cannon") as AudioClip;	
		yield return null;
	}
	IEnumerator LoadFortAudioFiles(){
		audioCrash1 = Resources.Load("Audio/fortcrash1") as AudioClip;
		audioBoysFalling1 = Resources.Load("Audio/boysfalling1") as AudioClip;
		audioCrash2 = Resources.Load("Audio/fortcrash2") as AudioClip;
		audioBoysFalling2 = Resources.Load("Audio/boysfalling2") as AudioClip;
		audioPopUp = Resources.Load("Audio/boyspopup") as AudioClip;
		audioWahOh = Resources.Load("Audio/wahoh") as AudioClip;
		audioTruce = Resources.Load("Audio/truce") as AudioClip;
		audioSplat = Resources.Load("Audio/splat") as AudioClip;
		yield return null;
	}

	IEnumerator LoadFortBoyAudioFiles(){
		audioGoGetEm = Resources.Load("Audio/gogetem") as AudioClip;
		audioGoGoGo = Resources.Load("Audio/gogogo") as AudioClip;
		audioFire = Resources.Load("Audio/fire") as AudioClip;
		audioPaintballGun = Resources.Load("Audio/paintball") as AudioClip;
		audioSpitWad = Resources.Load("Audio/spitwad") as AudioClip;
		audioSlingShot = Resources.Load("Audio/slingshot") as AudioClip;
		yield return null;
	}
	IEnumerator LoadGUITextures(){
		thrownObjectHitTex = Resources.Load("images/spritesheets/rangedobjects/hit") as Texture;
		yield return null;
	}
	void OnDoubleClick(){
		if(currentLevel != 0 || tutorialSequence == 5 || tutorialFinished){
			if(GetComponent<Camera>().orthographicSize == 16.8f){
				dblClkZoomIn = true;
			}
			if(GetComponent<Camera>().orthographicSize == 7.2f){
				dblClkZoomOut = true;
				if(currentLevel == 0){
					ContinueTutorial();
				}
			}
		}
	}

	void OnCollisionEnter(Collision col){
		collidedWith = col.gameObject;
	}

	void OnCollisionExit(Collision col){
		collidedWith = null;
}
}

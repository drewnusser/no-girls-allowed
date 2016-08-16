#pragma strict
var startHealth : int = 1000;
var health : int;
var level : int;
var xFrameOffset : float;
var yFrameOffset : float;
var halved : boolean;
var halving : boolean;
var dying : boolean;
var deadSet : boolean;
var dead : boolean;
var xFrameOffsetArray = [0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75];
var yFrameOffsetArray = [0.75,0.75,0.75,0.75,0.5,0.5,0.5,0.5,0.25,0.25,0.25,0.25,0.0,0.0,0.0,0.0];
var i : int = 0;
var nextFrameTime : float;
var animationSpeed : float = 0.1;
var mainCamera : GameObject;
var cameraScript : Camera_Script;
var caller : GameObject;
var fortBoy1 : GameObject;
var fortBoy2 : GameObject;
var callerScript : FortBoy_Script;
var fortBoy1Script : FortBoy_Script;
var fortBoy2Script : FortBoy_Script;
var timeVictory : boolean;
var victoryTimer : int;
var dustCloud : GameObject;
var roofTex : Texture;
var houseBGTex : Texture;
var houseBG : GameObject;
var houseBGScript : HouseBG_Script;
var unlockedBinoculars : int;
var isCastle : boolean;

var audioHouseCrash1 : AudioClip;

var newLifeBar : GameObject;
var lifeBar : GameObject;
var lifeBarScript : LifeBar_Script;

function Start () {
	unlockedBinoculars = PlayerPrefs.GetInt("unlockedBinoculars");
	level = PlayerPrefs.GetInt("currentlevel");
	caller = GameObject.FindGameObjectWithTag("Caller");
	callerScript = caller.GetComponent("FortBoy_Script");
	fortBoy1 = GameObject.FindGameObjectWithTag("FortBoy1");
	fortBoy1Script = fortBoy1.GetComponent("FortBoy_Script");
	fortBoy2 = GameObject.FindGameObjectWithTag("FortBoy2");
	fortBoy2Script = fortBoy2.GetComponent("FortBoy_Script");
	mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
	cameraScript = mainCamera.GetComponent("Camera_Script");
	houseBG = GameObject.FindGameObjectWithTag("HouseBG");
	houseBGScript = houseBG.GetComponent("HouseBG_Script");
	SetHouse(level);
	health = startHealth;
	if(unlockedBinoculars == 1){
		SpawnLifeBar();
	}
}

function Update () {
	yFrameOffset = GetComponent.<Renderer>().material.mainTextureOffset.y;
	xFrameOffset = GetComponent.<Renderer>().material.mainTextureOffset.x;
	
	if(health <= (startHealth/2) && health > 0 && halved == false && halving == false){	
		Halve();
		houseBGScript.Halve();
	}
	if(health <= 0 && dead == false && dying == false){
		Die();
	}
	
	if(dying == false){
		if(!isCastle){
			if(transform.position.y != -1.25){
				transform.position.y = -1.25;
			}
		}
		else{
			if(transform.position.y != 3.85){
				transform.position.y = 3.85;
			}
		}
	}
	
	//hide when fort is halved or dead
	if(halving == true && Time.time > nextFrameTime){
		if(i <= 15){
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 15){
				halved = true;
				halving = false;
			}
			nextFrameTime = Time.time + animationSpeed;
			GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
			GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
		}
	}

	if(halved == true && dying == false && health > 0){
		i = 15;
	}
	
	//Dying
	if(dying == true && Time.time > nextFrameTime){
		if(i <= 15){
			deadSet = true;
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 1){
				Instantiate(dustCloud, Vector3(transform.position.x, -3, 3.8), Quaternion.identity);
			}
			if(i == 15){			
				cameraScript.ZoomWon();
				dead = true;
				dying = false;
				GetComponent.<Renderer>().enabled = false;
				timeVictory = true;
				i = 0;
			}
			transform.Translate(Vector3(0, -3 * Time.deltaTime, 0));
			nextFrameTime = Time.time + animationSpeed;
			GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
			GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
		}
	}
	
	//Timing for victory menu
	if(timeVictory == true){
		if(victoryTimer < 400){
			victoryTimer++;		
		}
		if(victoryTimer >= 200){
			cameraScript.SlideWonIn();
		}
	}
}

function TakeDamage(damage : int){
	health = health - damage;
}

function Die(){
	health = 0;
	callerScript.Celebrate();
	fortBoy1Script.Celebrate();
	fortBoy2Script.Celebrate();
	GetComponent.<AudioSource>().PlayOneShot(audioHouseCrash1);
	if(deadSet == false){
		i = 0;
	}
	dying = true;
}

function Halve(){
	GetComponent.<AudioSource>().PlayOneShot(audioHouseCrash1);
	halving = true;
}

function SetHouse(currentLevel : int){
	if(currentLevel < 10){
		roofTex = Resources.Load("images/spritesheets/playhouse/playhouseroof");
		houseBGTex = Resources.Load("images/spritesheets/playhouse/playhousebg");
		startHealth = 1000;
	}else{
		var boxCollider : BoxCollider = GetComponent(BoxCollider);
		roofTex = Resources.Load("images/spritesheets/playhouse/castleroof");
		houseBGTex = Resources.Load("images/spritesheets/playhouse/castlebg");
		transform.position.y = 3.85;
		boxCollider.size = Vector3(1,3,1);
		startHealth = 2000;
		isCastle = true;
	}
	GetComponent.<Renderer>().material.mainTexture = roofTex;
	houseBG.GetComponent.<Renderer>().material.mainTexture = houseBGTex;
}

function SpawnLifeBar(){
	newLifeBar = Instantiate(lifeBar, Vector3(transform.position.x, transform.position.y + 3,transform.position.z - .1), Quaternion.identity);
	lifeBarScript = newLifeBar.GetComponent("LifeBar_Script");
	lifeBarScript.SetParent(gameObject);
}
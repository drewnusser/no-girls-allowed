#pragma strict

var health : int = 100;
var speed : int = 4;
var frameTime : float;
var animationSpeed : float = .03;
var retreatAnimationSpeed = .1;
var fallAnimationSpeed = .08;
var fightAnimationSpeed = .1;
var fightOffset : int = 12;
var secondFightOffset : int = 99;
var thirdFightOffset : int = 99;
var nextFrameTime : float;
var yFrameOffset : float;
var xFrameOffset : float;
var blownUp : boolean = false;
var nextShot : float;
var falling : boolean = false;
var fell : boolean = false;
var fighting : boolean = false;
var walking : boolean;

var walkingTex : Texture;
var fallingTex : Texture;
var retreatTex : Texture;
var fightingTex : Texture;

var range : int = 0;
var rangedUnit : boolean;
var power : int = 15;
var shooting : boolean;
var yFightOffset : int;
var xFightOffset : int;
var popPoints : int;
var boy : GameObject;
var newBoy : GameObject;
var boyScript : Boy_Script;
var firedCannon : boolean;

var skeletonTex : Texture;
var dogSkeletonTex : Texture;

var cannonRollingAwayTex : Texture;
var cannonFightingTex : Texture;

var collidedWith : GameObject;
var nextGirl : GameObject;
var girlScript : Girl_Script;
var girlHealth : int;
var girlCollided : GameObject;
var collideCount : int = 0;
var alive : boolean = true;
var girlAlive : boolean = true;
var state : String = "Walking";
var thisBoy : String = "";
var house : GameObject;
var houseScript : Roof_Script;
var i : int;
var fort : GameObject;
var fortScript : Fort_Script;
var electrocutingDamage : int;
var electrocuting : boolean;

var xFrameOffsetArray = [0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75];
var yFrameOffsetArray = [0.75,0.75,0.75,0.75,0.5,0.5,0.5,0.5,0.25,0.25,0.25,0.25,0.0,0.0,0.0,0.0];

//ranged units
var scanner : GameObject;
var newScanner : GameObject;
var scannerScript : Scanner_Script;
var scanFrequency : float = 0.75;
var nextScanTime : float;
var rangeObject : GameObject;
var newRangeObject : GameObject;
var rangeObjectScript : RangeObject_Script;
var fireCracker : GameObject;
var newFireCracker : GameObject;

var unlockedBinoculars : int;

var boyXml : TextAsset;

var reachedHouse : boolean;

var newLifeBar : GameObject;
var lifeBar : GameObject;
var lifeBarScript : LifeBar_Script;

var mainCamera : GameObject;
var cameraScript : Camera_Script;

var startScaleX : float;
var startScaleY : float;
var bigScaleX : float;
var bigScaleY : float;

var startPosY : float;
var bigPosY : float;

var gotBig : boolean;
var gotSmall : boolean;
var startHealth : int;
var startPower : int;
var bigPower : int;
var bigHealth : int;

var houseHealth : int;

var colliderSize : Vector3;

var currentCollisions : Array = [];

function Start () {
	mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
	cameraScript = mainCamera.GetComponent("Camera_Script");
	unlockedBinoculars = PlayerPrefs.GetInt("unlockedBinoculars");
	house = GameObject.FindGameObjectWithTag("Roof");
	houseScript = house.GetComponent("Roof_Script");
	fort = GameObject.FindGameObjectWithTag("Fort");
	fortScript = fort.GetComponent("Fort_Script");
	startScaleX = transform.localScale.x;
	startScaleY = transform.localScale.y;
	bigScaleX = transform.localScale.x * 1.5;
	bigScaleY = transform.localScale.y * 1.5;
	startPosY = transform.position.y;
	bigPosY = transform.position.y + .5;
	startPower = power;
	startHealth = health;
	bigPower = power * 2;
	bigHealth = health * 2;
	gotSmall = true;
	if(unlockedBinoculars == 1){
		SpawnLifeBar();
	}
	colliderSize = GetComponent.<BoxCollider>().size;
	GetComponent.<BoxCollider>().size = new Vector3(colliderSize.x + Random.Range(-0.1, 0.1), colliderSize.y, colliderSize.z);
}

function Update () {
	if(houseScript.health > 0 && fortScript.health > 0){	
		if(cameraScript.powerCardActive == true && gotBig == false && thisBoy != "Rosebush"){
			GetBig();
		}
		if(cameraScript.powerCardActive == false && gotSmall == false && thisBoy != "Rosebush"){
			GetSmall();
		}
	
		if(transform.position.x < -30 || transform.position.x > 30){
			Destroy(gameObject);
		}
	
		if(thisBoy != "HangGlider"){
			if(state == "Retreating" || state == "Falling"){
				transform.position.y = -2.6;
				transform.position.z = 3.1;
			}
			if(state == "Walking" || state == "Fighting"){
				if(cameraScript.powerCardActive == true && thisBoy != "Rosebush"){
					transform.position.y = -2.5;
				}
				else{
					transform.position.y = -3;
				}
				transform.position.z = 3.3;
			}
		}
		if(thisBoy == "HangGlider"){
			transform.position.z = 3.1;
			if(transform.position.y != 4){
				transform.position.y = 4;
			}
		}
		
		yFrameOffset = GetComponent.<Renderer>().material.mainTextureOffset.y;
		xFrameOffset = GetComponent.<Renderer>().material.mainTextureOffset.x;
		
		//Set up states
		if(health <= 0 && fell == false){
			state = "Falling";
		}
		
		if(rangedUnit == false){			
			if(collideCount > 0 && health > 0 && electrocuting == false){
				state = "Fighting";
			}
		}
		if(fell == true && falling == false){
			state = "Retreating";
		}
		if(collideCount == 0 && fell == false && health > 0 && shooting == false && electrocuting == false){
			state = "Walking";
		}
		
		if(rangedUnit == true && (state == "Walking" || state == "Fighting")){
			if(Time.time > nextScanTime){
				ScanForTarget();
				nextScanTime = Time.time + scanFrequency;
			}
		}
	
		//Falling
		if(state == "Falling" && Time.time > nextFrameTime){
			if(fell == false){
				if(thisBoy == "Rosebush"){
					fallAnimationSpeed = 0.04;
				}
				Fall();
			}
			if(i <= 15){
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				i++;
				if(i == 2){				
					if(thisBoy == "Dog"){
						GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioDogFall);
					}
				}
				if(i == 8){
					if(thisBoy != "Dog" && thisBoy != "Rosebush"){
						GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioFall);
					}
				}
				if(i == 15){
					if(thisBoy == "Rosebush"){
						Destroy(gameObject);
					}
					else{
						fell = true;
						falling = false;
						i = 0;
						Retreat();
					}
				}
				transform.Translate(Vector3(speed * Time.deltaTime * (-.1), 0, 0));
				nextFrameTime = Time.time + fallAnimationSpeed;
				GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
				GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
			}
		}
	
		//Fighting
		if(state == "Fighting" && Time.time > nextFrameTime){
			if(fighting == false){
				Fight();
			}
			if(i <= 15){
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				i++;
				if(i == 3){
					if(thisBoy == "Mikey"){
						GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioMikeyAttack);
					}
					if(thisBoy == "Dog"){
						GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioDogAttack);
					}
				}
				if(i == fightOffset || i == secondFightOffset || i == thirdFightOffset){
					if(rangedUnit == true){
						newRangeObject = Instantiate(rangeObject, Vector3(transform.position.x +1, transform.position.y,transform.position.z), Quaternion.identity);
						rangeObjectScript = newRangeObject.GetComponent("RangeObject_Script");
						rangeObjectScript.SetObject(gameObject);
					}
					else{
						if(collidedWith != null){
							if(thisBoy == "Knight" || thisBoy == "Baseball"){
								GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioStick);		
							}
							if(thisBoy == "Mikey"){
								GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioSlap);
							}
							if(collidedWith.CompareTag("Girl")){
								girlScript.TakeDamage(power);
							}
							if(collidedWith.CompareTag("Roof")){
								houseScript.TakeDamage(power);
							}
						}
					}
				}
				if(i == 15){
					i = 0;
				}
				GetComponent.<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
				transform.Translate(Vector3(0 , 0, 0));	
				nextFrameTime = Time.time + fightAnimationSpeed;
				GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
				GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
			}
		}
	
	
		//Retreating
		if(state == "Retreating" && Time.time > nextFrameTime){
			Retreat();
			if(i <= 15){
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				i++;
				if(i == 15){
					if(thisBoy == "Ninja"){
						Destroy(gameObject);
					}else{
						i = 0;
					}					
				}
				if(thisBoy == "Mikey"){
					retreatAnimationSpeed = .06;
					transform.Translate(Vector3(speed * Time.deltaTime * (-2), 0, 0));
				}
				else{
					transform.Translate(Vector3(speed * Time.deltaTime * (-1), 0, 0));
				}
				nextFrameTime = Time.time + retreatAnimationSpeed;
				GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
				GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
			}
		}
		
		//Retreating
		if(state == "Electrocuting" && Time.time > nextFrameTime){
			if(i <= 15){
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				i++;
				if(i == 8){				
					TakeDamage(electrocutingDamage);
				}
				if(i >= 15){
					electrocuting = false;
					if(walking == false){
						ResumeWalking();
					}
				}
				nextFrameTime = Time.time + 0.01;
				GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
				GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
			}
		}
		
		//Walking
		if(state == "Walking" && Time.time > nextFrameTime){
			if(walking == false){
				ResumeWalking();
			}
			if(i <= 15){
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				i++;
				if(thisBoy == "HangGlider" && i == 13 && transform.position.x > -12){
					newFireCracker = Instantiate(fireCracker, Vector3(transform.position.x + .5, transform.position.y - 1,transform.position.z), Quaternion.identity);
				}
				if(thisBoy == "Mikey" && i == 4){
					GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioMikeyWalk);
				}
				if(i == 15){
					i = 0;
				}
				if(thisBoy == "Cannon"){				
					if(transform.position.x < -11 && firedCannon == false){
						transform.Translate(Vector3((5 * Time.deltaTime), 0, 0));
					}else if(transform.position.x >= -11){
						if(firedCannon == false){
							FireCannon();
							firedCannon = true;	
						}
						transform.Translate(Vector3((speed * Time.deltaTime), 0, 0));				
					}else if(firedCannon == true){
						transform.Translate(Vector3((-2 * Time.deltaTime), 0, 0));
					}
				}else{
					transform.Translate(Vector3(speed * Time.deltaTime, 0, 0));
				}
				
				nextFrameTime = Time.time + animationSpeed;
				GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
				GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
			}
		}
	}
}

function OnCollisionEnter(col : Collision){
	if(thisBoy == "Cannon"){
		if(col.gameObject.CompareTag("Girl")){
			currentCollisions.push(col.gameObject);
			collidedWith = col.gameObject;
			girlScript = collidedWith.GetComponent("Girl_Script");
			girlHealth = girlScript.health;
			girlScript.TakeDamage(health);
			TakeDamage(girlHealth);
		}
		if(col.gameObject.CompareTag("Roof")){
			currentCollisions.push(col.gameObject);
			reachedHouse = true;
			houseHealth = houseScript.health;
			houseScript.TakeDamage(health);				
			TakeDamage(houseHealth);
		}
	}else{
		if(col.gameObject.CompareTag("Girl")){
			currentCollisions.push(col.gameObject);
			collideCount++;
			if(collideCount > 0){
				collidedWith = col.gameObject;
				girlScript = collidedWith.GetComponent("Girl_Script");
				girlHealth = girlScript.health;
			}else{
				nextGirl = col.gameObject;
			}
		}
		if(col.gameObject.CompareTag("Left Border") || col.gameObject.CompareTag("Right Border")){
			Destroy(gameObject);
		}
		if(col.gameObject.CompareTag("Roof")){
			currentCollisions.push(col.gameObject);
			collideCount++;
			reachedHouse = true;
			collidedWith = col.gameObject;
		}
	}
	//Debug.Log("Added: " + girlScript.thisGirl);
}

function OnCollisionExit(col : Collision){
	if(col.gameObject.CompareTag("Girl") || col.gameObject.CompareTag("Roof")){
		for(var i = 0; i < currentCollisions.length; i++){
			if(currentCollisions[i] == col.gameObject){
				currentCollisions.splice(i, 1);
				//Debug.Log("Removed: " + girlScript.thisGirl);
			}
		}
		collideCount--;
		if(collideCount == 0){
			collidedWith = null;
		}
		else{
			collidedWith = currentCollisions[Random.Range(0, currentCollisions.length - 1)];
			girlScript = collidedWith.GetComponent.<Girl_Script>();
			//Debug.Log("New target: " + collidedWith.GetComponent.<Girl_Script>().thisGirl);
		}
	}
}

function GetBig(){
	transform.localScale.x = bigScaleX;
	transform.localScale.y = bigScaleY;
	transform.position.y = bigPosY;
	power = bigPower;
	health = health * 2;
	if(health > 0 && unlockedBinoculars == 1){
		lifeBarScript.TimesTwo();
	}
	gotSmall = false;
	gotBig = true;
}

function GetSmall(){
	transform.localScale.x = startScaleX;
	transform.localScale.y = startScaleY;
	transform.position.y = startPosY;
	power = startPower;
	health = health / 2;
	if(health > 0 && unlockedBinoculars == 1){
		lifeBarScript.DivideByTwo();
	}
	gotSmall = true;
	gotBig = false;
}

function Fight(){
	GetComponent.<Renderer>().material.mainTexture=fightingTex;
	if(fighting == false){
		i = Random.Range(0,4);
	}
	walking = false;
	fighting = true;
}

function Fall(){
	walking = false;
	fighting = false;
	alive = false;
	GetComponent.<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
	GetComponent.<Renderer>().material.mainTexture=fallingTex;
	if(thisBoy == "Rosebush"){
		transform.position.y -= .1;
	}
	else{
		transform.position.y += .05;	
	}
	transform.position.z = Random.Range(3.01, 3.15);
	if(falling == false){
		i = 0;
	}
	falling = true;
}

function ResumeWalking(){
	i = Random.Range(0, 8);
	walking = true;
	fighting = false;
	GetComponent.<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
	if(thisBoy == "Cannon"){
		if(firedCannon == true){
			if(transform.position.x >= -11){
				GetComponent.<Renderer>().material.mainTexture=cannonFightingTex;
			}if(transform.position.x < -11){
				GetComponent.<Renderer>().material.mainTexture=cannonRollingAwayTex;
			}
		}else{
			GetComponent.<Renderer>().material.mainTexture=walkingTex;
		}
	}
	else{
		GetComponent.<Renderer>().material.mainTexture=walkingTex;
	}
}

function Retreat(){
	falling = false;
	GetComponent.<Renderer>().material.mainTexture=retreatTex;
}


function TakeDamage(damage : int){
	if(health > 0){
		health = health - damage;
	}
}

function SetBoy(boyType : String){
	thisBoy = boyType;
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
						var thisUnit : String = reader.content;
					}
					if(thisUnit == thisBoy){
						if(reader.tagName == "health"){
							health = parseInt(reader.content);
						}
						if(reader.tagName == "power"){
							power = parseInt(reader.content);
						}
						if(reader.tagName == "speed"){
							speed = parseInt(reader.content);
						}
						if(reader.tagName == "range"){
							range = parseInt(reader.content);
							if(range > 0){
								rangedUnit = true;
							}
						}
						if(reader.tagName == "fightoffset"){
							fightOffset = parseInt(reader.content);
						}
						if(reader.tagName == "secondfightoffset"){
							secondFightOffset = parseInt(reader.content);
						}
						if(reader.tagName == "thirdfightoffset"){
							thirdFightOffset = parseInt(reader.content);
						}
						if(reader.tagName == "animspeed"){
							animationSpeed = parseFloat(reader.content);
						}
						if(reader.tagName == "fightspeed"){
							fightAnimationSpeed = parseFloat(reader.content);
						}
						if(reader.tagName == "popPoints"){
							popPoints = parseInt(reader.content);
						}
						if(reader.tagName == "walkingTex"){
							walkingTex = Resources.Load(reader.content);
						}
						if(reader.tagName == "fightingTex"){
							fightingTex = Resources.Load(reader.content);
						}
						if(reader.tagName == "fallingTex"){
							fallingTex = Resources.Load(reader.content);
						}
						if(reader.tagName == "retreatTex"){
							retreatTex = Resources.Load(reader.content);
						}
					}
				}
			}
		}
	}	
	ResumeWalking();
}

function FireCannon(){
	if(firedCannon == false){
		transform.position.x = -10.5;
		GetComponent.<Renderer>().material.mainTexture = cannonFightingTex;
		newBoy = Instantiate(boy, Vector3(-11.1,-2.6, 3.1 ), Quaternion.identity);
		GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioCannon);
		boyScript = newBoy.GetComponent("Boy_Script");
		boyScript.SetBoy("Cannon");
		boyScript.firedCannon = true;
		boyScript.RollCannonAway();
		firedCannon = true;
	}
}

function Electrocute(damage : int){
	fighting = false;
	walking = false;
	GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioElectrocute);
	transform.position.x -= 0.5;
	i = 0;
	electrocuting = true;
	electrocutingDamage = damage;
	state = "Electrocuting";
	if(thisBoy != "Rosebush"){
		if(thisBoy == "Dog"){
			GetComponent.<Renderer>().material.mainTexture=dogSkeletonTex;
		}
		else{
			GetComponent.<Renderer>().material.mainTexture=skeletonTex;
		}
	}
}

function RollCannonAway(){
	state = "Retreating";	
	GetComponent.<Renderer>().material.mainTexture=cannonRollingAwayTex;
}

function ScanForTarget() {
	newScanner = Instantiate(scanner, Vector3(transform.position.x +2, transform.position.y,transform.position.z), Quaternion.identity);
	scannerScript = newScanner.GetComponent("Scanner_Script");
	scannerScript.SetReferrer(gameObject, range);
}

function SpawnLifeBar(){
	if(thisBoy != "Cannon" || firedCannon == false){
		newLifeBar = Instantiate(lifeBar, Vector3(transform.position.x, transform.position.y + 2,transform.position.z - .1), Quaternion.identity);
		lifeBarScript = newLifeBar.GetComponent("LifeBar_Script");
		lifeBarScript.SetParent(gameObject);
	}
}
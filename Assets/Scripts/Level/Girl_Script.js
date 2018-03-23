import System.Threading;

#pragma strict
var health : int = 10;
var speed : int = 4;
var frameTime : float;
var animationSpeed : float = .08;
var fightAnimationSpeed : float = .08;
var retreatAnimationSpeed : float = .1;
var nextFrame : float;
var nextFrameTime : float;
var yFrameOffset : float;
var xFrameOffset : float;
var falling : boolean;
var fell : boolean;
var fighting : boolean;
var walking : boolean;
var flying : boolean;
var rising : boolean = true;
var lowering : boolean;
var xmlText : String;
var tokenRandomizer : int;
public var token : GameObject;
var generatedToken : boolean = false;

var walkingTex : Texture;
var fallingTex : Texture;
var retreatTex : Texture;
var fightingTex : Texture;
var flyingTex : Texture;

var collidedWith : GameObject;
var nextBoy : GameObject;
var boyScript : Boy_Script;
var boyHealth : int;
var collideCount : int = 0;
var state : String = "Spawning";
var fightOffset : int = 13;
var secondFightOffset : int = 99;
var thirdFightOffset : int = 99;
var power : int;
var shooting : boolean;
var range : int;
var points : int = 10;
var money : int;
var house : GameObject;
var houseScript : Roof_Script;
var mainCamera : GameObject;
var cameraScript : Camera_Script;
var pointsAdded : boolean;
var unlockedBinoculars : int;

var startHealth : int;
var girl : GameObject;
var newGirl : GameObject;
var girlScript : Girl_Script;
var girlType : String;
var thisGirl : String;
var fort : GameObject;
var fortScript : Fort_Script;

var xFrameOffsetArray = [0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75];
var yFrameOffsetArray = [0.75,0.75,0.75,0.75,0.5,0.5,0.5,0.5,0.25,0.25,0.25,0.25,0.0,0.0,0.0,0.0];
var i : int;
var rangedUnit : boolean = false;


//ranged units
var scanner : GameObject;
var newScanner : GameObject;
var scannerScript : Scanner_Script;
var scanFrequency : float = 0.75;
var nextScanTime : float;
var rangeObject : GameObject;

var newRangeObject : GameObject;
var rangeObjectScript : RangeObject_Script;

var newScoreText : GameObject;
var scoreText : GameObject;
var scoreTextScript : ScoreText_Script;

var reachedFort : boolean;

var newLifeBar : GameObject;
var lifeBar : GameObject;
var lifeBarScript : LifeBar_Script;

var slowedDown : boolean;
var spedUp : boolean;
var startSpeed : float;
var slowedSpeed : float;

var xmlString : String;

var loadingThread : Thread;

var colliderSize : Vector3;

var currentCollisions : Array = [];

function Start () {
	state = "Spawning";
	startSpeed = speed;
	slowedSpeed = speed/2;
	yield SetUpGameObjects();
	unlockedBinoculars = PlayerPrefs.GetInt("unlockedBinoculars");
	
	if(thisGirl != "Catapult"){
		newScoreText = Instantiate(scoreText, Vector3(40, 10, 10), Quaternion.identity);
		scoreTextScript = newScoreText.GetComponent("ScoreText_Script");
	}
	if(thisGirl == "" || thisGirl == null){
		SetGirl("Elmyra", xmlString);
	}
	if(unlockedBinoculars == 1){
		SpawnLifeBar();
	}
	colliderSize = GetComponent.<BoxCollider>().size;
	GetComponent.<BoxCollider>().size = new Vector3(colliderSize.x + Random.Range(-0.1, 0.1), colliderSize.y, colliderSize.z);
}

function SetUpGameObjects(){
	mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
	cameraScript = mainCamera.GetComponent("Camera_Script");
	house = GameObject.FindGameObjectWithTag("Roof");
	houseScript = house.GetComponent("Roof_Script");
	fort = GameObject.FindGameObjectWithTag("Fort");
	fortScript = fort.GetComponent("Fort_Script");
	yield;
}

function Update () {
	if(fortScript.health > 0 && houseScript.health > 0){
		if(cameraScript.slowCardActive == true && slowedDown == false){
			SlowDown();
		}
		if(cameraScript.slowCardActive == false && spedUp == false){
			SpeedBackUp();
		}
	
		if(transform.position.x >= 27){
			Destroy(gameObject);
		}
		yFrameOffset = GetComponent.<Renderer>().material.mainTextureOffset.y;
		xFrameOffset = GetComponent.<Renderer>().material.mainTextureOffset.x;
		
		//Set up states
		if(health <= 0 && fell == false && state != "Spawning"){
			state = "Falling";
		}
		if(rangedUnit == true && (state == "Walking" || state == "Fighting")){
			if(Time.time > nextScanTime){
				ScanForTarget();
				nextScanTime = Time.time + scanFrequency;
			}
		}
		if(rangedUnit == false){
			if(collideCount > 0 && health > 0){
				state = "Fighting";
			}
		}
		if(fell == true && falling == false){
			state = "Retreating";
		}
		if(collideCount == 0 && falling == false && fell == false && health > 0 && state != "Flying" && state != "CatapultFiring" && shooting == false && state != "Spawning"){
			state = "Walking";
		}
		
		if(health > startHealth){
			health = startHealth;
		}
		
		//Falling
		if(state == "Falling" && Time.time > nextFrameTime){
			if(fell == false ){
				Fall();
			}
			if(i <= 15){
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				i++;
				if(i == 15){
					fell = true;
					falling = false;
					i = 0;
					Retreat();
				}
				transform.Translate(Vector3(0, 0, 0));
				nextFrameTime = Time.time + retreatAnimationSpeed;
				GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
				GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
			}
		}
		
		//Fighting
		if(state == "Fighting" && Time.time > nextFrameTime){
			if(fighting == false){
				Fight();
			}		
			if(thisGirl == "Ellie"){
				transform.position.y = -1.9;
			}else{
				transform.position.y = -3;
			}
			
			if(i <= 15){
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				i++;
				if(thisGirl == "DeeDee"){
					if(i == 2){
						GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioLick);
					}
				}
				if(i == 2){
					if(thisGirl == "Witch"){
						GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioWitchCackle);
					}
					if(thisGirl == "Bertha"){
						GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioBerthaFighting);
					}
				}
				if(i == fightOffset || i == secondFightOffset || i == thirdFightOffset){
					if(rangedUnit == true){
						if(thisGirl == "Witch"){
							newRangeObject = Instantiate(rangeObject, Vector3(transform.position.x - 3.2, (transform.position.y + .3),transform.position.z), Quaternion.identity);
							rangeObjectScript = newRangeObject.GetComponent("RangeObject_Script");
							rangeObjectScript.SetObject(gameObject);
						}else if(thisGirl == "Ellie"){
							newRangeObject = Instantiate(rangeObject, Vector3(transform.position.x - 4.0, (transform.position.y - 1.3),transform.position.z), Quaternion.identity);
							rangeObjectScript = newRangeObject.GetComponent("RangeObject_Script");
							rangeObjectScript.SetObject(gameObject);
						}else{
							newRangeObject = Instantiate(rangeObject, Vector3(transform.position.x - 1, transform.position.y,transform.position.z), Quaternion.identity);
							rangeObjectScript = newRangeObject.GetComponent("RangeObject_Script");
							rangeObjectScript.SetObject(gameObject);
							if(thisGirl == "Trooper"){
								GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioPaintball);
							}						
						}
					}else{
						if(thisGirl == "Nerd" || thisGirl == "DeeDee"){
							GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioStick);
						}
						if(thisGirl == "Bertha"){
							GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioSlap);
						}
						if(collidedWith != null){						
								if(collidedWith.CompareTag("Boy")){
								boyScript.TakeDamage(power);
							}
							if(collidedWith.CompareTag("Fort")){
								fortScript.TakeDamage(power);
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
			if(thisGirl == "Ellie"){
				transform.position.y = -1.5;
			}else if(thisGirl == "Catapult"){
				transform.position.y = -0.9;
			}else{
				transform.position.y = -2.6;
			}
			if(i <= 15){
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				i++;
				if(i == 15){
					i = 0;
				}
				if(thisGirl == "Witch"){
					transform.Translate(Vector3(15 * Time.deltaTime, 0, 0));
				}
				else{
					transform.Translate(Vector3(speed * Time.deltaTime, 0, 0));
				}
				nextFrameTime = Time.time + retreatAnimationSpeed;
				GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
				GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
			}
		}
		
		//Walking
		if(state == "Walking" && Time.time > nextFrameTime){
			if(walking == false){
				ResumeWalking();
			}
			if(thisGirl == "Ellie"){
				transform.position.y = -1.9;
			}else if(thisGirl == "Catapult"){
				transform.position.y = -1.3;
			}
			
			else{
				transform.position.y = -3;
			}
			
			transform.position.z = 3.3;		
			
				if(thisGirl == "Catapult"){					
					if(transform.position.x > 20){
						transform.Translate(Vector3(speed * Time.deltaTime * (-1), 0, 0));
					}else if(transform.position.x <= 20){
						FireCatapult();
					}
				}
			
			if(i <= 15){
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				i++;
				if(i == 15){
					i = 0;
				}
				transform.Translate(Vector3(speed * Time.deltaTime * (-1), 0, 0));
				nextFrameTime = Time.time + animationSpeed;
				GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
				GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
			}
		}
		//Catapult Firing
		if(state == "CatapultFiring" && Time.time > nextFrameTime){
			transform.position.y = -1.9;			
			transform.position.z = 3.3;			
			if(i <= 15){
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				i++;
				if(i == 15){
					LaunchViking();
					i = 0;
				}
				nextFrameTime = Time.time + animationSpeed;
				GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
				GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
			}
		}
		//Viking Flying
		if(state == "Flying" && Time.time > nextFrameTime){
			if(flying == false){
				Fly();
			}
			if(i <= 15){
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				i++;
				if(i == 15){
					i = 0;
				}
				/*
				//Creating the arch
				if(transform.position.y < 1.0 && rising == true){
					transform.position.x -= .4;
					transform.position.y += .4;
				}
				if(transform.position.y >= 1.0 && transform.position.y < 3.0 && rising == true){
					transform.position.x -= .4;
					transform.position.y += .3;
					transform.position.z = 3.4;
				}*/
				if(thisGirl == "Trooper"){
					if(transform.position.y >= 3.0){
						rising = false;
						lowering = true;
					}
					if(transform.position.y > 1.0 && lowering == true){
						transform.position.x -= .4;
						transform.position.y -= .3;
						transform.position.z = 3.3;
					}
					if(transform.position.y <= 1.0 && transform.position.y > -3.0 && lowering == true){
						transform.position.x -= .4;
						transform.position.y -= .6;
					}
				}
				if(transform.position.y <= -3.0){
					LandViking();
				}
				nextFrameTime = Time.time + 0.1;
				GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
				GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
			}
		}
	}
}

function OnCollisionEnter(col : Collision){
	if(col.gameObject.CompareTag("Boy")){
		currentCollisions.push(col.gameObject);
		collideCount++;
		if(collideCount > 0){
			collidedWith = col.gameObject;
			boyScript = collidedWith.GetComponent("Boy_Script");
			boyHealth = boyScript.health;
		}else{
			nextBoy = col.gameObject;
		}
	}
	if(col.gameObject.CompareTag("Left Border") || col.gameObject.CompareTag("Right Border")){
		Destroy(gameObject);
	}
	if(col.gameObject.CompareTag("Fort")){
		currentCollisions.push(col.gameObject);
		reachedFort = true;
		collideCount++;
		collidedWith = col.gameObject;
	}
}

function OnTriggerEnter(col: Collider){
	if(col.gameObject.CompareTag("Explosion")){
		TakeDamage(100);
	}
}

function OnCollisionExit(col : Collision){
	if(col.gameObject.CompareTag("Boy") || col.gameObject.CompareTag("Fort")){
		for(var i = 0; i < currentCollisions.length; i++){
			if(currentCollisions[i] == col.gameObject){
				currentCollisions.splice(i, 1);
				//Debug.Log("Removed: " + boyScript.thisBoy);
			}
		}
		//transform.position.x += .01;
		collideCount--;
		if(collideCount == 0){
			collidedWith = null;
		}
		else{
			collidedWith = currentCollisions[Random.Range(0, currentCollisions.length - 1)];
			boyScript = collidedWith.GetComponent.<Boy_Script>();
			//Debug.Log("New target: " + collidedWith.GetComponent.<Boy_Script>().thisBoy);
		}
	}
}

function SlowDown(){
	speed = slowedSpeed;
	slowedDown = true;
	spedUp = false;
}

function SpeedBackUp(){
	speed = startSpeed;
	spedUp = true;
	slowedDown = false;
}

function LaunchViking(){
	health = 0;
	Retreat();
	newGirl = Instantiate(girl, Vector3(18.8, -1.0, -5), Quaternion.identity);
	girlScript = newGirl.GetComponent("Girl_Script");
	girlScript.SetGirl("Viking", xmlString);
	newGirl.transform.localScale.x -= 3.7;
	newGirl.transform.localScale.y -= 3.7;
	girlScript.GetComponent.<Rigidbody>().velocity.x = -7;
	girlScript.GetComponent.<Rigidbody>().velocity.y = 10;
	girlScript.GetComponent.<Rigidbody>().useGravity = true;
}

function FireCatapult(){
	walking = false;
	state = "CatapultFiring";
	transform.position.x = 20.5;
	GetComponent.<Renderer>().material.mainTexture=fightingTex;
}

function Fight(){
	transform.position.z = 3.3;
	GetComponent.<Renderer>().material.mainTexture=fightingTex;
	if(fighting == false){
		i = 0;
	}
	walking = false;
	fighting = true;
}

function Fall(){
	GetComponent.<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
	if(thisGirl != "Catapult" && pointsAdded == false && health <= 0){
		cameraScript.AddPointsAndMoney(points);
		scoreTextScript.SetOffScript(transform.position, points.ToString());
		pointsAdded = true;
	}	
	fighting = false;
	GetComponent.<Renderer>().material.mainTexture=fallingTex;
	transform.position.z = Random.Range(3.01, 3.15);
	if(falling == false){
		if(thisGirl == "Bertha"){
			GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioBerthaFall);
		}else if(thisGirl == "Ellie"){
			GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioEllieFall);
		}else if(thisGirl != "Catapult"){
			GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioGirlFall);
		}
		i = 0;

		if(!generatedToken){
			tokenRandomizer = Random.Range(0, 30);
			if(tokenRandomizer == 1){
				GenerateToken();
				generatedToken = true;
			}
		}
	}
	falling = true;
}

function GenerateToken(){
	Instantiate(token, Vector3(transform.position.x, transform.position.y + 1, 3.5f), Quaternion.identity);
}

function ResumeWalking(){
	GetComponent.<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
	transform.position.z = 3.3;
	if(unlockedBinoculars == 1){
		lifeBarScript.transform.position.z = 3.2;
	}
	i = Random.Range(0, 8);
	fighting = false;
	walking = true;
	flying = false;
	state = "Walking";
	GetComponent.<Renderer>().material.mainTexture=walkingTex;
}

function Retreat(){
	if(thisGirl == "Bertha"){
		GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioBerthaCrying);
	}
	transform.position.z = Random.Range(3.01, 3.15);
	walking = false;
	state = "Retreating";
	falling = false;
	GetComponent.<Renderer>().material.mainTexture=retreatTex;
}

function TakeDamage(damage : int){
	if(health > 0){
		health -= damage;
	}
}

function ScanForTarget() {
	newScanner = Instantiate(scanner, Vector3(transform.position.x -2, transform.position.y,transform.position.z), Quaternion.identity);
	scannerScript = newScanner.GetComponent("Scanner_Script");
	scannerScript.SetReferrer(gameObject, range);
}

function Fly(){
	var randTrooperStart : float = Random.Range(8.0, 12.0);
	flying = true;
	if(thisGirl == "Viking"){
		transform.position.y = -1;
	}
	if(thisGirl == "Trooper"){
		transform.position.y = randTrooperStart;
	}
	i = 0;
	transform.position.z = 3.4;
	GetComponent.<Renderer>().material.mainTexture = flyingTex;
}

function LandViking(){
	rising = false;
	lowering = false;
	if(thisGirl == "Viking"){
		fightingTex  = Resources.Load("images/spritesheets/catapult/VikingAttack");
		fallingTex  = Resources.Load("images/spritesheets/catapult/VikingFalling");
		retreatTex  = Resources.Load("images/spritesheets/catapult/VikingRetreat");
		GetComponent.<Rigidbody>().velocity.x = 0;
		GetComponent.<Rigidbody>().velocity.y = 0;
		GetComponent.<Rigidbody>().useGravity = false;
	}
	ResumeWalking();
}

function SetGirl(girlType : String, xmlText : String){
	mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
	cameraScript = mainCamera.GetComponent("Camera_Script");
	var girlGenerator = GameObject.FindGameObjectWithTag("GirlGenerator");
	var girlGeneratorScript = girlGenerator.GetComponent(GirlGenerator_Script);
	thisGirl = girlType;
	xmlString = xmlText;	
	var xmlReader = new TinyXmlReader(xmlText);
    yield SetGirlXML(xmlReader);
	if(thisGirl == "Viking"){
		walkingTex  = Resources.Load("images/spritesheets/catapult/VikingWalking");
		//fightingTex  = Resources.Load("images/spritesheets/catapult/VikingAttack");
		//fallingTex  = Resources.Load("images/spritesheets/catapult/VikingFalling");
		//retreatTex  = Resources.Load("images/spritesheets/catapult/VikingRetreat");
		flyingTex  = Resources.Load("images/spritesheets/catapult/VikingFlying");
	}
	StartWalking();
}

function SetGirlImages(walkingImage : Texture, fightingImage : Texture, fallingImage : Texture, retreatImage : Texture, flyingImage : Texture){
	walkingTex = walkingImage;
	fightingTex = fightingImage;
	fallingTex = fallingImage;
	retreatTex = retreatImage;
	flyingTex = flyingImage;
	yield;
}

function SetGirlXML(reader : TinyXmlReader){
	while (reader.Read())
	{
		if (reader.tagName == "girltype" && reader.isOpeningTag)
		{
			while(reader.Read("girltype")) // read as long as not encountering the closing tag for Skills
			{ 
				if (reader.isOpeningTag)
				{
					if(reader.tagName == "name"){
						var thisUnit : String = reader.content;
					}
					if(thisUnit == thisGirl){
						if(reader.tagName == "health"){
							startHealth = parseInt(reader.content);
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
						if(reader.tagName == "points"){
							points = parseInt(reader.content);
						}
					}
				}
			}
		}
	}
	yield;
}

function StartWalking(){
	if(thisGirl == "Ellie"){
		transform.localScale.x += 2.8;
		transform.localScale.y += 2.8;
	}
	if(thisGirl == "Catapult"){
		transform.localScale.x += 3.8;
		transform.localScale.y += 3.8;
	}
	if(thisGirl == "Viking" || thisGirl == "Trooper"){
		state = "Flying";
		Fly();
	}else{
		ResumeWalking();
	}
}

function SpawnLifeBar(){
	newLifeBar = Instantiate(lifeBar, Vector3(transform.position.x, transform.position.y + 2,transform.position.z - .1), Quaternion.identity);
	lifeBarScript = newLifeBar.GetComponent("LifeBar_Script");
	lifeBarScript.SetParent(gameObject);
}

function Couchify(){
	var startPosition : Vector3 = transform.position;
	transform.position.z = 3.2;
	GetComponent.<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
	health = 0;
}
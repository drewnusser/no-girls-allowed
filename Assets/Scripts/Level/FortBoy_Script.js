#pragma strict
var firing : boolean = false;
var hideAnimationSpeed : float = 0.07;
var fireAnimationSpeed : float = 0.03 ;
var idleAnimationSpeed : float = 0.09;
var moving : boolean;
var pushingCouch : boolean;
var randAnimTime : float;
var nextAnimTime : float;
var xFrameOffset : float;
var yFrameOffset : float;
var nextFrameTime : float;
var thrownScript : ThrownObject_Script;
var thrownScript2 : ThrownObject_Script;
var thrownScript3 : ThrownObject_Script;
var thrownObject : GameObject;
var newThrownObject : GameObject;
var newThrownObject2 : GameObject;
var newThrownObject3 : GameObject;
var firePower : float;
var fired : boolean = false;
var thisWeapon : String;
var weaponType : String;
var hiding : boolean = false;
var popping : boolean = false;
var fort : GameObject;
var fortScript : Fort_Script;
var i : int = 0;
var xFrameOffsetArray = [0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75];
var yFrameOffsetArray = [0.75,0.75,0.75,0.75,0.5,0.5,0.5,0.5,0.25,0.25,0.25,0.25,0.0,0.0,0.0,0.0];
var startedHide : boolean;
var startedPop : boolean;
var hidden : boolean;
var hideTimes : int;
var celebrating : boolean;
var startPosition : Vector3;
var startPositionHalved : Vector3;
var resetInt : boolean;
var calling : boolean;

var callerIdleTex : Texture;
var boy1IdleTex : Texture;
var boy2IdleTex : Texture;
var callerFireTex : Texture;
var callerGoGoGoTex : Texture;
var boy1FireTex : Texture;
var boy1SpitWadTex : Texture;
var boy1PaintballTex : Texture;
var boy2FireTex : Texture;
var callerHideTex : Texture;
var boy1HideTex : Texture;
var boy2HideTex : Texture;
var callerPopTex : Texture;
var boy1PopTex : Texture;
var boy2PopTex : Texture;
var callerCelebrateTex : Texture;
var boy1CelebrateTex : Texture;
var boy2CelebrateTex : Texture;
var callerCouchTex : Texture;
var boy1CouchTex : Texture;
var boy2CouchTex : Texture;

var mainCamera : GameObject;
var cameraScript : Camera_Script;

function Start () {
	mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
	cameraScript = mainCamera.GetComponent("Camera_Script");
	fortScript = fort.GetComponent("Fort_Script");
	
	yield SetBoyTextures();
	
}

function SetBoyTextures(){
	if(gameObject.CompareTag("Caller")){
		callerIdleTex = Resources.Load("images/spritesheets/fort/christmasfortboy1idle");
		callerGoGoGoTex = Resources.Load("images/spritesheets/fort/christmasFortBoy1GoGoGo");
		callerFireTex = Resources.Load("images/spritesheets/fort/christmasFortBoy1Fire");
		callerHideTex = Resources.Load("images/spritesheets/fort/christmasfortboy1Hide");
		callerPopTex = Resources.Load("images/spritesheets/fort/christmasfortboy1PopUp");
		callerCelebrateTex = Resources.Load("images/spritesheets/fort/christmasFortBoy1Celebrate");
		callerCouchTex = Resources.Load("images/spritesheets/fort/christmasFortBoy1Couch");
	}
	if(gameObject.CompareTag("FortBoy1")){
		boy1IdleTex = Resources.Load("images/spritesheets/fort/fortboy2idle");
		boy1SpitWadTex = Resources.Load("images/spritesheets/fort/FortBoy2SpitWad");
		boy1PaintballTex = Resources.Load("images/spritesheets/fort/FortBoy2Paintball");
		boy1FireTex = Resources.Load("images/spritesheets/fort/FortBoy2Attack");
		boy1HideTex = Resources.Load("images/spritesheets/fort/fortboy2Hide");
		boy1PopTex = Resources.Load("images/spritesheets/fort/fortboy2PopUp");
		boy1CelebrateTex = Resources.Load("images/spritesheets/fort/FortBoy2Celebrate");
		boy1CouchTex = Resources.Load("images/spritesheets/fort/FortBoy2Couch");
	}
	if(gameObject.CompareTag("FortBoy2")){
		boy2IdleTex = Resources.Load("images/spritesheets/fort/fortboy3idle");
		boy2FireTex = Resources.Load("images/spritesheets/fort/FortBoy3Attack");
		boy2HideTex = Resources.Load("images/spritesheets/fort/fortboy3Hide");
		boy2PopTex = Resources.Load("images/spritesheets/fort/fortboy3PopUp");
		boy2CelebrateTex = Resources.Load("images/spritesheets/fort/FortBoy3Celebrate");
		boy2CouchTex = Resources.Load("images/spritesheets/fort/FortBoy3Couch");
	}
	yield;
}

function Update () {

	yFrameOffset = GetComponent.<Renderer>().material.mainTextureOffset.y;
	xFrameOffset = GetComponent.<Renderer>().material.mainTextureOffset.x;
	
	if(celebrating == false && fired == false && firing == true && hiding == false && popping == false && Time.time > nextFrameTime){
		if(i <= 15){
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			if(i == 9 && fired == false && !gameObject.CompareTag("Caller")){	
				if(weaponType == "thrownObject"){
					if(cameraScript.spreadCardActive){
						newThrownObject = Instantiate(thrownObject, startPosition, Quaternion.identity) as GameObject;
						newThrownObject2 = Instantiate(thrownObject, startPosition, Quaternion.identity) as GameObject;
						newThrownObject3 = Instantiate(thrownObject, startPosition, Quaternion.identity) as GameObject;
					}
					else{
						newThrownObject = Instantiate(thrownObject, startPosition, Quaternion.identity) as GameObject;
					}				
				}
				if(weaponType == "shotObject"){
					if(fortScript.halved == false){
						if(cameraScript.spreadCardActive){
							newThrownObject = Instantiate(thrownObject, startPosition, Quaternion.identity) as GameObject;
							newThrownObject2 = Instantiate(thrownObject, startPosition, Quaternion.identity) as GameObject;
							newThrownObject3 = Instantiate(thrownObject, startPosition, Quaternion.identity) as GameObject;
						}
						else{
							newThrownObject = Instantiate(thrownObject, startPosition, Quaternion.identity) as GameObject;
						}
					}
					else{
						if(cameraScript.spreadCardActive){
							newThrownObject = Instantiate(thrownObject, startPositionHalved, Quaternion.identity) as GameObject;
							newThrownObject2 = Instantiate(thrownObject, startPositionHalved, Quaternion.identity) as GameObject;
							newThrownObject3 = Instantiate(thrownObject, startPositionHalved, Quaternion.identity) as GameObject;
						}
						else{
							newThrownObject = Instantiate(thrownObject, startPositionHalved, Quaternion.identity) as GameObject;
						}
					}				
				}
				if(cameraScript.spreadCardActive){
					thrownScript = newThrownObject.GetComponent("ThrownObject_Script");
					thrownScript.LaunchWeapon(firePower, weaponType, thisWeapon);
					thrownScript2 = newThrownObject2.GetComponent("ThrownObject_Script");
					thrownScript2.LaunchWeapon(firePower + 1, weaponType, thisWeapon);
					thrownScript3 = newThrownObject3.GetComponent("ThrownObject_Script");
					thrownScript3.LaunchWeapon(firePower - 1, weaponType, thisWeapon);
				}
				else{
					thrownScript = newThrownObject.GetComponent("ThrownObject_Script");
					thrownScript.LaunchWeapon(firePower, weaponType, thisWeapon);
				}
			}
			i++;
			if(i == 15){
				ResetTexture();
				fired = true;
				resetInt = false;
				firing = false;
				i = 0;
			}
			GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
			GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
			nextFrameTime = Time.time + fireAnimationSpeed;
		}
	}
	
	if(fortScript.halved == true && fortScript.halving == false && fortScript.health > 0 && GetComponent.<Renderer>().enabled == false){
		PopUp();
	}
	
	if(calling == false && firing == false && hiding == false && popping == false && pushingCouch == false && celebrating == false && Time.time > nextAnimTime){
		RandomAnim();
		randAnimTime = Random.Range(6.0, 10.0);
		nextAnimTime = Time.time + randAnimTime;
	}
	
	if(moving == true && firing == false && hiding == false && popping == false && pushingCouch == false && celebrating == false && Time.time > nextFrameTime){
		if(i <= 15){
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 15){
				i = 0;
				moving = false;
			}
			nextFrameTime = Time.time + idleAnimationSpeed;
			GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
			GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
		}
	}
	
	if(calling == true && celebrating == false && firing == false && hiding == false && popping == false && moving == false && Time.time > nextFrameTime){
		if(i <= 15){
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 15){
				ResetTexture();
				i = 0;
				calling = false;
			}
			nextFrameTime = Time.time + hideAnimationSpeed;
			GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
			GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
		}
	}
	
	if(pushingCouch == true && celebrating == false && firing == false && hiding == false && popping == false && moving == false && Time.time > nextFrameTime){
		if(i <= 15){
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 15){
				ResetTexture();
				i = 0;
				pushingCouch = false;
			}
			nextFrameTime = Time.time + hideAnimationSpeed;
			GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
			GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
		}
	}
	
	//hide when fort is halved or dead
	if(hiding == true && Time.time > nextFrameTime){
		if(i <= 15){
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 15){
				GetComponent.<Renderer>().enabled = false;
				i = 0;
				hiding = false;
			}
			nextFrameTime = Time.time + hideAnimationSpeed;
			GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
			GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
		}
	}
	
	//pop up after hiding
	if(popping == true && Time.time > nextFrameTime){
		if(i <= 15){
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 15){
				i = 0;
				popping = false;
				ResetTexture();
			}
			nextFrameTime = Time.time + hideAnimationSpeed;
			GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
			GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
		}
	}
	
	//celebrate after victory
	if(celebrating == true && Time.time > nextFrameTime){
		if(i <= 15){
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 15){
				i = 0;
			}
			nextFrameTime = Time.time + hideAnimationSpeed;
			GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
			GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
		}
	}
}

function Fire(weapon : String, weaponClass : String, distance : float){
	if(celebrating == false){
		i = 0;
		fired = false;
		popping = false;
		firePower = distance;
		firing = true;
		weaponType = weaponClass;
		thisWeapon = weapon;
		
		if(weaponType == "thrownObject"){
			if(gameObject.CompareTag("FortBoy2")){
				GetComponent.<Renderer>().material.mainTexture=boy2FireTex;
				startPosition = Vector3(-14.0, 4.3, 3.3);
				startPositionHalved  = Vector3(-14.0, 4.3, 3.3);
			}
		}
		if(weaponType == "shotObject"){
			if(gameObject.CompareTag("FortBoy1")){
				if(thisWeapon == "Acorn"){
					GetComponent.<Renderer>().material.mainTexture=boy1FireTex;
					startPosition = Vector3(-12.0, 4.3, 3.3);
					startPositionHalved = Vector3(-11.0, 3.5, 3.3);
				}
				if(thisWeapon == "SpitWad"){
					GetComponent.<Renderer>().material.mainTexture = boy1SpitWadTex;
					startPosition = Vector3(-10.0, 3.0, 3.3);
					startPositionHalved  = Vector3(-9.0, 2.0, 3.3);
				}
				if(thisWeapon == "Paintball"){
					GetComponent.<Renderer>().material.mainTexture = boy1PaintballTex;
					startPosition = Vector3(-10.0, 3.0, 3.3);
					startPositionHalved  = Vector3(-9.0, 2.0, 3.3);
				}
			}
		}
	}
}
function ResetTexture(){
	if(gameObject.CompareTag("Caller")){
		GetComponent.<Renderer>().material.mainTexture=callerIdleTex;
	}
	if(gameObject.CompareTag("FortBoy1")){
		GetComponent.<Renderer>().material.mainTexture=boy1IdleTex;
	}
	if(gameObject.CompareTag("FortBoy2")){
		GetComponent.<Renderer>().material.mainTexture=boy2IdleTex;
	}
	firing = false;
	moving = false;
	hiding = false;
	popping = false;
}
function RandomAnim(){
	if(gameObject.CompareTag("Caller")){
		GetComponent.<Renderer>().material.mainTexture=callerIdleTex;
	}
	if(gameObject.CompareTag("FortBoy1")){
		GetComponent.<Renderer>().material.mainTexture=boy1IdleTex;
	}
	if(gameObject.CompareTag("FortBoy2")){
		GetComponent.<Renderer>().material.mainTexture=boy2IdleTex;
	}
	moving = true;
}

function Hide(){
	if(gameObject.CompareTag("Caller")){
		GetComponent.<Renderer>().material.mainTexture=callerHideTex;
	}
	if(gameObject.CompareTag("FortBoy1")){
		GetComponent.<Renderer>().material.mainTexture=boy1HideTex;
	}
	if(gameObject.CompareTag("FortBoy2")){
		GetComponent.<Renderer>().material.mainTexture=boy2HideTex;
	}
	firing = false;
	moving = false;
	hiding = true;
}

function PopUp(){
	if(gameObject.CompareTag("Caller")){
		GetComponent.<Renderer>().material.mainTexture=callerPopTex;
		transform.position.y = 0.3;
		transform.position.x = -9.9;
	}
	if(gameObject.CompareTag("FortBoy1")){
		GetComponent.<Renderer>().material.mainTexture=boy1PopTex;
		transform.position.y = 1.3;
		transform.position.x = -11.5;
	}
	if(gameObject.CompareTag("FortBoy2")){
		GetComponent.<Renderer>().material.mainTexture=boy2PopTex;
	}
	popping = true;
	GetComponent.<Renderer>().enabled = true;
}

function Celebrate(){
	GetComponent.<Renderer>().enabled = true;
	if(gameObject.CompareTag("Caller")){
		GetComponent.<Renderer>().material.mainTexture=callerCelebrateTex;
	}
	if(gameObject.CompareTag("FortBoy1")){
		hideAnimationSpeed = 0.04;
		GetComponent.<Renderer>().material.mainTexture=boy1CelebrateTex;
	}
	if(gameObject.CompareTag("FortBoy2")){
		GetComponent.<Renderer>().material.mainTexture=boy2CelebrateTex;
	}
	moving = false;
	celebrating = true;
}

function PlayGoGoGo(){
	var randInt = Random.Range(0, 10);
	calling = true;
	i = 0;
	if(hiding == false){
		if(randInt < 5.0){
			GetComponent.<Renderer>().material.mainTexture=callerGoGoGoTex;
			GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioGoGoGo);
		}
		else{
			GetComponent.<Renderer>().material.mainTexture=callerGoGoGoTex;
			GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioGoGetEm);
		}
	}
}

function PlayFire(){
	i = 0;
	GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioFire);
	if(celebrating == false && hiding == false){
		GetComponent.<Renderer>().material.mainTexture=callerFireTex;
		fired = false;
		firing = true;
	}
}

function PlayWeaponAudio(){
	if(thisWeapon == "Acorn"){
		GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioSlingShot);
	}
	if(thisWeapon == "SpitWad"){
		GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioSpitWad);
	}
	if(thisWeapon == "Paintball"){
		GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioPaintballGun);
	}
}

function PushCouch(){
	if(gameObject.CompareTag("Caller")){
		GetComponent.<Renderer>().material.mainTexture=callerCouchTex;
	}
	if(gameObject.CompareTag("FortBoy1")){
		GetComponent.<Renderer>().material.mainTexture=boy1CouchTex;
	}
	if(gameObject.CompareTag("FortBoy2")){
		GetComponent.<Renderer>().material.mainTexture=boy2CouchTex;
	}
	pushingCouch = true;
}

function PlayCouchAudio(){

}
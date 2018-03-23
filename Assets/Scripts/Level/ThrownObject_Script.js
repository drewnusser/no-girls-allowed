#pragma strict
var myTexture : Texture;
var thisWeapon : String;
var targetX : int;
var targetY : int;
var power : int = 50;
var girlScript : Girl_Script;
var girlHealth : int;
var angle : float;
var weaponType : String;
var diaperCloud : GameObject;
var newDiaperCloud : GameObject;
var diaperCloudScript : ParticleCloud_Script;
var mainCamera : GameObject;
var cameraScript : Camera_Script;
public var appleTex : Texture;
public var balloonTex : Texture;
public var diaperTex : Texture;
public var acornTex : Texture;
public var spitWadTex : Texture;
public var paintballTex : Texture;
public var couchTex : Texture;

function Start () {
}

function Update () {
}

function OnCollisionEnter(col : Collision){
	if(col.gameObject.CompareTag("Bottom Border") || col.gameObject.CompareTag("Left Border") || col.gameObject.CompareTag("Right Border")){
		Destroy(gameObject);
	}
	if(col.gameObject.CompareTag("Girl")){
		transform.localScale.x = 1.2;
		transform.localScale.y = 1.2;
		GetComponent.<Renderer>().material.mainTexture = cameraScript.thrownObjectHitTex;
		if(thisWeapon == "Diaper" || thisWeapon == "Paintball" || thisWeapon == "SpitWad" || thisWeapon == "Balloon"){
			GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioSplat);
		}
		if(thisWeapon == "Acorn" || thisWeapon == "Apple"){
			GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioStick);
		}
		girlScript = col.gameObject.GetComponent("Girl_Script");
		girlScript.TakeDamage(power);
		if(transform.position.y >= -1){
			transform.position.y = -1.5;
		}
		transform.position.z = 3.4;
		GetComponent.<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
		yield WaitForSeconds(0.2);
		Destroy(gameObject);
		//GetComponent.<Renderer>().enabled = false;
		//transform.position.z = -1;
	}
}

function LaunchWeapon(distance : float, weaponClass : String, weapon : String){
	mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
	cameraScript = mainCamera.GetComponent("Camera_Script");
	weaponType = weaponClass;
	thisWeapon = weapon;
	if(weaponType == "thrownObject"){
		transform.localScale = Vector2(0.75, 0.75);
		if(weapon == "Apple"){
			power = 20;
			myTexture = appleTex;
		}
		if(weapon == "Balloon"){
			power = 100;
			myTexture = balloonTex;
		}
		if(weapon == "Diaper"){
			var newDiaperCloud = Instantiate(diaperCloud, Vector3(transform.position.x, transform.position.y, 3.0), Quaternion.Euler(270, 0, 0));
			diaperCloudScript = newDiaperCloud.GetComponent("ParticleCloud_Script");
			diaperCloudScript.SetParent(gameObject);
			power = 200;
			myTexture = diaperTex;
		}	
		GetComponent.<Rigidbody>().AddTorque (0, 0, 100);
		GetComponent.<Rigidbody>().velocity.y = 5;
		GetComponent.<Rigidbody>().velocity.x = distance;
	}
	if(weaponType == "shotObject"){	
		if(weapon == "Acorn"){
			power = 10;
			myTexture = acornTex;
		}
		if(weapon == "SpitWad"){
			power = 50;
			myTexture = spitWadTex;
		}
		if(weapon == "Paintball"){
			transform.localScale = Vector2(0.4, 0.4);
			power = 120;
			myTexture = paintballTex;
		}
		GetComponent.<Rigidbody>().AddTorque (0, 0, 100);
		GetComponent.<Rigidbody>().velocity.y = 1;
		GetComponent.<Rigidbody>().velocity.x = distance;
	}
	GetComponent.<Renderer>().material.mainTexture=myTexture;
}
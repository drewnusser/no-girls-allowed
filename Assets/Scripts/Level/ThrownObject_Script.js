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

function Start () {
	IgnoreCollisions("Boy");
	IgnoreCollisions("Fort");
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
		renderer.material.mainTexture = cameraScript.thrownObjectHitTex;
		if(thisWeapon == "Diaper" || thisWeapon == "Paintball" || thisWeapon == "SpitWad" || thisWeapon == "Balloon"){
			audio.PlayOneShot(cameraScript.audioSplat);
		}
		if(thisWeapon == "Acorn" || thisWeapon == "Apple"){
			audio.PlayOneShot(cameraScript.audioStick);
		}
		girlScript = col.gameObject.GetComponent("Girl_Script");
		girlScript.TakeDamage(power);
		if(transform.position.y >= -1){
			transform.position.y = -1.5;
		}
		transform.position.z = 3.4;
		rigidbody.constraints = RigidbodyConstraints.FreezeAll;
		yield WaitForSeconds(0.2);
		Destroy(gameObject);
		//renderer.enabled = false;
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
			myTexture = cameraScript.appleTex;
		}
		if(weapon == "Balloon"){
			power = 100;
			myTexture = cameraScript.balloonTex;
		}
		if(weapon == "Diaper"){
			var newDiaperCloud = Instantiate(diaperCloud, Vector3(transform.position.x, transform.position.y, 3.0), Quaternion.Euler(270, 0, 0));
			diaperCloudScript = newDiaperCloud.GetComponent("ParticleCloud_Script");
			diaperCloudScript.SetParent(gameObject);
			power = 200;
			myTexture = cameraScript.diaperTex;
		}	
		rigidbody.AddTorque (0, 0, 100);
		rigidbody.velocity.y = 5;
		rigidbody.velocity.x = distance;
	}
	if(weaponType == "shotObject"){	
		if(weapon == "Acorn"){
			power = 10;
			myTexture = cameraScript.acornTex;
		}
		if(weapon == "SpitWad"){
			power = 50;
			myTexture = cameraScript.spitWadTex;
		}
		if(weapon == "Paintball"){
			transform.localScale = Vector2(0.4, 0.4);
			power = 120;
			myTexture = cameraScript.paintballTex;Resources.Load("images/spritesheets/weapons/Paintball");
		}
		rigidbody.AddTorque (0, 0, 100);
		rigidbody.velocity.y = 1;
		rigidbody.velocity.x = distance;
	}
	renderer.material.mainTexture=myTexture;
}

function IgnoreCollisions(tag : String) { 
    var objects = GameObject.FindGameObjectsWithTag(tag); 
    for (o in objects) { 
        if (o.GetComponent("Collider") && o != gameObject)
        Physics.IgnoreCollision(collider, o.collider); 
    } 
}
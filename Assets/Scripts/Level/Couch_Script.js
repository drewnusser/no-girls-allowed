#pragma strict
var dropping : boolean;
var girlScript : Girl_Script;
var mainCamera : GameObject;
var cameraScript : Camera_Script;
var landed : boolean;
var audioThrowCouch : AudioClip;
var dustCloud : GameObject;
var newDustCloud : GameObject;
var dustCloudParticleSystem : ParticleSystem;
var destroyedCloud : boolean;

function Start () {
	mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
	cameraScript = mainCamera.GetComponent("Camera_Script");
	IgnoreCollisions("Scanner");
	IgnoreCollisions("Fort");
	IgnoreCollisions("Boy");
	IgnoreCollisions("RangeObject");
	IgnoreCollisions("LifeBar");
	IgnoreCollisions("Bottom Border");
	audio.PlayOneShot(audioThrowCouch);
}

function Update () {
	if(!cameraScript.isPaused){
		if(transform.position.y < 4.8 && dropping == false && landed == false){
			transform.position.y += .08;
		}
		if(transform.position.y >= 4.8 && dropping == false){
			Drop();
		}
		if(transform.position.y <= -1.0 && dropping == true && landed == false){
			Land();
		}
		if(landed == true && destroyedCloud == false){
			if (!dustCloudParticleSystem.IsAlive()){
				Destroy(newDustCloud);
				destroyedCloud = true;
			}
		}
	}
}

function Drop(){
	dropping = true;
	rigidbody.velocity.y = 1;
	rigidbody.velocity.x = 4;
	rigidbody.useGravity = true;
	transform.position.z = 3.3;
}

function Land(){
	landed = true;
	dropping = false;
	transform.position.z = 3.1;
	transform.position.y = -2.0;
	rigidbody.constraints = RigidbodyConstraints.FreezeAll;
	newDustCloud = Instantiate(dustCloud, Vector3(-6, -3, 3.5), Quaternion.identity);
	dustCloudParticleSystem = newDustCloud.particleSystem;
}

function OnCollisionEnter(col : Collision){
	if(col.gameObject.CompareTag("Girl")){
		girlScript = col.gameObject.GetComponent("Girl_Script");
		girlScript.Couchify();
	}
}

function IgnoreCollisions(tag : String) { 
    var objects = GameObject.FindGameObjectsWithTag(tag); 
    for (o in objects) { 
        if (o.GetComponent("Collider") && o != gameObject)
        Physics.IgnoreCollision(collider, o.collider); 
    } 
}
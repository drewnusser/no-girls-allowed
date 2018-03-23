#pragma strict
var i : int;
var audioExplosion : AudioClip;
var girlScript : Girl_Script;
var cameraScript : Camera_Script;

function Start () {
	cameraScript = Camera.main.GetComponent("Camera_Script");
	GetComponent.<AudioSource>().PlayOneShot(audioExplosion);
}

function Update () {
	if(!cameraScript.isPaused){
		if(i < 20){
			transform.localScale.x += .05;
			transform.localScale.y += .05;
			i++;
		}
		else{
			Destroy(gameObject);
		}
	}
}
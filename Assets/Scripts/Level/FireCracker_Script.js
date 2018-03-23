#pragma strict
var explosion : GameObject;
var i : int;
var audioFuse : AudioClip;
var animationSpeed : float = 0.1;
var nextFrameTime : float;
var explosionScript : Explosion_Script;
var cameraScript : Camera_Script;

function Start () {
	cameraScript = Camera.main.GetComponent("Camera_Script");
	GetComponent.<AudioSource>().PlayOneShot(audioFuse);
}

function Update () {
	if(!cameraScript.isPaused){
		if(transform.position.y <= -3.8){
			if(i < 100 && (i%4) == 0){
				transform.position.y = -3.8;
				Explode();
			}
			else{
				Destroy(gameObject);
			}
		}
	}
}

function Explode(){
	var expX = Random.Range(-3.0, 3.0);
	var expY = Random.Range(.01, .5);
	yield MyWaitFunction(.2);
	Instantiate(explosion, Vector3(transform.position.x + expX, -3.8 + expY, 3.3), Quaternion.identity);
	i++;
}

function MyWaitFunction (delay : float) {
    var timer = Time.time + delay;
    while (Time.time < timer) {
        yield;
    }
}
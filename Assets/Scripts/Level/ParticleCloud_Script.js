#pragma strict
var parentObject : GameObject;
var deadCounter : int;

function Start () {

}

function Update () {
	if(parentObject == null || transform.position.y <= 0){
		GetComponent.<ParticleSystem>().Stop();
		deadCounter++;
	}
	else if(transform.position.y < -2){
		Destroy(gameObject);
	}
	else{
		transform.position = Vector3(parentObject.transform.position.x, parentObject.transform.position.y + .5, 3.0);
	}
	if(deadCounter >= 150){
		Destroy(gameObject);
	}
	
}

function SetParent(parent : GameObject){
	parentObject = parent;
}

function MyWaitFunction (delay : float) {
    var timer = Time.time + delay;
    while (Time.time < timer) {
        yield;
    }
}
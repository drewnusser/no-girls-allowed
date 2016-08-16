#pragma strict
var cameraScript : Camera_Script;

function Start () {
	cameraScript = GameObject.FindGameObjectWithTag("MainCamera").GetComponent("Camera_Script");
}

function Update () {
	if(cameraScript.minutes == 0 && cameraScript.seconds <= 10 && cameraScript.isPaused == false){
		if(!GetComponent.<AudioSource>().isPlaying){
			GetComponent.<AudioSource>().Play();
		}
	}
	if(cameraScript.isPaused || cameraScript.minutes > 0 || cameraScript.seconds > 10){
		if(GetComponent.<AudioSource>().isPlaying){
			GetComponent.<AudioSource>().Stop();
		}
	}	
}
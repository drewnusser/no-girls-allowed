#pragma strict
var cameraScript : Camera_Script;

function Start () {
	cameraScript = GameObject.FindGameObjectWithTag("MainCamera").GetComponent("Camera_Script");
}

function Update () {
	if(cameraScript.minutes == 0 && cameraScript.seconds <= 10 && cameraScript.isPaused == false){
		if(!audio.isPlaying){
			audio.Play();
		}
	}
	if(cameraScript.isPaused || cameraScript.minutes > 0 || cameraScript.seconds > 10){
		if(audio.isPlaying){
			audio.Stop();
		}
	}	
}
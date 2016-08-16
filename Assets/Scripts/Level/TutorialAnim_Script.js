#pragma strict

var animationSpeed : float = .04;
var nextFrameTime : float;
var yFrameOffset : float;
var xFrameOffset : float;
var i : int;
var xFrameOffsetArray = [0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75];
var yFrameOffsetArray = [0.75,0.75,0.75,0.75,0.5,0.5,0.5,0.5,0.25,0.25,0.25,0.25,0.0,0.0,0.0,0.0];
var mainCamera : GameObject;
var cameraScript : Camera_Script;
var myGUIStyle : GUIStyle;
var backupStyle : GUIStyle;
var myFont : Font;

function Start () {
	mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
	cameraScript = mainCamera.GetComponent("Camera_Script");
	myGUIStyle.font = myFont;
	myGUIStyle.fontSize = 90;
}

function Update () {
	transform.position.x = mainCamera.transform.position.x;
	if(i <= 15 && Time.time > nextFrameTime){
		xFrameOffset = xFrameOffsetArray[i];
		yFrameOffset = yFrameOffsetArray[i];
		i++;
		if(i >= 15){
			i = 0;
		}
		nextFrameTime = Time.time + animationSpeed;
		GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
		GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
	}
	if(cameraScript.dblClkZoomOut == true){
		gameObject.SetActive(false);
	}
}
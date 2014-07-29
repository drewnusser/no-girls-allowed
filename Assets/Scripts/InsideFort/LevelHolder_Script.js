#pragma strict
var innerText : TextMesh;
var myLevelNumber : String;
var mainCamera : GameObject;
var mainCameraScript : InsideFort_Script;

function Start () {
	mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
	mainCameraScript = mainCamera.GetComponent("InsideFort_Script");
	innerText = GetComponentInChildren(TextMesh);
	myLevelNumber = innerText.text;
}

function Update () {

}


function OnMouseUp(){
	if(mainCameraScript.pinching == false && mainCameraScript.panning == false){
		PlayerPrefs.SetInt("currentlevel",parseInt(myLevelNumber));
		mainCameraScript.SlideLoadScreenIn();
	}
}

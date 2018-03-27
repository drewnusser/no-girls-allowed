#pragma strict
var mainScreenScript : MainScreen_Script;
var aboutButtonScript : MainScreenButton_Script;

function Start () {
	mainScreenScript = GameObject.FindGameObjectWithTag("MainCamera").GetComponent("MainScreen_Script");
	aboutButtonScript = GameObject.FindGameObjectWithTag("AboutButton").GetComponent("MainScreenButton_Script");
}

function Update () {

}

function OnMouseDown(){
	mainScreenScript.SlideAboutOut();
	aboutButtonScript.ResetButton();
}
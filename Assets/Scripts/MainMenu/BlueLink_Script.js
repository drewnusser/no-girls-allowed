#pragma strict
var aboutHeader : GameObject;
var aboutText : GameObject;
var audioClick : AudioClip;

function Start () {
	aboutHeader = GameObject.FindGameObjectWithTag("AboutHeader");
	aboutText = GameObject.FindGameObjectWithTag("AboutText");
}

function Update () {
}

function OnMouseDown(){
	GetComponent.<AudioSource>().PlayOneShot(audioClick);
	if(gameObject.CompareTag("AboutLink")){
		Application.OpenURL("http://trickbow.com");
	}
	if(gameObject.CompareTag("HighScoresLink")){
		Application.OpenURL("http://trickbow.com");
	}
}
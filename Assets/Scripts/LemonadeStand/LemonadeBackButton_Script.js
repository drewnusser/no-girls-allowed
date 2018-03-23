#pragma strict
import UnityEngine.SceneManagement;
var lemonadeCameraScript : LemonadeCamera_Script;

function Start () {
	lemonadeCameraScript = GameObject.FindGameObjectWithTag("MainCamera").GetComponent("LemonadeCamera_Script");
}

function Update () {

}

function OnMouseDown(){
	if(!lemonadeCameraScript.overlayActive && !lemonadeCameraScript.zoomedIn){
		if(lemonadeCameraScript.weaponsActive){
			lemonadeCameraScript.SlideWeaponsOut();
		}
		else if(lemonadeCameraScript.recruitsActive){
			lemonadeCameraScript.SlideRecruitsOut();
		}
		else if(lemonadeCameraScript.infoActive){
			lemonadeCameraScript.SlideInfoOut();
		}
		else if(lemonadeCameraScript.fortActive){
			lemonadeCameraScript.SlideFortOut();
		}
		else{
			SceneManager.LoadScene("InsideFort");
		}
	}
}
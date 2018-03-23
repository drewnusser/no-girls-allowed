#pragma strict
import UnityEngine.SceneManagement;
var lemonadeCameraScript : LemonadeCamera_Script;
var somethingActive : boolean;
var growing : boolean = true;
var shrinking : boolean;
var audioBuzzer : AudioClip;
var audioClick : AudioClip;

function Start () {
	lemonadeCameraScript = GameObject.FindGameObjectWithTag("MainCamera").GetComponent("LemonadeCamera_Script");
}

function Update () {
	if(lemonadeCameraScript.infoActive || lemonadeCameraScript.weaponsActive || lemonadeCameraScript.recruitsActive || lemonadeCameraScript.fortActive){
		somethingActive = true;
	}else{
		somethingActive = false;
	}
	
	if(gameObject.CompareTag("MoneyButton")){
		if(transform.localScale.x < 0.065 && growing == true){
			transform.localScale.x += .0005;
			transform.localScale.y += .0005;
		}else if(transform.localScale.x > 0.05 && shrinking == true){
			transform.localScale.x -= .0005;
			transform.localScale.y -= .0005;
		}else if(transform.localScale.x >= 0.065){
			growing = false;
			shrinking = true;
		}else if(transform.localScale.x <= 0.05){
			growing = true;
			shrinking = false;
		}
	}
	
}

function OnMouseDown(){
	if(!somethingActive){
		if(gameObject.CompareTag("WeaponsButton")){
			GetComponent.<AudioSource>().PlayOneShot(audioClick);
			lemonadeCameraScript.SlideWeaponsIn();
		}
		if(gameObject.CompareTag("RecruitsButton")){
			GetComponent.<AudioSource>().PlayOneShot(audioClick);
			lemonadeCameraScript.SlideRecruitsIn();
		}	
		if(gameObject.CompareTag("InfoButton")){
			GetComponent.<AudioSource>().PlayOneShot(audioClick);
			lemonadeCameraScript.SlideInfoIn();
		}
		if(gameObject.CompareTag("FortButton")){	
			GetComponent.<AudioSource>().PlayOneShot(audioClick);
			lemonadeCameraScript.SlideFortIn();
		}
		if(gameObject.CompareTag("MoneyButton")){
			GetComponent.<AudioSource>().PlayOneShot(audioClick);
			SceneManager.LoadScene("IAP");
		}
	}
}
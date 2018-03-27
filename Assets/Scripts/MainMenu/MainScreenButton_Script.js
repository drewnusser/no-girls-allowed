#pragma strict
var playScript : MainScreenButton_Script;
var aboutScript : MainScreenButton_Script;
var quitScript : MainScreenButton_Script;
var play : boolean;
var about : boolean;
var quit : boolean;
var xFrameOffsetArray = [0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75];
var yFrameOffsetArray = [0.75,0.75,0.75,0.75,0.5,0.5,0.5,0.5,0.25,0.25,0.25,0.25,0.0,0.0,0.0,0.0];
var i : int = 0;
var nextFrameTime : float;
var animationSpeed : float = .08;
var xFrameOffset : float;
var yFrameOffset : float;
var mainScreenScript : MainScreen_Script;
var mainScreen : GameObject;
var selected : boolean;
public var startSize : Vector3;
var growing : boolean = true;
var shrinking : boolean;
var gamepadButton : GameObject;

var audioClick : AudioClip;

function Start () {
    gamepadButton = transform.FindChild("Button").gameObject;
	mainScreen = GameObject.FindGameObjectWithTag("MainCamera");
	mainScreenScript = mainScreen.GetComponent("MainScreen_Script");
	playScript = GameObject.FindGameObjectWithTag("PlayButton").GetComponent("MainScreenButton_Script");
	aboutScript = GameObject.FindGameObjectWithTag("AboutButton").GetComponent("MainScreenButton_Script");
	quitScript = GameObject.FindGameObjectWithTag("QuitButton").GetComponent("MainScreenButton_Script");
	startSize = transform.localScale;
	if(!selected){
	    gamepadButton.GetComponent.<Renderer>().enabled = false;
	}
}

function Update () {
	GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffsetArray[i];
	GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffsetArray[i];

	//play
	if(play == true && Time.time > nextFrameTime){
		if(i < 15){
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 15){				
				Application.LoadLevel("InsideFort");
			}
			nextFrameTime = Time.time + animationSpeed;
			GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
			GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
		}
	}
	//about
	if(about == true && Time.time > nextFrameTime){
		if(i < 15){
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 15){
				mainScreenScript.SlideAboutIn();
			}
			nextFrameTime = Time.time + animationSpeed;
			GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
			GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
		}
	}
	//quit
	if(quit == true && Time.time > nextFrameTime){
		if(i < 15){
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 15){
				Application.Quit();
			}
			nextFrameTime = Time.time + animationSpeed;
			GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
			GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
		}
	}
	
	if(selected){
		if(transform.localScale.x < 3.5 && growing){
			transform.localScale.x += .08;
			transform.localScale.y += .08;
		}else{
			//growing = false;
		}
	/*
		if(!play && !about && !quit){
			if(transform.localScale.x < 3.5 && growing){
				transform.localScale.x += .01;
				transform.localScale.y += .01;
			}
			else if(transform.localScale.x > startSize.x && shrinking){
				transform.localScale.x -= .01;
				transform.localScale.y -= .01;
			}else if(transform.localScale.x >= 3.5){
				growing = false;
				shrinking = true;
			}else if(transform.localScale.x <= startSize.x){
				growing = true;
				shrinking = false;
			}
		}*/
	}
}

public function SetGamepadButton(buttonActive : boolean){
    if(gamepadButton == null){
        gamepadButton = transform.FindChild("Button").gameObject;
    }
    gamepadButton.GetComponent.<Renderer>().enabled = buttonActive;
}

public function Clickeroo(){
    SetGamepadButton(false);
	selected = false;
	transform.localScale = startSize;
	GetComponent.<AudioSource>().PlayOneShot(audioClick);
	if(gameObject.CompareTag("PlayButton")){
		if(aboutScript.about == false && quitScript.quit == false){
			play = true;
		}
	}
	if(gameObject.CompareTag("AboutButton")){
		if(playScript.play == false && quitScript.quit == false){
			about = true;
		}
	}
	if(gameObject.CompareTag("QuitButton")){
		if(aboutScript.about == false && playScript.play == false){
			quit = true;
		}
	}
	transform.position.z = 0.65;
}

function OnMouseDown(){
	Clickeroo();
}

function OnGUI(){
}

function ResetButton(){
	transform.position.z = 0.6;
	i = 0;
	play = false;
	about = false;
	quit = false;
}
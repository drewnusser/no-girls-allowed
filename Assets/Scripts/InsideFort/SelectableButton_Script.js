#pragma strict
var audioClick : AudioClip;
public var selected : boolean;
public var startSize : Vector3;
var growing : boolean = true;
var shrinking : boolean;
public var gamepadButton : GameObject;
var buttonArray: GameObject[];
var insideFortScript : InsideFort_Script;
var buttonScript : SelectableButton_Script;
var menuHandler : InsideFortMenuHandler_Script;

function Start () {
    insideFortScript = Camera.main.GetComponent.<InsideFort_Script>();
    menuHandler = Camera.main.GetComponent.<InsideFortMenuHandler_Script>();
	startSize = transform.localScale;
	gamepadButton = transform.FindChild("Button").gameObject;
	if(!selected){
	    SetGamepadButton(false);
	}
	if(gameObject.name == "WarPlan"){
	    selected = true;
	}
}

function Update () {

	if(selected){
		if(transform.localScale.x < (startSize.x * 1.25) && growing){
			transform.localScale.x += .08;
			transform.localScale.y += .08;
		}else{
			growing = false;
		}
	}
}

public function SetGamepadButton(buttonActive : boolean){
    gamepadButton.GetComponent.<Renderer>().enabled = buttonActive;
}

public function Clickeroo(){
    SetGamepadButton(false);
	selected = false;
	transform.localScale = startSize;
	GetComponent.<AudioSource>().PlayOneShot(audioClick);
	if(gameObject.name == "WarPlan"){
	    GetComponent.<WarPlan_Script>().OnMouseDown();
	}else{
	    GetComponent.<InsideFortButton_Script>().OnMouseDown();
	}
}

function OnMouseDown(){
	Clickeroo();
}

public function Select(){
    buttonArray = insideFortScript.buttonArray;
    for (var i = 0; i <buttonArray.Length; i++){
        buttonScript = buttonArray[i].GetComponent.<SelectableButton_Script>();
        buttonScript.selected = false;
        buttonScript.SetGamepadButton(false);
        buttonScript.transform.localScale = buttonScript.startSize;
    }
    selected = true;
    SetGamepadButton(true);
    transform.localScale = new Vector3(startSize.x * 1.2, startSize.y * 1.2, startSize.z);
}
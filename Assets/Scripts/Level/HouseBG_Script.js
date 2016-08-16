#pragma strict
var level : int;
var xFrameOffset : float;
var yFrameOffset : float;
var halved : boolean;
var halving : boolean;
var dying : boolean;
var deadSet : boolean;
var dead : boolean;
var xFrameOffsetArray = [0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75];
var yFrameOffsetArray = [0.75,0.75,0.75,0.75,0.5,0.5,0.5,0.5,0.25,0.25,0.25,0.25,0.0,0.0,0.0,0.0];
var i : int = 0;
var nextFrameTime : float;
var animationSpeed : float = 0.1;
var roofScript : Roof_Script;
var currentLevel : int;

function Start () {
	roofScript = GameObject.FindGameObjectWithTag("Roof").GetComponent("Roof_Script");
	currentLevel = PlayerPrefs.GetInt("currentlevel");
}

function Update () {
//hide when fort is halved or dead
	if(halving == true && Time.time > nextFrameTime){
		if(i <= 15){
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 15){
				halved = true;
				halving = false;
			}
			nextFrameTime = Time.time + animationSpeed;
			GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
			GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
		}
	}

	if(halved == true && dying == false && roofScript.health > 0){
		if(i != 15){
			i = 15;
		}
	}
	
	//Dying
	if(dying == true && Time.time > nextFrameTime){
		if(i <= 15){
			deadSet = true;
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 15){			
				dead = true;
				dying = false;
				GetComponent.<Renderer>().enabled = false;
				i = 0;
			}
			transform.Translate(Vector3(0, -3 * Time.deltaTime, 0));
			nextFrameTime = Time.time + animationSpeed;
			GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
			GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
		}
	}
}

function Die(){
	if(deadSet == false){
		i = 0;
	}
	dying = true;
}

function Halve(){
	halving = true;
}
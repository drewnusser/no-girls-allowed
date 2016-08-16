#pragma strict
var startHealth : int;
var health : int;
var level : int;
var fortLevel : int;
var xFrameOffset : float;
var yFrameOffset : float;
var halved : boolean = false;
var dead : boolean = false;
var nextFrameTime : float;
var animationSpeed : float = 0.11;
var flagAnimationSpeed : float = 0.10;

var halfTex : Texture;
var deadTex : Texture;
var punchingTex : Texture;

var caller : GameObject;
var fortBoy1 : GameObject;
var fortBoy2 : GameObject;
var callerScript : FortBoy_Script;
var fortBoy1Script : FortBoy_Script;
var fortBoy2Script : FortBoy_Script;
var dying : boolean = false;
var deadSet : boolean = false;
var waving : boolean = false;
var punching : boolean = false;
var fortDustCloud : GameObject;
var halving : boolean = false;
var xFrameOffsetArray = [0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75];
var yFrameOffsetArray = [0.75,0.75,0.75,0.75,0.5,0.5,0.5,0.5,0.25,0.25,0.25,0.25,0.0,0.0,0.0,0.0];
var i : int = 0;
var mainCamera : GameObject;
var cameraScript : Camera_Script;
var timeLost : boolean;
var lossTimer : float;

var playedCrash1 : boolean;
var playedCrash2 : boolean;
var playedSurrender : boolean;

function Start () {
	fortLevel = PlayerPrefs.GetInt("fortLevel");
	caller = GameObject.FindGameObjectWithTag("Caller");
	callerScript = caller.GetComponent("FortBoy_Script");
	fortBoy1 = GameObject.FindGameObjectWithTag("FortBoy1");
	fortBoy1Script = fortBoy1.GetComponent("FortBoy_Script");
	fortBoy2 = GameObject.FindGameObjectWithTag("FortBoy2");
	fortBoy2Script = fortBoy2.GetComponent("FortBoy_Script");
	mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
	cameraScript = mainCamera.GetComponent("Camera_Script");
	SetLevel();
	health = startHealth;
}

function Update () {

	yFrameOffset = GetComponent.<Renderer>().material.mainTextureOffset.y;
	xFrameOffset = GetComponent.<Renderer>().material.mainTextureOffset.x;
	
	if(transform.position.x != -11 && waving == false && punching == false){
		transform.position.x = -11;
	}
	
	if(health > startHealth){
		health = startHealth;
	}
	
	if(health <= (startHealth/2) && health > 0 && halved == false){
		Halve();
	}
	if(health <= 0 && dead == false){
		Die();
		health = 0;
	}
	
	
	//hide when fort is halved or dead
	if(halving == true && Time.time > nextFrameTime){
		if(i <= 15){
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 1){
				HideBoys();
			}
			if(i == 15){
				halved = true;
				halving = false;				
				PopBoys();
			}
			nextFrameTime = Time.time + animationSpeed;
			GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
			GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
		}
	}

	if(halved == true && dying == false && health > 0){
		i = 15;
	}
	
	//Dying
	if(dying == true && Time.time > nextFrameTime){
		if(i <= 15){
			deadSet = true;
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 1){
				HideBoys();
			}
			if(i == 12){
				Instantiate(fortDustCloud, Vector3(-12, -3, 3.8), Quaternion.identity);
			}
			if(i == 15){
				dead = true;
				dying = false;
				GetComponent.<Renderer>().enabled = false;
				caller.GetComponent.<Renderer>().enabled = false;
				fortBoy1.GetComponent.<Renderer>().enabled = false;
				fortBoy2.GetComponent.<Renderer>().enabled = false;
				WaveFlag();
			}
			nextFrameTime = Time.time + animationSpeed;
			GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
			GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
		}
	}
	
	//Waving the flag
	if(waving == true && Time.time > nextFrameTime){
		if(i <= 15){
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 15){
				i = 0;
				waving = false;
				PunchGround();
			}
			nextFrameTime = Time.time + flagAnimationSpeed;
			GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
			GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
		}
	}
	//Punching the ground
	if(punching == true && Time.time > nextFrameTime){
		if(i <= 15){
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 15){
				cameraScript.SlideLostIn();
			}
			nextFrameTime = Time.time + flagAnimationSpeed;
			GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
			GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
		}
	}
}

function TakeDamage(damage : int){
	if(health > 0){
		health = health - damage;
	}
}

function HideBoys(){
	callerScript.Hide();
	fortBoy1Script.Hide();
	fortBoy2Script.Hide();
}

function PopBoys(){
	GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioPopUp);
	callerScript.PopUp();
	fortBoy1Script.PopUp();
	fortBoy2Script.PopUp();	
}

function Halve(){
	if(playedCrash1 == false){
		GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioCrash1);
		GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioBoysFalling1);
		playedCrash1 = true;
	}
	halving = true;
}

function Die(){
	halving = false;
	if(playedCrash2 == false){
		GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioCrash2);
		GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioBoysFalling2);
		playedCrash2 = true;
	}
	cameraScript.ZoomLost();
	GetComponent.<Renderer>().material.mainTexture=deadTex;
	if(deadSet == false){
		i = 0;
	}
	dying = true;
}

function WaveFlag(){
	var randFloat : float = Random.Range(0.0, 1.0);
	if(playedSurrender == false){		
		i = 0;
		if(randFloat > 0.5){
			GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioWahOh);
		}else{
			GetComponent.<AudioSource>().PlayOneShot(cameraScript.audioTruce);
		}
		playedSurrender = true;
	}
	transform.position.x = -13.5;
	transform.position.y = -1.3;
	transform.position.z = 3.4;
	transform.localScale.x -= .8;
	transform.localScale.y -= .8;
	GetComponent.<Renderer>().material.mainTexture=punchingTex;
	GetComponent.<Renderer>().enabled = true;
	waving = true;
}

function PunchGround(){
	GetComponent.<Renderer>().material.mainTexture=punchingTex;
	GetComponent.<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
	punching = true;
}

function SetLevel(){
	var xmlText : String;
	var xmlFile : TextAsset;
	
	xmlFile = Resources.Load("Data/Fort");
	xmlText = xmlFile.text;
	//xmlText = System.IO.File.ReadAllText(Resources.Load("Data/Fort"));

	var reader = TinyXmlReader(xmlText);
	while (reader.Read())
	{
		if (reader.tagName == "level" && reader.isOpeningTag)
		{
			while(reader.Read("level")) // read as long as not encountering the closing tag for Skills
			{ 
				if (reader.isOpeningTag)
				{
					if(reader.tagName == "number"){
						var thisLevel : int = parseInt(reader.content);
					}
					if(fortLevel == thisLevel){
						if(reader.tagName == "halfTex"){
							halfTex = Resources.Load(reader.content);
							GetComponent.<Renderer>().material.mainTexture = halfTex;
						}
						if(reader.tagName == "deadTex"){
							deadTex = Resources.Load(reader.content);
						}
						if(reader.tagName == "punchingTex"){
							punchingTex = Resources.Load(reader.content);
						}
						if(reader.tagName == "maxHealth"){
							startHealth = parseInt(reader.content);
						}
					}						
				}
			}
		}
	}
}
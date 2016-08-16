#pragma strict
var level : int;
var girlType : String;
var randTrooperStart : float;
var randGenTime : float;
var nextGenTime : float;
var randGirlGen : float;
var girl : GameObject;
var newGirl : GameObject;
var girlScript : Girl_Script;
var tutorial : boolean;
var girl1 : String;
var girl2 : String;
var girl3 : String;
var girl4 : String;
var girl5 : String;
var randomGirl : String;
var girlStringArray : String[];
var walkingTexArray : Texture[];
var fightingTexArray : Texture[];
var fallingTexArray : Texture[];
var retreatTexArray : Texture[];
var flyingTexArray : Texture[];
var girlsLoaded : boolean;

var girlXmlFile : TextAsset;
var girlXmlText : String;

function Start () {
	girlStringArray = new String[5];
	walkingTexArray = new Texture[5];
	fightingTexArray = new Texture[5];
	fallingTexArray = new Texture[5];
	retreatTexArray = new Texture[5];
	flyingTexArray = new Texture[5];
	level = PlayerPrefs.GetInt("currentlevel");
	if(level >= 20){
		level = 20;
	}
	yield GenerateGirls(level);
	yield LoadGirlXML();
}

function Update () {
	if(level > 0 && girlsLoaded){
		if(Time.time > nextGenTime){
			GenerateGirl();
			randGenTime = Random.Range(4.0, 10.0);
			nextGenTime = Time.time + randGenTime;
		}
	}
}

function GenerateGirls(currentLevel : int){	
	var xmlText : String;
	var xmlFile : TextAsset;
	var newLevel : int;
	
	xmlFile = Resources.Load("Data/Levels");
	xmlText = xmlFile.text;
	//xmlText = System.IO.File.ReadAllText(Resources.Load("Data/Levels"));

	var reader = TinyXmlReader(xmlText);
	while (reader.Read()){
		if (reader.tagName == "level" && reader.isOpeningTag){
			while(reader.Read("level")) // read as long as not encountering the closing tag for Skills
			{ 
				if (reader.isOpeningTag)
				{
					if(reader.tagName == "number"){
						newLevel = parseInt(reader.content);
					}
					if(newLevel == currentLevel){
						if(reader.tagName == "girl1"){
							girl1 = reader.content;
						}
						if(reader.tagName == "girl2"){
							girl2 = reader.content;
						}
						if(reader.tagName == "girl3"){
							girl3 = reader.content;
						}
						if(reader.tagName == "girl4"){
							girl4 = reader.content;
						}
						if(reader.tagName == "girl5"){
							girl5 = reader.content;
						}					
					}
				}
			}
		}
	}
	girlStringArray = [girl1, girl2, girl3, girl4, girl5];
	yield;
}

function GenerateGirl(){
	var girlInt : int;
	randGirlGen = Random.Range(0.0,10.0);
	
	if(randGirlGen < 2){
		randomGirl = girl1;
	}
	else if(randGirlGen < 4){
		randomGirl = girl2;
	}
	else if(randGirlGen < 6){
		randomGirl = girl3;
	}
	else if(randGirlGen < 8){
		randomGirl = girl4;
	}
	else if(randGirlGen < 10){
		randomGirl = girl5;
	}
	else{
		randomGirl = girl5;
	}
	if(randomGirl == "Trooper"){
		newGirl = Instantiate(girl, Vector3(22, 10, -5), Quaternion.identity);
	}else{
		newGirl = Instantiate(girl, Vector3(22, -3.0, -5), Quaternion.identity);
	}
	girlScript = newGirl.GetComponent("Girl_Script");
	girlScript.SetGirl(randomGirl, girlXmlText);
	
	for(var i = 0; i < girlStringArray.Length; i++){
		if(girlStringArray[i] == randomGirl){
			girlInt = i;
		}
	}
	
	yield girlScript.SetGirlImages(walkingTexArray[girlInt], fightingTexArray[girlInt], fallingTexArray[girlInt], retreatTexArray[girlInt], flyingTexArray[girlInt]);
}


function LoadGirlXML(){
	girlXmlFile = Resources.Load("Data/Girls");
	girlXmlText = girlXmlFile.text;
	for(var i = 0; i < girlStringArray.Length; i++){
		yield LoadGirlImages(girlStringArray[i], i, girlXmlText);
		if(i == (girlStringArray.Length - 1)){
			girlsLoaded = true;
			//Debug.Log("Girls Loaded");
		}
	}
	yield;
}

function LoadGirlImages(girl : String, girlInt : int, xmlText : String){
	//xmlText = System.IO.File.ReadAllText(Resources.Load("Data/Levels"));
	var reader = TinyXmlReader(xmlText);
	
	while (reader.Read())
	{
		if (reader.tagName == "girltype" && reader.isOpeningTag)
		{
			while(reader.Read("girltype")) // read as long as not encountering the closing tag for Skills
			{ 
				if (reader.isOpeningTag)
				{
					if(reader.tagName == "name"){
						var thisUnit : String = reader.content;
					}
					if(thisUnit == girl){
						if(reader.tagName == "walkingTex"){
							walkingTexArray[girlInt] = Resources.Load(reader.content);
						}
						if(reader.tagName == "fightingTex"){
							fightingTexArray[girlInt] = Resources.Load(reader.content);
						}
						if(reader.tagName == "fallingTex"){
							fallingTexArray[girlInt] = Resources.Load(reader.content);
						}
						if(reader.tagName == "retreatTex"){
							retreatTexArray[girlInt] = Resources.Load(reader.content);
						}
						if(reader.tagName == "flyingTex"){
							flyingTexArray[girlInt] = Resources.Load(reader.content);
						}
					}
				}
			}
		}
	}
	yield;
}
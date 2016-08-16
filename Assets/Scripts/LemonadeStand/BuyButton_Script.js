#pragma strict
var parentUnit : String;
var grayTex : Texture;
var greenTex : Texture;
var grayedOut : boolean;
var parentOrder : int;
var stringToReplace : String;
var itemType : String;
var weaponType : String;
var parentType : String;
var money : int;
var price : int;
var lemonadeCameraScript : LemonadeCamera_Script;
var lemonadeZoomButtonScript : LemonadeZoomButton_Script;
var unitHolderArray : GameObject[];
var unitLemonadeZoomButtonScript : LemonadeZoomButton_Script;
var audioChaChing : AudioClip;
var FBConsole : GameObject;
var FBScript : InteractiveConsole;

function Start () {
	lemonadeZoomButtonScript = transform.parent.GetComponentInChildren(LemonadeZoomButton_Script);
	lemonadeCameraScript = GameObject.FindGameObjectWithTag("MainCamera").GetComponent("LemonadeCamera_Script");
	unitHolderArray = GameObject.FindGameObjectsWithTag("UnitHolder");
	FBConsole = GameObject.FindGameObjectWithTag("FacebookConsole");
	FBScript = FBConsole.GetComponent("InteractiveConsole");
}

function UpdateUnit(currentUnit : String, unitType : String, currentOrder : int, cost : int, baseUnit : String){
	parentType = unitType;
	parentUnit = currentUnit;
	parentOrder = currentOrder;
	price = cost;
	weaponType = baseUnit;
}

function Update () {	
}

function GrayOutButton(){
	grayedOut = true;
	GetComponent.<Renderer>().material.mainTexture = grayTex;
}

function UnGrayButton(){
	grayedOut = false;
	GetComponent.<Renderer>().material.mainTexture = greenTex;
}

function OnMouseDown(){
	try{
		if(grayedOut == false){
		    Debug.Log("Unlocked: (parent) " + parentUnit);
		    FBScript.fbPosted = false;
			UnlockItem(parentType, parentOrder, parentUnit);
			GetComponent.<AudioSource>().PlayOneShot(audioChaChing);
		}
	}
	catch (err) {
	    Debug.Log(err.Message);
	}
}

function UnlockItem(itemType : String, itemOrder : int, thisUnit : String){
	Debug.Log("Unlocked: (this) " + thisUnit);
	var bragString : String;
	if(itemType == "Recruit"){
		stringToReplace = "highestUnit";
	}
	else if(itemType == "Weapon"){
		if(weaponType == "Thrower"){
			stringToReplace = "highestThrower";
		}
		else{
			stringToReplace = "highestShooter";
		}
	}else if(itemType == "Upgrade"){
		if(weaponType == "Fort"){
			stringToReplace = "fortLevel";
		}
		else{
			stringToReplace = "popPointsLevel";
		}	
	}
	if(thisUnit == "Mikey"){
		bragString = "Crazy " + thisUnit;
	}else if(thisUnit == "Balloon"){
		bragString = "the Water " + thisUnit;
	}else if(thisUnit == "Diaper"){
		bragString = "the Dirty " + thisUnit;
	}else if(thisUnit == "Paintball"){
		bragString = "the " + thisUnit + " Gun";
	}else{
		bragString = "the " + thisUnit;
	}

	PlayerPrefs.SetInt("money", PlayerPrefs.GetInt("money") - price);
	PlayerPrefs.SetInt(stringToReplace, itemOrder);
	lemonadeCameraScript.ShowSharingScreen(bragString, price);
	GrayOutButton();
	for(var i : int = 0; i < unitHolderArray.length; i++){
		var currentZoomScript : LemonadeZoomButton_Script = unitHolderArray[i].GetComponentInChildren(LemonadeZoomButton_Script);
		currentZoomScript.PopulateStats(currentZoomScript.gameObject.tag);
		currentZoomScript.AddCheckAfterBuying(thisUnit);
	}	
}

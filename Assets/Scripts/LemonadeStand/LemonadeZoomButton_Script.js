#pragma strict
var lemonadeCameraScript : LemonadeCamera_Script;
var lerpingOver : boolean;
var startPosition : Vector3;
var newPosition : Vector3;
var statsText : TextMesh;
var priceText : TextMesh;
var requiredText : TextMesh;
var buyButton : Transform;
var checkMark : Transform;
var health : int;
var power : int;
var speed : int;
var cost : int;
var gotChildren : boolean;
var unitType : String;
var highUnit : int;
var highThrower : int;
var highShooter : int;
var highFort : int;
var highPopPoints : int;
var money : int;
var buyButtonScript : BuyButton_Script;
var baseUnit : String;
var weaponOrder : int;
var recruitOrder : int;
var upgradeOrder : int;
var currentOrder : int;
var thisUnit : String;
var xmlText : String;

var statsPopulated : boolean;

function Start () {
	highUnit = PlayerPrefs.GetInt("highestUnit");
	highShooter = PlayerPrefs.GetInt("highestShooter");
	highThrower = PlayerPrefs.GetInt("highestThrower");
	money = PlayerPrefs.GetInt("money");
	
	
	lemonadeCameraScript = GameObject.FindGameObjectWithTag("MainCamera").GetComponent("LemonadeCamera_Script");
	startPosition = Vector3(transform.position.x, transform.position.y - 8, transform.position.z);
	
	for (var child : Transform in transform.parent) {
		if(child.GetComponent(TextMesh) != null){
			if(child.CompareTag("Stats")){
				statsText = child.GetComponent(TextMesh);
			}
			if(child.CompareTag("Price")){
				priceText = child.GetComponent(TextMesh);
			}
			if(child.CompareTag("Required")){
				requiredText = child.GetComponent(TextMesh);
			}
		}
		if(child.CompareTag("BuyButton")){
			buyButton = child;
			buyButtonScript = buyButton.GetComponent("BuyButton_Script");
		}
		if(child.CompareTag("CheckMark")){
			checkMark = child;
			checkMark.gameObject.SetActive(false);
		}
	}
	DeactivateItems();
}

function Update () {
	if(lerpingOver){
		transform.position = Vector3.Lerp(transform.position, newPosition, Time.deltaTime * 5.0);
	}
	
	highUnit = PlayerPrefs.GetInt("highestUnit");
	highShooter = PlayerPrefs.GetInt("highestShooter");
	highThrower = PlayerPrefs.GetInt("highestThrower");
	highFort = PlayerPrefs.GetInt("fortLevel");
	highPopPoints = PlayerPrefs.GetInt("popPointsLevel");
	money = PlayerPrefs.GetInt("money");
	
	if(statsPopulated == false){	
		PopulateStats(gameObject.tag);
		AddCheck();
		statsPopulated = true;
	}

}

function DeactivateItems(){
	buyButton.gameObject.SetActive(false);
	priceText.gameObject.SetActive(false);
	statsText.gameObject.SetActive(false);
	requiredText.gameObject.SetActive(false);
}

function OnMouseDown(){
statsPopulated = false;
	if(!lemonadeCameraScript.zoomedIn && !lemonadeCameraScript.zoomingIn){
		newPosition = Vector3(transform.position.x + .65, transform.position.y, transform.position.z);
		lerpingOver = true;
		statsText.gameObject.SetActive(true);
		priceText.gameObject.SetActive(true);
		requiredText.gameObject.SetActive(true);
		buyButton.gameObject.SetActive(true);		
		
		//Recruits
		if(gameObject.CompareTag("Knight")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(3.1, 1.15, 1));
		}
		if(gameObject.CompareTag("Ninja")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(0, 1.15, 1));
		}
		if(gameObject.CompareTag("Mikey")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(-3.1, 1.15, 1));
		}
		if(gameObject.CompareTag("Baseball")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(3.1, -.4, 1));
		}
		if(gameObject.CompareTag("Cowboy")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(0, -.4, 1));
		}
		if(gameObject.CompareTag("Sumo")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(-3.1, -.4, 1));
		}
		if(gameObject.CompareTag("HangGlider")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(3.1, -1.95, 1));
		}
		if(gameObject.CompareTag("Dog")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(0, -1.95, 1));
		}
		if(gameObject.CompareTag("Cannon")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(-3.1, -1.95, 1));
		}
		
		//Weapons
		if(gameObject.CompareTag("Acorn")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(3.1, .75, 1));
		}
		if(gameObject.CompareTag("SpitWad")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(0, .75, 1));
		}
		if(gameObject.CompareTag("Paintball")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(-3.1, .75, 1));
		}
		if(gameObject.CompareTag("Apple")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(3.1, -1.5, 1));
		}
		if(gameObject.CompareTag("Balloon")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(0, -1.5, 1));
		}
		if(gameObject.CompareTag("Diaper")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(-3.1, -1.5, 1));
		}
		
		//Upgrades
		if(gameObject.CompareTag("FortLv1")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(3.1, .75, 1));
		}
		if(gameObject.CompareTag("FortLv2")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(0, .75, 1));
		}
		if(gameObject.CompareTag("FortLv3")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(-3.1, .75, 1));
		}
		if(gameObject.CompareTag("PopPointsLv1")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(3.1, -1.5, 1));
		}
		if(gameObject.CompareTag("PopPointsLv2")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(0, -1.5, 1));
		}
		if(gameObject.CompareTag("PopPointsLv3")){
			lemonadeCameraScript.ZoomToRecruitOrWeapon(Vector3(-3.1, -1.5, 1));
		}		
	}
}

function ResetPosition(){
	lerpingOver = false;
	transform.position = Vector3(transform.parent.position.x, transform.parent.position.y - .1, transform.parent.position.z + .01);
	DeactivateItems();
}

function PopulateStats(currentUnit : String){
	for (var child : Transform in transform.parent) {
		if(child.CompareTag("BuyButton")){
			buyButton = child;
			buyButtonScript = buyButton.GetComponent("BuyButton_Script");
		}
	}

	if(transform.parent.parent.CompareTag("RecruitBG")){
		xmlText = lemonadeCameraScript.recruitXmlText;
		unitType = "Recruit";
	}
	if(transform.parent.parent.CompareTag("WeaponBG")){
		xmlText = lemonadeCameraScript.weaponXmlText;
		unitType = "Weapon";
	}
	if(transform.parent.parent.CompareTag("FortBG")){
		xmlText = lemonadeCameraScript.upgradeXmlText;
		unitType = "Upgrade";
	}
	
	//xmlFile = Resources.Load("Data/Boys");
	//xmlText = xmlFile.text;
	//xmlText = System.IO.File.ReadAllText(Resources.Load("Data/Boys"));
	/*
	if(unitType == "Recruit"){
		xmlFile = Resources.Load("Data/Boys");
		xmlText = xmlFile.text;
	}else if(unitType == "Weapon"){		
		xmlFile = Resources.Load("Data/Weapons");
		xmlText = xmlFile.text;
	}else if(unitType == "Upgrade"){	
		xmlFile = Resources.Load("Data/Upgrades");
		xmlText = xmlFile.text;
	}*/
	
	
	if(unitType == "Recruit"){
		var reader = TinyXmlReader(xmlText);
		while (reader.Read()){
			if (reader.tagName == "boytype" && reader.isOpeningTag){
				while(reader.Read("boytype")) // read as long as not encountering the closing tag for Skills
				{ 
					if (reader.isOpeningTag)
					{
						if(reader.tagName == "name"){
							thisUnit = reader.content;
						}
						if(thisUnit == currentUnit){
							if(reader.tagName == "cost"){
								cost = parseInt(reader.content);
							}
							if(reader.tagName == "health"){
								health = parseInt(reader.content);
							}
							if(reader.tagName == "speed"){
								speed = parseInt(reader.content);
							}
							if(unitType != "Cannon"){
								if(reader.tagName == "power"){
									power = parseInt(reader.content);
								}
							}else{
								power = health;
							}
							if(reader.tagName == "order"){
								recruitOrder = parseInt(reader.content);
								currentOrder = recruitOrder;
								if(recruitOrder <= highUnit){
									buyButtonScript.GrayOutButton();
								}
								else if(recruitOrder > highUnit && recruitOrder != (highUnit + 1)){
									buyButtonScript.GrayOutButton();
								}
								else if(recruitOrder == (highUnit + 1) && money < cost){
									buyButtonScript.GrayOutButton();
								}
							}
							
							statsText.text = "Health: " + health.ToString() + "\n";
							statsText.text += "Power: " + power.ToString() + "\n";
							statsText.text += "Speed: " + speed.ToString() + "\n";
							priceText.text = "$" + cost.ToString();
						}
					}
				}
			}
		}
	}
	
	if(unitType == "Weapon"){
		reader = TinyXmlReader(xmlText);
		while (reader.Read()){
			if (reader.tagName == "weapontype" && reader.isOpeningTag){
				while(reader.Read("weapontype")) // read as long as not encountering the closing tag for Skills
				{ 
					if (reader.isOpeningTag)
					{
						if(reader.tagName == "name"){
							thisUnit = reader.content;
						}
						if(thisUnit == currentUnit){
							if(reader.tagName == "base"){
								baseUnit = reader.content;
							}
							if(reader.tagName == "cost"){
								cost = parseInt(reader.content);
							}
							if(reader.tagName == "power"){
								power = parseInt(reader.content);
							}
							if(reader.tagName == "order"){
								weaponOrder = parseInt(reader.content);
								currentOrder = weaponOrder;
								if(baseUnit == "Shooter"){
									if(weaponOrder <= highShooter){
										buyButtonScript.GrayOutButton();
									}
									else if(weaponOrder > highShooter && weaponOrder != (highShooter + 1)){
										buyButtonScript.GrayOutButton();
									}
									else if(weaponOrder == (highShooter + 1) && money < cost){
										buyButtonScript.GrayOutButton();
									}
								}
								if(baseUnit == "Thrower"){
									if(weaponOrder <= highThrower){
										buyButtonScript.GrayOutButton();
									}
									else if(weaponOrder > highThrower && weaponOrder != (highThrower + 1)){
										buyButtonScript.GrayOutButton();
									}									
									else if(weaponOrder == (highThrower + 1) && money < cost){
										buyButtonScript.GrayOutButton();
									}
								}
							}
							
							statsText.text = "Power: " + power.ToString() + "\n";
							statsText.text += "Unit: " + baseUnit + "\n";
							priceText.text = "$" + cost.ToString();
						}
					}
				}
			}
		}
	}	
	if(unitType == "Upgrade"){
		reader = TinyXmlReader(xmlText);
		while (reader.Read()){
			if (reader.tagName == "upgradetype" && reader.isOpeningTag){
				while(reader.Read("upgradetype")) // read as long as not encountering the closing tag for Skills
				{ 
					if (reader.isOpeningTag)
					{
						if(reader.tagName == "name"){
							thisUnit = reader.content;
						}
						if(thisUnit == currentUnit){
							if(reader.tagName == "base"){
								baseUnit = reader.content;
							}
							if(reader.tagName == "cost"){
								cost = parseInt(reader.content);
							}
							if(reader.tagName == "points"){
								power = parseInt(reader.content);
							}
							if(reader.tagName == "order"){
								upgradeOrder = parseInt(reader.content);
								currentOrder = upgradeOrder;
								if(baseUnit == "Fort"){
									if(upgradeOrder <= highFort){
										buyButtonScript.GrayOutButton();
									}
									else if(upgradeOrder > highFort && upgradeOrder != (highFort + 1)){
										buyButtonScript.GrayOutButton();
									}
									else if(upgradeOrder == (highFort + 1) && money < cost){
										buyButtonScript.GrayOutButton();
									}
									statsText.text = "Fort Health: " + power.ToString() + "\n";									
								}
								if(baseUnit == "PopPoints"){
									if(upgradeOrder <= highPopPoints){
										buyButtonScript.GrayOutButton();
									}
									else if(upgradeOrder > highPopPoints && upgradeOrder != (highPopPoints + 1)){
										buyButtonScript.GrayOutButton();
									}									
									else if(upgradeOrder == (highPopPoints + 1) && money < cost){
										buyButtonScript.GrayOutButton();
									}
									statsText.text = "Popularity: " + power.ToString() + "\n";
								}
							}
							priceText.text = "$" + cost.ToString();
						}
					}
				}
			}
		}
	}
	buyButtonScript.UpdateUnit(currentUnit, unitType, currentOrder, cost, baseUnit);
}

function AddCheckAfterBuying(thisOne : String){
	if(gameObject.tag == thisOne){
		checkMark.gameObject.SetActive(true);
	}
}

function AddCheck(){

	if(unitType == "Weapon"){
		if(baseUnit == "Thrower"){
			if(money >= cost){
				if(weaponOrder == highThrower + 1){
					buyButtonScript.UnGrayButton();
				}
			}
			if(weaponOrder <= highThrower){
				checkMark.gameObject.SetActive(true);
			}
			else{
				checkMark.gameObject.SetActive(false);
			}
		}
		if(baseUnit == "Shooter"){
			if(money >= cost){
				if(weaponOrder == highShooter + 1){
					buyButtonScript.UnGrayButton();
				}
			}
			if(weaponOrder <= highShooter){
				checkMark.gameObject.SetActive(true);
			}
			else{
				checkMark.gameObject.SetActive(false);
			}
		}
	}
	if(unitType == "Recruit"){
		if(recruitOrder == highUnit + 1 && money >= cost){
			buyButtonScript.UnGrayButton();
		}
		if(recruitOrder <= highUnit){
			checkMark.gameObject.SetActive(true);
		}
		else{
			checkMark.gameObject.SetActive(false);
		}
	}
	if(unitType == "Upgrade"){
		if(baseUnit == "Fort"){
			if(money >= cost){
				if(upgradeOrder == highFort + 1){
					buyButtonScript.UnGrayButton();
				}
			}
			if(upgradeOrder <= highFort){
				checkMark.gameObject.SetActive(true);
			}
			else{
				checkMark.gameObject.SetActive(false);
			}
		}
		if(baseUnit == "PopPoints"){
			if(money >= cost){
				if(upgradeOrder == highPopPoints + 1){
					buyButtonScript.UnGrayButton();
				}
			}
			if(upgradeOrder <= highPopPoints){
				checkMark.gameObject.SetActive(true);
			}
			else{
				checkMark.gameObject.SetActive(false);
			}
		}
	}
}
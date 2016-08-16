#pragma strict
var startHealth : int;
var healthPercentage : float;
var boyScript : Boy_Script;
var girlScript : Girl_Script;
var roofScript : Roof_Script;
var childLifebar : Transform;
var anchor : Transform;
var lifebarWidth : float;
var greenTex : Texture;
var yellowTex : Texture;
var redTex : Texture;
var setYellow : boolean;
var setRed : boolean;
var parentUnit : GameObject;

function Start () {
	anchor = transform.GetChild(0);
	childLifebar = transform.GetChild(1);
}

function Update () {
	if(parentUnit != null){
		transform.position.x = parentUnit.transform.position.x;		
			
		if(parentUnit.CompareTag("Boy")){
			transform.position.y = parentUnit.transform.position.y + 2;
			childLifebar.localScale.x = (parseFloat(boyScript.health) / parseFloat(startHealth) * .98);
			childLifebar.localPosition.x = (anchor.localPosition.x - (childLifebar.localScale.x/2)) * .98 - .01;
			if(boyScript.health < (.67*startHealth) && boyScript.health >= (.33*startHealth) && setYellow == false){
				setYellow = true;
				childLifebar.GetComponent.<Renderer>().material.mainTexture = yellowTex;
			}
			if(boyScript.health < (.33*startHealth) && boyScript.health >= 1 && setRed == false){
				setRed = true;
				childLifebar.GetComponent.<Renderer>().material.mainTexture = redTex;
			}
			if(boyScript.health <= 0){
				Destroy(gameObject);
			}
		}
		if(parentUnit.CompareTag("Girl")){
			transform.position.y = parentUnit.transform.position.y + 2;
			childLifebar.localScale.x = (parseFloat(girlScript.health) / parseFloat(startHealth) * .98);
			childLifebar.localPosition.x = (anchor.localPosition.x - (childLifebar.localScale.x/2)) * .98 - .01;
			if(girlScript.health < (.67*startHealth) && girlScript.health >= (.33*startHealth) && setYellow == false){
				setYellow = true;
				childLifebar.GetComponent.<Renderer>().material.mainTexture = yellowTex;
			}
			if(girlScript.health < (.33*startHealth) && girlScript.health >= 1 && setRed == false){
				setRed = true;
				childLifebar.GetComponent.<Renderer>().material.mainTexture = redTex;
			}
			if(girlScript.health <= 0){
				Destroy(gameObject);
			}
		}
		if(parentUnit.CompareTag("Roof")){
			transform.position.y = parentUnit.transform.position.y + 3;
			childLifebar.localScale.x = (parseFloat(roofScript.health) / parseFloat(startHealth) * .98);
			childLifebar.localPosition.x = (anchor.localPosition.x - (childLifebar.localScale.x/2)) * .98 - .01;
			if(roofScript.health < (.67*startHealth) && roofScript.health >= (.33*startHealth) && setYellow == false){
				setYellow = true;
				childLifebar.GetComponent.<Renderer>().material.mainTexture = yellowTex;
			}
			if(roofScript.health < (.33*startHealth) && roofScript.health >= 1 && setRed == false){
				setRed = true;
				childLifebar.GetComponent.<Renderer>().material.mainTexture = redTex;
			}
			if(roofScript.health <= 0){
				Destroy(gameObject);
			}
		}
		
	}else{
		Destroy(gameObject);
	}
}

function SetParent(parentObject : GameObject){
	parentUnit = parentObject;
	if(parentUnit.CompareTag("Boy")){
		boyScript = parentUnit.GetComponent("Boy_Script");
		startHealth = boyScript.health;
	}
	if(parentUnit.CompareTag("Girl")){
		girlScript = parentUnit.GetComponent("Girl_Script");
		startHealth = girlScript.health;
	}
	if(parentUnit.CompareTag("Roof")){
		roofScript = parentUnit.GetComponent("Roof_Script");
		startHealth = roofScript.health;
	}
	
}

function TimesTwo(){
	startHealth = startHealth * 2;
}
function DivideByTwo(){
	startHealth = startHealth / 2;
}
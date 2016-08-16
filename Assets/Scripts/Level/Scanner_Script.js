#pragma strict
var speed : int = 3;
var startX : int;
var currentX : int;
var range : int;
var referringUnit : GameObject;
var boyScript : Boy_Script;
var girlScript : Girl_Script;

function Start () {
	startX = transform.position.x;
}

function Update () {
	currentX = transform.position.x;
	if(referringUnit != null){
		if(referringUnit.CompareTag("Boy")){
			transform.Translate(Vector3(speed * Time.deltaTime, 0, 0));
			if(currentX - startX >= range){
				if(referringUnit != null){
					boyScript.shooting = false;
					if(boyScript.health > 0){
						boyScript.ResumeWalking();
					}
					Destroy(gameObject);
				}
			}
		}
		if(referringUnit.CompareTag("Girl")){
			transform.Translate(Vector3(speed * Time.deltaTime * (-1), 0, 0));
			if(startX - currentX >= range){
				if(referringUnit != null){
					girlScript.shooting = false;
					if(girlScript.health > 0){
						girlScript.ResumeWalking();
					}
					Destroy(gameObject);
				}
			}
		}
	}
}

function OnTriggerEnter(col : Collider){
	if(referringUnit.CompareTag("Boy")){
		if(col.gameObject.CompareTag("Roof")){
			boyScript.state = "Fighting";
			boyScript.Fight();
			boyScript.shooting = true;
		}
		if(col.gameObject.CompareTag("Girl")){
			boyScript.state = "Fighting";
			boyScript.Fight();
			boyScript.shooting = true;
		}
	}
	if(referringUnit.CompareTag("Girl")){
		if(col.gameObject.CompareTag("Boy")){
			girlScript.state = "Fighting";
			girlScript.Fight();
			girlScript.shooting = true;
		}
		if(col.gameObject.CompareTag("Fort")){
			girlScript.state = "Fighting";
			girlScript.Fight();
			girlScript.shooting = true;
		}
	}
	Destroy(gameObject);
}

function SetReferrer(referrer : GameObject, distance : int){
	referringUnit = referrer;
	if (referrer.CompareTag("Boy")){
		IgnoreCollisions("Boy");
		IgnoreCollisions("Fort");
		speed = 12;
		range = distance;
		boyScript = referringUnit.GetComponent("Boy_Script");
	}
	if(referrer.CompareTag("Girl")){
		IgnoreCollisions("Girl");
		IgnoreCollisions("Roof");
		speed = 12;
		range = distance;
		girlScript = referringUnit.GetComponent("Girl_Script");
	}
	IgnoreCollisions("ThrownObject");
	IgnoreCollisions("FireCracker");
	IgnoreCollisions("RangeObject");
	IgnoreCollisions("Scanner");
}

function IgnoreCollisions(tag : String) { 
    var objects = GameObject.FindGameObjectsWithTag(tag); 
    for (o in objects) { 
        if (o.GetComponent("Collider") && o != gameObject)
        Physics.IgnoreCollision(GetComponent.<Collider>(), o.GetComponent.<Collider>()); 
	}
}
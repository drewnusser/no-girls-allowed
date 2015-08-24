#pragma strict
var myTexture : Texture;

var unitType : String;
var structureUnit : String;

var boyScript : Boy_Script;
var girlScript : Girl_Script;
var colBoyScript : Boy_Script;
var colGirlScript : Girl_Script;
var colFortScript : Fort_Script;
var colHouseScript : Roof_Script;
var growing : boolean = true;
var shrinking : boolean;
var mainCamera : GameObject;
var cameraScript : Camera_Script;

var xFrameOffset : float;
var yFrameOffset : float;
var animationSpeed : float = 0.05;
var nextFrameTime : float;
var rising : boolean = true;
var lowering : boolean;

var xFrameOffsetArray = [0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75];
var yFrameOffsetArray = [0.75,0.75,0.75,0.75,0.5,0.5,0.5,0.5,0.25,0.25,0.25,0.25,0.0,0.0,0.0,0.0];
var i : int = 0;

var power : int;

function Start () {
	mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
	cameraScript = mainCamera.GetComponent("Camera_Script");
	IgnoreCollisions("Scanner");
	IgnoreCollisions("RangeObject");
	IgnoreCollisions(gameObject.tag);
}

function Update () {
	if(!cameraScript.isPaused){
		yFrameOffset = renderer.material.mainTextureOffset.y;
		xFrameOffset = renderer.material.mainTextureOffset.x;
		if(unitType == "Girl"){
			if(girlScript.thisGirl == "Witch" && Time.time >= nextFrameTime){
				if(i <= 15){
					xFrameOffset = xFrameOffsetArray[i];
					yFrameOffset = yFrameOffsetArray[i];
					i++;
					if(i == 15){
						i = 0;
						Destroy(gameObject);
					}
					nextFrameTime = Time.time + animationSpeed;
					renderer.material.mainTextureOffset.y = yFrameOffset;
					renderer.material.mainTextureOffset.x = xFrameOffset;
				}
			}
			if(girlScript.thisGirl == "Ellie" && Time.time >= nextFrameTime){
				if(i <= 15){
					xFrameOffset = xFrameOffsetArray[i];
					yFrameOffset = yFrameOffsetArray[i];
					i++;
					if(i == 15){
						i = 0;
						Destroy(gameObject);
					}
					nextFrameTime = Time.time + animationSpeed;
					renderer.material.mainTextureOffset.y = yFrameOffset;
					renderer.material.mainTextureOffset.x = xFrameOffset;
				}
			}
			if(girlScript.thisGirl == "Princess"){
				if(transform.position.y < -2.5 && rising == true){
					transform.position.y += 0.01;
				}else if(transform.position.y > -3.5 && lowering == true){
					transform.position.y -= 0.01;
				}else if(transform.position.y >= -2.5){
					rising = false;
					lowering = true;
				}else if(transform.position.y <= -3.5){
					rising = true;
					lowering = false;
				}
			}
				
			if(girlScript.thisGirl == "Fairy"){
				if(transform.localScale.x < 2.001 && growing == true){
					transform.localScale.x += .0005;
					transform.localScale.y += .0005;
				}else if(transform.localScale.x > 0.05 && shrinking == true){
					transform.localScale.x -= .0005;
					transform.localScale.y -= .0005;
				}else if(transform.localScale.x >= 2.001){
					growing = false;
					shrinking = true;
				}else if(transform.localScale.x <= 1.990){
					growing = true;
					shrinking = false;
				}
			}	
		}
	}
}

function OnCollisionEnter(col : Collision){
	if(col.gameObject.CompareTag("Boy")){
		colBoyScript = col.gameObject.GetComponent("Boy_Script");
		if(girlScript.thisGirl == "Ellie"){
			colBoyScript.TakeDamage(power);
		}else if(girlScript.thisGirl == "Witch"){
			colBoyScript.Electrocute(power);
		}else{
			colBoyScript.TakeDamage(power);		
			Destroy(gameObject);		
		}
	}
	if(col.gameObject.CompareTag("Girl")){
		colGirlScript = col.gameObject.GetComponent("Girl_Script");
		colGirlScript.TakeDamage(power);
		Destroy(gameObject);
	}
	if(col.gameObject.CompareTag("Bottom Border")){
		Destroy(gameObject);
	}
	if(col.gameObject.CompareTag("Fort")){
		colFortScript = col.gameObject.GetComponent("Fort_Script");
		if(girlScript.thisGirl == "Ellie"){
			colFortScript.TakeDamage(power);
		}else if(girlScript.thisGirl == "Witch"){
			colFortScript.TakeDamage(power);
		}else{
			colFortScript.TakeDamage(power);		
			Destroy(gameObject);		
		}
	}
	if(col.gameObject.CompareTag("Roof")){
		colHouseScript = col.gameObject.GetComponent("Roof_Script");
		colHouseScript.TakeDamage(power);
		Destroy(gameObject);
	}	
}

function IgnoreCollisions(tag : String) { 
    var objects = GameObject.FindGameObjectsWithTag(tag); 
    for (o in objects) { 
        if (o.GetComponent("Collider") && o != gameObject)
        Physics.IgnoreCollision(collider, o.collider); 
    } 
}

function SetObject(unit : GameObject){
	unitType = unit.tag;
	if(unit.CompareTag("Boy")){
		transform.localScale.x -= 1.3;
		transform.localScale.y -= 1.3;
		IgnoreCollisions("Fort");
		structureUnit = "Roof";
		boyScript = unit.GetComponent("Boy_Script");
		power = boyScript.power;
		if(boyScript.thisBoy == "Ninja"){
			myTexture = Resources.Load("images/spritesheets/rangedobjects/Star");
			rigidbody.AddTorque (0, 0, 100);
			rigidbody.velocity.y = 1;
			rigidbody.velocity.x = 14;
		}
		if(boyScript.thisBoy == "Cowboy"){
			myTexture = Resources.Load("images/spritesheets/rangedobjects/Dart");
			rigidbody.velocity.y = 1;
			rigidbody.velocity.x = 18;
		}	
	}
	if(unit.CompareTag("Girl")){
		IgnoreCollisions("Roof");
		structureUnit = "Fort";
		girlScript = unit.GetComponent("Girl_Script");
		power = girlScript.power;
		if(girlScript.thisGirl == "Princess"){
			transform.localScale.x = transform.localScale.x * .5;
			transform.localScale.y = transform.localScale.y * .5;
			myTexture = Resources.Load("images/spritesheets/Princess/Lips");
			rigidbody.velocity.x = -4;
			rigidbody.useGravity = false;
		}
		if(girlScript.thisGirl == "Fairy"){
			myTexture = Resources.Load("images/spritesheets/Fairy/PoofBall");
			rigidbody.AddTorque (0, 0, 100);
			rigidbody.velocity.x = -6;
			rigidbody.useGravity = false;
		}
		if(girlScript.thisGirl == "Trooper"){
			myTexture = Resources.Load("images/spritesheets/weapons/Paintball");
			transform.localScale.x -= 1.6;
			transform.localScale.y -= 1.6;
			rigidbody.velocity.y = .5;
			rigidbody.velocity.x = -21.5;
			rigidbody.useGravity = true;
		}
		if(girlScript.thisGirl == "Witch"){
			myTexture = Resources.Load("images/spritesheets/witch/Lightning");
			rigidbody.velocity.x = 0;
			rigidbody.useGravity = false;
			renderer.material.mainTextureScale = Vector2(.25, .25);
			transform.localScale.x += 3;
		}
		if(girlScript.thisGirl == "Ellie"){
			myTexture = Resources.Load("images/spritesheets/ellie/WaterSpray");
			rigidbody.velocity.x = 0;
			rigidbody.useGravity = false;
			renderer.material.mainTextureScale = Vector2(.25, .25);
			transform.localScale.y += 1;
			transform.localScale.x += 2;
		}
	}
	renderer.material.mainTexture = myTexture;
	IgnoreCollisions(unit.tag);
}
#pragma strict
var ellapsedTime : int;
var boyScript : Boy_Script;

function Start () {
}

function Update () {
	ellapsedTime += 1;
	if(ellapsedTime >= 30){
		Destroy(gameObject);
	}
}

function OnCollisionEnter(col : Collision){
	if(col.gameObject.CompareTag("Boy")){
		boyScript = col.gameObject.GetComponent("Boy_Script");
		boyScript.TakeDamage(100);
	}
}
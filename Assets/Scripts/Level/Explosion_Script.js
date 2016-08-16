#pragma strict
var i : int;
var audioExplosion : AudioClip;
var girlScript : Girl_Script;

function Start () {
	GetComponent.<AudioSource>().PlayOneShot(audioExplosion);
}

function Update () {
	if(i < 30){
		if(i < 10){
			transform.localScale.x -= .02;
			transform.localScale.y -= .02;
		}
		if(i < 20){
			transform.localScale.x -= .1;
			transform.localScale.y -= .1;
		}
		if(i < 25){
			transform.localScale.x -= .02;
			transform.localScale.y -= .02;
		}
		i++;
	}
	else{
		Destroy(gameObject);
	}

}

function OnCollisionEnter(col : Collision){
	if(col.gameObject.CompareTag("Girl")){
		girlScript = col.gameObject.GetComponent("Girl_Script");
		girlScript.TakeDamage(100);
	}
}
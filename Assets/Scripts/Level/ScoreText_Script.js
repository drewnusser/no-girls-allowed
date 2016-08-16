#pragma strict
var thisText : TextMesh;
var girlDead : boolean;

function Start () {
	thisText = gameObject.GetComponent(TextMesh);
	transform.rotation.y = 180;
}

function Update () {
	if(girlDead == true){
		transform.position = Vector3.Lerp(transform.position, Vector3(transform.position.x, transform.position.y + .2, 3.8), Time.deltaTime * 2.0);
		GetComponent.<Renderer>().material.color.a -= .01;
		if(GetComponent.<Renderer>().material.color.a <= 0.1){
			Destroy(gameObject);
		}
	}
}

function SetOffScript(girlPosition : Vector3, points : String){
	transform.position = Vector3(girlPosition.x, girlPosition.y + 2, 3.8);
	thisText.text = "$" + points;
	girlDead = true;
}
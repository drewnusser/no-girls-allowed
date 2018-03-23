#pragma strict
var innerText : TextMesh;
var myLevelNumber : String;
var insideFortScript : InsideFort_Script;
var growing : boolean;
var shrinking : boolean;
var siblingLevels : GameObject[];
public var selected;
var startSize: Vector3;

function Start () {
	insideFortScript = Camera.main.GetComponent.<InsideFort_Script>();
	innerText = GetComponentInChildren(TextMesh);
	myLevelNumber = innerText.text;
	startSize = transform.localScale;
}

function Update () {
    if(selected){
        if(transform.localScale.x < 0.06 && growing == true){
            transform.localScale.x += .0005;
            transform.localScale.y += .0005;
        }else if(transform.localScale.x > 0.04 && shrinking == true){
            transform.localScale.x -= .0005;
            transform.localScale.y -= .0005;
        }else if(transform.localScale.x >= 0.06){
            growing = false;
            shrinking = true;
        }else if(transform.localScale.x <= 0.04){
            growing = true;
            shrinking = false;
        }
    }
}


public function OnMouseUp(){
    if(insideFortScript.pinching == false && insideFortScript.panning == false){
    	Camera.main.GetComponent.<InsideFort_Script>().loadingLevel = true;
		PlayerPrefs.SetInt("currentlevel",parseInt(myLevelNumber));
		insideFortScript.SlideLoadScreenIn();
	}
}

public function Select(){
    Camera.main.GetComponent.<InsideFort_Script>().selectedLevel = parseInt(GetComponentInChildren.<TextMesh>().text);
    growing = true;
    selected = true;
}

public function DeSelect(){
    selected = false;
    growing = false;
    shrinking = false;
    transform.localScale = startSize;
    //Debug.Log("Deselected: " + myLevelNumber);
}
#pragma strict
var textColor : Color = Color.black;
var native_width : float = 1280;
var native_height : float = 720;
var rx : float;
var ry : float;
var dimSet : boolean;
var animationSpeed : float = .02;
var loopSpeed : float = 3.0;
var nextFrameTime : float;
var nextLoopTime : float;
var yFrameOffset : float;
var xFrameOffset : float;
var i : int;
var animating : boolean;
var zoomingIn : boolean;
var zoomingOut : boolean;
var zoomedIn : boolean;
var xFrameOffsetArray = [0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75];
var yFrameOffsetArray = [0.75,0.75,0.75,0.75,0.5,0.5,0.5,0.5,0.25,0.25,0.25,0.25,0.0,0.0,0.0,0.0];
var insideFortScript : InsideFort_Script;
public var levelNumberArray : GameObject[];
var index : int;
var FBScript : InteractiveConsole;
var highLevel : int;
var zoomSize : float = 0.4f;

var backButtonTex : Texture;
var backButtonBGTex : Texture;
var myGUIStyle : GUIStyle;
public var higherLevelButton : GameObject;
public var lowerLevelButton : GameObject;
public var selectedLevelButton : GameObject;

function Start () {
	if(GameObject.FindGameObjectWithTag("FacebookConsole") != null){
		FBScript = GameObject.FindGameObjectWithTag("FacebookConsole").GetComponent("InteractiveConsole");
	}
	Time.timeScale = 1.0;
	insideFortScript = Camera.main.GetComponent("InsideFort_Script");
	levelNumberArray = GameObject.FindGameObjectsWithTag("LevelNumber");
	for(index = 0; index < levelNumberArray.length; index++){
		levelNumberArray[index].GetComponent(TextMesh).GetComponent.<Renderer>().material.color = textColor;
		levelNumberArray[index].transform.parent.gameObject.SetActive(false);
		/*if(parseInt(levelNumberArray[index].GetComponent(TextMesh).text) <= insideFortScript.maxLevel){
		    levelNumberArray[index].transform.parent.gameObject.SetActive(true);
		    if(parseInt(levelNumberArray[index].GetComponent(TextMesh).text) == insideFortScript.maxLevel){
		        levelNumberArray[index].transform.parent.gameObject.GetComponent.<LevelHolder_Script>().Select();
		        selectedLevelButton = levelNumberArray[index].transform.parent.gameObject;
		        higherLevelButton = levelNumberArray[index + 1].transform.parent.gameObject;
		        lowerLevelButton = levelNumberArray[index - 1].transform.parent.gameObject;
		    }
		}*/
	}
	zoomedIn = false;
	zoomingIn = false;
	zoomingOut = false;
	animating = false;
	nextFrameTime = 0.0;
	nextLoopTime = 0.0;
	highLevel = PlayerPrefs.GetInt("level");
}

function Update () {

	yFrameOffset = GetComponent.<Renderer>().material.mainTextureOffset.y;
	xFrameOffset = GetComponent.<Renderer>().material.mainTextureOffset.x;

	if(Time.time > nextLoopTime){
		RandomAnim();
		loopSpeed = Random.Range(1.0, 3.0);
		nextLoopTime = Time.time + loopSpeed;
	}
	
	//Loop through frames to simulate wind
	if(animating == true && Time.time > nextFrameTime){
		if(i <= 15){
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 15){
				i = 0;
				animating = false;
			}
			nextFrameTime = Time.time + animationSpeed;
			GetComponent.<Renderer>().material.mainTextureOffset.y = yFrameOffset;
			GetComponent.<Renderer>().material.mainTextureOffset.x = xFrameOffset;
		}
	}
	
	if(zoomedIn == false){
	    if(Camera.main.GetComponent.<Camera>().orthographicSize <= zoomSize){
	        Camera.main.GetComponent.<Camera>().orthographicSize = zoomSize;
			zoomingIn = false;
			zoomedIn = true;
		}
	}
	
	if(zoomingIn == true && zoomedIn == false){	
		Camera.main.GetComponent.<Camera>().transform.position = Vector3.Lerp(Camera.main.transform.position, Vector3(2.6, -2, 4), Time.deltaTime * 10.0);
		if(Camera.main.GetComponent.<Camera>().orthographicSize > zoomSize){
    		Camera.main.GetComponent.<Camera>().orthographicSize -= .1;
		}
	}	
	if(Camera.main.GetComponent.<Camera>().orthographicSize >= 4.2){
		Camera.main.GetComponent.<Camera>().orthographicSize = 4.2;
		zoomingOut = false;
		zoomedIn = false;
	}
	if(zoomingOut == true && zoomedIn == true){	
		Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.position, Vector3(0, 0, 4), Time.deltaTime * 10.0);
		if(Camera.main.GetComponent.<Camera>().orthographicSize < 4.2){
    		Camera.main.GetComponent.<Camera>().orthographicSize += .1;
		}
	}
	
}

function RandomAnim(){
	animating = true;
}

function ZoomIn(){
	zoomingIn = true;
	for(index = 0; index < levelNumberArray.length; index++){
		if(parseInt(levelNumberArray[index].GetComponent(TextMesh).text) <= insideFortScript.maxLevel){
		    levelNumberArray[index].transform.parent.gameObject.SetActive(true);
	    }
    }
}

public function ChangeSelection(direction : float){
    //selectedLevelButton.GetComponent.<LevelHolder_Script>().DeSelect();
    var dirToHigherButton : Vector3 = higherLevelButton.transform.position - selectedLevelButton.transform.position;
    dirToHigherButton = selectedLevelButton.transform.InverseTransformDirection(dirToHigherButton);
    var angleToHigherButton : float = Mathf.Atan2(dirToHigherButton.y, dirToHigherButton.x) * Mathf.Rad2Deg;
    
    var dirToLowerButton : Vector3 = lowerLevelButton.transform.position - selectedLevelButton.transform.position;
    dirToHigherButton = selectedLevelButton.transform.InverseTransformDirection(dirToLowerButton);
    var angleToLowerButton : float = Mathf.Atan2(dirToLowerButton.y, dirToLowerButton.x) * Mathf.Rad2Deg;


    //Debug.Log(direction + " " + angleToHigherButton + "(up) " + angleToLowerButton + "(down)");


    /*higherLevelButton.GetComponent.<LevelHolder_Script>().DeSelect();
    lowerLevelButton.GetComponent.<LevelHolder_Script>().DeSelect();*/
}


function ZoomOut(){
	zoomingOut = true;
	for(index = 0; index < levelNumberArray.length; index++){
		levelNumberArray[index].transform.parent.gameObject.SetActive(false);
	}
}

function OnGUI(){
	//scale to fit all screens
	if(dimSet == false){
		rx = Screen.width / native_width;
		ry = Screen.height / native_height;
		dimSet = true;
	}
	GUI.matrix = Matrix4x4.TRS(Vector3(0,0,0), Quaternion.identity, Vector3(rx,ry,1));
	
	if(zoomedIn == true && !Camera.main.GetComponent.<InsideFort_Script>().loadingLevel){
	    if(Camera.main.GetComponent.<Camera>().orthographicSize <= zoomSize){
			GUI.DrawTexture(Rect(0, 60, 100, 100), backButtonBGTex, ScaleMode.ScaleToFit, true, 1.0f);
		}		
		if(GUI.Button(Rect(20, 80, 80, 80), backButtonTex, myGUIStyle)){
			ZoomOut();
		};
	}
}

function OnMouseDown(){
    /*if(Input.GetJoystickNames().Length > 0){
        zoomSize = 1.6f;
    }else{
        zoomSize = 0.4f;
    }*/
    if(FBScript != null){
		if(FBScript.fbActive == false /* && gpgScript.gpgActive == false*/){
			if(insideFortScript.overlayActive == false){
				if(zoomedIn == false){
					ZoomIn();
				}
			}
		}
	}
}
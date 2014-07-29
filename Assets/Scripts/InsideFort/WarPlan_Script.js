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
var mainCamera : GameObject;
var xFrameOffsetArray = [0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75,0.0,0.25,0.5,0.75];
var yFrameOffsetArray = [0.75,0.75,0.75,0.75,0.5,0.5,0.5,0.5,0.25,0.25,0.25,0.25,0.0,0.0,0.0,0.0];
var insideFortScript : InsideFort_Script;
var levelNumberArray : GameObject[];
var index : int;
var FBScript : InteractiveConsole;

var backButtonTex : Texture;
var backButtonBGTex : Texture;
var myGUIStyle : GUIStyle;

function Start () {
	FBScript = GameObject.FindGameObjectWithTag("FacebookConsole").GetComponent("InteractiveConsole");
	Time.timeScale = 1.0;
	mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
	insideFortScript = mainCamera.GetComponent("InsideFort_Script");
	levelNumberArray = GameObject.FindGameObjectsWithTag("LevelNumber");
	for(index = 0; index < levelNumberArray.length; index++){
		levelNumberArray[index].GetComponent(TextMesh).renderer.material.color = textColor;
		levelNumberArray[index].transform.parent.gameObject.SetActive(false);
	}
	zoomedIn = false;
	zoomingIn = false;
	zoomingOut = false;
	animating = false;
	nextFrameTime = 0.0;
	nextLoopTime = 0.0;
}

function Update () {

	yFrameOffset = renderer.material.mainTextureOffset.y;
	xFrameOffset = renderer.material.mainTextureOffset.x;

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
			renderer.material.mainTextureOffset.y = yFrameOffset;
			renderer.material.mainTextureOffset.x = xFrameOffset;
		}
	}
	
	if(zoomedIn == false){
		if(mainCamera.camera.orthographicSize <= 0.4){
			mainCamera.camera.orthographicSize = 0.4;
			zoomingIn = false;
			zoomedIn = true;
		}
	}
	
	if(zoomingIn == true && zoomedIn == false){	
		mainCamera.camera.transform.position = Vector3.Lerp(mainCamera.transform.position, Vector3(2.6, -2, 4), Time.deltaTime * 10.0);
		if(mainCamera.camera.orthographicSize > 0.4){
    		mainCamera.camera.orthographicSize -= .1;
		}
	}	
	if(mainCamera.camera.orthographicSize >= 3.6){
		mainCamera.camera.orthographicSize = 3.6;
		zoomingOut = false;
		zoomedIn = false;
	}
	if(zoomingOut == true && zoomedIn == true){	
		mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, Vector3(0, 0, 4), Time.deltaTime * 10.0);
		if(mainCamera.camera.orthographicSize < 3.6){
    		mainCamera.camera.orthographicSize += .1;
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
	
	if(zoomedIn == true){
		if(mainCamera.camera.orthographicSize <= 0.4){
			GUI.DrawTexture(Rect(0, 60, 100, 100), backButtonBGTex, ScaleMode.ScaleToFit, true, 1.0f);
		}		
		if(GUI.Button(Rect(20, 80, 80, 80), backButtonTex, myGUIStyle)){
			ZoomOut();
		};
	}
}

function OnMouseUp(){
	if(FBScript.fbActive == false /* && gpgScript.gpgActive == false*/){
		if(insideFortScript.overlayActive == false){
			if(zoomedIn == false){
				ZoomIn();
			}
		}
	}
}
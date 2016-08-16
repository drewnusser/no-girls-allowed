#pragma strict
var warPlanScript : WarPlan_Script;

function Start () {
	warPlanScript = GameObject.Find("WarPlan").GetComponent("WarPlan_Script");
}

function Update () {

}

function OnMouseDown(){
	warPlanScript.ZoomOut();
}
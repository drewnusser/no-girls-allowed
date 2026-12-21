using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TargetSlider_Script : MonoBehaviour {
	string selectedWeaponType;
	Camera_ScriptCS cameraScript;
	float startPosX = -12.0f;
	// Use this for initialization
	void Start () {
		selectedWeaponType = "shotObject";
		cameraScript = Camera.main.GetComponent<Camera_ScriptCS>();
	}

	// The slider is drag-only. Pressing it makes it the selected UI object, and a
	// selected slider also moves on Horizontal input (arrow keys, or a connected
	// gamepad whose stick drifts), which kept pushing it after release. Never let
	// it stay selected; dragging works without selection.
	void LateUpdate () {
		EventSystem eventSystem = EventSystem.current;
		if(eventSystem != null && eventSystem.currentSelectedGameObject == gameObject){
			eventSystem.SetSelectedGameObject(null);
		}
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	public void SetSelectedWeaponType(string selectedWeapon){
		selectedWeaponType = selectedWeapon;
		if(selectedWeaponType == "thrownObject"){
			startPosX = -14.0f;
		}else{
			startPosX = -12.0f;
		}
	}

	public void HandleChange(){
		if(GetComponent<Slider>().value > 0.0f){
			cameraScript.ShowTrajectory(GetComponent<Slider>().value, startPosX, selectedWeaponType);
		}
	}
}
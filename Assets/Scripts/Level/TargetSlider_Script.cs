using System.Collections;
using System.Collections.Generic;
using UnityEngine;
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
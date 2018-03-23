using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetSlider_Script : MonoBehaviour {
	string selectedWeaponType;
	// Use this for initialization
	void Start () {
		selectedWeaponType = "shotObject";
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	void SetSelectedWeaponType(){
		selectedWeaponType = PlayerPrefs.GetString("SelectedWeaponType");
	}
}

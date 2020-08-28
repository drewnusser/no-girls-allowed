using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WeaponButton_Script : MonoBehaviour {
	public string selectedWeaponType;
	public string weapon;
	public int weaponInt;
	GameObject targetSlider;
	int highestThrowingWeapon;
	int highestShootingWeapon;
	// Use this for initialization
	void Start () {
		highestThrowingWeapon = PlayerPrefs.GetInt("highestThrower");
		highestShootingWeapon = PlayerPrefs.GetInt("highestShooter");
		if(PlayerPrefs.GetInt("currentlevel") == 0){
			highestThrowingWeapon = 0;
			highestShootingWeapon = 0;
		}
		if(selectedWeaponType == "shotObject"){
			if(weaponInt > highestShootingWeapon){
				gameObject.SetActive(false);
			}
		}
		if(selectedWeaponType == "thrownObject"){
			if(weaponInt > highestThrowingWeapon){
				gameObject.SetActive(false);
			}
		}
		targetSlider = GameObject.Find("TargetSlider");
		if(weapon != "Acorn"){
			transform.Find("Check").GetComponent<Image>().enabled = false;
		}
		if(weapon == "couch"){
			if(PlayerPrefs.GetInt("unlockedCouch") == 0 || PlayerPrefs.GetInt("currentlevel") == 0){
				gameObject.SetActive(false);
			}
		}
	}

	public void SetSelectedWeaponType(){
		PlayerPrefs.SetString("SelectedWeaponType", selectedWeaponType);
		PlayerPrefs.SetString("SelectedWeapon", weapon);
		if(selectedWeaponType == "shotObject"){
			targetSlider.GetComponent<Slider>().maxValue = 25.0f;
		}
		if(selectedWeaponType == "thrownObject"){
			targetSlider.GetComponent<Slider>().maxValue = 10.0f;
		}
		if(selectedWeaponType == "couch"){
			targetSlider.GetComponent<Slider>().maxValue = 3.0f;
		}
		targetSlider.GetComponent<TargetSlider_Script>().SetSelectedWeaponType(selectedWeaponType);
		ShowHideCheckMark();
	}

	public void ShowHideCheckMark(){
		GameObject[] checkMarks = GameObject.FindGameObjectsWithTag("Check");
		Camera.main.GetComponent<AudioSource>().PlayOneShot(Camera.main.GetComponent<Camera_ScriptCS>().audioClick);
		for(int i = 0; i < checkMarks.Length; i++){
			if(checkMarks[i].GetComponent<Image>().enabled){
				checkMarks[i].GetComponent<Image>().enabled = false;
			}
		}
		transform.Find("Check").GetComponent<Image>().enabled = true;
	}
}

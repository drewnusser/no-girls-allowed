using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoadingScreen_Script : MonoBehaviour {
	public Sprite loadingBiggerView;
	public Sprite loadingBinoculars;
	public Sprite loadingCards;
	public Sprite loadingCouch;
	public Sprite loadingLemonadeStand;
	public Sprite loadingMoney;
	public Sprite loadingPremium;
	public Sprite loadingRosebush;

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	public void LoadLevel(){
		SceneManager.LoadScene("Main");
	}
	public void ReturnIdle(){
		GetComponent<Animator>().SetBool("Idle", true);
	}
	public void RemoveIdle(){
		GetComponent<Animator>().SetBool("Idle", false);
	}
	void PauseForTutorial(){
		if(PlayerPrefs.GetInt("currentlevel") == 0){
			//GameObject.Find("PauseButton").SetActive(false);
			GameObject.Find("PauseBG").GetComponent<Image>().enabled = true;
			GameObject.Find("TutorialImage").GetComponent<RectTransform>().localScale = new Vector3(0, 0, 0);
			GameObject.Find("TutorialRotate").GetComponent<Image>().enabled = false;
			GameObject.Find("TutorialTappy").GetComponent<Image>().enabled = false;
			GameObject.Find("ArrowHolderHouse").GetComponent<RectTransform>().localScale = new Vector3(0, 0, 0);
			GameObject.Find("ArrowHolderBoy").GetComponent<RectTransform>().localScale = new Vector3(0, 0, 0);
			GameObject.Find("ArrowHolderWeapon").GetComponent<RectTransform>().localScale = new Vector3(0, 0, 0);
			GameObject.Find("ArrowHolderTarget").GetComponent<RectTransform>().localScale = new Vector3(0, 0, 0);
			//GameObject.Find("PausePanel").GetComponent<RectTransform>().sizeDelta = new Vector3(0, 0, 0);
			GameObject.Find("TutorialPanel").GetComponent<Animator>().SetTrigger("Show");
			Time.timeScale = 0.0f;
		}
	}
	public void SetLoadingScreen(){
		float randomLoad;
		randomLoad = Random.Range(0.0f, 8.0f);
		if(randomLoad <= 1.0f){
			GetComponent<Image>().sprite = loadingBiggerView;
		}
		else if(randomLoad <= 2.0f){
			GetComponent<Image>().sprite = loadingBinoculars;
		}
		else if(randomLoad <= 3.0f){
			GetComponent<Image>().sprite = loadingCards;
		}
		else if(randomLoad <= 4.0f){
			GetComponent<Image>().sprite = loadingCouch;
		}
		else if(randomLoad <= 5.0f){
			GetComponent<Image>().sprite = loadingLemonadeStand;
		}
		else if(randomLoad <= 6.0f){
			GetComponent<Image>().sprite = loadingMoney;
		}
		else if(randomLoad <= 7.0f){
			GetComponent<Image>().sprite = loadingPremium;
		}
		else{
			GetComponent<Image>().sprite = loadingRosebush;
		}

	}
}

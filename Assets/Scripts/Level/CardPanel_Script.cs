using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardPanel_Script : MonoBehaviour {
	public bool cardsActive;
	// Use this for initialization
	void Start () {
		if(PlayerPrefs.GetInt("currentlevel") == 0){
			GameObject.Find("CardsButton").GetComponent<Image>().enabled = false;
			GameObject.Find("CardsButton").GetComponent<Button>().enabled = false;
			GetComponent<Image>().enabled = false;
		}
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	public void UpdateCards(){
		GameObject.Find("PowerCard").transform.GetChild(0).GetComponent<Text>().text = "x" + PlayerPrefs.GetInt("PowerCard");
		GameObject.Find("HealthCard").transform.GetChild(0).GetComponent<Text>().text = "x" + PlayerPrefs.GetInt("HealthCard");
		GameObject.Find("PopCard").transform.GetChild(0).GetComponent<Text>().text = "x" + PlayerPrefs.GetInt("PopCard");
		GameObject.Find("SlowCard").transform.GetChild(0).GetComponent<Text>().text = "x" + PlayerPrefs.GetInt("SlowCard");
		GameObject.Find("SpreadCard").transform.GetChild(0).GetComponent<Text>().text = "x" + PlayerPrefs.GetInt("SpreadCard");
		GameObject.Find("TimeCard").transform.GetChild(0).GetComponent<Text>().text = "x" + PlayerPrefs.GetInt("TimeCard");
	}

	public void SlideInOut(){
		if(cardsActive){
			GetComponent<Animator>().SetTrigger("SlideOut");
			cardsActive = false;
		}
		else{
			GetComponent<Animator>().SetTrigger("SlideIn");
			cardsActive = true;
		}
	}
}

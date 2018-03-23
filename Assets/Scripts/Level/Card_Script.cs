using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Card_Script : MonoBehaviour {
	public Sprite normalCard;
	public Sprite greyCard;
	public bool cardActive;
	bool timeStarted;
	float startTime;
	GameObject cardPanel;
	public bool hasTimer;
	GameObject timerBG;
	GameObject timer;
	float timerWidth = 150f;

	// Use this for initialization
	void Start () {
		normalCard = GetComponent<Image>().sprite;
		cardPanel = GameObject.Find("CardsPanel");
		if(PlayerPrefs.GetInt(gameObject.name) <= 0){
			GetComponent<Image>().sprite = greyCard;
		}
		transform.Find("Text").GetComponent<Text>().text = "x" + PlayerPrefs.GetInt(gameObject.name);
		if(hasTimer){
			timerBG = transform.Find("TimerBG").gameObject;
			timer = timerBG.transform.Find("Timer").gameObject;
			timerBG.GetComponent<RectTransform>().localScale = new Vector3(0,0,0);
		}
	}
	
	// Update is called once per frame
	void Update () {
		if(cardActive){
			if(hasTimer){

			}
		}
	}

	public void UseCard(){
		if(!cardActive){
			//PlayerPrefs.SetInt(gameObject.name, PlayerPrefs.GetInt(gameObject.name) - 1);
			transform.Find("Text").GetComponent<Text>().text = "x" + PlayerPrefs.GetInt(gameObject.name);
			cardPanel.GetComponent<CardPanel_Script>().SlideInOut();
			if(hasTimer){
				StartTimer();
			}
		}
	}

	void EndTimer(){
		//Debug.Log("End Timer" + timerBG.transform.parent.gameObject.name);
		if(PlayerPrefs.GetInt(gameObject.name) > 0){
			GetComponent<Image>().sprite = normalCard;
		}
		//timerBG.GetComponent<RectTransform>().localScale = new Vector3(0,0,0);
	}

	public void StartTimer(){
		//Debug.Log("Start Timer" + timerBG.transform.parent.gameObject.name);
		startTime = Time.time;
		GetComponent<Image>().sprite = greyCard;
		timerBG.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
		timeStarted = true;
		cardActive = true;
		timerWidth = 150f;
	}
}

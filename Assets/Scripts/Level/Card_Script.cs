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
	Camera_ScriptCS cameraScript;
	Fort_ScriptCS fortScript;

	// Use this for initialization
	void Start () {
		fortScript = GameObject.Find("Fort Front").GetComponent<Fort_ScriptCS>();
		normalCard = GetComponent<Image>().sprite;
		cardPanel = GameObject.Find("CardsPanel");
		cameraScript = Camera.main.GetComponent<Camera_ScriptCS>();
		if(PlayerPrefs.GetInt(gameObject.name) <= 0){
			GetComponent<Button>().interactable = false;
			GetComponent<Image>().sprite = greyCard;
		}
		transform.Find("Text").GetComponent<Text>().text = "x" + PlayerPrefs.GetInt(gameObject.name);
		if(hasTimer){
			timerBG = transform.Find("TimerBG").gameObject;
			timer = timerBG.transform.Find("Timer").gameObject;
			timerBG.GetComponent<RectTransform>().localScale = new Vector3(0f,0f,0f);
		}
	}
	
	// Update is called once per frame
	void Update () {
		if(cardActive){
			if(hasTimer){
				if(Time.time - startTime >= 20){
					EndTimer();					
				}else{
					transform.Find("TimerBG").transform.Find("Timer").GetComponent<RectTransform>().sizeDelta = new Vector3(160f - (Time.time - startTime) * 8f, 8f, 1f);
					if(transform.Find("TimerBG").GetComponent<RectTransform>().localScale.x == 0){
						transform.Find("TimerBG").GetComponent<RectTransform>().localScale = new Vector3(1f,1f,1f);
					}	
				}
			}
		}		
		if(PlayerPrefs.GetInt(gameObject.name) <= 0){
			if(GetComponent<Button>().interactable){
				GetComponent<Button>().interactable = false;
				GetComponent<Image>().sprite = greyCard;
			}
		} else{
			if(!GetComponent<Button>().interactable){
				GetComponent<Button>().interactable = true;
				GetComponent<Image>().sprite = normalCard;
			}
		}
	}

	public void UseCard(){
		if(!cardActive){
			PlayerPrefs.SetInt(gameObject.name, PlayerPrefs.GetInt(gameObject.name) - 1);
			transform.Find("Text").GetComponent<Text>().text = "x" + PlayerPrefs.GetInt(gameObject.name);
			cardPanel.GetComponent<CardPanel_Script>().SlideInOut();
			if(hasTimer){
				StartTimer();
			}
			if(gameObject.name == "TimeCard"){
				cameraScript.minutes += 2;
			}
			if(gameObject.name == "HealthCard"){
				fortScript.health += fortScript.startHealth/2;
			}
		}
	}

	void EndTimer(){
		timerBG.GetComponent<RectTransform>().localScale = new Vector3(0f, 0f, 0f);
		if(PlayerPrefs.GetInt(gameObject.name) > 0){
			GetComponent<Image>().sprite = normalCard;
		}		
		cardActive = false;
		timeStarted = false;
	}

	public void StartTimer(){
		startTime = Time.time;
		GetComponent<Image>().sprite = greyCard;
		timerBG.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
		timeStarted = true;
		cardActive = true;
		timerWidth = 150f;
	}
}

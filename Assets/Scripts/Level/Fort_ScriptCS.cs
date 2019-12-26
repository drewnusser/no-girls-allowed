using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fort_Script : MonoBehaviour {
	int health;
	int startHealth;
	int fortLevel;
	GameObject caller;
	FortBoy_Script callerScript;
	GameObject fortBoy1;
	FortBoy_Script fortBoy1Script;
	GameObject fortBoy2;
	FortBoy_Script fortBoy2Script;
	MainHandler_Script mainHandler;
	bool dead;
	bool halved;
	Camera_ScriptCS cameraScript;
	bool playedSurrender;
	GameObject boysDefeated;
	GameObject newBoysDefeated;
	bool waving;

	// Use this for initialization
	void Start () {
		fortLevel = PlayerPrefs.GetInt("fortLevel");
		caller = GameObject.FindGameObjectWithTag("Caller");
		callerScript = caller.GetComponent<FortBoy_Script>();
		fortBoy1 = GameObject.FindGameObjectWithTag("FortBoy1");
		fortBoy1Script = fortBoy1.GetComponent<FortBoy_Script>();
		fortBoy2 = GameObject.FindGameObjectWithTag("FortBoy2");
		fortBoy2Script = fortBoy2.GetComponent<FortBoy_Script>();
		mainHandler = Camera.main.GetComponent<MainHandler_Script>();
		SetLevel();
		health = startHealth;
	}
	
	// Update is called once per frame
	void Update () {
		if(health > startHealth){
			health = startHealth;
		}
		if(health <= (startHealth/2) && health > 0 && halved == false){
			Halve();
		}
		if(health <= 0 && dead == false){
			Die();
			health = 0;
		}
	}

	void TakeDamage(int damage){
		if(health > 0){
			health = health - damage;
			PlayerPrefs.SetInt("FortHealth", health);
		}
	}

	void Halve(){
		GetComponent<AudioSource>().PlayOneShot(mainHandler.audioCrash1);
		GetComponent<AudioSource>().PlayOneShot(mainHandler.audioBoysFalling1);
		//animation trigger boys halving
	}

	void Die(){
		GetComponent<AudioSource>().PlayOneShot(mainHandler.audioCrash2);
		GetComponent<AudioSource>().PlayOneShot(mainHandler.audioBoysFalling2);
		cameraScript.ZoomLost();
	}

	void HideBoys(){
		callerScript.Hide();
		fortBoy1Script.Hide();
		fortBoy2Script.Hide();
	}

	void PopBoys(){
		GetComponent<AudioSource>().PlayOneShot(mainHandler.audioPopUp);
		callerScript.PopUp();
		fortBoy1Script.PopUp();
		fortBoy2Script.PopUp();	
	}

	void WaveFlag(){
		float randFloat = Random.Range(0.0f, 1.0f);
		if(playedSurrender == false){		
			//i = 0;
			if(randFloat > 0.5){
				GetComponent<AudioSource>().PlayOneShot(mainHandler.audioWahOh);
			}else{
				GetComponent<AudioSource>().PlayOneShot(mainHandler.audioTruce);
			}
			playedSurrender = true;
		}
		transform.position = new Vector3(-13.5f, -1.3f, 3.4f);
		transform.localScale = new Vector2(transform.localScale.x - 0.8f, transform.localScale.y - 0.8f);
		newBoysDefeated = Instantiate(boysDefeated, new Vector3(-14f, -3.5f, 3.7f), Quaternion.identity);
		if(fortLevel == 1){
			newBoysDefeated.transform.Find("Bags").GetComponent<SpriteRenderer>().enabled = true;
		}
		if(fortLevel == 2){
			newBoysDefeated.transform.Find("Bricks").GetComponent<SpriteRenderer>().enabled = true;
		}

		//animation trigger for punching
		GetComponent<Renderer>().enabled = false;
		waving = true;
		//yield WaitForSeconds(3.5);
		waving = false;
		Camera.main.GetComponent<GUIPanelHandler_Script>().SlideLostIn();
	}

	void SetLevel(){
		
	}
}

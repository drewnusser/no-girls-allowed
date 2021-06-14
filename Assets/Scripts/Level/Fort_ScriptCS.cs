using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fort_ScriptCS : MonoBehaviour {
	public int startHealth = 1000;
	public int health = 1000;
	int level;
	int fortLevel;
	float xFrameOffset;
	float yFrameOffset;
	public bool halved = false;
	bool dead = false;
	float nextFrameTime;
	float animationSpeed = 0.11f;
	float flagAnimationSpeed = 0.10f;
	Texture halfTex;
	Texture deadTex;
	Texture punchingTex;
	GameObject caller;
	GameObject fortBoy1;
	GameObject fortBoy2;
	FortBoy_Script callerScript;
	FortBoy_Script fortBoy1Script;
	FortBoy_Script fortBoy2Script;
	bool dying = false;
	bool deadSet = false;
	bool waving = false;
	bool punching = false;
	public GameObject fortDustCloud;
	public GameObject boysDefeated;
	GameObject newBoysDefeated;
	public bool halving = false;
	float[] xFrameOffsetArray = new float[]{0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f};
	float[] yFrameOffsetArray = new float[]{0.75f,0.75f,0.75f,0.75f,0.5f,0.5f,0.5f,0.5f,0.25f,0.25f,0.25f,0.25f,0.0f,0.0f,0.0f,0.0f};
	int i = 0;
	Camera mainCamera;
	Camera_ScriptCS cameraScript;
	bool timeLost;
	float lossTimer;
	bool playedCrash1;
	bool playedCrash2;
	bool playedSurrender;
	MainHandler_Script mainHandler;

	// Use this for initialization
	void Start () {
		fortLevel = PlayerPrefs.GetInt("fortLevel");
		caller = GameObject.FindGameObjectWithTag("Caller");
		callerScript = caller.GetComponent<FortBoy_Script>();
		fortBoy1 = GameObject.FindGameObjectWithTag("FortBoy1");
		fortBoy1Script = fortBoy1.GetComponent<FortBoy_Script>();
		fortBoy2 = GameObject.FindGameObjectWithTag("FortBoy2");
		fortBoy2Script = fortBoy2.GetComponent<FortBoy_Script>();
		mainCamera = Camera.main;
		cameraScript = mainCamera.GetComponent<Camera_ScriptCS>();
		mainHandler = mainCamera.GetComponent<MainHandler_Script>();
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
		//hide when fort is halved or dead
		if(halving == true && Time.time > nextFrameTime){
			if(i <= 15){
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				i++;
				if(i == 1){
					HideBoys();
				}
				if(i == 15){
					halved = true;
					halving = false;				
					PopBoys();
				}
				nextFrameTime = Time.time + animationSpeed;
            	GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
			}
		}

		if(halved == true && dying == false && health > 0){
			i = 15;
		}
		
		//Dying
		if(dying == true && Time.time > nextFrameTime){
			if(i <= 15){
				deadSet = true;
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				i++;
				if(i == 1){
					HideBoys();
				}
				if(i == 12){
					Instantiate(fortDustCloud, new Vector3(-12f, -3f, 3.8f), Quaternion.identity);
				}
				if(i == 15){
					dead = true;
					dying = false;
					GetComponent<Renderer>().enabled = false;
					caller.GetComponent<Renderer>().enabled = false;
					fortBoy1.GetComponent<Renderer>().enabled = false;
					fortBoy2.GetComponent<Renderer>().enabled = false;
					WaveFlag();
				}
				nextFrameTime = Time.time + animationSpeed;
            	GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
			}
		}
	}

	public void TakeDamage(int damage){
		if(health > 0){
			health = health - damage;
			PlayerPrefs.SetInt("FortHealth", health);
		}
	}

	void Halve(){
		if(playedCrash1 == false){
			GetComponent<AudioSource>().PlayOneShot(cameraScript.audioCrash1);
			GetComponent<AudioSource>().PlayOneShot(cameraScript.audioBoysFalling1);
				//GetComponent<Animator>().SetTrigger("Halve");
			playedCrash1 = true;
		}
		halving = true;
	}

	void Die(){
		halving = false;
		if(playedCrash2 == false){
			GetComponent<AudioSource>().PlayOneShot(cameraScript.audioCrash2);
			GetComponent<AudioSource>().PlayOneShot(cameraScript.audioBoysFalling2);
			//GetComponent<Animator>().SetTrigger("Die");
			playedCrash2 = true;
		}
		cameraScript.ZoomLost();
		GetComponent<Renderer>().material.mainTexture=deadTex;
		if(deadSet == false){
			i = 0;
		}
		dying = true;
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
		if(GameObject.Find("SeasonHandler").GetComponent<SeasonHandler>().isChristmas){
			newBoysDefeated.transform.Find("SantaHat").GetComponent<SpriteRenderer>().enabled = true;
		}
		if(fortLevel == 1){
			newBoysDefeated.transform.Find("Bags").GetComponent<SpriteRenderer>().enabled = true;
		}
		if(fortLevel == 2){
			newBoysDefeated.transform.Find("Bricks").GetComponent<SpriteRenderer>().enabled = true;
		}

		//animation trigger for punching
		GetComponent<Renderer>().enabled = false;
		waving = true;
		StartCoroutine(WaitAndSlideLostIn());
	}

	IEnumerator WaitAndSlideLostIn(){
		yield return new WaitForSeconds(3.5f);
		waving = false;
		Camera.main.GetComponent<Camera_ScriptCS>().SlideLostIn();
	}

	void SetLevel(){
		string xmlText;
		TextAsset xmlFile;
		int thisLevel = 0;
		
		xmlFile = Resources.Load("Data/Fort") as TextAsset;
		xmlText = xmlFile.text;
		//xmlText = System.IO.File.ReadAllText(Resources.Load("Data/Fort"));

		TinyXmlReaderCS reader = new TinyXmlReaderCS(xmlText);
		while (reader.Read())
		{
			if (reader.tagName == "level" && reader.isOpeningTag)
			{
				while(reader.Read("level")) // read as long as not encountering the closing tag for Skills
				{ 
					if (reader.isOpeningTag)
					{
						if(reader.tagName == "number"){
							thisLevel = int.Parse(reader.content);
						}
						if(fortLevel == thisLevel){
							if(reader.tagName == "halfTex"){
								halfTex = Resources.Load(reader.content) as Texture;
								GetComponent<Renderer>().material.mainTexture = halfTex;
							}
							if(reader.tagName == "deadTex"){
								deadTex = Resources.Load(reader.content) as Texture;
							}
							if(reader.tagName == "punchingTex"){
								punchingTex = Resources.Load(reader.content) as Texture;
							}
							if(reader.tagName == "maxHealth"){
								startHealth = int.Parse(reader.content);
								PlayerPrefs.SetInt("MaxHealth", startHealth);
								PlayerPrefs.SetInt("FortHealth", startHealth);
							}
						}						
					}
				}
			}
		}
	}
}

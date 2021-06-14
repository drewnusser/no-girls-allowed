using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FortBoy_Script : MonoBehaviour {
	public bool firing = false;
	float hideAnimationSpeed = 0.07f;
	float fireAnimationSpeed = 0.03f;
	float idleAnimationSpeed = 0.09f;
	public bool moving;
	bool pushingCouch;
	float randAnimTime;
	float nextAnimTime;
	float xFrameOffset;
	float yFrameOffset;
	float nextFrameTime;
	ThrownObject_Script thrownScript;
	ThrownObject_Script thrownScript2;
	ThrownObject_Script thrownScript3;
	public GameObject thrownObject;
	GameObject newThrownObject;
	GameObject newThrownObject2;
	GameObject newThrownObject3;
	float firePower;
	bool fired = false;
	string thisWeapon;
	string weaponType;
	public bool hiding = false;
	public bool popping = false;
	public GameObject fort;
	Fort_ScriptCS fortScript;
	int i = 0;
	float[] xFrameOffsetArray = new float[]{0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f};
	float[] yFrameOffsetArray = new float[]{0.75f,0.75f,0.75f,0.75f,0.5f,0.5f,0.5f,0.5f,0.25f,0.25f,0.25f,0.25f,0.0f,0.0f,0.0f,0.0f};
	bool startedHide;
	bool startedPop;
	bool hidden;
	int hideTimes;
	bool celebrating;
	Vector3 startPosition;
	Vector3 startPositionHalved;
	bool resetInt;
	bool calling;

	Texture callerIdleTex;
	Texture boy1IdleTex;
	Texture boy2IdleTex;
	Texture callerFireTex;
	Texture callerGoGoGoTex;
	Texture boy1FireTex;
	Texture boy1SpitWadTex;
	Texture boy1PaintballTex;
	Texture boy2FireTex;
	Texture callerHideTex;
	Texture boy1HideTex;
	Texture boy2HideTex;
	Texture callerPopTex;
	Texture boy1PopTex;
	Texture boy2PopTex;
	Texture callerCelebrateTex;
	Texture boy1CelebrateTex;
	Texture boy2CelebrateTex;
	Texture callerCouchTex;
	Texture boy1CouchTex;
	Texture boy2CouchTex;

	Camera mainCamera;
	Camera_ScriptCS cameraScript;
	GameObject spreadCard;
	// Use this for initialization
	void Start () {		
		mainCamera = Camera.main;
		cameraScript = mainCamera.GetComponent<Camera_ScriptCS>();
		fortScript = fort.GetComponent<Fort_ScriptCS>();
		spreadCard = GameObject.Find("SpreadCard");
		StartCoroutine(SetBoyTextures());
	}
	
	// Update is called once per frame
	void Update () {
		yFrameOffset = GetComponent<Renderer>().material.mainTextureOffset.y;
		xFrameOffset = GetComponent<Renderer>().material.mainTextureOffset.x;
		
		if(celebrating == false && fired == false && firing == true && hiding == false && popping == false && Time.time > nextFrameTime){
			if(i <= 15){
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				if(i == 9 && fired == false && !gameObject.CompareTag("Caller")){	
					if(weaponType == "thrownObject"){
						if(spreadCard.GetComponent<Card_Script>().cardActive){
							newThrownObject = Instantiate(thrownObject, startPosition, Quaternion.identity) as GameObject;
							newThrownObject2 = Instantiate(thrownObject, startPosition, Quaternion.identity) as GameObject;
							newThrownObject3 = Instantiate(thrownObject, startPosition, Quaternion.identity) as GameObject;
						}
						else{
							newThrownObject = Instantiate(thrownObject, startPosition, Quaternion.identity) as GameObject;
						}				
					}
					if(weaponType == "shotObject"){
						if(fortScript.halved == false){
							if(spreadCard.GetComponent<Card_Script>().cardActive){
								newThrownObject = Instantiate(thrownObject, startPosition, Quaternion.identity) as GameObject;
								newThrownObject2 = Instantiate(thrownObject, startPosition, Quaternion.identity) as GameObject;
								newThrownObject3 = Instantiate(thrownObject, startPosition, Quaternion.identity) as GameObject;
							}
							else{
								newThrownObject = Instantiate(thrownObject, startPosition, Quaternion.identity) as GameObject;
							}
						}
						else{
							if(spreadCard.GetComponent<Card_Script>().cardActive){
								newThrownObject = Instantiate(thrownObject, startPositionHalved, Quaternion.identity) as GameObject;
								newThrownObject2 = Instantiate(thrownObject, startPositionHalved, Quaternion.identity) as GameObject;
								newThrownObject3 = Instantiate(thrownObject, startPositionHalved, Quaternion.identity) as GameObject;
							}
							else{
								newThrownObject = Instantiate(thrownObject, startPositionHalved, Quaternion.identity) as GameObject;
							}
						}				
					}
					if(spreadCard.GetComponent<Card_Script>().cardActive){
						thrownScript = newThrownObject.GetComponent<ThrownObject_Script>();
						thrownScript.LaunchWeapon(firePower, weaponType, thisWeapon);
						thrownScript2 = newThrownObject2.GetComponent<ThrownObject_Script>();
						thrownScript2.LaunchWeapon(firePower + 1f, weaponType, thisWeapon);
						thrownScript3 = newThrownObject3.GetComponent<ThrownObject_Script>();
						thrownScript3.LaunchWeapon(firePower - 1f, weaponType, thisWeapon);
					}
					else{
						thrownScript = newThrownObject.GetComponent<ThrownObject_Script>();
						thrownScript.LaunchWeapon(firePower, weaponType, thisWeapon);
					}
				}
				i++;
				if(i == 15){
					ResetTexture();
					fired = true;
					resetInt = false;
					firing = false;
					i = 0;
				}
            	GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
				nextFrameTime = Time.time + fireAnimationSpeed;
			}
		}
		
		if(fortScript.halved == true && fortScript.halving == false && fortScript.health > 0 && GetComponent<Renderer>().enabled == false){
			PopUp();
		}
		
		if(calling == false && firing == false && hiding == false && popping == false && pushingCouch == false && celebrating == false && Time.time > nextAnimTime){
			RandomAnim();
			randAnimTime = Random.Range(6.0f, 10.0f);
			nextAnimTime = Time.time + randAnimTime;
		}
		
		if(moving == true && firing == false && hiding == false && popping == false && pushingCouch == false && celebrating == false && Time.time > nextFrameTime){
			if(i <= 15){
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				i++;
				if(i == 15){
					i = 0;
					moving = false;
				}
				nextFrameTime = Time.time + idleAnimationSpeed;
				GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
			}
		}
		
		if(calling == true && celebrating == false && firing == false && hiding == false && popping == false && moving == false && Time.time > nextFrameTime){
			if(i <= 15){
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				i++;
				if(i == 15){
					ResetTexture();
					i = 0;
					calling = false;
				}
				nextFrameTime = Time.time + hideAnimationSpeed;
				GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
			}
		}
		
		if(pushingCouch == true && celebrating == false && firing == false && hiding == false && popping == false && moving == false && Time.time > nextFrameTime){
			if(i <= 15){
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				i++;
				if(i == 15){
					ResetTexture();
					i = 0;
					pushingCouch = false;
				}
				nextFrameTime = Time.time + hideAnimationSpeed;
				GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
			}
		}
		
		//hide when fort is halved or dead
		if(hiding == true && Time.time > nextFrameTime){
			if(i <= 15){
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				i++;
				if(i == 15){
					GetComponent<Renderer>().enabled = false;
					i = 0;
					hiding = false;
				}
				nextFrameTime = Time.time + hideAnimationSpeed;
				GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
			}
		}
		
		//pop up after hiding
		if(popping == true && Time.time > nextFrameTime){
			if(i <= 15){
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				i++;
				if(i == 15){
					i = 0;
					popping = false;
					ResetTexture();
				}
				nextFrameTime = Time.time + hideAnimationSpeed;
				GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
			}
		}
		
		//celebrate after victory
		if(celebrating == true && Time.time > nextFrameTime){
			if(i <= 15){
				xFrameOffset = xFrameOffsetArray[i];
				yFrameOffset = yFrameOffsetArray[i];
				i++;
				if(i == 15){
					i = 0;
				}
				nextFrameTime = Time.time + hideAnimationSpeed;
				GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
			}
		}
	}
	public void PlayGoGoGo(){
		var randInt = Random.Range(0, 10);
		calling = true;
		i = 0;
		if(hiding == false){
			if(randInt < 5.0){
				GetComponent<Renderer>().material.mainTexture=callerGoGoGoTex;
				GetComponent<AudioSource>().PlayOneShot(cameraScript.audioGoGoGo);
			}
			else{
				GetComponent<Renderer>().material.mainTexture=callerGoGoGoTex;
				GetComponent<AudioSource>().PlayOneShot(cameraScript.audioGoGetEm);
			}
		}
	}
	IEnumerator SetBoyTextures(){
		if(gameObject.CompareTag("Caller")){
			if(!GameObject.Find("SeasonHandler").GetComponent<SeasonHandler>().isChristmas){
				callerIdleTex = Resources.Load("images/spritesheets/fort/fortboy1idle") as Texture;
				callerGoGoGoTex = Resources.Load("images/spritesheets/fort/FortBoy1GoGoGo") as Texture;
				callerFireTex = Resources.Load("images/spritesheets/fort/FortBoy1Fire") as Texture;
				callerHideTex = Resources.Load("images/spritesheets/fort/fortboy1Hide") as Texture;
				callerPopTex = Resources.Load("images/spritesheets/fort/fortboy1PopUp") as Texture;
				callerCelebrateTex = Resources.Load("images/spritesheets/fort/FortBoy1Celebrate") as Texture;
				callerCouchTex = Resources.Load("images/spritesheets/fort/FortBoy1Couch") as Texture;
			}
			else{
				callerIdleTex = Resources.Load("images/spritesheets/fort/christmasfortboy1idle") as Texture;
				callerGoGoGoTex = Resources.Load("images/spritesheets/fort/christmasFortBoy1GoGoGo") as Texture;
				callerFireTex = Resources.Load("images/spritesheets/fort/christmasFortBoy1Fire") as Texture;
				callerHideTex = Resources.Load("images/spritesheets/fort/christmasfortboy1Hide") as Texture;
				callerPopTex = Resources.Load("images/spritesheets/fort/christmasfortboy1PopUp") as Texture;
				callerCelebrateTex = Resources.Load("images/spritesheets/fort/christmasFortBoy1Celebrate") as Texture;
				callerCouchTex = Resources.Load("images/spritesheets/fort/christmasFortBoy1Couch") as Texture;
			}
		}
		if(gameObject.CompareTag("FortBoy1")){
			boy1IdleTex = Resources.Load("images/spritesheets/fort/fortboy2idle") as Texture;
			boy1SpitWadTex = Resources.Load("images/spritesheets/fort/FortBoy2SpitWad") as Texture;
			boy1PaintballTex = Resources.Load("images/spritesheets/fort/FortBoy2Paintball") as Texture;
			boy1FireTex = Resources.Load("images/spritesheets/fort/FortBoy2Attack") as Texture;
			boy1HideTex = Resources.Load("images/spritesheets/fort/fortboy2Hide") as Texture;
			boy1PopTex = Resources.Load("images/spritesheets/fort/fortboy2PopUp") as Texture;
			boy1CelebrateTex = Resources.Load("images/spritesheets/fort/FortBoy2Celebrate") as Texture;
			boy1CouchTex = Resources.Load("images/spritesheets/fort/FortBoy2Couch") as Texture;
		}
		if(gameObject.CompareTag("FortBoy2")){
			boy2IdleTex = Resources.Load("images/spritesheets/fort/fortboy3idle") as Texture;
			boy2FireTex = Resources.Load("images/spritesheets/fort/FortBoy3Attack") as Texture;
			boy2HideTex = Resources.Load("images/spritesheets/fort/fortboy3Hide") as Texture;
			boy2PopTex = Resources.Load("images/spritesheets/fort/fortboy3PopUp") as Texture;
			boy2CelebrateTex = Resources.Load("images/spritesheets/fort/FortBoy3Celebrate") as Texture;
			boy2CouchTex = Resources.Load("images/spritesheets/fort/FortBoy3Couch") as Texture;
		}
		yield return null;
	}

	public void Hide(){		
		if(gameObject.CompareTag("Caller")){
			GetComponent<Renderer>().material.mainTexture=callerHideTex;
		}
		if(gameObject.CompareTag("FortBoy1")){
			GetComponent<Renderer>().material.mainTexture=boy1HideTex;
		}
		if(gameObject.CompareTag("FortBoy2")){
			GetComponent<Renderer>().material.mainTexture=boy2HideTex;
		}
		firing = false;
		moving = false;
		hiding = true;
	}

	public void PopUp(){
		if(gameObject.CompareTag("Caller")){
			GetComponent<Renderer>().material.mainTexture=callerPopTex;
			transform.position = new Vector3(-9.9f, 0.3f, transform.position.z);
		}
		if(gameObject.CompareTag("FortBoy1")){
			GetComponent<Renderer>().material.mainTexture=boy1PopTex;
			transform.position = new Vector3(-11.5f, 1.3f, transform.position.z);
		}
		if(gameObject.CompareTag("FortBoy2")){
			GetComponent<Renderer>().material.mainTexture=boy2PopTex;
		}
		popping = true;
		GetComponent<Renderer>().enabled = true;
	}
	public void Celebrate(){
		GetComponent<Renderer>().enabled = true;
		if(gameObject.CompareTag("Caller")){
			GetComponent<Renderer>().material.mainTexture=callerCelebrateTex;
		}
		if(gameObject.CompareTag("FortBoy1")){
			hideAnimationSpeed = 0.04f;
			GetComponent<Renderer>().material.mainTexture=boy1CelebrateTex;
		}
		if(gameObject.CompareTag("FortBoy2")){
			GetComponent<Renderer>().material.mainTexture=boy2CelebrateTex;
		}
		moving = false;
		celebrating = true;
	}
	public void Fire(string weapon, string weaponClass, float distance){
		if(celebrating == false){
			i = 0;
			fired = false;
			popping = false;
			firePower = distance;
			firing = true;
			weaponType = weaponClass;
			thisWeapon = weapon;
			
			if(weaponType == "thrownObject"){
				if(gameObject.CompareTag("FortBoy2")){
					GetComponent<Renderer>().material.mainTexture=boy2FireTex;
					startPosition = new Vector3(-14.0f, 4.3f, 3.3f);
					startPositionHalved  = new Vector3(-14.0f, 4.3f, 3.3f);
				}
			}
			if(weaponType == "shotObject"){
				if(gameObject.CompareTag("FortBoy1")){
					if(thisWeapon == "Acorn"){
						GetComponent<Renderer>().material.mainTexture=boy1FireTex;
						startPosition = new Vector3(-12.0f, 4.3f, 3.3f);
						startPositionHalved = new Vector3(-11.0f, 3.5f, 3.3f);
					}
					if(thisWeapon == "SpitWad"){
						GetComponent<Renderer>().material.mainTexture = boy1SpitWadTex;
						startPosition = new Vector3(-10.0f, 3.0f, 3.3f);
						startPositionHalved  = new Vector3(-9.0f, 2.0f, 3.3f);
					}
					if(thisWeapon == "Paintball"){
						GetComponent<Renderer>().material.mainTexture = boy1PaintballTex;
						startPosition = new Vector3(-10.0f, 3.0f, 3.3f);
						startPositionHalved  = new Vector3(-9.0f, 2.0f, 3.3f);
					}
				}
			}
		}
	}
	public void PlayWeaponAudio(){
		if(thisWeapon == "Acorn"){
			GetComponent<AudioSource>().PlayOneShot(cameraScript.audioSlingShot);
		}
		if(thisWeapon == "SpitWad"){
			GetComponent<AudioSource>().PlayOneShot(cameraScript.audioSpitWad);
		}
		if(thisWeapon == "Paintball"){
			GetComponent<AudioSource>().PlayOneShot(cameraScript.audioPaintballGun);
		}
	}
	public void PlayFire(){
		i = 0;
		GetComponent<AudioSource>().PlayOneShot(cameraScript.audioFire);
		if(celebrating == false && hiding == false){
			GetComponent<Renderer>().material.mainTexture=callerFireTex;
			fired = false;
			firing = true;
		}
	}
	void ResetTexture(){
		if(gameObject.CompareTag("Caller")){
			GetComponent<Renderer>().material.mainTexture=callerIdleTex;
		}
		if(gameObject.CompareTag("FortBoy1")){
			GetComponent<Renderer>().material.mainTexture=boy1IdleTex;
		}
		if(gameObject.CompareTag("FortBoy2")){
			GetComponent<Renderer>().material.mainTexture=boy2IdleTex;
		}
		firing = false;
		moving = false;
		hiding = false;
		popping = false;
	}
	void RandomAnim(){
		if(gameObject.CompareTag("Caller")){
			GetComponent<Renderer>().material.mainTexture=callerIdleTex;
		}
		if(gameObject.CompareTag("FortBoy1")){
			GetComponent<Renderer>().material.mainTexture=boy1IdleTex;
		}
		if(gameObject.CompareTag("FortBoy2")){
			GetComponent<Renderer>().material.mainTexture=boy2IdleTex;
		}
		moving = true;
	}
	

	public void PushCouch(){
		if(gameObject.CompareTag("Caller")){
			GetComponent<Renderer>().material.mainTexture=callerCouchTex;
		}
		if(gameObject.CompareTag("FortBoy1")){
			GetComponent<Renderer>().material.mainTexture=boy1CouchTex;
		}
		if(gameObject.CompareTag("FortBoy2")){
			GetComponent<Renderer>().material.mainTexture=boy2CouchTex;
		}
		pushingCouch = true;
	}
	void PlayCouchAudio(){

	}
}

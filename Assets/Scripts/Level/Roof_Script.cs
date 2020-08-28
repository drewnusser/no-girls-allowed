using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Roof_Script : MonoBehaviour
{
    int startHealth = 1000;
    public int health;
    int level;
    float xFrameOffset;
    float yFrameOffset;
    bool halved;
    bool halving;
    bool dying;
    bool deadSet;
    bool dead;
    float[] xFrameOffsetArray = new float[]{0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f};
    float[] yFrameOffsetArray = new float[]{0.75f,0.75f,0.75f,0.75f,0.5f,0.5f,0.5f,0.5f,0.25f,0.25f,0.25f,0.25f,0.0f,0.0f,0.0f,0.0f};
    int i = 0;
    float nextFrameTime;
    float animationSpeed = 0.1f;
    GameObject mainCamera;
    Camera_ScriptCS cameraScript;
    GameObject caller;
    GameObject fortBoy1;
    GameObject fortBoy2;
    FortBoy_Script callerScript;
    FortBoy_Script fortBoy1Script;
    FortBoy_Script fortBoy2Script;
    bool timeVictory;
    int victoryTimer;
    public GameObject dustCloud;
    Texture roofTex;
    Texture houseBGTex;
    GameObject houseBG;
    HouseBG_Script houseBGScript;
    int unlockedBinoculars;
    bool isCastle;

    public AudioClip audioHouseCrash1;

    GameObject newLifeBar;
    public GameObject lifeBar;
    LifeBar_Script lifeBarScript;
    // Start is called before the first frame update
    void Start()
    {
        unlockedBinoculars = PlayerPrefs.GetInt("unlockedBinoculars");
        level = PlayerPrefs.GetInt("currentlevel");
        caller = GameObject.FindGameObjectWithTag("Caller");
        callerScript = caller.GetComponent<FortBoy_Script>();
        fortBoy1 = GameObject.FindGameObjectWithTag("FortBoy1");
        fortBoy1Script = fortBoy1.GetComponent<FortBoy_Script>();
        fortBoy2 = GameObject.FindGameObjectWithTag("FortBoy2");
        fortBoy2Script = fortBoy2.GetComponent<FortBoy_Script>();
        mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        cameraScript = mainCamera.GetComponent<Camera_ScriptCS>();
        houseBG = GameObject.FindGameObjectWithTag("HouseBG");
        houseBGScript = houseBG.GetComponent<HouseBG_Script>();
        SetHouse(level);
        health = startHealth;
        if(unlockedBinoculars == 1){
            SpawnLifeBar();
        }
    }

    // Update is called once per frame
    void Update()
    {
		yFrameOffset = GetComponent<Renderer>().material.mainTextureOffset.y;
		xFrameOffset = GetComponent<Renderer>().material.mainTextureOffset.x;
        
        if(health <= (startHealth/2) && health > 0 && halved == false && halving == false){	
            Halve();
            houseBGScript.Halve();
        }
        if(health <= 0 && dead == false && dying == false){
            Die();
        }
        
        if(!dying){
            if(!isCastle){
                if(transform.position.y != -1.25f){
                    transform.position = new Vector3(transform.position.x, -1.25f, transform.position.z);
                }
            }
            else{
                if(transform.position.y != 3.85f){
                    transform.position = new Vector3(transform.position.x, 3.85f, transform.position.z);
                }
            }
        }
        
        //hide when fort is halved or dead
        if(halving && Time.time > nextFrameTime){
            if(i <= 15){
                xFrameOffset = xFrameOffsetArray[i];
                yFrameOffset = yFrameOffsetArray[i];
                i++;
                if(i == 15){
                    halved = true;
                    halving = false;
                }
                nextFrameTime = Time.time + animationSpeed;
                GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
            }
        }

        if(halved && !dying && health > 0){
            i = 15;
        }
        
        //Dying
        if(dying && Time.time > nextFrameTime){
            if(i <= 15){
                deadSet = true;
                xFrameOffset = xFrameOffsetArray[i];
                yFrameOffset = yFrameOffsetArray[i];
                i++;
                if(i == 1){
                    Instantiate(dustCloud, new Vector3(transform.position.x, -3f, 3.8f), Quaternion.identity);
                }
                if(i == 15){			
                    cameraScript.ZoomWon();
                    dead = true;
                    dying = false;
                    GetComponent<Renderer>().enabled = false;
                    timeVictory = true;
                    i = 0;
                }
                transform.Translate(new Vector3(0f, -3f * Time.deltaTime, 0f));
                nextFrameTime = Time.time + animationSpeed;
                GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
            }
        }
        //Timing for victory menu
        if(timeVictory){
            if(victoryTimer < 400){
                victoryTimer++;		
            }
            if(victoryTimer >= 200){
                cameraScript.SlideWonIn();
            }
        }
    }
    public void TakeDamage(int damage){
        health = health - damage;
    }

    void Die(){
        health = 0;
        callerScript.Celebrate();
        fortBoy1Script.Celebrate();
        fortBoy2Script.Celebrate();
        GetComponent<AudioSource>().PlayOneShot(audioHouseCrash1);
        if(deadSet == false){
            i = 0;
        }
        dying = true;
    }

    void Halve(){
        GetComponent<AudioSource>().PlayOneShot(audioHouseCrash1);
        halving = true;
    }

    void SetHouse(int currentLevel){
        if(currentLevel < 10){
            roofTex = Resources.Load("images/spritesheets/playhouse/playhouseroof") as Texture;
            houseBGTex = Resources.Load("images/spritesheets/playhouse/playhousebg") as Texture;
            startHealth = 1000;
        }else{
            BoxCollider boxCollider  = GetComponent<BoxCollider>();
            roofTex = Resources.Load("images/spritesheets/playhouse/castleroof") as Texture;
            houseBGTex = Resources.Load("images/spritesheets/playhouse/castlebg") as Texture;
            transform.position = new Vector3(transform.position.x, 3.85f, transform.position.z);
            boxCollider.size = new Vector3(1f,3f,1f);
            startHealth = 2000;
            isCastle = true;
        }
        GetComponent<Renderer>().material.mainTexture = roofTex;
        houseBG.GetComponent<Renderer>().material.mainTexture = houseBGTex;
    }

    void SpawnLifeBar(){
        newLifeBar = Instantiate(lifeBar, new Vector3(transform.position.x, transform.position.y + 3f,transform.position.z - .1f), Quaternion.identity);
        lifeBarScript = newLifeBar.GetComponent<LifeBar_Script>();
        lifeBarScript.SetParent(gameObject);
    }
}

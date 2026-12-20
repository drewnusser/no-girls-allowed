using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boy_Script : MonoBehaviour
{
    public int health = 10;
    int speed = 4;
    float frameTime;
    public float animationSpeed = .08f;
    public float fightAnimationSpeed = .08f;
    public float retreatAnimationSpeed = .1f;
    public float fallAnimationSpeed = .05f;
	float nextFrame;
	int fightOffset = 12;
	int secondFightOffset = 99;
	int thirdFightOffset = 99;
    float nextFrameTime;
    float yFrameOffset;
    float xFrameOffset;
	bool blownUp = false;
	float nextShot;
    bool falling;
    bool fell;
    bool fighting;
    bool walking;
    Texture walkingTex;
    Texture fallingTex;
    Texture retreatTex;
    Texture fightingTex;
    int range = 0;
    bool rangedUnit;
    public int power;
    public bool shooting;
    int yFightOffset;
    int xFightOffset;
    int popPoints;
    public GameObject boy;
    GameObject newBoy;
    Boy_Script boyScript;
    bool firedCannon;
    public Texture skeletonTex;
    public Texture dogSkeletonTex;
    public Texture cannonRollingAwayTex;
    public Texture cannonFightingTex;
    GameObject collidedWith;
    GameObject nextGirl;
    Girl_Script girlScript;
    int girlHealth;
    GameObject girlCollided;
    int collideCount = 0;
    bool alive = true;
    bool girlAlive = true;
    public string state = "Walking";
    public string thisBoy = "";
    GameObject house;
    Roof_Script houseScript;
    int i;
    GameObject fort;
    Fort_ScriptCS fortScript;
    int electrocutingDamage;
    bool electrocuting;

    float[] xFrameOffsetArray = new float[]{0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f};
    float[] yFrameOffsetArray = new float[]{0.75f,0.75f,0.75f,0.75f,0.5f,0.5f,0.5f,0.5f,0.25f,0.25f,0.25f,0.25f,0.0f,0.0f,0.0f,0.0f};

    //ranged units
    public GameObject scanner;
    GameObject newScanner;
    Scanner_Script scannerScript;
    float scanFrequency = 0.75f;
    float nextScanTime;
    public GameObject rangeObject;
    GameObject newRangeObject;
    RangeObject_Script rangeObjectScript;
    public GameObject fireCracker;
    GameObject newFireCracker;
    int unlockedBinoculars;
    TextAsset boyXml;
    bool reachedHouse;
    GameObject newLifeBar;
    public GameObject lifeBar;
    LifeBar_Script lifeBarScript;
    Camera mainCamera;
    Camera_ScriptCS cameraScript;
    float startScaleX;
    float startScaleY;
    float bigScaleX;
    float bigScaleY;

    float startPosY;
    float bigPosY;

    bool gotBig;
    bool gotSmall;
    int startHealth;
    int startPower;
    int bigPower;
    int bigHealth;
    int houseHealth;
    Vector3 colliderSize;
    List<GameObject> currentCollisions = new List<GameObject>();
    GameObject powerCard;
    // Start is called before the first frame update
    void Start()
    {
        powerCard = GameObject.Find("PowerCard");
        mainCamera = Camera.main;
        cameraScript = mainCamera.GetComponent<Camera_ScriptCS>();
        unlockedBinoculars = PlayerPrefs.GetInt("unlockedBinoculars");
        house = GameObject.FindGameObjectWithTag("Roof");
        houseScript = house.GetComponent<Roof_Script>();
        fort = GameObject.FindGameObjectWithTag("Fort");
        fortScript = fort.GetComponent<Fort_ScriptCS>();
        startScaleX = transform.localScale.x;
        startScaleY = transform.localScale.y;
        bigScaleX = transform.localScale.x * 1.5f;
        bigScaleY = transform.localScale.y * 1.5f;
        startPosY = transform.position.y;
        bigPosY = transform.position.y + .5f;
        startPower = power;
        startHealth = health;
        bigPower = power * 2;
        bigHealth = health * 2;
        gotSmall = true;
        if(unlockedBinoculars == 1){
            SpawnLifeBar();
        }
        colliderSize = GetComponent<BoxCollider>().size;
        GetComponent<BoxCollider>().size = new Vector3(colliderSize.x + Random.Range(-0.1f, 0.1f), colliderSize.y, colliderSize.z);
    }

    // Update is called once per frame
    void Update()
    {
        if(houseScript.health > 0 && fortScript.health > 0){	
            if(powerCard.GetComponent<Card_Script>().cardActive && !gotBig && thisBoy != "Rosebush"){
                GetBig();
            }
            if(!powerCard.GetComponent<Card_Script>().cardActive && !gotSmall && thisBoy != "Rosebush"){
                GetSmall();
            }
        
            if(transform.position.x < -30f || transform.position.x > 30f){
                Destroy(gameObject);
            }
        
            if(thisBoy != "HangGlider"){
                if(state == "Retreating" || state == "Falling"){
                    transform.position = new Vector3(transform.position.x, -2.6f, transform.position.z);
                }
                if(state == "Walking" || state == "Fighting"){
                    if(powerCard.GetComponent<Card_Script>().cardActive == true && thisBoy != "Rosebush"){
                        transform.position = new Vector3(transform.position.x, -2.5f, transform.position.z);
                    }
                    else{
                        transform.position = new Vector3(transform.position.x, -3f, transform.position.z);
                    }
                    transform.position = new Vector3(transform.position.x, transform.position.y, 3.3f);
                }
            }
            if(thisBoy == "HangGlider"){
                transform.position = new Vector3(transform.position.x, transform.position.y, 3.1f);
                if(transform.position.y != 4f){
                    transform.position = new Vector3(transform.position.x, 4f, transform.position.z);
                }
            }
            
            GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
            
            //Set up states
            if(health <= 0 && fell == false){
                state = "Falling";
            }
            
            if(rangedUnit == false){			
                if(collideCount > 0 && health > 0 && electrocuting == false){
                    state = "Fighting";
                }
            }
            if(fell == true && falling == false){
                state = "Retreating";
            }
            if(collideCount == 0 && fell == false && health > 0 && shooting == false && electrocuting == false){
                state = "Walking";
            }
            
            if(rangedUnit == true && (state == "Walking" || state == "Fighting")){
                if(Time.time > nextScanTime){
                    ScanForTarget();
                    nextScanTime = Time.time + scanFrequency;
                }
            }
        
            //Falling
            if(state == "Falling" && Time.time > nextFrameTime){
                if(fell == false){
                    if(thisBoy == "Rosebush"){
                        fallAnimationSpeed = 0.04f;
                    }
                    Fall();
                }
                if(i <= 15){
                    xFrameOffset = xFrameOffsetArray[i];
                    yFrameOffset = yFrameOffsetArray[i];
                    i++;
                    if(i == 2){				
                        if(thisBoy == "Dog"){
                            GetComponent<AudioSource>().PlayOneShot(cameraScript.audioDogFall);
                        }
                    }
                    if(i == 8){
                        if(thisBoy != "Dog" && thisBoy != "Rosebush"){
                            GetComponent<AudioSource>().PlayOneShot(cameraScript.audioFall);
                        }
                    }
                    if(i == 15){
                        if(thisBoy == "Rosebush"){
                            Destroy(gameObject);
                        }
                        else{
                            fell = true;
                            falling = false;
                            i = 0;
                            Retreat();
                        }
                    }
                    transform.Translate(new Vector3(speed * fallAnimationSpeed * (-.1f), 0f, 0f));
                    nextFrameTime = Time.time + fallAnimationSpeed;
                    GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
                }
            }
        
            //Fighting
            if(state == "Fighting" && Time.time > nextFrameTime){
                if(fighting == false){
                    Fight();
                }
                if(i <= 15){
                    xFrameOffset = xFrameOffsetArray[i];
                    yFrameOffset = yFrameOffsetArray[i];
                    i++;
                    if(i == 3){
                        if(thisBoy == "Mikey"){
                            GetComponent<AudioSource>().PlayOneShot(cameraScript.audioMikeyAttack);
                        }
                        if(thisBoy == "Dog"){
                            GetComponent<AudioSource>().PlayOneShot(cameraScript.audioDogAttack);
                        }
                    }
                    if(i == fightOffset || i == secondFightOffset || i == thirdFightOffset){
                        if(rangedUnit == true){
                            newRangeObject = Instantiate(rangeObject, new Vector3(transform.position.x +1f, transform.position.y,transform.position.z), Quaternion.identity);
                            rangeObjectScript = newRangeObject.GetComponent<RangeObject_Script>();
                            rangeObjectScript.SetObject(gameObject);
                        }
                        else{
                            if(collidedWith != null){
                                if(thisBoy == "Knight" || thisBoy == "Baseball"){
                                    GetComponent<AudioSource>().PlayOneShot(cameraScript.audioStick);		
                                }
                                if(thisBoy == "Mikey"){
                                    GetComponent<AudioSource>().PlayOneShot(cameraScript.audioSlap);
                                }
                                if(collidedWith.CompareTag("Girl")){
                                    girlScript.TakeDamage(power);
                                }
                                if(collidedWith.CompareTag("Roof")){
                                    houseScript.TakeDamage(power);
                                }
                            }
                        }
                    }
                    if(i == 15){
                        i = 0;
                    }
                    GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
                    transform.Translate(new Vector3(0 , 0, 0));	
                    nextFrameTime = Time.time + fightAnimationSpeed;
                    GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
                }
            }
        
        
            //Retreating
            if(state == "Retreating" && Time.time > nextFrameTime){
                Retreat();
                if(i <= 15){
                    xFrameOffset = xFrameOffsetArray[i];
                    yFrameOffset = yFrameOffsetArray[i];
                    i++;
                    if(i == 15){
                        if(thisBoy == "Ninja"){
                            Destroy(gameObject);
                        }else{
                            i = 0;
                        }					
                    }
                    if(thisBoy == "Mikey"){
                        retreatAnimationSpeed = .06f;
                        transform.Translate(new Vector3(speed * retreatAnimationSpeed * (-2f), 0f, 0f));
                    }
                    else{
                        transform.Translate(new Vector3(speed * retreatAnimationSpeed * (-1f), 0f, 0f));
                    }
                    nextFrameTime = Time.time + retreatAnimationSpeed;
                    GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
                }
            }
            
            //Retreating
            if(state == "Electrocuting" && Time.time > nextFrameTime){
                if(i <= 15){
                    xFrameOffset = xFrameOffsetArray[i];
                    yFrameOffset = yFrameOffsetArray[i];
                    i++;
                    if(i == 8){				
                        TakeDamage(electrocutingDamage);
                    }
                    if(i >= 15){
                        electrocuting = false;
                        if(walking == false){
                            ResumeWalking();
                        }
                    }
                    nextFrameTime = Time.time + 0.01f;
                    GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
                }
            }
            
            //Walking
            if(state == "Walking" && Time.time > nextFrameTime){
                if(walking == false){
                    ResumeWalking();
                }
                if(i <= 15){
                    xFrameOffset = xFrameOffsetArray[i];
                    yFrameOffset = yFrameOffsetArray[i];
                    i++;
                    if(thisBoy == "HangGlider" && i == 13 && transform.position.x > -12f){
                        newFireCracker = Instantiate(fireCracker, new Vector3(transform.position.x + .5f, transform.position.y - 1f,transform.position.z), Quaternion.identity);
                    }
                    if(thisBoy == "Mikey" && i == 4){
                        GetComponent<AudioSource>().PlayOneShot(cameraScript.audioMikeyWalk);
                    }
                    if(i == 15){
                        i = 0;
                    }
                    if(thisBoy == "Cannon"){				
                        if(transform.position.x < -11f && firedCannon == false){
                            transform.Translate(new Vector3((5f * animationSpeed), 0f, 0f));
                        }else if(transform.position.x >= -11){
                            if(firedCannon == false){
                                FireCannon();
                                firedCannon = true;	
                            }
                            transform.Translate(new Vector3((speed * animationSpeed), 0f, 0f));				
                        }else if(firedCannon == true){
                            transform.Translate(new Vector3((-2 * animationSpeed), 0f, 0f));
                        }
                    }else{
                        transform.Translate(new Vector3(speed * animationSpeed, 0f, 0f));
                    }
                    
                    nextFrameTime = Time.time + animationSpeed;
                    GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
                }
            }
        }
    }

    void OnCollisionEnter(Collision col){
        if(thisBoy == "Cannon"){
            if(col.gameObject.CompareTag("Girl")){
                currentCollisions.Add(col.gameObject);
                collidedWith = col.gameObject;
                girlScript = collidedWith.GetComponent<Girl_Script>();
                girlHealth = girlScript.health;
                girlScript.TakeDamage(health);
                TakeDamage(girlHealth);
            }
            if(col.gameObject.CompareTag("Roof")){
                currentCollisions.Add(col.gameObject);
                reachedHouse = true;
                houseHealth = houseScript.health;
                houseScript.TakeDamage(health);				
                TakeDamage(houseHealth);
            }
        }else{
            if(col.gameObject.CompareTag("Girl")){
                currentCollisions.Add(col.gameObject);
                collideCount++;
                if(collideCount > 0){
                    collidedWith = col.gameObject;
                    girlScript = collidedWith.GetComponent<Girl_Script>();
                    girlHealth = girlScript.health;
                }else{
                    nextGirl = col.gameObject;
                }
            }
            if(col.gameObject.CompareTag("Left Border") || col.gameObject.CompareTag("Right Border")){
                Destroy(gameObject);
            }
            if(col.gameObject.CompareTag("Roof")){
                currentCollisions.Add(col.gameObject);
                collideCount++;
                reachedHouse = true;
                collidedWith = col.gameObject;
            }
        }
        //Debug.Log("Added: " + girlScript.thisGirl);
    }

    void OnCollisionExit(Collision col){
        if(col.gameObject.CompareTag("Girl") || col.gameObject.CompareTag("Roof")){
            for(var i = 0; i < currentCollisions.Count; i++){
                if(currentCollisions[i] == col.gameObject){
                    currentCollisions.Remove(col.gameObject);
                    //Debug.Log("Removed: " + girlScript.thisGirl);
                }
            }
            collideCount--;
            if(collideCount == 0){
                collidedWith = null;
            }
            else{
                collidedWith = currentCollisions[Random.Range(0, currentCollisions.Count - 1)];
                girlScript = collidedWith.GetComponent<Girl_Script>();
                //Debug.Log("New target: " + collidedWith.GetComponent<Girl_Script>().thisGirl);
            }
        }
    }

    void GetBig(){
        transform.localScale = new Vector3(bigScaleX, bigScaleY, transform.localScale.z);
        transform.position = new Vector3(transform.position.x, bigPosY, transform.position.z);
        power = bigPower;
        health = health * 2;
        if(health > 0 && unlockedBinoculars == 1){
            lifeBarScript.TimesTwo();
        }
        gotSmall = false;
        gotBig = true;
    }

    void GetSmall(){
        transform.localScale = new Vector3(startScaleX, startScaleY, transform.localScale.z);
        transform.position = new Vector3(transform.position.x, startPosY, transform.position.z);
        power = startPower;
        health = health / 2;
        if(health > 0 && unlockedBinoculars == 1){
            lifeBarScript.DivideByTwo();
        }
        gotSmall = true;
        gotBig = false;
    }

    public void Fight(){
        GetComponent<Renderer>().material.mainTexture=fightingTex;
        if(fighting == false){
            i = Random.Range(0,4);
        }
        walking = false;
        fighting = true;
    }

    void Fall(){
        if(!falling){
            walking = false;
            fighting = false;
            alive = false;
            float posY;
            float posZ = Random.Range(3.01f, 3.15f);
            GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
            GetComponent<Renderer>().material.mainTexture=fallingTex;
            if(thisBoy == "Rosebush"){
                posY = transform.position.y - 0.1f;
            }
            else{
                posY = transform.position.y + 0.5f;
            }
            transform.position = new Vector3(transform.position.x, posY, posZ);
            i = 0;
        }
        falling = true;
    }

    public void ResumeWalking(){
        i = Random.Range(0, 8);
        walking = true;
        fighting = false;
        GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
        if(thisBoy == "Cannon"){
            if(firedCannon == true){
                if(transform.position.x >= -11f){
                    GetComponent<Renderer>().material.mainTexture=cannonFightingTex;
                }if(transform.position.x < -11f){
                    GetComponent<Renderer>().material.mainTexture=cannonRollingAwayTex;
                }
            }else{
                GetComponent<Renderer>().material.mainTexture=walkingTex;
            }
        }
        else{
            GetComponent<Renderer>().material.mainTexture=walkingTex;
        }
    }

    void Retreat(){
        falling = false;
        GetComponent<Renderer>().material.mainTexture=retreatTex;
    }


    public void TakeDamage(int damage){
        if(health > 0){
            health = health - damage;
        }
    }

    public void SetBoy(string boyType){
        string thisUnit = "";
        thisBoy = boyType;
        string xmlText;
        TextAsset xmlFile;
        
        xmlFile = Resources.Load("Data/Boys") as TextAsset;
        xmlText = xmlFile.text;
        //xmlText = System.IO.File.ReadAllText(Resources.Load("Data/Boys"));
        
        TinyXmlReaderCS reader = new TinyXmlReaderCS(xmlText);
        while (reader.Read()){
            if (reader.tagName == "boytype" && reader.isOpeningTag){
                while(reader.Read("boytype")) // read as long as not encountering the closing tag for Skills
                { 
                    if (reader.isOpeningTag)
                    {
                        if(reader.tagName == "name"){
                            thisUnit = reader.content;
                        }
                        if(thisUnit == thisBoy){
                            if(reader.tagName == "health"){
                                health = int.Parse(reader.content);
                            }
                            if(reader.tagName == "power"){
                                power = int.Parse(reader.content);
                            }
                            if(reader.tagName == "speed"){
                                speed = int.Parse(reader.content);
                            }
                            if(reader.tagName == "range"){
                                range = int.Parse(reader.content);
                                if(range > 0){
                                    rangedUnit = true;
                                }
                            }
                            if(reader.tagName == "fightoffset"){
                                fightOffset = int.Parse(reader.content);
                            }
                            if(reader.tagName == "secondfightoffset"){
                                secondFightOffset = int.Parse(reader.content);
                            }
                            if(reader.tagName == "thirdfightoffset"){
                                thirdFightOffset = int.Parse(reader.content);
                            }
                            if(reader.tagName == "animSpeed"){
                                animationSpeed = float.Parse(reader.content);
                            }
                            if(reader.tagName == "fightspeed"){
                                fightAnimationSpeed = float.Parse(reader.content);
                            }
                            if(reader.tagName == "popPoints"){
                                popPoints = int.Parse(reader.content);
                            }
                            if(reader.tagName == "walkingTex"){
                                walkingTex = Resources.Load(reader.content) as Texture;
                            }
                            if(reader.tagName == "fightingTex"){
                                fightingTex = Resources.Load(reader.content) as Texture;
                            }
                            if(reader.tagName == "fallingTex"){
                                fallingTex = Resources.Load(reader.content) as Texture;
                            }
                            if(reader.tagName == "retreatTex"){
                                retreatTex = Resources.Load(reader.content) as Texture;
                            }
                        }
                    }
                }
            }
        }	
        ResumeWalking();
    }

    void FireCannon(){
        if(firedCannon == false){
            transform.position = new Vector3(-10.5f, transform.position.y, transform.position.z);
            GetComponent<Renderer>().material.mainTexture = cannonFightingTex;
            newBoy = Instantiate(boy, new Vector3(-11.1f,-2.6f, 3.1f), Quaternion.identity);
            GetComponent<AudioSource>().PlayOneShot(cameraScript.audioCannon);
            boyScript = newBoy.GetComponent<Boy_Script>();
            boyScript.SetBoy("Cannon");
            boyScript.firedCannon = true;
            boyScript.RollCannonAway();
            firedCannon = true;
        }
    }

    public void Electrocute(int damage){
        fighting = false;
        walking = false;
        GetComponent<AudioSource>().PlayOneShot(cameraScript.audioElectrocute);
        transform.position = new Vector3(transform.position.x - 0.5f, transform.position.y, transform.position.z);
        i = 0;
        electrocuting = true;
        electrocutingDamage = damage;
        state = "Electrocuting";
        if(thisBoy != "Rosebush"){
            if(thisBoy == "Dog"){
                GetComponent<Renderer>().material.mainTexture=dogSkeletonTex;
            }
            else{
                GetComponent<Renderer>().material.mainTexture=skeletonTex;
            }
        }
    }

    void RollCannonAway(){
        state = "Retreating";	
        GetComponent<Renderer>().material.mainTexture=cannonRollingAwayTex;
    }

    void ScanForTarget() {
        newScanner = Instantiate(scanner, new Vector3(transform.position.x +2f, transform.position.y,transform.position.z), Quaternion.identity);
        scannerScript = newScanner.GetComponent<Scanner_Script>();
        scannerScript.SetReferrer(gameObject, range);
    }

    void SpawnLifeBar(){
        if(thisBoy != "Cannon" || firedCannon == false){
            newLifeBar = Instantiate(lifeBar, new Vector3(transform.position.x, transform.position.y + 2f,transform.position.z - .1f), Quaternion.identity);
            lifeBarScript = newLifeBar.GetComponent<LifeBar_Script>();
            lifeBarScript.SetParent(gameObject);
        }
    }
}

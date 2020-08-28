using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Girl_Script : MonoBehaviour
{
    public int health = 10;
    public int speed = 4;
    float frameTime;
    float animationSpeed = .08f;
    float fightAnimationSpeed = .08f;
    float retreatAnimationSpeed = .1f;
    float nextFrame;
    float nextFrameTime;
    float yFrameOffset;
    float xFrameOffset;
    bool falling;
    bool fell;
    bool fighting;
    bool walking;
    bool flying;
    bool lowering;
    string xmlText;
    int tokenRandomizer;
    public GameObject token;
    bool generatedToken = false;
    Texture walkingTex;
    Texture fallingTex;
    Texture retreatTex;
    Texture fightingTex;
    Texture flyingTex;
    GameObject collidedWith;
    GameObject nextBoy;
    Boy_Script boyScript;
    int boyHealth;
    int collideCount = 0;
    public string state = "Spawning";
    int fightOffset = 13;
    int secondFightOffset = 99;
    int thirdFightOffset = 99;
    public int power;
    public bool shooting;
    int range;
    int points = 10;
    int money;
    GameObject house;
    Roof_Script houseScript;
    Camera mainCamera;
    Camera_ScriptCS cameraScript;
    bool pointsAdded;
    int unlockedBinoculars;
    int startHealth;
    public GameObject girl;
    GameObject newGirl;
    Girl_Script girlScript;
    string girlType;
    public string thisGirl;
    GameObject fort;
    Fort_ScriptCS fortScript;
    float[] xFrameOffsetArray = new float[]{0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f};
    float[] yFrameOffsetArray = new float[]{0.75f,0.75f,0.75f,0.75f,0.5f,0.5f,0.5f,0.5f,0.25f,0.25f,0.25f,0.25f,0.0f,0.0f,0.0f,0.0f};
    int i;
    bool rangedUnit = false;
    //ranged units
    public GameObject scanner;
    GameObject newScanner;
    Scanner_Script scannerScript;
    float scanFrequency = 0.75f;
    float nextScanTime;
    public GameObject rangeObject;
    GameObject newRangeObject;
    RangeObject_Script rangeObjectScript;
    GameObject newScoreText;
    public GameObject scoreText;
    ScoreText_Script scoreTextScript;
    bool reachedFort;
    GameObject newLifeBar;
    public GameObject lifeBar;
    LifeBar_Script lifeBarScript;
    bool slowedDown;
    bool spedUp = true;
    int startSpeed;
    int slowedSpeed;
    string xmlString;
    Vector3 colliderSize;
    List<GameObject> currentCollisions = new List<GameObject>();
    GameObject slowCard;
    public bool launchedViking = false;
    // Start is called before the first frame update
    void Start()
    {
        slowCard = GameObject.Find("SlowCard");
        startSpeed = speed;
        slowedSpeed = speed/2;
        StartCoroutine(SetUpGameObjects());
        unlockedBinoculars = PlayerPrefs.GetInt("unlockedBinoculars");
        
        if(thisGirl != "Catapult"){
            newScoreText = Instantiate(scoreText, new Vector3(40f, 10f, 0f), Quaternion.identity);
            newScoreText.transform.parent = gameObject.transform;
            scoreTextScript = newScoreText.GetComponent<ScoreText_Script>();
        }
        if(thisGirl == "" || thisGirl == null){
            SetGirl("Elmyra", xmlString);
        }
        if(unlockedBinoculars == 1){
            SpawnLifeBar();
        }
        colliderSize = GetComponent<BoxCollider>().size;
        GetComponent<BoxCollider>().size = new Vector3(colliderSize.x + Random.Range(-0.1f, 0.1f), colliderSize.y, colliderSize.z);
    }
    IEnumerator SetUpGameObjects(){
        mainCamera = Camera.main;
        cameraScript = mainCamera.GetComponent<Camera_ScriptCS>();
        house = GameObject.FindGameObjectWithTag("Roof");
        houseScript = house.GetComponent<Roof_Script>();
        fort = GameObject.FindGameObjectWithTag("Fort");
        fortScript = fort.GetComponent<Fort_ScriptCS>();
        yield return null;
    }

    // Update is called once per frame
    void Update()
    {
        if(thisGirl == "Viking"){
            //Debug.Log(state);
        }
        if(fortScript.health > 0 && houseScript.health > 0){
            if(slowCard.GetComponent<Card_Script>().cardActive && !slowedDown){
                SlowDown();
            }
            if(!slowCard.GetComponent<Card_Script>().cardActive && !spedUp){
                SpeedBackUp();
            }
        
            if(transform.position.x >= 27){
                Destroy(gameObject);
            }
            yFrameOffset = GetComponent<Renderer>().material.mainTextureOffset.y;
            xFrameOffset = GetComponent<Renderer>().material.mainTextureOffset.x;
            
            //Set up states
            if(health <= 0 && !fell && state != "Spawning"){
                state = "Falling";
            }
            if(rangedUnit && (state == "Walking" || state == "Fighting")){
                if(Time.time > nextScanTime){
                    ScanForTarget();
                    nextScanTime = Time.time + scanFrequency;
                }
            }
            if(!rangedUnit){
                if(collideCount > 0 && health > 0){
                    state = "Fighting";
                }
            }
            if(fell == true && !falling){
                state = "Retreating";
            }
            if(collideCount == 0 && !falling && !fell && health > 0 && state != "Flying" && state != "CatapultFiring" && !shooting && state != "Spawning"){
                state = "Walking";
            }
            
            if(health > startHealth){
                health = startHealth;
            }
            
            //Falling
            if(state == "Falling" && Time.time > nextFrameTime){
                if(fell == false ){
                    Fall();
                }
                if(i <= 15){
                    xFrameOffset = xFrameOffsetArray[i];
                    yFrameOffset = yFrameOffsetArray[i];
                    i++;
                    if(i == 15){
                        fell = true;
                        falling = false;
                        i = 0;
                        Retreat();
                    }
                    transform.Translate(new Vector3(0, 0, 0));
                    nextFrameTime = Time.time + retreatAnimationSpeed;
                    GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
                }
            }
            
            //Fighting
            if(state == "Fighting" && Time.time > nextFrameTime){
                if(fighting == false){
                    Fight();
                }		
                if(thisGirl == "Ellie"){
                     transform.position = new Vector3(transform.position.x, -1.9f, transform.position.z);
                }else{
                     transform.position = new Vector3(transform.position.x, -3f, transform.position.z);
                }
                
                if(i <= 15){
                    xFrameOffset = xFrameOffsetArray[i];
                    yFrameOffset = yFrameOffsetArray[i];
                    i++;
                    if(thisGirl == "DeeDee"){
                        if(i == 2){
                            GetComponent<AudioSource>().PlayOneShot(cameraScript.audioLick);
                        }
                    }
                    if(i == 2){
                        if(thisGirl == "Witch"){
                            GetComponent<AudioSource>().PlayOneShot(cameraScript.audioWitchCackle);
                        }
                        if(thisGirl == "Bertha"){
                            GetComponent<AudioSource>().PlayOneShot(cameraScript.audioBerthaFighting);
                        }
                    }
                    if(i == fightOffset || i == secondFightOffset || i == thirdFightOffset){
                        if(rangedUnit == true){
                            if(thisGirl == "Witch"){
                                newRangeObject = Instantiate(rangeObject, new Vector3(transform.position.x - 3.2f, (transform.position.y + .3f),transform.position.z), Quaternion.identity);
                                rangeObjectScript = newRangeObject.GetComponent<RangeObject_Script>();
                                rangeObjectScript.SetObject(gameObject);
                            }else if(thisGirl == "Ellie"){
                                newRangeObject = Instantiate(rangeObject, new Vector3(transform.position.x - 4.0f, (transform.position.y - 1.3f),transform.position.z), Quaternion.identity);
                                rangeObjectScript = newRangeObject.GetComponent<RangeObject_Script>();
                                rangeObjectScript.SetObject(gameObject);
                            }else{
                                newRangeObject = Instantiate(rangeObject, new Vector3(transform.position.x - 1f, transform.position.y,transform.position.z), Quaternion.identity);
                                rangeObjectScript = newRangeObject.GetComponent<RangeObject_Script>();
                                rangeObjectScript.SetObject(gameObject);
                                if(thisGirl == "Trooper"){
                                    GetComponent<AudioSource>().PlayOneShot(cameraScript.audioPaintball);
                                }						
                            }
                        }else{
                            if(thisGirl == "Nerd" || thisGirl == "DeeDee"){
                                GetComponent<AudioSource>().PlayOneShot(cameraScript.audioStick);
                            }
                            if(thisGirl == "Bertha"){
                                GetComponent<AudioSource>().PlayOneShot(cameraScript.audioSlap);
                            }
                            if(collidedWith != null){						
                                    if(collidedWith.CompareTag("Boy")){
                                    boyScript.TakeDamage(power);
                                }
                                if(collidedWith.CompareTag("Fort")){
                                    fortScript.TakeDamage(power);
                                }
                            }
                        }
                    }
                    if(i == 15){
                        i = 0;
                    }
                    GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
                    transform.Translate(new Vector3(0f , 0f, 0f));	
                    nextFrameTime = Time.time + fightAnimationSpeed;
                    GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
                }
            }
            
            //Retreating
            if(state == "Retreating" && Time.time > nextFrameTime){
                if(thisGirl == "Ellie"){
                    transform.position = new Vector3(transform.position.x, -1.5f, transform.position.z);
                }else if(thisGirl == "Catapult"){
                    transform.position = new Vector3(transform.position.x, -0.9f, transform.position.z);
                }else{
                    transform.position = new Vector3(transform.position.x, -2.6f, transform.position.z);
                }
                if(i <= 15){
                    xFrameOffset = xFrameOffsetArray[i];
                    yFrameOffset = yFrameOffsetArray[i];
                    i++;
                    if(i == 15){
                        i = 0;
                    }
                    if(thisGirl == "Witch"){
                        transform.Translate(new Vector3(15 * Time.deltaTime, 0f, 0f));
                    }
                    else{
                        transform.Translate(new Vector3(speed * Time.deltaTime, 0f, 0f));
                    }
                    nextFrameTime = Time.time + retreatAnimationSpeed;
                    GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
                }
            }
            
            //Walking
            if(state == "Walking" && Time.time > nextFrameTime){
                if(walking == false){
                    ResumeWalking();
                }
                if(thisGirl == "Ellie"){
                    transform.position = new Vector3(transform.position.x, -1.9f, transform.position.z);
                }else if(thisGirl == "Catapult"){
                    transform.position = new Vector3(transform.position.x, -1.3f, transform.position.z);
                }
                
                else{
                    transform.position = new Vector3(transform.position.x, -3f, transform.position.z);
                }
                
                    transform.position = new Vector3(transform.position.x, transform.position.y, 3.3f);
                
                    if(thisGirl == "Catapult"){					
                        if(transform.position.x > 20f){
                            transform.Translate(new Vector3(speed * Time.deltaTime * (-1f), 0f, 0f));
                        }else if(transform.position.x <= 20f){
                            FireCatapult();
                        }
                    }
                
                if(i <= 15){
                    xFrameOffset = xFrameOffsetArray[i];
                    yFrameOffset = yFrameOffsetArray[i];
                    i++;
                    if(i == 15){
                        i = 0;
                    }
                    transform.Translate(new Vector3(speed * Time.deltaTime * (-1f), 0f, 0f));
                    nextFrameTime = Time.time + animationSpeed;
                    GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
                }
            }
            //Catapult Firing
            if(state == "CatapultFiring" && Time.time > nextFrameTime){
                transform.position = new Vector3(transform.position.x, -1.9f, 3.3f);
                if(i <= 15){
                    xFrameOffset = xFrameOffsetArray[i];
                    yFrameOffset = yFrameOffsetArray[i];
                    i++;
                    if(i == 15){
                        LaunchViking();
                        i = 0;
                    }
                    nextFrameTime = Time.time + animationSpeed;
                    GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
                }
            }
            //Viking Flying
            if(state == "Flying" && Time.time > nextFrameTime){
                if(i <= 15){
                    xFrameOffset = xFrameOffsetArray[i];
                    yFrameOffset = yFrameOffsetArray[i];
                    i++;
                    if(i == 15){
                        i = 0;
                    }
                    if(thisGirl == "Trooper"){
                        if(transform.position.y >= -3.0f){
                            lowering = true;
                        }else{
                            ResumeWalking();
                        }
                        if(transform.position.y > 1.0f && lowering == true){
                            transform.position = new Vector3(transform.position.x - .4f, transform.position.y - .3f, 3.3f);
                        }
                        if(transform.position.y <= 1.0f && transform.position.y > -3.0f && lowering == true){
                            transform.position = new Vector3(transform.position.x - .4f, transform.position.y - .6f, transform.position.z);
                        }
                    }
                    if(transform.position.y <= -3.0f && launchedViking){
                        LandViking();
                    }
                    nextFrameTime = Time.time + 0.1f;
                    GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
                }
            }
        }
    }
    void OnTriggerEnter(Collider col){
        if(col.gameObject.CompareTag("Explosion")){
            TakeDamage(100);
        }
    }

    void OnCollisionEnter(Collision col){
        if(col.gameObject.CompareTag("Boy")){
            currentCollisions.Add(col.gameObject);
            collideCount++;
            if(collideCount > 0){
                collidedWith = col.gameObject;
                boyScript = collidedWith.GetComponent<Boy_Script>();
                boyHealth = boyScript.health;
            }else{
                nextBoy = col.gameObject;
            }
        }
        if(col.gameObject.CompareTag("Left Border") || col.gameObject.CompareTag("Right Border")){
            Destroy(gameObject);
        }
        if(col.gameObject.CompareTag("Fort")){
            currentCollisions.Add(col.gameObject);
            reachedFort = true;
            collideCount++;
            collidedWith = col.gameObject;
        }
    }

    void OnCollisionExit(Collision col){
        if(col.gameObject.CompareTag("Boy") || col.gameObject.CompareTag("Fort")){
            for(var i = 0; i < currentCollisions.Count; i++){
                if(currentCollisions[i] == col.gameObject){
                    currentCollisions.Remove(col.gameObject);
                }
            }
            //transform.position.x += .01;
            collideCount--;
            if(collideCount == 0){
                collidedWith = null;
            }
            else{
                collidedWith = currentCollisions[Random.Range(0, currentCollisions.Count - 1)];
                boyScript = collidedWith.GetComponent<Boy_Script>();
            }
        }
    }

    void SlowDown(){
        speed = slowedSpeed;
        animationSpeed *= 2;
        fightAnimationSpeed *= 2;
        slowedDown = true;
        spedUp = false;
    }

    void SpeedBackUp(){
        speed = startSpeed;
        animationSpeed /= 2;
        fightAnimationSpeed /= 2;
        spedUp = true;
        slowedDown = false;
    }

    void LaunchViking(){
        Debug.Log("Viking launching.");
        health = 0;
        newGirl = Instantiate(girl, new Vector3(18.8f, 1.0f, 3.3f), Quaternion.identity);
        girlScript = newGirl.GetComponent<Girl_Script>();
        girlScript.SetGirl("Viking", xmlString);
        //girlScript.
        newGirl.transform.localScale = new Vector3(newGirl.transform.localScale.x - 3.7f, newGirl.transform.localScale.y - 3.7f, .001f);
        girlScript.GetComponent<Rigidbody>().velocity = new Vector3(-7f, 10f, 0f);
        girlScript.GetComponent<Rigidbody>().useGravity = true;
        girlScript.launchedViking = true;
        Retreat();
    }

    void FireCatapult(){
        walking = false;
        state = "CatapultFiring";
        transform.position = new Vector3(20.5f, transform.position.y, transform.position.z);
        GetComponent<Renderer>().material.mainTexture=fightingTex;
    }

    public void Fight(){
        transform.position = new Vector3(transform.position.x, transform.position.y, 3.3f);
        GetComponent<Renderer>().material.mainTexture=fightingTex;
        if(fighting == false){
            i = 0;
        }
        walking = false;
        fighting = true;
    }

    void Fall(){
        GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
        if(thisGirl != "Catapult" && !pointsAdded && health <= 0){
            cameraScript.AddPointsAndMoney(points);
            scoreTextScript.Deploy(transform.position, points.ToString());
            pointsAdded = true;
        }	
        fighting = false;
        GetComponent<Renderer>().material.mainTexture=fallingTex;
        transform.position = new Vector3(transform.position.x, transform.position.y, Random.Range(3.01f, 3.15f));
        if(!falling){
            if(thisGirl == "Bertha"){
                GetComponent<AudioSource>().PlayOneShot(cameraScript.audioBerthaFall);
            }else if(thisGirl == "Ellie"){
                GetComponent<AudioSource>().PlayOneShot(cameraScript.audioEllieFall);
            }else if(thisGirl != "Catapult"){
                GetComponent<AudioSource>().PlayOneShot(cameraScript.audioGirlFall);
            }
            i = 0;

            if(!generatedToken){
                tokenRandomizer = Random.Range(0, 30);
                if(tokenRandomizer == 1 && thisGirl != "Catapult"){
                    GenerateToken();
                    generatedToken = true;
                }
            }
        }
        falling = true;
    }

    void GenerateToken(){
        Instantiate(token, new Vector3(transform.position.x, transform.position.y + 1f, 3.5f), Quaternion.identity);
    }

    public void ResumeWalking(){
        if(thisGirl == "Viking"){
            Debug.Log("Viking walking.");
        }
        GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
        transform.position = new Vector3(transform.position.x, transform.position.y, 3.3f);
        if(unlockedBinoculars == 1){
            lifeBarScript.transform.position = new Vector3(lifeBarScript.transform.position.x, lifeBarScript.transform.position.y, 3.2f);
        }
        i = Random.Range(0, 8);
        fighting = false;
        flying = false;
        walking = true;
        state = "Walking";
        GetComponent<Renderer>().material.mainTexture=walkingTex;
    }

    void Retreat(){
        if(thisGirl == "Bertha"){
            GetComponent<AudioSource>().PlayOneShot(cameraScript.audioBerthaCrying);
        }
        transform.position = new Vector3(transform.position.x, transform.position.y, Random.Range(3.01f, 3.15f));
        walking = false;
        state = "Retreating";
        falling = false;
        GetComponent<Renderer>().material.mainTexture=retreatTex;
    }

    public void TakeDamage(int damage){
        if(health > 0){
            health -= damage;
        }
    }

    void ScanForTarget() {
        newScanner = Instantiate(scanner, new Vector3(transform.position.x -2f, transform.position.y,transform.position.z), Quaternion.identity);
        scannerScript = newScanner.GetComponent<Scanner_Script>();
        scannerScript.SetReferrer(gameObject, range);
    }

    void Fly(){
        Debug.Log("Fly: " + thisGirl);
        state = "Flying";
        float randTrooperStart = Random.Range(8.0f, 12.0f);
        flying = true;
        if(thisGirl == "Viking"){
            transform.position = new Vector3(transform.position.x, 1f, transform.position.z);
        }
        if(thisGirl == "Trooper"){
            transform.position = new Vector3(transform.position.x, randTrooperStart, transform.position.z);
        }
        i = 0;
        transform.position = new Vector3(transform.position.x, transform.position.y, 3.4f);
        GetComponent<Renderer>().material.mainTexture = flyingTex;
    }

    void LandViking(){
        Debug.Log("Viking landing.");
        lowering = false;
        if(thisGirl == "Viking"){
            fightingTex  = Resources.Load("images/spritesheets/catapult/VikingAttack") as Texture;
            fallingTex  = Resources.Load("images/spritesheets/catapult/VikingFalling") as Texture;
            retreatTex  = Resources.Load("images/spritesheets/catapult/VikingRetreat") as Texture;
            GetComponent<Rigidbody>().velocity = new Vector3(0, 0, 0);
            GetComponent<Rigidbody>().useGravity = false;
        }
        ResumeWalking();
    }

    public void SetGirl(string girlType, string xmlText){
        mainCamera = Camera.main;
        cameraScript = mainCamera.GetComponent<Camera_ScriptCS>();
        thisGirl = girlType;
        xmlString = xmlText;
        TinyXmlReaderCS xmlReader = new TinyXmlReaderCS(xmlText);
        StartCoroutine(SetGirlXML(xmlReader));
        if(thisGirl == "Viking"){
            walkingTex  = Resources.Load("images/spritesheets/catapult/VikingWalking") as Texture;
            fightingTex  = Resources.Load("images/spritesheets/catapult/VikingAttack") as Texture;
            fallingTex  = Resources.Load("images/spritesheets/catapult/VikingFalling") as Texture;
            retreatTex  = Resources.Load("images/spritesheets/catapult/VikingRetreat") as Texture;
            flyingTex  = Resources.Load("images/spritesheets/catapult/VikingFlying") as Texture;
            Fly();
        }
    }

    public void SetGirlImages(Texture walkingImage, Texture fightingImage, Texture fallingImage, Texture retreatImage, Texture flyingImage){
        walkingTex = walkingImage;
        fightingTex = fightingImage;
        fallingTex = fallingImage;
        retreatTex = retreatImage;
        flyingTex = flyingImage;
        StartWalking();
    }

    IEnumerator SetGirlXML(TinyXmlReaderCS reader){
        string thisUnit = "";
        while (reader.Read())
        {
            if (reader.tagName == "girltype" && reader.isOpeningTag)
            {
                while(reader.Read("girltype")) // read as long as not encountering the closing tag for Skills
                { 
                    if (reader.isOpeningTag)
                    {
                        if(reader.tagName == "name"){
                            thisUnit = reader.content;
                        }
                        if(thisUnit == thisGirl){
                            if(reader.tagName == "health"){
                                startHealth = int.Parse(reader.content);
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
                            if(reader.tagName == "animspeed"){
                                animationSpeed = float.Parse(reader.content);
                            }
                            if(reader.tagName == "fightspeed"){
                                fightAnimationSpeed = float.Parse(reader.content);
                            }				
                            if(reader.tagName == "points"){
                                points = int.Parse(reader.content);
                            }
                        }
                    }
                }
            }
        }
        yield return null;
    }

    void StartWalking(){
        if(thisGirl == "Ellie"){
            transform.localScale = new Vector3(transform.localScale.x + 2.8f, transform.localScale.y + 2.8f, transform.localScale.z);
        }
        else if(thisGirl == "Catapult"){
            transform.localScale = new Vector3(transform.localScale.x + 3.8f, transform.localScale.y + 3.8f, transform.localScale.z);
        }
        if(thisGirl == "Viking" || thisGirl == "Trooper"){
            Fly();
        }else{
            ResumeWalking();
        }
    }

    void SpawnLifeBar(){
        newLifeBar = Instantiate(lifeBar, new Vector3(transform.position.x, transform.position.y + 2f,transform.position.z - .1f), Quaternion.identity);
        lifeBarScript = newLifeBar.GetComponent<LifeBar_Script>();
        lifeBarScript.SetParent(gameObject);
    }

    public void Couchify(){
        Vector3 startPosition = transform.position;
        transform.position = new Vector3(transform.position.x, transform.position.y, 3.2f);
        GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
        health = 0;
    }
}

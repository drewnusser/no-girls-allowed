using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RangeObject_Script : MonoBehaviour
{
    Texture myTexture;
    string unitType;
    string structureUnit;
    Boy_Script boyScript;
    Girl_Script girlScript;
    Boy_Script colBoyScript;
    Girl_Script colGirlScript;
    Fort_ScriptCS colFortScript;
    Roof_Script colHouseScript;
    bool growing = true;
    bool shrinking;
    Camera mainCamera;
    Camera_ScriptCS cameraScript;
    float xFrameOffset;
    float yFrameOffset;
    float animationSpeed = 0.05f;
    float nextFrameTime;
    bool rising = true;
    bool lowering;
    bool dissolving;
    float spawnTime;
    Color myColor;
    float[] xFrameOffsetArray = new float[]{0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f};
    float[] yFrameOffsetArray = new float[]{0.75f,0.75f,0.75f,0.75f,0.5f,0.5f,0.5f,0.5f,0.25f,0.25f,0.25f,0.25f,0.0f,0.0f,0.0f,0.0f};
    int i = 0;
    int power;

    // Start is called before the first frame update
    void Start()
    {
        mainCamera = Camera.main;
        cameraScript = mainCamera.GetComponent<Camera_ScriptCS>();
        IgnoreCollisions("Scanner");
        IgnoreCollisions("RangeObject");
        IgnoreCollisions(gameObject.tag);
        spawnTime = Time.time;
        myColor = GetComponent<Renderer>().material.color;
        
    }

    // Update is called once per frame
    void Update()
    {
        if(!cameraScript.isPaused){
            yFrameOffset = GetComponent<Renderer>().material.mainTextureOffset.y;
            xFrameOffset = GetComponent<Renderer>().material.mainTextureOffset.x;
            if(unitType == "Girl"){
                if(girlScript.thisGirl == "Witch" && Time.time >= nextFrameTime){
                    if(i <= 15){
                        xFrameOffset = xFrameOffsetArray[i];
                        yFrameOffset = yFrameOffsetArray[i];
                        i++;
                        if(i == 15){
                            i = 0;
                            Destroy(gameObject);
                        }
                        nextFrameTime = Time.time + animationSpeed;
                        GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
                    }
                }
                if(girlScript.thisGirl == "Ellie" && Time.time >= nextFrameTime){
                    if(i <= 15){
                        xFrameOffset = xFrameOffsetArray[i];
                        yFrameOffset = yFrameOffsetArray[i];
                        i++;
                        if(i == 15){
                            i = 0;
                            Destroy(gameObject);
                        }
                        nextFrameTime = Time.time + animationSpeed;
                        GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
                    }
                }
                if(girlScript.thisGirl == "Princess"){
                    if(transform.position.y < -2.5f && rising == true){
                        transform.position = new Vector3(transform.position.x, transform.position.y + 0.01f, transform.position.z);
                    }else if(transform.position.y > -3.5f && lowering == true){
                        transform.position = new Vector3(transform.position.x, transform.position.y - 0.01f, transform.position.z);
                    }else if(transform.position.y >= -2.5f){
                        rising = false;
                        lowering = true;
                    }else if(transform.position.y <= -3.5f){
                        rising = true;
                        lowering = false;
                    }
                }
                    
                if(girlScript.thisGirl == "Fairy"){
                    if(transform.localScale.x < 2.001f && growing == true){
                        transform.localScale = new Vector2(transform.localScale.x + .0005f, transform.localScale.y + .0005f);
                    }else if(transform.localScale.x > 0.05f && shrinking == true){
                        transform.localScale = new Vector2(transform.localScale.x - .0005f, transform.localScale.y - .0005f);
                    }else if(transform.localScale.x >= 2.001f){
                        growing = false;
                        shrinking = true;
                    }else if(transform.localScale.x <= 1.990f){
                        growing = true;
                        shrinking = false;
                    }
                    if(Time.time - spawnTime > 0.2f && !dissolving){
                        dissolving = true;
                    }
                    if(dissolving){				
                        if(myColor.a > 0.01f){
                            myColor.a -= .007f;
                            GetComponent<Renderer>().material.color = myColor;
                            transform.localScale = new Vector2(transform.localScale.x + .01f, transform.localScale.y + .01f);
                        }
                        else{
                            Destroy(gameObject);
                        }
                    }
                }	
            }
        }
    }
    void OnCollisionEnter(Collision col){
        if(col.gameObject.CompareTag("Boy")){
            colBoyScript = col.gameObject.GetComponent<Boy_Script>();
            if(girlScript.thisGirl == "Ellie"){
                colBoyScript.TakeDamage(power);
            }else if(girlScript.thisGirl == "Witch"){
                colBoyScript.Electrocute(power);
            }else{
                colBoyScript.TakeDamage(power);		
                Destroy(gameObject);		
            }
        }
        if(col.gameObject.CompareTag("Girl")){
            colGirlScript = col.gameObject.GetComponent<Girl_Script>();
            colGirlScript.TakeDamage(power);
            Destroy(gameObject);
        }
        if(col.gameObject.CompareTag("Bottom Border")){
            Destroy(gameObject);
        }
        if(col.gameObject.CompareTag("Fort")){
            colFortScript = col.gameObject.GetComponent<Fort_ScriptCS>();
            if(girlScript.thisGirl == "Ellie"){
                colFortScript.TakeDamage(power);
            }else if(girlScript.thisGirl == "Witch"){
                colFortScript.TakeDamage(power);
            }else{
                colFortScript.TakeDamage(power);		
                Destroy(gameObject);		
            }
        }
        if(col.gameObject.CompareTag("Roof")){
            colHouseScript = col.gameObject.GetComponent<Roof_Script>();
            colHouseScript.TakeDamage(power);
            Destroy(gameObject);
        }	
    }

    void IgnoreCollisions(string tag) { 
        var objects = GameObject.FindGameObjectsWithTag(tag); 
        foreach (GameObject o in objects) { 
            if (o.GetComponent<Collider>() && o != gameObject)
            Physics.IgnoreCollision(GetComponent<Collider>(), o.GetComponent<Collider>()); 
        } 
    }

    public void SetObject(GameObject unit){
        unitType = unit.tag;
        if(unit.CompareTag("Boy")){
            transform.localScale = new Vector3(transform.localScale.x - 1.3f, transform.localScale.y - 1.3f, transform.localScale.z);
            IgnoreCollisions("Fort");
            structureUnit = "Roof";
            boyScript = unit.GetComponent<Boy_Script>();
            power = boyScript.power;
            if(boyScript.thisBoy == "Ninja"){
                myTexture = Resources.Load("images/spritesheets/rangedobjects/Star") as Texture;
                GetComponent<Rigidbody>().AddTorque (0f, 0f, 100f);
                GetComponent<Rigidbody>().linearVelocity = new Vector3(14f, 1f, 0f);
            }
            if(boyScript.thisBoy == "Cowboy"){
                myTexture = Resources.Load("images/spritesheets/rangedobjects/Dart") as Texture;
                GetComponent<Rigidbody>().linearVelocity = new Vector3(18f, 1f, 0f);
            }	
        }
        if(unit.CompareTag("Girl")){
            IgnoreCollisions("Roof");
            structureUnit = "Fort";
            girlScript = unit.GetComponent<Girl_Script>();
            power = girlScript.power;
            if(girlScript.thisGirl == "Princess"){
                transform.localScale = new Vector3(transform.localScale.x * .5f, transform.localScale.y, transform.localScale.z);
                transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y * .5f, transform.localScale.z);
                myTexture = Resources.Load("images/spritesheets/Princess/Lips") as Texture;
                GetComponent<Rigidbody>().linearVelocity = new Vector3(-4f,0,0);
                GetComponent<Rigidbody>().useGravity = false;
            }
            if(girlScript.thisGirl == "Fairy"){
                myTexture = Resources.Load("images/spritesheets/Fairy/PoofBall") as Texture;
                GetComponent<Rigidbody>().AddTorque (0.0f, 0f, 100f);
                GetComponent<Rigidbody>().linearVelocity = new Vector3(-6f,0,0);
                GetComponent<Rigidbody>().useGravity = false;
            }
            if(girlScript.thisGirl == "Trooper"){
                myTexture = Resources.Load("images/spritesheets/weapons/Paintball") as Texture;
                transform.localScale = new Vector3(transform.localScale.x - 1.6f, transform.localScale.y - 1.6f, transform.localScale.z);
                GetComponent<Rigidbody>().linearVelocity = new Vector3(-23.5f,.5f,0);
                GetComponent<Rigidbody>().useGravity = true;
            }
            if(girlScript.thisGirl == "Witch"){
                myTexture = Resources.Load("images/spritesheets/witch/Lightning") as Texture;
                GetComponent<Rigidbody>().linearVelocity = new Vector3(0,0,0);
                GetComponent<Rigidbody>().useGravity = false;
                GetComponent<Renderer>().material.mainTextureScale = new Vector2(.25f, .25f);
                transform.localScale = new Vector3(transform.localScale.x + 3f, transform.localScale.y, transform.localScale.z);
            }
            if(girlScript.thisGirl == "Ellie"){
                myTexture = Resources.Load("images/spritesheets/ellie/WaterSpray") as Texture;
                GetComponent<Rigidbody>().linearVelocity = new Vector3(0,0,0);
                GetComponent<Rigidbody>().useGravity = false;
                GetComponent<Renderer>().material.mainTextureScale = new Vector2(.25f, .25f);
                transform.localScale = new Vector3(transform.localScale.x + 2f, transform.localScale.y + 1f, transform.localScale.z);
                
                
            }
        }
        GetComponent<Renderer>().material.mainTexture = myTexture;
        IgnoreCollisions(unit.tag);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HouseBG_Script : MonoBehaviour
{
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
    Roof_Script roofScript;
    int currentLevel;
    // Start is called before the first frame update
    void Start()
    {
        roofScript = GameObject.FindGameObjectWithTag("Roof").GetComponent<Roof_Script>();
        currentLevel = PlayerPrefs.GetInt("currentlevel");        
    }

    // Update is called once per frame
    void Update()
    {
        //hide when fort is halved or dead
        if(halving == true && Time.time > nextFrameTime){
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

        if(halved == true && dying == false && roofScript.health > 0){
            if(i != 15){
                i = 15;
            }
        }
        
        //Dying
        if(dying == true && Time.time > nextFrameTime){
            if(i <= 15){
                deadSet = true;
                xFrameOffset = xFrameOffsetArray[i];
                yFrameOffset = yFrameOffsetArray[i];
                i++;
                if(i == 15){			
                    dead = true;
                    dying = false;
                    GetComponent<Renderer>().enabled = false;
                    i = 0;
                }
                transform.Translate(new Vector3(0f, -3 * Time.deltaTime, 0f));
                nextFrameTime = Time.time + animationSpeed;
                GetComponent<Renderer>().material.mainTextureOffset = new Vector2(xFrameOffset, yFrameOffset);
            }
        }
    }
    public void Die(){
        if(deadSet == false){
            i = 0;
        }
        dying = true;
    }

    public void Halve(){
        halving = true;
    }
}

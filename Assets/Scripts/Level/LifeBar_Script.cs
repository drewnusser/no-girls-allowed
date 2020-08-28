using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeBar_Script : MonoBehaviour
{
    int startHealth;
    float healthPercentage;
    Boy_Script boyScript;
    Girl_Script girlScript;
    Roof_Script roofScript;
    Transform childLifebar;
    Transform anchor;
    float lifebarWidth;
    public Texture greenTex;
    public Texture yellowTex;
    public Texture redTex;
    bool setYellow;
    bool setRed;
    GameObject parentUnit;
    // Start is called before the first frame update
    void Start()
    {
        anchor = transform.GetChild(0);
        childLifebar = transform.GetChild(1);        
    }

    // Update is called once per frame
    void Update()
    {
        if(parentUnit != null){
            transform.position = new Vector2(parentUnit.transform.position.x, transform.position.y);
                
            if(parentUnit.CompareTag("Boy")){
                transform.position = new Vector3(transform.position.x, parentUnit.transform.position.y + 2f, 2.2f);
                childLifebar.localScale = new Vector2((float.Parse(boyScript.health.ToString()) / float.Parse(startHealth.ToString()) * .98f), childLifebar.localScale.y);
                childLifebar.localPosition = new Vector3((anchor.localPosition.x - (childLifebar.localScale.x/2)) * .98f - .01f, childLifebar.localPosition.y, 2.3f);
                if(boyScript.health < (.67f*startHealth) && boyScript.health >= (.33*startHealth) && setYellow == false){
                    setYellow = true;
                    childLifebar.GetComponent<Renderer>().material.mainTexture = yellowTex;
                }
                if(boyScript.health < (.33f*startHealth) && boyScript.health >= 1 && setRed == false){
                    setRed = true;
                    childLifebar.GetComponent<Renderer>().material.mainTexture = redTex;
                }
                if(boyScript.health <= 0){
                    Destroy(gameObject);
                }
            }
            if(parentUnit.CompareTag("Girl")){
                transform.position = new Vector3(transform.position.x, parentUnit.transform.position.y + 2f, 2.2f);
                childLifebar.localScale = new Vector3((float.Parse(girlScript.health.ToString()) / float.Parse(startHealth.ToString()) * .98f), childLifebar.localScale.y, childLifebar.localScale.z);
                childLifebar.localPosition = new Vector3((anchor.localPosition.x - (childLifebar.localScale.x/2)) * .98f - .01f, childLifebar.localPosition.y, 2.3f);
                if(girlScript.health < (.67f*startHealth) && girlScript.health >= (.33f*startHealth) && setYellow == false){
                    setYellow = true;
                    childLifebar.GetComponent<Renderer>().material.mainTexture = yellowTex;
                }
                if(girlScript.health < (.33f*startHealth) && girlScript.health >= 1 && setRed == false){
                    setRed = true;
                    childLifebar.GetComponent<Renderer>().material.mainTexture = redTex;
                }
                if(girlScript.health <= 0){
                    Destroy(gameObject);
                }
            }
            if(parentUnit.CompareTag("Roof")){
                transform.position = new Vector3(transform.position.x, parentUnit.transform.position.y + 3f, transform.position.z);
                childLifebar.localScale = new Vector3((float.Parse(roofScript.health.ToString()) / float.Parse(startHealth.ToString()) * .98f), childLifebar.localScale.y, childLifebar.localScale.z);
                childLifebar.localPosition = new Vector3((anchor.localPosition.x - (childLifebar.localScale.x/2)) * .98f - .01f, childLifebar.localPosition.y, childLifebar.localPosition.z);
                if(roofScript.health < (.67f*startHealth) && roofScript.health >= (.33f*startHealth) && setYellow == false){
                    setYellow = true;
                    childLifebar.GetComponent<Renderer>().material.mainTexture = yellowTex;
                }
                if(roofScript.health < (.33f*startHealth) && roofScript.health >= 1 && setRed == false){
                    setRed = true;
                    childLifebar.GetComponent<Renderer>().material.mainTexture = redTex;
                }
                if(roofScript.health <= 0){
                    Destroy(gameObject);
                }
            }
            
        }else{
            Destroy(gameObject);
        }
    }
    public void SetParent(GameObject parentObject){
        parentUnit = parentObject;
        if(parentUnit.CompareTag("Boy")){
            boyScript = parentUnit.GetComponent<Boy_Script>();
            startHealth = boyScript.health;
        }
        if(parentUnit.CompareTag("Girl")){
            girlScript = parentUnit.GetComponent<Girl_Script>();
            startHealth = girlScript.health;
        }
        if(parentUnit.CompareTag("Roof")){
            roofScript = parentUnit.GetComponent<Roof_Script>();
            startHealth = roofScript.health;
        }
        
    }

    public void TimesTwo(){
        startHealth = startHealth * 2;
    }
    public void DivideByTwo(){
        startHealth = startHealth / 2;
    }
}

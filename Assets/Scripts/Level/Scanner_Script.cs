using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scanner_Script : MonoBehaviour
{
    int speed = 3;
    float startX;
    float currentX;
    float range;
    GameObject referringUnit;
    Boy_Script boyScript;
    Girl_Script girlScript;
    // Start is called before the first frame update
    void Start()
    {
        startX = transform.position.x;
    }

    // Update is called once per frame
    void Update()
    {
        currentX = transform.position.x;
        if(referringUnit != null){
            if(referringUnit.CompareTag("Boy")){
                transform.Translate(new Vector3(speed * Time.deltaTime, 0, 0));
                if(currentX - startX >= range){
                    if(referringUnit != null){
                        boyScript.shooting = false;
                        if(boyScript.health > 0){
                            boyScript.ResumeWalking();
                        }
                        Destroy(gameObject);
                    }
                }
            }
            if(referringUnit.CompareTag("Girl")){
                transform.Translate(new Vector3(speed * Time.deltaTime * (-1), 0, 0));
                if(startX - currentX >= range){
                    if(referringUnit != null){
                        girlScript.shooting = false;
                        if(girlScript.health > 0){
                            girlScript.ResumeWalking();
                        }
                        Destroy(gameObject);
                    }
                }
            }
        }
    }
    void OnTriggerEnter(Collider col){
        if(referringUnit.CompareTag("Boy")){
            if(col.gameObject.CompareTag("Roof")){
                boyScript.state = "Fighting";
                boyScript.Fight();
                boyScript.shooting = true;
            }
            if(col.gameObject.CompareTag("Girl")){
                boyScript.state = "Fighting";
                boyScript.Fight();
                boyScript.shooting = true;
            }
        }
        if(referringUnit.CompareTag("Girl")){
            if(col.gameObject.CompareTag("Boy")){
                girlScript.state = "Fighting";
                girlScript.Fight();
                girlScript.shooting = true;
            }
            if(col.gameObject.CompareTag("Fort")){
                girlScript.state = "Fighting";
                girlScript.Fight();
                girlScript.shooting = true;
            }
        }
        Destroy(gameObject);
    }

    public void SetReferrer(GameObject referrer, int distance){
        referringUnit = referrer;
        if (referrer.CompareTag("Boy")){
            IgnoreCollisions("Boy");
            IgnoreCollisions("Fort");
            speed = 12;
            range = distance;
            boyScript = referringUnit.GetComponent<Boy_Script>();
        }
        if(referrer.CompareTag("Girl")){
            IgnoreCollisions("Girl");
            IgnoreCollisions("Roof");
            speed = 12;
            range = distance;
            girlScript = referringUnit.GetComponent<Girl_Script>();
        }
        IgnoreCollisions("ThrownObject");
        IgnoreCollisions("FireCracker");
        IgnoreCollisions("RangeObject");
        IgnoreCollisions("Scanner");
    }

    void IgnoreCollisions(string tag) { 
        var objects = GameObject.FindGameObjectsWithTag(tag); 
        foreach (GameObject o in objects) { 
            if (o.GetComponent<Collider>() && o != gameObject)
            Physics.IgnoreCollision(GetComponent<Collider>(), o.GetComponent<Collider>()); 
        }
    }
}

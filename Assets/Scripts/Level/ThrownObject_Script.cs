using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrownObject_Script : MonoBehaviour
{
    Texture myTexture;
    string thisWeapon;
    int targetX;
    int targetY;
    int power = 50;
    Girl_Script girlScript;
    int girlHealth;
    float angle;
    string weaponType;
    public GameObject diaperCloud;
    GameObject newDiaperCloud;
    ParticleCloud_Script diaperCloudScript;
    Camera mainCamera;
    Camera_ScriptCS cameraScript;
    public Texture appleTex;
    public Texture balloonTex;
    public Texture diaperTex;
    public Texture acornTex;
    public Texture spitWadTex;
    public Texture paintballTex;
    public Texture couchTex;

    void OnCollisionEnter(Collision col){
        if(col.gameObject.CompareTag("Bottom Border") || col.gameObject.CompareTag("Left Border") || col.gameObject.CompareTag("Right Border")){
            Destroy(gameObject);
        }
        if(col.gameObject.CompareTag("Girl")){
            transform.localScale = new Vector3(1.2f, 1.2f, transform.localScale.z);
            GetComponent<Renderer>().material.mainTexture = cameraScript.thrownObjectHitTex;
            if(thisWeapon == "Diaper" || thisWeapon == "Paintball" || thisWeapon == "SpitWad" || thisWeapon == "Balloon"){
                GetComponent<AudioSource>().PlayOneShot(cameraScript.audioSplat);
            }
            if(thisWeapon == "Acorn" || thisWeapon == "Apple"){
                GetComponent<AudioSource>().PlayOneShot(cameraScript.audioStick);
            }
            girlScript = col.gameObject.GetComponent<Girl_Script>();
            girlScript.TakeDamage(power);
            if(transform.position.y >= -1f){
                transform.position = new Vector3(transform.position.x, -1.5f, transform.position.z);
            }
                transform.position = new Vector3(transform.position.x, transform.position.y, 3.4f);
            GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
            
            StartCoroutine(WaitAndDestroy(0.2f));
        }
    }

    IEnumerator WaitAndDestroy(float delay){
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }

    public void LaunchWeapon(float distance, string weaponClass, string weapon){
        mainCamera = Camera.main;
        cameraScript = mainCamera.GetComponent<Camera_ScriptCS>();
        weaponType = weaponClass;
        thisWeapon = weapon;
        if(weaponType == "thrownObject"){
            transform.localScale = new Vector2(0.75f, 0.75f);
            if(weapon == "Apple"){
                power = 20;
                myTexture = appleTex;
            }
            if(weapon == "Balloon"){
                power = 100;
                myTexture = balloonTex;
            }
            if(weapon == "Diaper"){
                var newDiaperCloud = Instantiate(diaperCloud, new Vector3(transform.position.x, transform.position.y, 3.0f), Quaternion.Euler(270f, 0f, 0f));
                diaperCloudScript = newDiaperCloud.GetComponent<ParticleCloud_Script>();
                diaperCloudScript.SetParent(gameObject);
                power = 200;
                myTexture = diaperTex;
            }	
            GetComponent<Rigidbody>().AddTorque (0f, 0f, 100f);
            GetComponent<Rigidbody>().velocity = new Vector3(distance, 5f, 0f);
        }
        if(weaponType == "shotObject"){	
            if(weapon == "Acorn"){
                power = 10;
                myTexture = acornTex;
            }
            if(weapon == "SpitWad"){
                power = 50;
                myTexture = spitWadTex;
            }
            if(weapon == "Paintball"){
                transform.localScale = new Vector2(0.4f, 0.4f);
                power = 120;
                myTexture = paintballTex;
            }
            GetComponent<Rigidbody>().AddTorque (0f, 0f, 100f);
            GetComponent<Rigidbody>().velocity = new Vector3(distance, 1f, 0f);
        }
        GetComponent<Renderer>().material.mainTexture=myTexture;
    }
}

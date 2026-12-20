using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ThrownObject_Script : MonoBehaviour
{
    Sprite mySprite;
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
    public Sprite appleSprite;
    public Sprite balloonSprite;
    public Sprite diaperSprite;
    public Sprite acornSprite;
    public Sprite spitWadSprite;
    public Sprite paintballSprite;
    public Sprite couchSprite;
	public Sprite hitSprite;

    void OnCollisionEnter(Collision col){
        if(col.gameObject.CompareTag("Bottom Border") || col.gameObject.CompareTag("Left Border") || col.gameObject.CompareTag("Right Border")){
            Destroy(gameObject);
        }
        if(col.gameObject.CompareTag("Girl")){
            transform.localScale = new Vector3(1.2f, 1.2f, transform.localScale.z);
            GetComponent<SpriteRenderer>().sprite = hitSprite;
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
                mySprite = appleSprite;
            }
            if(weapon == "Balloon"){
                power = 100;
                mySprite = balloonSprite;
            }
            if(weapon == "Diaper"){
                var newDiaperCloud = Instantiate(diaperCloud, new Vector3(transform.position.x, transform.position.y, 3.0f), Quaternion.Euler(270f, 0f, 0f));
                diaperCloudScript = newDiaperCloud.GetComponent<ParticleCloud_Script>();
                diaperCloudScript.SetParent(gameObject);
                power = 200;
                mySprite = diaperSprite;
            }	
            GetComponent<Rigidbody>().AddTorque (0f, 0f, 100f);
            GetComponent<Rigidbody>().linearVelocity = new Vector3(distance, 5f, 0f);
        }
        if(weaponType == "shotObject"){	
            if(weapon == "Acorn"){
                power = 10;
                mySprite = acornSprite;
            }
            if(weapon == "SpitWad"){
                power = 50;
                mySprite = spitWadSprite;
            }
            if(weapon == "Paintball"){
                transform.localScale = new Vector2(0.4f, 0.4f);
                power = 120;
                mySprite = paintballSprite;
            }
            GetComponent<Rigidbody>().AddTorque (0f, 0f, 100f);
            GetComponent<Rigidbody>().linearVelocity = new Vector3(distance, 1f, 0f);
        }
        GetComponent<SpriteRenderer>().sprite = mySprite;
    }
}

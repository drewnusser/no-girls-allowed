using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Couch_Script : MonoBehaviour
{
    bool dropping;
    Girl_Script girlScript;
    Camera mainCamera;
    Camera_ScriptCS cameraScript;
    bool landed;
    AudioClip audioThrowCouch;
    public GameObject dustCloud;
    GameObject newDustCloud;
    ParticleSystem dustCloudParticleSystem;
    bool destroyedCloud;
    // Start is called before the first frame update
    void Start()
    {        
        mainCamera = Camera.main;
        cameraScript = mainCamera.GetComponent<Camera_ScriptCS>();
        GetComponent<AudioSource>().PlayOneShot(audioThrowCouch);
    }

    // Update is called once per frame
    void Update()
    {            
        if(!cameraScript.isPaused){
            if(transform.position.y < 4.8f && dropping == false && landed == false){
                transform.position = new Vector3(transform.position.x, transform.position.y + .08f, transform.position.z);
            }
            if(transform.position.y >= 4.8f && dropping == false){
                Drop();
            }
            if(transform.position.y <= -1.0f && dropping == true && landed == false){
                Land();
            }
            if(landed == true && destroyedCloud == false){
                if (!dustCloudParticleSystem.IsAlive()){
                    Destroy(newDustCloud);
                    destroyedCloud = true;
                }
            }
        }
    }
    void Drop(){
        dropping = true;
        GetComponent<Rigidbody>().linearVelocity = new Vector2(4f, 1f);
        GetComponent<Rigidbody>().useGravity = true;
        transform.position = new Vector3(transform.position.x, transform.position.y, 3.3f);
    }
    void Land(){
        landed = true;
        dropping = false;
        transform.position = new Vector3(transform.position.x, -2.0f, 3.1f);
        GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
        newDustCloud = Instantiate(dustCloud, new Vector3(-6f, -3f, 3.5f), Quaternion.identity);
        dustCloudParticleSystem = newDustCloud.GetComponent<ParticleSystem>();
    }

    void OnCollisionEnter(Collision col){
        if(col.gameObject.CompareTag("Girl")){
            girlScript = col.gameObject.GetComponent<Girl_Script>();
            girlScript.Couchify();
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireCracker_Script : MonoBehaviour
{
    
    public GameObject explosion;
    int i;
    public AudioClip audioFuse;
    float animationSpeed = 0.1f;
    float nextFrameTime;
    Explosion_Script explosionScript;
    Camera_ScriptCS cameraScript;
    // Start is called before the first frame update
    void Start()
    {
        cameraScript = Camera.main.GetComponent<Camera_ScriptCS>();
	    GetComponent<AudioSource>().PlayOneShot(audioFuse);
    }

    // Update is called once per frame
    void Update()
    {
        if(!cameraScript.isPaused){
            if(transform.position.y <= -3.8f){
                if(i < 100 && (i%4) == 0){
                    transform.position = new Vector3(transform.position.x, -3.8f, transform.position.z);
                    Explode();
                }
                else{
                    Destroy(gameObject);
                }
            }
        }        
    }
    void Explode(){
        var expX = Random.Range(-3.0f, 3.0f);
        var expY = Random.Range(.01f, .5f);
        StartCoroutine(MyWaitFunction());
        Instantiate(explosion, new Vector3(transform.position.x + expX, -3.8f + expY, 3.5f), Quaternion.identity);
        i++;
    }

    IEnumerator MyWaitFunction () {
        float timer = Time.time + 0.2f;
        while (Time.time < timer) {
            yield return null;
        }
    }
}

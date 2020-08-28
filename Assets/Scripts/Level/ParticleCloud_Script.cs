using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleCloud_Script : MonoBehaviour
{
    GameObject parentObject;
    int deadCounter;

    // Update is called once per frame
    void Update()
    {
        if(parentObject == null || transform.position.y <= 0){
            GetComponent<ParticleSystem>().Stop();
            deadCounter++;
        }
        else if(transform.position.y < -2){
            Destroy(gameObject);
        }
        else{
            transform.position = new Vector3(parentObject.transform.position.x, parentObject.transform.position.y + .5f, 3.0f);
        }
        if(deadCounter >= 150){
            Destroy(gameObject);
        }
    }

    public void  SetParent(GameObject parent){
        parentObject = parent;
    }

}

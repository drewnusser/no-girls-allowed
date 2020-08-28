using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lightning_Script : MonoBehaviour
{
    int ellapsedTime;
    Boy_Script boyScript;
    // Start is called before the first frame update
    void Start()
    {
        ellapsedTime += 1;
        if(ellapsedTime >= 30){
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision col){
        if(col.gameObject.CompareTag("Boy")){
            boyScript = col.gameObject.GetComponent<Boy_Script>();
            boyScript.TakeDamage(100);
        }
    }
}

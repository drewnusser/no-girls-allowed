using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreText_Script : MonoBehaviour
{
    bool girlDead;
    bool started;
    // Start is called before the first frame update
    public void Deploy(string points){
        GetComponent<TextMeshPro>().SetText("$" + points);
        girlDead = true;
        GetComponent<Animator>().SetTrigger("FadeOut");
    }
    public void DestroyObject(){
        Destroy(gameObject);
    }
}

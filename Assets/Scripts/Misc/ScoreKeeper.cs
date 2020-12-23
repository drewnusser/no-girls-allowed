using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using CloudOnce;

public class ScoreKeeper : MonoBehaviour
{
    public Text scoreText;
    int score;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(gameObject.name);
        if(GameObject.FindGameObjectsWithTag("ScoreKeeper").Length > 1){
            Destroy(gameObject);
        }
        Cloud.OnInitializeComplete += CloudOnceInitializeComplete;
        Cloud.Initialize(false, true);
    }

    public void CloudOnceInitializeComplete(){
        Debug.LogWarning("Initialized");
    }
}

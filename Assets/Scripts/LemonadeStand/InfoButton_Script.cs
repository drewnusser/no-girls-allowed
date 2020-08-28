using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InfoButton_Script : MonoBehaviour
{
    string body;
    void Start(){
        body = GameObject.Find("InfoPanel").transform.Find("Body").GetComponent<Text>().text;
    }
    public void SlideInfoIn(){
        GameObject.Find("InfoPanel").GetComponent<Animator>().SetTrigger("SlideIn");
        Camera.main.GetComponent<LemonadeCamera_Script>().infoActive = true;
    }
}

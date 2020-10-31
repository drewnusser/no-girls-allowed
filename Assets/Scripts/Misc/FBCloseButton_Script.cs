using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FBCloseButton_Script : MonoBehaviour
{
    // Start is called before the first frame update
    public void HandleClick(){
        GameObject.Find("PauseBG").GetComponent<Image>().enabled = false;
        //GameObject.Find("FacebookPanel").GetComponent<Animator>().SetTrigger("SlideOut");
    }
}

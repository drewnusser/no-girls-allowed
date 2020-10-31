using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InsideFortGPGButton_Script : MonoBehaviour
{
    [SerializeField] Sprite appleButtonSprite;
    // Start is called before the first frame update
    void Start(){
        if(Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.tvOS){
            GetComponent<Image>().sprite = appleButtonSprite;
        }
    }
    public void HandleClick()
    {
        GameObject.Find("PauseBG").GetComponent<Image>().enabled = true;
        GameObject.Find("GPGPanel").GetComponent<Animator>().SetTrigger("SlideInCenter");
    }
}

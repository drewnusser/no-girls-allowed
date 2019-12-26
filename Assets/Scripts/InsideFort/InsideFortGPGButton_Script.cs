using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InsideFortGPGButton_Script : MonoBehaviour
{
    // Start is called before the first frame update
    public void HandleClick()
    {
        GameObject.Find("PauseBG").GetComponent<Image>().enabled = true;
        GameObject.Find("GPGPanel").GetComponent<Animator>().SetTrigger("SlideInCenter");
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LemonadeBackButton_Script : MonoBehaviour
{
    LemonadeZoomButton_Script lemonadeZoomButtonScript;
    // Start is called before the first frame update
    void Start()
    {
        GetComponent<Button>().onClick.AddListener(HandleClick);
        lemonadeZoomButtonScript = transform.parent.Find("Image").GetComponent<LemonadeZoomButton_Script>();
    }

    // Update is called once per frame
    void HandleClick()
    {
        transform.parent.parent.Find("BackButton").GetComponent<Image>().enabled = true;
        lemonadeZoomButtonScript.ResetPosition();
    }
}
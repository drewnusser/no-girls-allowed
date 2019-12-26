using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialButton_Script : MonoBehaviour
{
    // Start is called before the first frame update
    public void ClickButton()
    {
        PlayerPrefs.SetInt("currentlevel",0);
        Camera.main.GetComponent<InsideFort_Script>().SlideLoadScreenIn();
    }
}

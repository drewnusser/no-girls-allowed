using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AchievementsButton_Script : MonoBehaviour
{
    public void HandleClick(){
        GameObject.Find("GPGHandler").GetComponent<GPGHandler_Script>().ShowAchievements();
    }
}

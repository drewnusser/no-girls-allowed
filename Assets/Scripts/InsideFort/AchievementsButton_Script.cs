using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AchievementsButton_Script : MonoBehaviour
{
    [SerializeField] Sprite appleAchSprite;
    void Start(){
        if(Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.tvOS){
            GetComponent<Image>().sprite = appleAchSprite;
        }
    }
}

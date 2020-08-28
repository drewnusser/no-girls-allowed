using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SocialPlatforms;

public class GPGButton_Script : MonoBehaviour
{
    public Sprite googleLogout;
    public Sprite googleLogin;
    public GPGHandler_Script gpgScript;
    // Start is called before the first frame update
    void Start()
    {
        if(Social.localUser.authenticated){
            GetComponent<Image>().sprite = googleLogout;
            GameObject.Find("LeaderboardButton").GetComponent<Button>().enabled = true;
            GameObject.Find("AchievementsButton").GetComponent<Button>().enabled = true;
        }else{
            GetComponent<Image>().sprite = googleLogin;
            GameObject.Find("LeaderboardButton").GetComponent<Button>().enabled = false;
            GameObject.Find("AchievementsButton").GetComponent<Button>().enabled = false;
        }
    }

    public void HandleClick(){
        gpgScript.SignInOut();
    }
}

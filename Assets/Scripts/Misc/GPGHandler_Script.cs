using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using UnityEngine.SocialPlatforms;

public class GPGHandler_Script : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        if(GameObject.FindGameObjectsWithTag("GPGHandler").Length > 1){
            Destroy(gameObject);
        }

    PlayGamesClientConfiguration config = new PlayGamesClientConfiguration.Builder()
        // enables saving game progress.
        // .EnableSavedGames()
        // requests a server auth code be generated so it can be passed to an
        //  associated back end server application and exchanged for an OAuth token.
        // .RequestServerAuthCode(false)
        // requests an ID token be generated.  This OAuth token can be used to
        //  identify the player to other services such as Firebase.
        //.RequestIdToken()
        .Build();

        PlayGamesPlatform.InitializeInstance(config);
        // recommended for debugging:
        //PlayGamesPlatform.DebugLogEnabled = true;
        // Activate the Google Play Games platform
        PlayGamesPlatform.Activate();
        InitialSignIn();
        GameObject.Find("GPGButton").GetComponent<GPGButton_Script>().gpgScript = GetComponent<GPGHandler_Script>();
    }

    void InitialSignIn(){
        PlayGamesPlatform.Instance.Authenticate(SignInInteractivity.CanPromptAlways, (result) =>{
            // handle results
            if(GameObject.Find("GPGButton")){                
                GameObject.Find("LeaderboardButton").GetComponent<Button>().enabled = true;
                GameObject.Find("AchievementsButton").GetComponent<Button>().enabled = true;
                GameObject.Find("GPGButton").GetComponent<Image>().sprite = GameObject.Find("GPGButton").GetComponent<GPGButton_Script>().googleLogout;
            }
        });
    }

    public void SignInOut(){
        if(Social.localUser.authenticated){
            SignOut();
        }else{
            SignIn();
        }
    }

    public void SignIn(){
        PlayGamesPlatform.Instance.Authenticate(SignInInteractivity.CanPromptAlways, (result) =>{
            // handle results
            if(GameObject.Find("GPGButton")){
                GameObject.Find("LeaderboardButton").GetComponent<Button>().enabled = true;
                GameObject.Find("AchievementsButton").GetComponent<Button>().enabled = true;
                GameObject.Find("GPGButton").GetComponent<Image>().sprite = GameObject.Find("GPGButton").GetComponent<GPGButton_Script>().googleLogout;
            }
        });
    }

    public void SignOut(){
        PlayGamesPlatform.Instance.SignOut();        
        if(GameObject.Find("GPGButton")){                
            GameObject.Find("LeaderboardButton").GetComponent<Button>().enabled = false;
            GameObject.Find("AchievementsButton").GetComponent<Button>().enabled = false;
            GameObject.Find("GPGButton").GetComponent<Image>().sprite = GameObject.Find("GPGButton").GetComponent<GPGButton_Script>().googleLogin;
        }
    }

    public void ShowAchievements(){
        Social.ShowAchievementsUI();
    }

    public void ShowLeaderboard(){
        Social.ShowLeaderboardUI();
    }

    public void ReportScore(string leaderboard, int value){
        Social.ReportScore(value, leaderboard, (bool success) =>{
            Debug.Log("Level " + (PlayerPrefs.GetInt("level") - 1) + " sent to leaderboard.");
            Debug.Log("$ " + PlayerPrefs.GetInt("money") + " sent to leaderboard.");
        });
    }

    public void UnlockAchievement(string achievement){
        Social.ReportProgress(achievement, 100.0f, (bool success) => {
			// handle success or failure
            Debug.Log("Unlocked achievement: " + achievement);
        });
    }
}

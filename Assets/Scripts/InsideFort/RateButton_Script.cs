using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RateButton_Script : MonoBehaviour
{
    // Start is called before the first frame update
    public void ClickButton()
    {
        if(Application.platform == RuntimePlatform.Android){
            Application.OpenURL("https://play.google.com/store/apps/details?id=com.TrickBow.NoGirlsAllowed");
            //Application.OpenURL("amzn://apps/android?p=com.TrickBow.NoGirlsAllowed");
        }
        if(Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.tvOS){
            Application.OpenURL("https://apps.apple.com/us/app/no-girls-allowed/id851116021");
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SignInButton : MonoBehaviour
{
    [SerializeField] Sprite googleLogout;
    [SerializeField] Sprite googleLogin;
    [SerializeField] Sprite appleLogout;
    [SerializeField] Sprite appleLogin;
    Sprite loginSprite;
    Sprite logoutSprite;
    // Start is called before the first frame update
    void Start()
    {
        if(Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.tvOS){
            loginSprite = appleLogin;
            logoutSprite = appleLogout;
        }else{
            loginSprite = googleLogin;
            logoutSprite = googleLogout;
        }
    }

    // Update is called once per frame
    public void HandleClick(){
        
    }
}

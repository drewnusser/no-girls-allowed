using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Facebook.Unity;
using Facebook.MiniJSON;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class InteractiveConsole : MonoBehaviour
{
    #region FB.ActivateApp() example
	float native_width = 1280.0f;
	float native_height = 720.0f;
    public bool isInit = false;
	public bool fbLoggedOut;
	public bool fbLoggedIn;
	public bool fbShowLeaderBoard;
	public bool fbActive;
	public Texture popUpBGTex;
	public Texture fbLogOutTex;
	public Texture fbLogInTex;
	public GUIStyle myGUIStyle;
	public GUIStyle smallGUIStyle;
	public Font myFont;
	public Texture closeBtnTex;
	public Texture overlayTex;
	private bool overlayActive;
	public bool fbPosted;
	public string xmlText;
	public TinyXmlReaderCS reader;
	public int bonusMoney;
	public string fbUserId;
	public string fbAccCode;
	string lastResponse;
	AccessToken currentToken;
	public string fbname;
	public string get_data;
	public Sprite fbLogin;
	public Sprite fbPostBlue;
	public Sprite fbPostGrey;

    private void CallFBActivateApp()
    {
		fbPosted = false;
        FB.ActivateApp();
    }

	public void InitLeaderBoard(){
		if(!FB.IsLoggedIn){
			fbActive = true;
			fbLoggedIn = false;
			fbLoggedOut = true;
			fbShowLeaderBoard = true;
		}else{
			/*if(PlayerPrefs.GetInt ("FirstLeaderboardInit") == 0){
				CallFBLogin();
				PlayerPrefs.SetInt ("FirstLeaderboardInit", 1);
			}*/
			SceneManager.LoadScene("LeaderBoard");
		}
	}

	public void ToggleLogin(){
		fbActive = true;
		if(!FB.IsLoggedIn){
			fbLoggedIn = false;
			fbLoggedOut = true;
		}else{
			fbLoggedIn = true;
			fbLoggedOut = false;
		}
	}

	public void CheckLoginState(){
		if(!FB.IsLoggedIn){
			fbLoggedIn = false;
			fbLoggedOut = true;
		}else{
			fbLoggedOut = false;
			fbLoggedIn = true;
		}
	}

    #endregion

    #region FB.Feed() example

	public void BragAboutLevel(string currentLevel){
		Debug.Log("onBragClicked");
		FB.ShareLink(
			contentURL: new Uri("http://nogirlsallowed.trickbow.com"),
			contentDescription: "I just beat " + currentLevel + " in No Girls Allowed! How far can you get?", 
			photoURL: new Uri("https://lh5.googleusercontent.com/-qpiXZuNrSo0/UoEPEl19pWI/AAAAAAAAKFw/cG0NzmH4C1E/h120/app_icon.png"),
			contentTitle: "I'm Dominating in No Girls Allowed!",
			callback: ShareCallback
		);

	}
	
	public void BragAboutItem(string thisItem){
		Debug.Log("onBragClicked");                                                                                            
		FB.ShareLink(      
			contentURL: new Uri("http://nogirlsallowed.trickbow.com"),                                                                                                            
			contentDescription: "I just unlocked " + thisItem + " in No Girls Allowed! Have you tried it yet?",
			photoURL: new Uri("https://lh5.googleusercontent.com/-qpiXZuNrSo0/UoEPEl19pWI/AAAAAAAAKFw/cG0NzmH4C1E/h120/app_icon.png"),                                                    
			contentTitle: "I'm Dominating in No Girls Allowed!",                                                                 
	        //link: "https://apps.facebook.com/" + FB.AppId + "/?challenge_brag=" + (FB.IsLoggedIn ? FB.UserId : "guest") 
			callback: ShareCallback
	        );
	}

	public void ShareCallback(IShareResult result){
		if (result.Cancelled || !String.IsNullOrEmpty(result.Error))
		{
			Debug.Log("ShareLink Error: " + result.Error);
			fbActive = false;
		}
		else if (!String.IsNullOrEmpty(result.PostId))
		{
			// Print post identifier of the shared content
			Debug.Log(result.PostId);
			Debug.Log(SceneManager.GetActiveScene().name);
			PlayerPrefs.SetInt("money", PlayerPrefs.GetInt("money") + bonusMoney);
			if(SceneManager.GetActiveScene().name == "Main"){
				Debug.Log(bonusMoney);
				GameObject.Find("FacebookButton").GetComponent<Image>().sprite = fbPostGrey;
				GameObject.Find("FacebookText").GetComponent<Text>().text = "Thanks for sharing!";
			}
			fbPosted = true;

		}
		else
		{
			// Share succeeded without postID
			Debug.Log("ShareLink success!");
			PlayerPrefs.SetInt("money", PlayerPrefs.GetInt("money") + bonusMoney);
			if(SceneManager.GetActiveScene().name == "Main"){
				GameObject.Find("FacebookButton").GetComponent<Image>().sprite = fbPostGrey;
				GameObject.Find("FacebookText").GetComponent<Text>().text = "Thanks for sharing!";
			}
			fbPosted = true;
		}
	}

    #endregion

    #region FB.Canvas.Pay() example

    public string PayProduct = "";

    private void CallFBPay()
    {
        FB.Canvas.Pay(PayProduct);
    }

    #endregion

    #region FB.API() example

    public string ApiQuery = "";

    private void CallFBAPI()
    {
        FB.API(ApiQuery, HttpMethod.GET, Callback);
    }

    #endregion

    #region FB.Canvas.SetResolution example

    public string Width = "800";
    public string Height = "600";
    public bool CenterHorizontal = true;
    public bool CenterVertical = false;
    public string Top = "10";
    public string Left = "10";

    public void CallCanvasSetResolution()
    {
        int width;
        if (!Int32.TryParse(Width, out width))
        {
            width = 800;
        }
        int height;
        if (!Int32.TryParse(Height, out height))
        {
            height = 600;
        }
        float top;
        if (!float.TryParse(Top, out top))
        {
            top = 0.0f;
        }
        float left;
        if (!float.TryParse(Left, out left))
        {
            left = 0.0f;
        }
    }

    #endregion

    #region GUI

    void Awake()
    {

		if (!FB.IsInitialized) {
			FB.Init ();
		}

		myGUIStyle.fontSize = 34;
		myGUIStyle.normal.textColor = Color.black;
		myGUIStyle.alignment = TextAnchor.UpperCenter;
		myGUIStyle.font = myFont;
		
		smallGUIStyle.fontSize = 28;
		smallGUIStyle.normal.textColor = Color.black;
		smallGUIStyle.alignment = TextAnchor.UpperCenter;
		smallGUIStyle.font = myFont;

		DontDestroyOnLoad(this.gameObject);
    }

	void OnEnable(){
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	void OnDisable(){
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}
	// Use this for initialization
	void OnSceneLoaded (Scene scene, LoadSceneMode mode) {
		fbPosted = false;
		if(!FB.IsInitialized){
			FB.Init();
		}
	}

    void OnGUI()
    {
		float rx = Screen.width / native_width;
		float ry = Screen.height / native_height;
		GUI.matrix = Matrix4x4.TRS(new Vector3(0,0,0), Quaternion.identity, new Vector3(rx,ry,1));

		if(fbActive){
			overlayActive = true;
			GUI.DrawTexture(new Rect(0, 0, 1280, 720), overlayTex, ScaleMode.ScaleToFit, true, 1.78f);
			if(fbLoggedIn == true){
				GUI.DrawTexture(new Rect(((native_width/2)-360), 100, 720, 520), popUpBGTex, ScaleMode.ScaleToFit, true, 1.5f);
				GUI.Label (new Rect(((native_width/2) - 200), 150, 400, 40), "You're already logged into Facebook.\nWant to log out?", myGUIStyle);
				if(GUI.Button (new Rect(((native_width/2)-200), 270, 400, 100), fbLogOutTex, myGUIStyle)){
					CallFBLogout();
				}
			}
			if(fbLoggedOut == true){
				GUI.DrawTexture(new Rect(((native_width/2)-360), 100, 720, 520), popUpBGTex, ScaleMode.ScaleToFit, true, 1.5f);
				GUI.Label (new Rect(((native_width/2) -200), 150, 400, 40), "Wanna Log Into Facebook?", myGUIStyle);				
				if(fbShowLeaderBoard){
					GUI.Label (new Rect(((native_width/2) -200), 190, 400, 40), "See how you stack up against your friends\n with the Facebook-powered leaderboard.", smallGUIStyle);
				}else{
					GUI.Label (new Rect(((native_width/2) -200), 190, 400, 40), "No Girls Allowed will access your friends\n list and you can post to your wall.", smallGUIStyle);
				}
				if(GUI.Button (new Rect(((native_width/2)-200), 270, 400, 100), fbLogInTex, myGUIStyle)){
					CallFBLogin();
				}
			}
			if(GUI.Button (new Rect(((native_width/2)-360), 110, 100, 100), closeBtnTex, myGUIStyle)){
				fbActive = false;
			}
		}        
    }

    #endregion

	#region FB.Login() example

	public void CallFBLogin()
	{
		if(FB.IsInitialized){
			var readPerms = new List<string>() { "email", "public_profile", "user_friends" };
			FB.LogInWithReadPermissions(readPerms);
			var perms = new List<string>() { "publish_actions" };
			FB.LogInWithPublishPermissions(perms, LoginCallback);
		}
		else{
			Debug.Log("FB Initializing");
			FB.Init();
			CallFBLogin();
		}
	}

	void LoginCallback(ILoginResult result)
	{
		if (result.Error != null)
			lastResponse = "Error Response:\n" + result.Error;
		else if (!FB.IsLoggedIn)
		{
			lastResponse = "Login cancelled by Player";
		}
		else
		{ //No issues, logged in
			fbActive = false;
			fbLoggedOut = false;
			fbLoggedIn = true;
			lastResponse = "Login was successful!";
			currentToken = AccessToken.CurrentAccessToken;
			fbAccCode = currentToken.ToString();
			fbUserId = currentToken.UserId;
			Debug.Log(SceneManager.GetActiveScene().name);
			if(SceneManager.GetActiveScene().name == "Main"){
				GameObject.Find("FacebookButton").GetComponent<Image>().sprite = fbPostBlue;
				GameObject.Find("FacebookText").GetComponent<Text>().text = "Want an easy $" + (PlayerPrefs.GetInt("currentlevel") * 100).ToString() + "? Brag about it.";
			}
		}
	}

	public void CallFBLogout(){
		FB.LogOut();
		fbActive = false;
	}

	#endregion

	void UserCallback(){
		var dict = Json.Deserialize(get_data) as IDictionary;
		fbname = dict["name"].ToString();
		PlayerPrefs.SetString("FBName", fbname);
		Debug.Log("FB Name: " + fbname);
	}

	void Callback(IGraphResult result){
		
	}
}

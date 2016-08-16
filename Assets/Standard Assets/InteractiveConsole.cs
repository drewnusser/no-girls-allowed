using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Facebook.Unity;
using Facebook.MiniJSON;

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
			Application.LoadLevel("App42-FB-LeaderBoard");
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
			contentURL: new Uri("http://www.nogirlsallowedgame.com"),
			contentDescription: "I just beat " + currentLevel + " in No Girls Allowed! How far can you get?", 
			photoURL: new Uri("https://lh5.googleusercontent.com/-qpiXZuNrSo0/UoEPEl19pWI/AAAAAAAAKFw/cG0NzmH4C1E/h120/app_icon.png"),
			contentTitle: "I'm Dominating in No Girls Allowed!",
			callback: ShareCallback
		);

	}
	
	public void BragAboutItem(string thisItem){
		Debug.Log("onBragClicked");                                                                                            
		FB.ShareLink(      
			contentURL: new Uri("http://www.nogirlsallowedgame.com"),                                                                                                            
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
			fbPosted = true;
		}
		else
		{
			fbPosted = true;
			// Share succeeded without postID
			Debug.Log("ShareLink success!");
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

	void OnLevelWasLoaded(int level){
		fbPosted = false;
		if(!FB.IsInitialized){
			FB.Init();
		}
	}

    private void FriendFilterArea() {
#if UNITY_WEBPLAYER
        GUILayout.BeginHorizontal();
#endif
#if UNITY_WEBPLAYER
        GUILayout.EndHorizontal();

        // Filter groups are not supported on mobile so no need to display
        // these buttons if not in web player.
        if (NumFriendFilterGroups > 0)
        {
            GUILayout.BeginVertical();
            GUILayout.BeginHorizontal();
            GUILayout.Label("Filter group name:", GUILayout.MaxWidth(150));
            GUILayout.Label("IDs (comma separated):");
            GUILayout.EndHorizontal();

            int deleteGroup = -1;
            for (int i = 0; i < FriendFilterGroupNames.Count(); i++)
            {
                GUILayout.BeginHorizontal();
                FriendFilterGroupNames[i] = GUILayout.TextField(FriendFilterGroupNames[i], GUILayout.MaxWidth(150));
                FriendFilterGroupIDs[i] = GUILayout.TextField(FriendFilterGroupIDs[i]);
                if (GUILayout.Button("del", GUILayout.ExpandWidth(false)))
                {
                    deleteGroup = i;
                }
                GUILayout.EndHorizontal();
            }
            if (deleteGroup >= 0)
            {
                NumFriendFilterGroups--;
                FriendFilterGroupNames.RemoveAt(deleteGroup);
                FriendFilterGroupIDs.RemoveAt(deleteGroup);
            }
            GUILayout.EndVertical();
        }

        if (Button("Add filter group..."))
        {
            FriendFilterGroupNames.Add("");
            FriendFilterGroupIDs.Add("");
            NumFriendFilterGroups++;
        }
#endif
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

        /*AddCommonHeader ();

        if (Button("Publish Install"))
        {
            CallFBActivateApp();
            status = "Install Published";
        }

        GUI.enabled = FB.IsLoggedIn;
        GUILayout.Space(10);
        LabelAndTextField("Title (optional): ", ref FriendSelectorTitle);
        LabelAndTextField("Message: ", ref FriendSelectorMessage);
        LabelAndTextField("Exclude Ids (optional): ", ref FriendSelectorExcludeIds);
        FriendFilterArea();
        LabelAndTextField("Max Recipients (optional): ", ref FriendSelectorMax);
        LabelAndTextField("Data (optional): ", ref FriendSelectorData);
        if (Button("Open Friend Selector"))
        {
            try
            {
                CallAppRequestAsFriendSelector();
                status = "Friend Selector called";
            }
            catch (Exception e)
            {
                status = e.Message;
            }
        }
        GUILayout.Space(10);
        LabelAndTextField("Title (optional): ", ref DirectRequestTitle);
        LabelAndTextField("Message: ", ref DirectRequestMessage);
        LabelAndTextField("To Comma Ids: ", ref DirectRequestTo);
        if (Button("Open Direct Request"))
        {
            try
            {
                CallAppRequestAsDirectRequest();
                status = "Direct Request called";
            }
            catch (Exception e)
            {
                status = e.Message;
            }
        }
        GUILayout.Space(10);
        LabelAndTextField("To Id (optional): ", ref FeedToId);
        LabelAndTextField("Link (optional): ", ref FeedLink);
        LabelAndTextField("Link Name (optional): ", ref FeedLinkName);
        LabelAndTextField("Link Desc (optional): ", ref FeedLinkDescription);
        LabelAndTextField("Link Caption (optional): ", ref FeedLinkCaption);
        LabelAndTextField("Picture (optional): ", ref FeedPicture);
        LabelAndTextField("Media Source (optional): ", ref FeedMediaSource);
        LabelAndTextField("Action Name (optional): ", ref FeedActionName);
        LabelAndTextField("Action Link (optional): ", ref FeedActionLink);
        LabelAndTextField("Reference (optional): ", ref FeedReference);
        GUILayout.BeginHorizontal();
        GUILayout.Label("Properties (optional)", GUILayout.Width(150));
        IncludeFeedProperties = GUILayout.Toggle(IncludeFeedProperties, "Include");
        GUILayout.EndHorizontal();
        if (Button("Open Feed Dialog"))
        {
            try
            {
                CallFBFeed();
                status = "Feed dialog called";
            }
            catch (Exception e)
            {
                status = e.Message;
            }
        }
        GUILayout.Space(10);

#if UNITY_WEBPLAYER
        LabelAndTextField("Product: ", ref PayProduct);
        if (Button("Call Pay"))
        {
            CallFBPay();
        }
        GUILayout.Space(10);
#endif

        LabelAndTextField("API: ", ref ApiQuery);
        if (Button("Call API"))
        {
            status = "API called";
            CallFBAPI();
        }
        GUILayout.Space(10);
        if (Button("Take & upload screenshot"))
        {
            status = "Take screenshot";

            StartCoroutine(TakeScreenshot());
        }

        if (Button("Get Deep Link"))
        {
            CallFBGetDeepLink();
        }

        GUI.enabled = true;
        if (Button("Log FB App Event"))
        {
            status = "Logged FB.AppEvent";
            CallAppEventLogEvent();
        }

#if UNITY_WEBPLAYER
        GUI.enabled = FB.IsInitialized;
        GUILayout.Space(10);

        LabelAndTextField("Game Width: ", ref Width);
        LabelAndTextField("Game Height: ", ref Height);
        GUILayout.BeginHorizontal();
        GUILayout.Label("Center Game:", GUILayout.Width(150));
        CenterVertical = GUILayout.Toggle(CenterVertical, "Vertically");
        CenterHorizontal = GUILayout.Toggle(CenterHorizontal, "Horizontally");
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        LabelAndTextField("or set Padding Top: ", ref Top);
        LabelAndTextField("set Padding Left: ", ref Left);
        GUILayout.EndHorizontal();
        if (Button("Set Resolution"))
        {
            status = "Set to new Resolution";
            CallCanvasSetResolution();
        }
        GUI.enabled = true;
#endif

        GUILayout.Space(10);

        GUILayout.EndVertical();
        GUILayout.EndScrollView();

        if (IsHorizontalLayout())
        {
            GUILayout.EndVertical();
        }

        AddCommonFooter();

        if (IsHorizontalLayout())
        {
            GUILayout.EndHorizontal();
        }*/
    }

    #endregion

	#region FB.Login() example

	public void CallFBLogin()
	{
		var readPerms = new List<string>() { "email", "public_profile", "user_friends" };
		FB.LogInWithReadPermissions(readPerms);
		var perms = new List<string>() { "publish_actions" };
		FB.LogInWithPublishPermissions(perms, LoginCallback);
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

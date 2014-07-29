using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public sealed class InteractiveConsole : MonoBehaviour
{
    #region FB.Init() example
	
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

	void Start(){
		fbPosted = false;
		if(!isInit){
			CallFBInit();
		}
	}

    private void CallFBInit()
    {
        FB.Init(OnInitComplete, OnHideUnity);
    }

	void OnLevelWasLoaded(int level){
		fbPosted = false;
	}

	public void InitLeaderBoard(){
		if(!FB.IsLoggedIn){
			fbActive = true;
			fbLoggedIn = false;
			fbLoggedOut = true;
			fbShowLeaderBoard = true;
		}else{
			if(PlayerPrefs.GetInt ("FirstLeaderboardInit") == 0){
				CallFBLogin();
				PlayerPrefs.SetInt ("FirstLeaderboardInit", 1);
			}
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

    private void OnInitComplete()
    {
        Debug.Log("FB.Init completed: Is user logged in? " + FB.IsLoggedIn);
        isInit = true;
    }

    private void OnHideUnity(bool isGameShown)
    {
        Debug.Log("Is game showing? " + isGameShown);
    }

    #endregion

    #region FB.Login() example

    public void CallFBLogin()
    {
        FB.Login("email,publish_actions", LoginCallback);
    }

    void LoginCallback(FBResult result)
    {
        if (result.Error != null)
            lastResponse = "Error Response:\n" + result.Error;
        else if (!FB.IsLoggedIn) {
            lastResponse = "Login cancelled by Player";
		}else{ //No issues, logged in
			fbActive = false;
			fbLoggedOut = false;
			fbLoggedIn = true;
			lastResponse = "Login was successful!";
			fbUserId = FB.UserId;
			fbAccCode = FB.AccessToken;
		}
	}
	
	private void CallFBLogout()
    {
		FB.Logout();
		fbActive = false;
		fbLoggedOut = true;
		fbLoggedIn = false;
	}
	#endregion

    #region FB.PublishInstall() example

    private void CallFBPublishInstall()
    {
        FB.PublishInstall(PublishComplete);
    }

    private void PublishComplete(FBResult result)
    {
        Debug.Log("publish response: " + result.Text);
    }

    #endregion

    #region FB.AppRequest() Friend Selector

    public string FriendSelectorTitle = "";
    public string FriendSelectorMessage = "Derp";
    public string FriendSelectorFilters = "[\"all\",\"app_users\",\"app_non_users\"]";
    public string FriendSelectorData = "{}";
    public string FriendSelectorExcludeIds = "";
    public string FriendSelectorMax = "";

    private void CallAppRequestAsFriendSelector()
    {
        // If there's a Max Recipients specified, include it
        int? maxRecipients = null;
        if (FriendSelectorMax != "")
        {
            try
            {
                maxRecipients = Int32.Parse(FriendSelectorMax);
            }
            catch (Exception e)
            {
                status = e.Message;
            }
        }

        // include the exclude ids
        string[] excludeIds = (FriendSelectorExcludeIds == "") ? null : FriendSelectorExcludeIds.Split(',');

        FB.AppRequest(
            FriendSelectorMessage,
            null,
            FriendSelectorFilters,
            excludeIds,
            maxRecipients,
            FriendSelectorData,
            FriendSelectorTitle,
            Callback
        );
    }
    #endregion

    #region FB.AppRequest() Direct Request

    public string DirectRequestTitle = "";
    public string DirectRequestMessage = "Herp";
    private string DirectRequestTo = "";

    private void CallAppRequestAsDirectRequest()
    {
        if (DirectRequestTo == "")
        {
            throw new ArgumentException("\"To Comma Ids\" must be specificed", "to");
        }
        FB.AppRequest(
            DirectRequestMessage,
            DirectRequestTo.Split(','),
            "",
            null,
            null,
            "",
            DirectRequestTitle,
            Callback
        );
    }

    #endregion

    #region FB.Feed() example

    public string FeedToId = "";
    public string FeedLink = "";
    public string FeedLinkName = "";
    public string FeedLinkCaption = "";
    public string FeedLinkDescription = "";
    public string FeedPicture = "";
    public string FeedMediaSource = "";
    public string FeedActionName = "";
    public string FeedActionLink = "";
    public string FeedReference = "";
    public bool IncludeFeedProperties = false;
    private Dictionary<string, string[]> FeedProperties = new Dictionary<string, string[]>();

    private void CallFBFeed()
    {
        Dictionary<string, string[]> feedProperties = null;
        if (IncludeFeedProperties)
        {
            feedProperties = FeedProperties;
        }
        FB.Feed(
            toId: FeedToId,
            link: FeedLink,
            linkName: FeedLinkName,
            linkCaption: FeedLinkCaption,
            linkDescription: FeedLinkDescription,
            picture: FeedPicture,
            mediaSource: FeedMediaSource,
            actionName: FeedActionName,
            actionLink: FeedActionLink,
            reference: FeedReference,
            properties: feedProperties,
            callback: Callback
        );
    }

	public void BragAboutLevel(string currentLevel){
		string appLink;
		appLink = "http://www.nogirlsallowedgame.com";
		FbDebug.Log("onBragClicked");
		FB.Feed(                                                                                                                 
	        linkCaption: "I just beat " + currentLevel + " in No Girls Allowed! How far can you get?",               
	        picture: "https://lh5.googleusercontent.com/-qpiXZuNrSo0/UoEPEl19pWI/AAAAAAAAKFw/cG0NzmH4C1E/h120/app_icon.png",                                                     
	        linkName: "I'm Dominating in No Girls Allowed!",                                                                 
	        //link: "https://apps.facebook.com/" + FB.AppId + "/?challenge_brag=" + (FB.IsLoggedIn ? FB.UserId : "guest")  
	        link: appLink,
	        callback: FeedCallback
	        );
	}
	
	public void BragAboutItem(string thisItem){
		string appLink;
		appLink = "http://www.nogirlsallowedgame.com";
		FbDebug.Log("onBragClicked");                                                                                            
		FB.Feed(                                                                                                                 
		        linkCaption: "I just unlocked " + thisItem + " in No Girls Allowed! Have you tried it yet?",
		        picture: "https://lh5.googleusercontent.com/-qpiXZuNrSo0/UoEPEl19pWI/AAAAAAAAKFw/cG0NzmH4C1E/h120/app_icon.png",                                                     
		        linkName: "I'm Dominating in No Girls Allowed!",                                                                 
		        //link: "https://apps.facebook.com/" + FB.AppId + "/?challenge_brag=" + (FB.IsLoggedIn ? FB.UserId : "guest")  
		        link: appLink,
		        callback: FeedCallback
		        );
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
        FB.API(ApiQuery, Facebook.HttpMethod.GET, Callback);
    }

    #endregion

    #region FB.GetDeepLink() example

    private void CallFBGetDeepLink()
    {
        FB.GetDeepLink(Callback);
    }

    #endregion

    #region FB.AppEvent.LogEvent example

    public float PlayerLevel = 1.0f;

    public void CallAppEventLogEvent()
    {
        var parameters = new Dictionary<string, object>();
        parameters[Facebook.FBAppEventParameterName.Level] = "Player Level";
        FB.AppEvents.LogEvent(Facebook.FBAppEventName.AchievedLevel, PlayerLevel, parameters);
        PlayerLevel++;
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
        if (CenterHorizontal && CenterVertical)
        {
            FB.Canvas.SetResolution(width, height, false, 0, FBScreen.CenterVertical(), FBScreen.CenterHorizontal());
        } 
        else if (CenterHorizontal) 
        {
            FB.Canvas.SetResolution(width, height, false, 0, FBScreen.Top(top), FBScreen.CenterHorizontal());
        } 
        else if (CenterVertical)
        {
            FB.Canvas.SetResolution(width, height, false, 0, FBScreen.CenterVertical(), FBScreen.Left(left));
        }
        else
        {
            FB.Canvas.SetResolution(width, height, false, 0, FBScreen.Top(top), FBScreen.Left(left));
        }
    }

    #endregion

    #region GUI

    private string status = "Ready";

    private string lastResponse = "";
    public GUIStyle textStyle = new GUIStyle();
    private Texture2D lastResponseTexture;

    private Vector2 scrollPosition = Vector2.zero;
#if UNITY_IOS || UNITY_ANDROID
    int buttonHeight = 60;
    int mainWindowWidth = Screen.width - 30;
    int mainWindowFullWidth = Screen.width;
#else
    int buttonHeight = 24;
    int mainWindowWidth = 500;
    int mainWindowFullWidth = 530;
#endif

    private int TextWindowHeight
    {
        get
        {
#if UNITY_IOS || UNITY_ANDROID
            return IsHorizontalLayout() ? Screen.height : 85;
#else
        return Screen.height;
#endif
        }
    }

    void Awake()
    {
        textStyle.alignment = TextAnchor.UpperLeft;
        textStyle.wordWrap = true;
        textStyle.padding = new RectOffset(10, 10, 10, 10);
        textStyle.stretchHeight = true;
        textStyle.stretchWidth = false;
		
		myGUIStyle.fontSize = 34;
		myGUIStyle.normal.textColor = Color.black;
		myGUIStyle.alignment = TextAnchor.UpperCenter;
		myGUIStyle.font = myFont;
		
		smallGUIStyle.fontSize = 28;
		smallGUIStyle.normal.textColor = Color.black;
		smallGUIStyle.alignment = TextAnchor.UpperCenter;
		smallGUIStyle.font = myFont;

        FeedProperties.Add("key1", new[] { "valueString1" });
        FeedProperties.Add("key2", new[] { "valueString2", "http://www.facebook.com" });

		GameObject.DontDestroyOnLoad(this.gameObject);

    }

    void OnGUI(){
		float rx = Screen.width / native_width;
		float ry = Screen.height / native_height;
		GUI.matrix = Matrix4x4.TRS(new Vector3(0,0,0), Quaternion.identity, new Vector3(rx,ry,1));
		
		if(fbActive){
			overlayActive = true;
			GUI.DrawTexture(new Rect(0, 0, 1280, 720), overlayTex, ScaleMode.ScaleToFit, true, 1.78f);
			if(fbLoggedIn == true){
				GUI.DrawTexture(new Rect(((native_width/2)-360), 100, 720, 520), popUpBGTex, ScaleMode.ScaleToFit, true, 1.5f);
				GUI.Label (new Rect(((native_width/2) - 200), 150, 400, 40), "You're logged into Facebook. Want out?", myGUIStyle);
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

		/*
        if (IsHorizontalLayout())
        {
            GUILayout.BeginHorizontal();
            GUILayout.BeginVertical();
        }
        GUILayout.Space(5);
        GUILayout.Box("Status: " + status, GUILayout.MinWidth(mainWindowWidth));

#if UNITY_IOS || UNITY_ANDROID
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Moved)
        {
            scrollPosition.y += Input.GetTouch(0).deltaPosition.y;
        }
#endif

        scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.MinWidth(mainWindowFullWidth));
        GUILayout.BeginVertical();
        GUI.enabled = !isInit;
        if (Button("FB.Init"))
        {
            CallFBInit();
            status = "FB.Init() called with " + FB.AppId;
        }

        GUILayout.BeginHorizontal();

        GUI.enabled = isInit;
        if (Button("Login"))
        {
            CallFBLogin();
            status = "Login called";
        }

#if UNITY_IOS || UNITY_ANDROID
        GUI.enabled = FB.IsLoggedIn;
        if (Button("Logout"))
        {
            CallFBLogout();
            status = "Logout called";
        }
        GUI.enabled = isInit;
#endif
        GUILayout.EndHorizontal();

#if UNITY_IOS || UNITY_ANDROID
        if (Button("Publish Install"))
        {
            CallFBPublishInstall();
            status = "Install Published";
        }
#endif

        GUI.enabled = FB.IsLoggedIn;
        GUILayout.Space(10);
        LabelAndTextField("Title (optional): ", ref FriendSelectorTitle);
        LabelAndTextField("Message: ", ref FriendSelectorMessage);
        LabelAndTextField("Exclude Ids (optional): ", ref FriendSelectorExcludeIds);
        LabelAndTextField("Filters (optional): ", ref FriendSelectorFilters);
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
#if UNITY_IOS || UNITY_ANDROID
        if (Button("Log FB App Event"))
        {
            status = "Logged FB.AppEvent";
            CallAppEventLogEvent();
        }
#endif

#if UNITY_WEBPLAYER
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
#endif

        GUILayout.Space(10);

        GUILayout.EndVertical();
        GUILayout.EndScrollView();

        if (IsHorizontalLayout())
        {
            GUILayout.EndVertical();
        }
        GUI.enabled = true;

        var textAreaSize = GUILayoutUtility.GetRect(640, TextWindowHeight);

        GUI.TextArea(
            textAreaSize,
            string.Format(
                " AppId: {0} \n Facebook Dll: {1} \n UserId: {2}\n IsLoggedIn: {3}\n AccessToken: {4}\n AccessTokenExpiresAt: {5}\n {6}",
                FB.AppId,
                (isInit) ? "Loaded Successfully" : "Not Loaded",
                FB.UserId,
                FB.IsLoggedIn,
                FB.AccessToken,
                FB.AccessTokenExpiresAt,
                lastResponse
            ), textStyle);

        if (lastResponseTexture != null)
        {
            var texHeight = textAreaSize.y + 200;
            if (Screen.height - lastResponseTexture.height < texHeight)
            {
                texHeight = Screen.height - lastResponseTexture.height;
            }
            GUI.Label(new Rect(textAreaSize.x + 5, texHeight, lastResponseTexture.width, lastResponseTexture.height), lastResponseTexture);
        }

        if (IsHorizontalLayout())
        {
            GUILayout.EndHorizontal();
        }
        */
    }

    void Callback(FBResult result)
    {
        lastResponseTexture = null;
        // Some platforms return the empty string instead of null.
        if (!String.IsNullOrEmpty(result.Error)){
            lastResponse = "Error Response:\n" + result.Error;
		}
        else if (!ApiQuery.Contains("/picture")){
            lastResponse = "Success Response:\n" + result.Text;
		}
        else
        {
            lastResponseTexture = result.Texture;
            lastResponse = "Success Response:\n";
        }
    }

	public void InitScreenshot(){
		status = "Take screenshot";		
		StartCoroutine(TakeScreenshot());
	}

	void FeedCallback(FBResult result)
	{	
		Debug.Log ("Result: " + result.Text);
		lastResponseTexture = null;

		if(result.Text.IndexOf("{\"cancelled\":true}") != -1){
			fbActive = false;
		}else{
			if (!String.IsNullOrEmpty(result.Error)){
				lastResponse = "Error Response:\n" + result.Error;
			}
			else if (!ApiQuery.Contains("/picture")){
				//xmlText = System.IO.File.ReadAllText(Application.persistentDataPath + "/Status.xml");
				//reader = new TinyXmlReaderCS(xmlText);
				//reader.Write(PlayerPrefs.GetInt ("money").ToString(),(PlayerPrefs.GetInt ("money") + bonusMoney).ToString(), "money", "/Status.xml");
				PlayerPrefs.SetInt("money", PlayerPrefs.GetInt("money") + bonusMoney);
				fbPosted = true;
				lastResponse = "Success Response:\n" + result.Text;
			}
			else{
				//xmlText = System.IO.File.ReadAllText(Application.persistentDataPath + "/Status.xml");
				//reader = new TinyXmlReaderCS(xmlText);
				//reader.Write(PlayerPrefs.GetInt ("money").ToString(),(PlayerPrefs.GetInt ("money") + bonusMoney).ToString(), "money", "/Status.xml");
				PlayerPrefs.SetInt("money", PlayerPrefs.GetInt("money") + bonusMoney);
				fbPosted = true;
				lastResponseTexture = result.Texture;
				lastResponse = "Success Response:\n";
			}
		}
	}

    public IEnumerator TakeScreenshot() 
    {
        yield return new WaitForEndOfFrame();

        var width = Screen.width;
        var height = Screen.height;
        var tex = new Texture2D(width, height, TextureFormat.RGB24, false);
        // Read screen contents into the texture
        tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        tex.Apply();
        byte[] screenshot = tex.EncodeToPNG();

        var wwwForm = new WWWForm();
        wwwForm.AddBinaryData("image", screenshot, "InteractiveConsole.png");
        wwwForm.AddField("message", "Check out where I rank in No Girls Allowed! How are you doing?");

        FB.API("me/photos", Facebook.HttpMethod.POST, Callback, wwwForm);
    }

    private bool Button(string label)
    {
        return GUILayout.Button(
          label, 
          GUILayout.MinHeight(buttonHeight), 
          GUILayout.MaxWidth(mainWindowWidth)
        );
    }

    private void LabelAndTextField(string label, ref string text)
    {
        GUILayout.BeginHorizontal();
        GUILayout.Label(label, GUILayout.MaxWidth(150));
        text = GUILayout.TextField(text);
        GUILayout.EndHorizontal();
    }

    private bool IsHorizontalLayout()
    {
#if UNITY_IOS || UNITY_ANDROID
        return Screen.orientation == ScreenOrientation.Landscape;
#else
        return true;
#endif
    }

    #endregion
}

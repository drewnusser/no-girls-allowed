using UnityEngine;
using System;
using System.Collections;
using System.Threading;
using UnityEngine.SocialPlatforms;
using System.Text.RegularExpressions;
using com.shephertz.app42.paas.sdk.csharp;
using com.shephertz.app42.paas.sdk.csharp.game;
using com.shephertz.app42.paas.sdk.csharp.social;
using System.Collections.Generic;
using Facebook.Unity;

public class FBLeaderBoard : MonoBehaviour {

	//===============Initialising Callbacks============================
	LeaderBoardCallBack callback = new LeaderBoardCallBack();
	SaveCallback saveCallback = new SaveCallback();
	GlobalLeaderBoard globalLBCallBack = new GlobalLeaderBoard();
	//===============Initialising Callbacks============================

	AppConstant constants = new AppConstant();
	Dictionary <string , object> dist = new Dictionary<string, object>();

	ServiceAPI sp = null;
	ScoreBoardService scoreBoardService = null;
	private static FBLeaderBoard con = null;

	private Vector2 scrollPosition = Vector2.zero;
	private bool app42 = true;
	public string scoreFromTxtFld;
	public static string defaultLoadingMessage;
	
	SocialService App42socialService = null;
	
	float native_width = 1280.0f;
	float native_height = 720.0f;
	public Texture lbGlobalTex;
	public Texture lbFriendsTex;
	public Texture bgTex;
	public GUISkin mySkin;
	GUIStyle smallHeadGUIStyle = new GUIStyle();
	GUIStyle headerGUIStyle = new GUIStyle();
	GUIStyle usernameGUIStyle = new GUIStyle();
	GUIStyle backupStyle = new GUIStyle();
	GUIStyle myGUIStyle = new GUIStyle();
	public Font myFont;
	Rect unRect = new Rect(20, 6, 50, 25);
	Rect moneyRect = new Rect(20, 35, 200, 45);
	string username;
	int money;
	int muted;
	public Texture soundTex;
	public Texture muteTex;
	public Texture whiteBGTex;
	public Texture backButtonTex;
	public Texture fbBorderTex;
	public Texture upArrowTex;
	public Texture downArrowTex;
	string currentLeaderBoard;
	GameObject FBConsole;
	InteractiveConsole FBScript;
	
	bool xPosOK;
	bool yPosOK;
	bool touchCountSet;
	bool positionSet;
	Vector2 startPosition;
	public int listCount;
	public bool listCountSet;


	// Use this for initialization
	void Start () {
		FBConsole = GameObject.FindGameObjectWithTag("FacebookConsole");
		FBScript = FBConsole.GetComponent<InteractiveConsole>();
		currentLeaderBoard = "Friends";
		muted = PlayerPrefs.GetInt("muted");
		if(muted == 1){
			AudioListener.volume = 0.0f;
			Mute ();
		}
		username = PlayerPrefs.GetString ("username");
		money = PlayerPrefs.GetInt ("money");
		App42socialService = App42API.BuildSocialService (); // Initializing Social Service.
		App42socialService.LinkUserFacebookAccount(AccessToken.CurrentAccessToken.UserId, AccessToken.CurrentAccessToken.TokenString, new UnityCallBack());
		defaultLoadingMessage = "Please Wait...";
		SaveScoreForFacebookUser(AccessToken.CurrentAccessToken.UserId, PlayerPrefs.GetInt ("level").ToString());

		usernameGUIStyle.fontSize = 34;
		usernameGUIStyle.normal.textColor = Color.black;
		usernameGUIStyle.font = myFont;

		headerGUIStyle.fontSize = 100;
		headerGUIStyle.normal.textColor = Color.black;
		headerGUIStyle.font = myFont;
		headerGUIStyle.alignment = TextAnchor.UpperCenter;
		
		smallHeadGUIStyle.fontSize = 30;
		smallHeadGUIStyle.normal.textColor = Color.black;
		smallHeadGUIStyle.font = myFont;

		//CallFBInit();
		//Debug.Log ("Ah yes, here we are: " + AccessToken.CurrentAccessToken.UserId + " " + AccessToken.CurrentAccessToken.TokenString);

	}
	
	// Update is called once per frame
	void Update () {	
		if(AppConstant.GetSaved())
		{
			defaultLoadingMessage = "SuccessFully Saved...";
			AppConstant.SetSaved(false);
			ShowApp42LeaderBoard(AccessToken.CurrentAccessToken.TokenString);
			defaultLoadingMessage = "";
			LeaderBoardCallBack.fList = new List<object>();
		}
		/*
		if(AccessToken.CurrentAccessToken.TokenString !="" && app42)
		{
			app42 = false;
			ShowApp42LeaderBoard(AccessToken.CurrentAccessToken.TokenString);
			LeaderBoardCallBack.fList = new List<object>();
		}*/

		if(Input.GetKeyDown(KeyCode.Escape) || Input.GetButtonDown("Cancel")) {
			Application.LoadLevel("InsideFort");
		}
		
		if(Input.touchCount == 1){
			if(touchCountSet == true){
				touchCountSet = false;
			}
			//Debug.Log (Input.GetTouch(0).deltaPosition.y);
			if(Input.GetTouch(0).position.x > (Screen.width * .25) && Input.GetTouch(0).position.x < (Screen.width * .75)){
				xPosOK = true;
			}
			if(Input.GetTouch(0).position.y > (Screen.height * .15) && Input.GetTouch(0).position.y < (Screen.height * .85)){
				yPosOK = true;
			}
			
			if(Input.GetTouch(0).phase == TouchPhase.Moved && xPosOK && yPosOK){
				
				scrollPosition.y += Input.GetTouch(0).deltaPosition.y * 2;
			}
		}
		if(Input.touchCount == 0 && touchCountSet == false){
			xPosOK = false;
			yPosOK = false;
			touchCountSet = true;
		}

	}

	void OnGUI()
	{		
		float rx = Screen.width / native_width;
		float ry = Screen.height / native_height;
		GUI.matrix = Matrix4x4.TRS(new Vector3(0,0,0), Quaternion.identity, new Vector3(rx,ry,1));
		
		GUI.DrawTexture(new Rect(255, 0, 800, 750), bgTex, ScaleMode.ScaleToFit, true, 1.1f);
		GUI.DrawTexture(new Rect(295, 70, 700, 660), whiteBGTex, ScaleMode.ScaleToFit, true, 1.2f);
		
		GUI.skin = mySkin;

		GUI.Label (new Rect(560, 30, 150, 50), currentLeaderBoard, headerGUIStyle);

		DrawOutline(unRect, username, Color.black, Color.white);
		DrawOutline(moneyRect, "$" + PlayerPrefs.GetInt("money").ToString(), Color.black, Color.white);

		if(GUI.Button(new Rect(300, 50, 80, 80), backButtonTex, myGUIStyle)){
			Application.LoadLevel ("InsideFort");
		};

		GUI.DrawTexture(new Rect(565, 180, 150, 15), upArrowTex, ScaleMode.ScaleToFit, true, 10.0f);
		GUI.DrawTexture(new Rect(565, 590, 150, 15), downArrowTex, ScaleMode.ScaleToFit, true, 10.0f);
		
		GUI.Label(new Rect(380, 140, 150, 50), "RANK", smallHeadGUIStyle);
		GUI.Label(new Rect(530, 140, 150, 50), "IMAGE", smallHeadGUIStyle);
		GUI.Label(new Rect(680, 140, 150, 50), "NAME", smallHeadGUIStyle);
		GUI.Label(new Rect(830, 140, 150, 50), "LEVEL", smallHeadGUIStyle);

		//GUILayout.BeginArea(new Rect (325,205,750,600));


		//GUILayout.BeginVertical();

		/*
		if	(GUILayout.Button("Connect", GUILayout.Height(30),GUILayout.Width(510)))
		{
			defaultLoadingMessage = "Please Wait...";
			CallFBInit();
		}*/
		
		if(LeaderBoardCallBack.GetFList().Count > 0){
			listCount = LeaderBoardCallBack.GetFList().Count;
			listCountSet = true;
		}
		scrollPosition = GUI.BeginScrollView (new Rect (320,190,640,400), scrollPosition, new Rect (0, 0, 640, (listCount * 120)), false, true);


		for(int i = 0; i < LeaderBoardCallBack.GetFList().Count; i++)
		{
			IList<object> details = (IList<object>)LeaderBoardCallBack.GetFList()[i];
			GUI.BeginGroup (new Rect(0,i * 120,640,120));
			GUI.Label(new Rect(0,20,150,120), details[0].ToString());
			if(dist.ContainsKey(details[2].ToString())){
				Texture2D tex = (Texture2D)dist[details[2].ToString()];
				//GUI.Box (new Rect(0,0,150,100), "");
				GUI.DrawTexture(new Rect(180, 20, 100, 100), tex, ScaleMode.ScaleToFit, true, 1.0f);
				GUI.DrawTexture(new Rect(180, 20, 100, 100), fbBorderTex, ScaleMode.ScaleToFit, true, 1.0f);
				//GUILayout.Box();
			}
			
			GUI.Label(new Rect(320,20,150,120), details[2].ToString());
			GUI.Label(new Rect(460,20,150,120), details[3].ToString());

			GUI.EndGroup();
		}
		GUI.Label(new Rect(0, 0, 640, 100), defaultLoadingMessage);		
		GUI.EndScrollView();
	//	scoreFromTxtFld = GUILayout.TextField(scoreFromTxtFld, 4, GUILayout.Height(30),GUILayout.Width(510));
	//	if	(GUILayout.Button("Save Score", GUILayout.Height(30),GUILayout.Width(510)))
	//	{
	//		defaultLoadingMessage = "Saving Score...";
	//		scoreFromTxtFld = Regex.Replace(scoreFromTxtFld, @"[^0-9]", "");
	//
	//		SaveScoreForFacebookUser(AccessToken.CurrentAccessToken.UserId, scoreFromTxtFld);
	//	}
		/*
		if	(GUILayout.Button("Global LeaderBoard", GUILayout.Height(30),GUILayout.Width(510)))
		{
			defaultLoadingMessage = "Please Wait...";
			ShowApp42GlobalLeaderBoard();
		}
		*/
		if(GUI.Button (new Rect(405, 600, 200, 65), lbFriendsTex, myGUIStyle)){
			defaultLoadingMessage = "Please Wait...";
			currentLeaderBoard = "Friends";
			listCountSet = false;
			Application.LoadLevel(Application.loadedLevel);
			//ShowApp42LeaderBoard(AccessToken.CurrentAccessToken.TokenString);
		}
		if(GUI.Button (new Rect(685, 600, 200, 65), lbGlobalTex, myGUIStyle)){
			defaultLoadingMessage = "Please Wait...";
			currentLeaderBoard = "Global";
			listCountSet = false;
			ShowApp42GlobalLeaderBoard();
		}
		//GUILayout.EndVertical();
		//GUILayout.EndArea();

		//mute button	
		if(muted == 0){
			if(GUI.Button(new Rect(1190, 43, 65, 65), soundTex, myGUIStyle)){
				Mute();
			}
		}
		if(muted == 1){
			if(GUI.Button(new Rect(1190, 43, 65, 65), muteTex, myGUIStyle)){
				UnMute();
			}
		}

	}//OnGUI End.
	
	void Mute(){
		AudioListener.volume = 0.0f;
		muted = 1;
		PlayerPrefs.SetInt("muted", 1);
	}
	
	void UnMute(){
		AudioListener.volume = 10.0f;
		muted = 0;
		PlayerPrefs.SetInt("muted", 0);
	}

	public void ShowApp42LeaderBoard(string fbAccessToken)
	{
		sp = AppConstant.GetServce();
		scoreBoardService = AppConstant.GetScoreService(sp);
		scoreBoardService.GetTopNRankersFromFacebook(constants.GameName, fbAccessToken, 20, callback);
	}

	public void ShowApp42GlobalLeaderBoard()
	{
		sp = AppConstant.GetServce();
		scoreBoardService = AppConstant.GetScoreService(sp); // Initializing scoreBoardService.
		scoreBoardService.GetTopNRankers(constants.GameName, 20, globalLBCallBack);
	}

	public void SaveScoreForFacebookUser(string userId, string score)
	{
		if(userId =="" || userId==null){
			defaultLoadingMessage = "Please Login to Facebook \nTo Save Score...";
		}

		if(score =="" || score==null){
			defaultLoadingMessage = "Please Enter Score \nValue...";
		}

		sp = AppConstant.GetServce();
		scoreBoardService = AppConstant.GetScoreService(sp);
		scoreBoardService.SaveUserScore(constants.GameName, userId, Convert.ToDouble(PlayerPrefs.GetInt ("level")), saveCallback);
	}

	private bool isInit = false;

	//==============FB_INIT==============================
	private void CallFBInit()
	{
		FB.Init(OnInitComplete, OnHideUnity);
	}
	
	private void OnInitComplete()
	{
		isInit = true;
		GUI.enabled = isInit && !FB.IsLoggedIn;
		CallFBLogin();
		defaultLoadingMessage = "Loading Data \nPlease Wait ...";
	}
	
	private void OnHideUnity(bool isGameShown)
	{
		Debug.Log("Is game showing? " + isGameShown);
	}
	
	private void CallFBLogin()
	{
		defaultLoadingMessage = "";
		var readPerms = new List<string>() { "email", "public_profile", "user_friends" };
		FB.LogInWithReadPermissions(readPerms);
		var perms = new List<string>() { "publish_actions" };
		FB.LogInWithPublishPermissions(perms);
	}
	//==============FB_INIT==============================


	public static FBLeaderBoard GetInstance ()
	{
		if (con == null) {
			con = (new GameObject ("FBLeaderBoard")).AddComponent<FBLeaderBoard> ();
			return con;
		} else {
			return con;
		}
		
	}

	IEnumerator ShowAllImages (string uri, string userName)
	{
		IEnumerator e = executeShowAll (uri,userName);
		while (e.MoveNext())
		{
			yield return e.Current;
		}
	}
	

	public string ExecuteShow (string url ,string userName)
	{
		string responseFromApp42 = null;
		StartCoroutine (ShowAllImages (url,userName));
		return responseFromApp42;
	}
	
	void Awake ()
	{
		// First we check if there are any other instances conflicting
		if (con != null && con != this) {
			// If that is the case, we destroy other instances
			Destroy (gameObject);
		}
		
		// Here we save our singleton instance
		con = this;
		
		// Furthermore we make sure that we don't destroy between scenes (this is optional)

		//DontDestroyOnLoad (gameObject);

	}
	/*
	void OnLevelWasLoaded(int newLevel){
		if(newLevel != 7){
			Destroy (gameObject);
		}
	}*/

	

	IEnumerator executeShowAll (string url, string userName)
	{
		WWW www = new WWW (url);
		while (!www.isDone) 
		{
			yield return null;  
		}
		if (www.isDone)
		{
			if(!dist.ContainsKey(userName))
			{
				dist.Add(userName,www.texture);
			}
			defaultLoadingMessage = "";
		}
		
	}
	//draw text of a specified color, with a specified outline color
	void DrawOutline(Rect position, string text, Color outColor, Color inColor){
		backupStyle = usernameGUIStyle;
		usernameGUIStyle.normal.textColor = outColor;
		position.x--;
		GUI.Label(position, text, usernameGUIStyle);
		position.x +=2;
		GUI.Label(position, text, usernameGUIStyle);
		position.x--;
		position.y--;
		GUI.Label(position, text, usernameGUIStyle);
		position.y +=2;
		GUI.Label(position, text, usernameGUIStyle);
		position.y--;
		usernameGUIStyle.normal.textColor = inColor;
		GUI.Label(position, text, usernameGUIStyle);
		usernameGUIStyle = backupStyle;
	}

	public class UnityCallBack : App42CallBack
	{
		com.shephertz.app42.paas.sdk.csharp.social.Social social;
		public void OnSuccess(object response)
		{
			social = (com.shephertz.app42.paas.sdk.csharp.social.Social) response;    
			App42Log.Console("userName is" + social.GetUserName()); 
			App42Log.Console("fb Access Token is" + social.GetFacebookAccessToken());
		}
		public void OnException(Exception e)
		{
			App42Log.Console("Exception : " + e);
		}
	}

}
//-----------------------------------------------------------------
//  Copyright 2013 Alex McAusland and Ballater Creations
//  All rights reserved
//  www.outlinegames.com
//-----------------------------------------------------------------
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using Unibill.Demo;

/// <summary>
/// An example of basic Unibill functionality.
/// </summary>
[AddComponentMenu("Unibill/UnibillDemo")]
public class UnibillDemo : MonoBehaviour {
	
	float native_width = 1280.0f;
	float native_height = 720.0f;
    private ComboBox box;
    private GUIContent[] comboBoxList;
    private GUIStyle listStyle;
    private int selectedItemIndex;
    private PurchasableItem[] items;
	public Texture moneyStackTex;
	public GUIStyle headerGUIStyle;
	public GUIStyle centerGUIStyle;
	public GUIStyle myGUIStyle;
	public Texture buyButtonTex;
	public Texture buyButtonGrayTex;
	public Texture checkMarkTex;
	public Texture binocularsTex;
	public Texture couchTex;
	public Texture rosebushTex;
	public Texture premiumTex;
	public AudioClip audioChaChing;
	
	public Texture cardIconTex;
	public Texture powerCardTex;
	public Texture popCardTex;
	public Texture healthCardTex;
	public Texture spreadCardTex;
	public Texture timeCardTex;
	public Texture slowCardTex;

	public Texture upArrowTex;
	public Texture downArrowTex;

	public Texture restorePurchasesTex;
	public Texture whiteBGTex;
	public Texture backButtonTex;
	public Texture storeBGTex;
	public Texture overlayTex;
    public Font myFont;
	public int unlockedPremium;
	public int unlockedRosebush;
	public int unlockedBinoculars;
	public int unlockedCouch;
	public GUISkin mySkin;
	public string xmlText;
	public string cardXmlText;
	public int numPowerCards;
	public int numPopCards;
	public int numHealthCards;
	public int numSlowCards;
	public int numSpreadCards;
	public int numTimeCards;
	string username;
	string[] cardNameArray = new string[] {"PowerCard","HealthCard","TimeCard","SpreadCard","SlowCard","PopCard"};
	GUIStyle alignLeftGUIStyle;
	GUIStyle style;
	Rect unRect = new Rect(20, 6, 50, 25);
	Rect moneyRect = new Rect(20, 35, 200, 45);
	GUIStyle usernameGUIStyle = new GUIStyle();
	GUIStyle backupStyle = new GUIStyle();
	int itemCounter;
	bool xPosOK;
	bool yPosOK;
	bool touchCountSet;
	bool positionSet;
	Vector2 startPosition;
	
	Vector2 scrollPosition = Vector2.zero;
	int muted;
	public Texture soundTex;
	public Texture muteTex;
	
	GameObject FBConsole;
	InteractiveConsole FBScript;
	public bool sharingActive;
	string itemString;
	bool overlayActive;
	public Texture bragBGTex;
	public Texture closeBtnTex;
	public Texture facebookLoginTex;
	public Texture facebookShareTex;
	public Texture facebookShareGrayTex;

	void Start () {
		muted = PlayerPrefs.GetInt("muted");
		if(muted == 1){
			AudioListener.volume = 0.0f;
			Mute ();
		}
		
		FBConsole = GameObject.FindGameObjectWithTag("FacebookConsole");
		FBScript = FBConsole.GetComponent("InteractiveConsole") as InteractiveConsole;
		headerGUIStyle.fontSize = 30;
		headerGUIStyle.alignment = TextAnchor.UpperCenter;
		centerGUIStyle.alignment = TextAnchor.UpperCenter;
		centerGUIStyle.fontSize = 26;
		unlockedPremium = PlayerPrefs.GetInt ("unlockedPremium");
		unlockedRosebush = PlayerPrefs.GetInt ("unlockedRosebush");
		unlockedBinoculars = PlayerPrefs.GetInt ("unlockedBinoculars");
		unlockedCouch = PlayerPrefs.GetInt ("unlockedCouch");
		username = PlayerPrefs.GetString ("username");
		numPowerCards = PlayerPrefs.GetInt ("PowerCard");
		numPopCards = PlayerPrefs.GetInt ("PopCard");
		numHealthCards = PlayerPrefs.GetInt ("HealthCard");
		numSlowCards = PlayerPrefs.GetInt ("SlowCard");
		numSpreadCards = PlayerPrefs.GetInt ("SpreadCard");
		numTimeCards = PlayerPrefs.GetInt ("TimeCard");
		usernameGUIStyle.fontSize = 34;

        if (UnityEngine.Resources.Load ("unibillInventory.json") == null) {
            Debug.LogError("You must define your purchasable inventory within the inventory editor!");
            this.gameObject.SetActive(false);
            return;
        }

        // We must first hook up listeners to Unibill's events.
        Unibiller.onBillerReady += onBillerReady;
        Unibiller.onTransactionsRestored += onTransactionsRestored;
        Unibiller.onPurchaseCancelled += onCancelled;
	    Unibiller.onPurchaseFailed += onFailed;
		Unibiller.onPurchaseCompleteEvent += onPurchased;

        // Now we're ready to initialise Unibill.
        Unibiller.Initialise();

        initCombobox();
    }
    
    /// <summary>
    /// This will be called when Unibill has finished initialising.
    /// </summary>
    private void onBillerReady(UnibillState state) {
        UnityEngine.Debug.Log("onBillerReady:" + state);
    }

    /// <summary>
    /// This will be called after a call to Unibiller.restoreTransactions().
    /// </summary>
    private void onTransactionsRestored (bool success) {
        Debug.Log("Transactions restored.");
    }

    /// <summary>
    /// This will be called when a purchase completes.
    /// </summary>
	private void onPurchased(PurchaseEvent e) {
        Debug.Log("Purchase OK: " + e.PurchasedItem.Id);
		Debug.Log(string.Format ("{0} has now been purchased {1} times.", e.PurchasedItem.name, Unibiller.GetPurchaseCount(e.PurchasedItem)));

		if(e.PurchasedItem.name == "$1000"){
			PlayerPrefs.SetInt ("money", PlayerPrefs.GetInt ("money") + 1000);
		}
		else if(e.PurchasedItem.name == "$5000"){
			PlayerPrefs.SetInt ("money", PlayerPrefs.GetInt ("money") + 5000);
		}
		else if(e.PurchasedItem.name == "$10000"){
			PlayerPrefs.SetInt ("money", PlayerPrefs.GetInt ("money") + 10000);
		}
		else if(e.PurchasedItem.name == "Card Combo Pack"){
			for(int cardCounter = 0; cardCounter < cardNameArray.Length; cardCounter++){
				PlayerPrefs.SetInt (cardNameArray[cardCounter], PlayerPrefs.GetInt (cardNameArray[cardCounter]) + 3);
			}
		}
		else if(e.PurchasedItem.name == "3 Power Cards"){
			PlayerPrefs.SetInt ("PowerCard", PlayerPrefs.GetInt ("PowerCard") + 3);
		}
		else if(e.PurchasedItem.name == "3 Health Cards"){
			PlayerPrefs.SetInt ("HealthCard", PlayerPrefs.GetInt ("HealthCard") + 3);
		}
		else if(e.PurchasedItem.name == "3 Popularity Cards"){
			PlayerPrefs.SetInt ("PopCard", PlayerPrefs.GetInt ("PopCard") + 3);
		}
		else if(e.PurchasedItem.name == "3 Time Cards"){
			PlayerPrefs.SetInt ("TimeCard", PlayerPrefs.GetInt ("TimeCard") + 3);
		}
		else if(e.PurchasedItem.name == "3 Slow Cards"){
			PlayerPrefs.SetInt ("SlowCard", PlayerPrefs.GetInt ("SlowCard") + 3);
		}
		else if(e.PurchasedItem.name == "3 Spread Cards"){
			PlayerPrefs.SetInt ("SpreadCard", PlayerPrefs.GetInt ("SpreadCard") + 3);
		}
		else if(e.PurchasedItem.name == "Binoculars"){
			PlayerPrefs.SetInt ("unlockedBinoculars", 1);
			unlockedBinoculars = 1;
		}
		else if(e.PurchasedItem.name == "Unlock Premium Version"){
			PlayerPrefs.SetInt ("unlockedPremium", 1);
			unlockedPremium = 1;
		}
		else if(e.PurchasedItem.name == "Rosebush"){
			PlayerPrefs.SetInt ("unlockedRosebush", 1);
			unlockedRosebush = 1;
		}
		else if(e.PurchasedItem.name == "Busted-up Couch"){
			PlayerPrefs.SetInt ("unlockedCouch", 1);
			unlockedCouch = 1;
		}

		
		ShowSharingScreen(e.PurchasedItem.name);

    }

    /// <summary>
    /// This will be called if a user opts to cancel a purchase
    /// after going to the billing system's purchase menu.
    /// </summary>
    private void onCancelled(PurchasableItem item) {
        Debug.Log("Purchase cancelled: " + item.Id);
    }
    
    /// <summary>
    /// This will be called is an attempted purchase fails.
    /// </summary>
    private void onFailed(PurchasableItem item) {
    Debug.Log("Purchase failed: " + item.Id);
    }

    private void initCombobox() {
        box = new ComboBox();
        items = Unibiller.AllPurchasableItems;
        comboBoxList = new GUIContent[items.Length];
        for (int t = 0; t < items.Length; t++) {
            comboBoxList[t] = new GUIContent(string.Format("{0} - {1}", items[t].localizedTitle, items[t].localizedPriceString));
        }
        
        listStyle = new GUIStyle();
        listStyle.font = myFont;
        listStyle.normal.textColor = Color.white; 
        listStyle.onHover.background =
    	listStyle.hover.background = new Texture2D(2, 2);
        listStyle.padding.left =
    	listStyle.padding.right =
        listStyle.padding.top =
        listStyle.padding.bottom = 4;

    }

	public void Update() {
		if(Input.GetKeyDown(KeyCode.Escape)) {
			Application.LoadLevel("LemonadeStand");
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

	void OnGUI () {
		float rx = Screen.width / native_width;
		float ry = Screen.height / native_height;
		GUI.matrix = Matrix4x4.TRS(new Vector3(0,0,0), Quaternion.identity, new Vector3(rx,ry,1));

        //selectedItemIndex = box.GetSelectedItemIndex ();
        //selectedItemIndex = box.List (new Rect (0, 0, Screen.width, Screen.width / 20.0f), comboBoxList [selectedItemIndex].text, comboBoxList, listStyle);
		
		GUI.skin = mySkin;
		
		DrawOutline(unRect, username, Color.black, Color.white);
		DrawOutline(moneyRect, "$" + PlayerPrefs.GetInt("money").ToString(), Color.black, Color.white);
		
		GUI.DrawTexture(new Rect(270, 0, 750, 750), storeBGTex, ScaleMode.ScaleToFit, true, 1.05f);
		GUI.DrawTexture(new Rect(295, 70, 700, 660), whiteBGTex, ScaleMode.ScaleToFit, true, 1.2f);

		GUI.DrawTexture(new Rect(565, 140, 150, 15), upArrowTex, ScaleMode.ScaleToFit, true, 10.0f);
		GUI.DrawTexture(new Rect(565, 650, 150, 15), downArrowTex, ScaleMode.ScaleToFit, true, 10.0f);

		if(GUI.Button(new Rect(300, 50, 80, 80), backButtonTex, myGUIStyle)){
			Application.LoadLevel ("LemonadeStand");
		};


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

		/*if(GUI.Button(new Rect(1030, 520, 300, 220), restorePurchasesTex, myGUIStyle)){
			Unibiller.restoreTransactions();
		}*/

		scrollPosition = GUI.BeginScrollView (new Rect (320,160,640,480), scrollPosition, new Rect (0, 0, 640, 1400), false, true);
		
		// Make four buttons - one in each corner. The coordinate system is defined
		// by the last parameter to BeginScrollView.
		
		//Icons
		GUI.DrawTexture(new Rect(0, -20, 120, 120), premiumTex, ScaleMode.ScaleToFit, true, 1.0f);
		GUI.DrawTexture(new Rect(0, 80, 120, 120), binocularsTex, ScaleMode.ScaleToFit, true, 1.0f);
		GUI.DrawTexture(new Rect(0, 180, 120, 120), rosebushTex, ScaleMode.ScaleToFit, true, 1.0f);
		GUI.DrawTexture(new Rect(0, 280, 120, 120), couchTex, ScaleMode.ScaleToFit, true, 1.0f);
		//Card Icons
		GUI.DrawTexture(new Rect(0, 385, 120, 120), cardIconTex, ScaleMode.ScaleToFit, true, 1.0f);
		GUI.DrawTexture(new Rect(0, 480, 120, 120), powerCardTex, ScaleMode.ScaleToFit, true, 1.0f);
		GUI.DrawTexture(new Rect(0, 580, 120, 120), healthCardTex, ScaleMode.ScaleToFit, true, 1.0f);
		GUI.DrawTexture(new Rect(0, 680, 120, 120), timeCardTex, ScaleMode.ScaleToFit, true, 1.0f);
		GUI.DrawTexture(new Rect(0, 780, 120, 120), spreadCardTex, ScaleMode.ScaleToFit, true, 1.0f);
		GUI.DrawTexture(new Rect(0, 880, 120, 120), slowCardTex, ScaleMode.ScaleToFit, true, 1.0f);
		GUI.DrawTexture(new Rect(0, 980, 120, 120), popCardTex, ScaleMode.ScaleToFit, true, 1.0f);
		GUI.DrawTexture(new Rect(0, 1080, 120, 120), moneyStackTex, ScaleMode.ScaleToFit, true, 1.0f);
		GUI.DrawTexture(new Rect(0, 1180, 120, 120), moneyStackTex, ScaleMode.ScaleToFit, true, 1.0f);
		GUI.DrawTexture(new Rect(0, 1280, 120, 120), moneyStackTex, ScaleMode.ScaleToFit, true, 1.0f);


		itemCounter = 0;
		foreach (PurchasableItem item in Unibiller.AllPurchasableItems) {
			GUI.Label(new Rect(0, (itemCounter * 100), 600, 50), item.name + " (" + item.localizedPriceString + ")", headerGUIStyle);
			GUI.Label(new Rect(0, (itemCounter * 100)+ 50, 600, 50), item.description, centerGUIStyle);
			if(itemCounter > 3){
				if (GUI.Button (new Rect(520, ((itemCounter) * 100), 80, 80), buyButtonTex, myGUIStyle)) {
					Unibiller.initiatePurchase(items[itemCounter]);
				}
			}else{
				if(itemCounter == 0){
					if(unlockedPremium == 1){
						GUI.DrawTexture(new Rect(520, ((itemCounter) * 100), 80, 80), buyButtonGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
						GUI.DrawTexture(new Rect(570, ((itemCounter) * 100), 65, 65), checkMarkTex, ScaleMode.ScaleToFit, true, 1.0f);
					}else{
						if (GUI.Button (new Rect(520, ((itemCounter) * 100), 80, 80), buyButtonTex, myGUIStyle)) {
							Unibiller.initiatePurchase(item);
							if(Unibiller.GetPurchaseCount(item) > 0){
								unlockedPremium = 1;
							}
						}
					}
				}
				if(itemCounter == 1){
					if(unlockedBinoculars == 1){
						GUI.DrawTexture(new Rect(520, ((itemCounter) * 100), 80, 80), buyButtonGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
						GUI.DrawTexture(new Rect(570, ((itemCounter) * 100), 65, 65), checkMarkTex, ScaleMode.ScaleToFit, true, 1.0f);
					}else{
						if (GUI.Button (new Rect(520, ((itemCounter) * 100), 80, 80), buyButtonTex, myGUIStyle)) {
							Unibiller.initiatePurchase(item);
							if(Unibiller.GetPurchaseCount(item) > 0){
								unlockedBinoculars = 1;
							}
						}
					}
				}
				if(itemCounter == 2){
					if(unlockedRosebush == 1){
						GUI.DrawTexture(new Rect(520, ((itemCounter) * 100), 80, 80), buyButtonGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
						GUI.DrawTexture(new Rect(570, ((itemCounter) * 100), 65, 65), checkMarkTex, ScaleMode.ScaleToFit, true, 1.0f);
					}else{
						if (GUI.Button (new Rect(520, ((itemCounter) * 100), 80, 80), buyButtonTex, myGUIStyle)) {
							Unibiller.initiatePurchase(item);
							if(Unibiller.GetPurchaseCount(item) > 0){
								unlockedRosebush = 1;
							}
						}
					}
				}
				if(itemCounter == 3){
					if(unlockedCouch == 1){
						GUI.DrawTexture(new Rect(520, ((itemCounter) * 100), 80, 80), buyButtonGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
						GUI.DrawTexture(new Rect(570, ((itemCounter) * 100), 65, 65), checkMarkTex, ScaleMode.ScaleToFit, true, 1.0f);
					}else{
						if (GUI.Button (new Rect(520, ((itemCounter) * 100), 80, 80), buyButtonTex, myGUIStyle)) {
							Unibiller.initiatePurchase(item);
							if(Unibiller.GetPurchaseCount(item) > 0){
								unlockedCouch = 1;
							}
						}
					}
				}
			}
			if(itemCounter != 13){
				GUI.DrawTexture(new Rect(50, (itemCounter * 100) + 90, 550, 2), overlayTex, ScaleMode.ScaleToFit, true, 251.0f);
			}
			itemCounter++;
		}
		/*
		//$1000
		GUI.Label(new Rect(0, 100, 500, 50), items[0].name, headerGUIStyle);
		GUI.Label(new Rect(0, 150, 500, 50), items[0].description, centerGUIStyle);
		GUI.Label(new Rect(830, 100, 500, 50), items[0].localizedPriceString, myGUIStyle);
		if (GUI.Button (new Rect(420, 80, 80, 80), buyButtonTex, myGUIStyle)) {
			Unibiller.initiatePurchase(items[0]);
		}
		//$5000
		GUI.Label(new Rect(360, 240, 500, 50), items[2].name, headerGUIStyle);
		GUI.Label(new Rect(360, 270, 500, 50), items[2].description, centerGUIStyle);
		GUI.Label(new Rect(830, 250, 500, 50), items[2].localizedPriceString, myGUIStyle);
		if (GUI.Button (new Rect(760, 230, 65, 65), buyButtonTex, myGUIStyle)) {
			Unibiller.initiatePurchase(items[2]);
		}
		//$10000
		GUI.Label(new Rect(360, 310, 500, 50), items[3].name, headerGUIStyle);
		GUI.Label(new Rect(360, 340, 500, 50), items[3].description, centerGUIStyle);
		GUI.Label(new Rect(830, 320, 500, 50), items[3].localizedPriceString, myGUIStyle);
		if (GUI.Button (new Rect(760, 300, 65, 65), buyButtonTex, myGUIStyle)) {
			Unibiller.initiatePurchase(items[3]);
		}
		//Premium
		GUI.Label(new Rect(360, 380, 500, 50), items[6].name, headerGUIStyle);
		GUI.Label(new Rect(360, 410, 500, 50), items[6].description, centerGUIStyle);
		GUI.Label(new Rect(830, 390, 500, 50), items[6].localizedPriceString, myGUIStyle);
		if(unlockedPremium == 1){
			GUI.DrawTexture(new Rect(760, 370, 65, 65), buyButtonGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
			GUI.DrawTexture(new Rect(830, 370, 65, 65), checkMarkTex, ScaleMode.ScaleToFit, true, 1.0f);
		}else{
			if (GUI.Button (new Rect(760, 370, 65, 65), buyButtonTex, myGUIStyle)) {
				Unibiller.initiatePurchase(items[6]);
				if(Unibiller.GetPurchaseCount(items[6]) > 0){
					unlockedPremium = 1;
				}
			}
		}
		//Binoculars
		GUI.Label(new Rect(360, 450, 500, 50), items[5].name, headerGUIStyle);
		GUI.Label(new Rect(360, 480, 500, 50), items[5].description, centerGUIStyle);
		GUI.Label(new Rect(830, 460, 500, 50), items[5].localizedPriceString, myGUIStyle);
		if(unlockedBinoculars == 1){
			GUI.DrawTexture(new Rect(760, 440, 65, 65), buyButtonGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
			GUI.DrawTexture(new Rect(830, 440, 65, 65), checkMarkTex, ScaleMode.ScaleToFit, true, 1.0f);
		}else{
			if (GUI.Button (new Rect(760, 440, 65, 65), buyButtonTex, myGUIStyle)) {
				Unibiller.initiatePurchase(items[5]);
			}
			if(Unibiller.GetPurchaseCount(items[5]) > 0){
				unlockedBinoculars = 1;
			}
		}
		//Rosebush
		GUI.Label(new Rect(360, 520, 500, 50), items[4].name, headerGUIStyle);
		GUI.Label(new Rect(360, 550, 500, 50), items[4].description, centerGUIStyle);
		GUI.Label(new Rect(830, 530, 500, 50), items[4].localizedPriceString, myGUIStyle);
		if(unlockedRosebush == 1){
			GUI.DrawTexture(new Rect(760, 510, 65, 65), buyButtonGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
			GUI.DrawTexture(new Rect(830, 510, 65, 65), checkMarkTex, ScaleMode.ScaleToFit, true, 1.0f);
		}else{
			if (GUI.Button (new Rect(760, 510, 65, 65), buyButtonTex, myGUIStyle)) {
				Unibiller.initiatePurchase(items[4]);
			}
			if(Unibiller.GetPurchaseCount(items[4]) > 0){
				unlockedRosebush = 1;
			}
		}
		//Couch
		GUI.Label(new Rect(360, 590, 500, 50), items[1].name, headerGUIStyle);
		GUI.Label(new Rect(360, 620, 500, 50), items[1].description, centerGUIStyle);
		GUI.Label(new Rect(830, 600, 500, 50), items[1].localizedPriceString, myGUIStyle);
		if(unlockedCouch == 1){
			GUI.DrawTexture(new Rect(760, 580, 65, 65), buyButtonGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
			GUI.DrawTexture(new Rect(830, 580, 65, 65), checkMarkTex, ScaleMode.ScaleToFit, true, 1.0f);
		}else{
			if (GUI.Button (new Rect(760, 580, 65, 65), buyButtonTex, myGUIStyle)) {
				Unibiller.initiatePurchase(items[1]);
			}
			if(Unibiller.GetPurchaseCount(items[1]) > 0){
				unlockedCouch = 1;
			}
		}
		*/
		// End the scroll view that we began above.
		GUI.EndScrollView ();



		/*
        if (GUI.Button (new Rect (Screen.width / 2.0f, Screen.height - Screen.width / 6.0f, Screen.width / 2.0f, Screen.width / 6.0f), "Restore transactions")) {
            Unibiller.restoreTransactions();
        }*/

        // Draw the purchase names for our various purchasables.
        /*int start = 160;
        foreach (PurchasableItem item in Unibiller.AllNonConsumablePurchasableItems) {
			GUI.Label(new Rect(360, start, 500, 50), item.name , centerGUIStyle);
			//GUI.Label(new Rect(Screen.width - Screen.width * 0.1f, start, 500, 50), Unibiller.GetPurchaseCount(item).ToString(), listStyle);
			start += 80;
		}*/
		
		//GUI.Label(new Rect(0, start - 10, 500, 50), "Item", listStyle);


        //GUI.Label(new Rect(Screen.width - Screen.width * 0.2f, start - 10, 500, 50), "Count", listStyle);

		if(sharingActive){
			overlayActive = true;
			GUI.DrawTexture(new Rect(0, 0, 1280, 720), overlayTex, ScaleMode.ScaleToFit, true, 1.78f);
			GUI.DrawTexture(new Rect((native_width/2 - 475), 150, 950, 475), bragBGTex, ScaleMode.ScaleToFit, true, 2.0f);
			GUI.Label(new Rect((native_width/2 - 230), 180, 460, 80), "Congrats, you've unlocked " + itemString + "!", headerGUIStyle);
			if(GUI.Button (new Rect(((native_width/2)- 465), 140, 100, 100), closeBtnTex, myGUIStyle)){
				overlayActive = false;
				sharingActive = false;
			}
			
			FBScript.CheckLoginState();
			//FB Share Button
			if(FBScript.fbLoggedIn == false){
				GUI.Label(new Rect((native_width/2 - 230), 215, 460, 80), "Share it with your friends by signing in to Facebook.", headerGUIStyle);
				if(GUI.Button(new Rect((native_width/2 - 200), 375, 400, 100), facebookLoginTex, myGUIStyle)){
					FBScript.CallFBLogin();
				};		
			}else{
				if(FBScript.fbLoggedIn == true && FBScript.fbPosted == false){
					GUI.Label(new Rect((native_width/2 - 230), 215, 460, 80), "Tell your friends all about it with Facebook!", headerGUIStyle);
					if(GUI.Button(new Rect((native_width/2) - 200, 375, 400, 100), facebookShareTex, myGUIStyle)){
						FBScript.BragAboutItem(itemString);
					};
				}else{
					GUI.Label(new Rect((native_width/2 - 230), 215, 460, 80), "Congrats, you've shared it with your friends.", headerGUIStyle);
					GUI.DrawTexture(new Rect((native_width/2) - 200, 375, 400, 100), facebookShareGrayTex);
				}
			}
		}


	}
	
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

	
	void ShowSharingScreen(string itemName){
		FBScript.CheckLoginState();
		sharingActive = true;
		itemString = itemName;		
		audio.PlayOneShot(audioChaChing);
	}

}
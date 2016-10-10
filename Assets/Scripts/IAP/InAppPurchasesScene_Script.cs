using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;

public class InAppPurchasesScene_Script : MonoBehaviour, IStoreListener {

	float native_width = 1280.0f;
	float native_height = 720.0f;
    private GUIStyle listStyle;
    private int selectedItemIndex;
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

	private static IStoreController m_StoreController;                                                                  // Reference to the Purchasing system.
	private static IExtensionProvider m_StoreExtensionProvider;                                                         // Reference to store-specific Purchasing subsystems.

	// Product identifiers for all products capable of being purchased: "convenience" general identifiers for use with Purchasing, and their store-specific identifier counterparts 
	// for use with and outside of Unity Purchasing. Define store-specific identifiers also on each platform's publisher dashboard (iTunes Connect, Google Play Developer Console, etc.)

	private static string kProductIDConsumable =    "consumable";                                                         // General handle for the consumable product.
	private static string kProductIDNonConsumable = "nonconsumable";                                                  // General handle for the non-consumable product.
	private static string kProductIDSubscription =  "subscription";                                                   // General handle for the subscription product.

	private static string kProductNameAppleConsumable =    "com.unity3d.test.services.purchasing.consumable";             // Apple App Store identifier for the consumable product.
	private static string kProductNameAppleNonConsumable = "com.unity3d.test.services.purchasing.nonconsumable";      // Apple App Store identifier for the non-consumable product.
	private static string kProductNameAppleSubscription =  "com.unity3d.test.services.purchasing.subscription";       // Apple App Store identifier for the subscription product.

	private static string kProductNameGooglePlayConsumable =    "com.unity3d.test.services.purchasing.consumable";        // Google Play Store identifier for the consumable product.
	private static string kProductNameGooglePlayNonConsumable = "com.unity3d.test.services.purchasing.nonconsumable";     // Google Play Store identifier for the non-consumable product.
	private static string kProductNameGooglePlaySubscription =  "com.unity3d.test.services.purchasing.subscription";  // Google Play Store identifier for the subscription product.
	string[] items;

    void Start () {
		muted = PlayerPrefs.GetInt("muted");
		if(muted == 1){
			AudioListener.volume = 0.0f;
			Mute ();
		}

		// If we haven't set up the Unity Purchasing reference
		if (m_StoreController == null)
		{
			// Begin to configure our connection to Purchasing
			InitializePurchasing();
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

    }

	void Update(){
		if(Input.GetKeyDown(KeyCode.Escape) || Input.GetButtonDown("Cancel")) {
			Application.LoadLevel("LemonadeStand");
		}
		if(Input.touchCount == 1){
			if(touchCountSet == true){
				touchCountSet = false;
			}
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

		#if UNITY_IPHONE
		if(GUI.Button(new Rect(1030, 520, 300, 220), restorePurchasesTex, myGUIStyle)){
			RestorePurchases ();
		}
		#endif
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

		for (int i = 0; i < m_StoreController.products.all.Length; i++){
			Product item = m_StoreController.products.all [i];
			GUI.Label(new Rect(0, (itemCounter * 100), 600, 50), item.metadata.localizedTitle.Replace(" (No Girls Allowed)","") + " (" + item.metadata.localizedPriceString + ")", headerGUIStyle);
			GUI.Label(new Rect(0, (itemCounter * 100)+ 50, 600, 50), item.metadata.localizedDescription.Replace("&#39;","'"), centerGUIStyle);
			if(itemCounter > 3){
				if (GUI.Button (new Rect(520, ((itemCounter) * 100), 80, 80), buyButtonTex, myGUIStyle)) {
					kProductIDConsumable = item.definition.id;
					BuyProductID(item.definition.id);
				}
			}else{
				if(itemCounter == 0){
					if(unlockedPremium == 1){
						GUI.DrawTexture(new Rect(520, ((itemCounter) * 100), 80, 80), buyButtonGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
						GUI.DrawTexture(new Rect(570, ((itemCounter) * 100), 65, 65), checkMarkTex, ScaleMode.ScaleToFit, true, 1.0f);
					}else{
						if (GUI.Button (new Rect(520, ((itemCounter) * 100), 80, 80), buyButtonTex, myGUIStyle)) {
							kProductIDNonConsumable = item.definition.id;
							BuyProductID(item.definition.id);
							/*if(!string.IsNullOrEmpty(item.hasReceipt.ToString())){
								unlockedPremium = 1;
							}*/
						}
					}
				}
				if(itemCounter == 1){
					if(unlockedBinoculars == 1){
						GUI.DrawTexture(new Rect(520, ((itemCounter) * 100), 80, 80), buyButtonGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
						GUI.DrawTexture(new Rect(570, ((itemCounter) * 100), 65, 65), checkMarkTex, ScaleMode.ScaleToFit, true, 1.0f);
					}else{
						if (GUI.Button (new Rect(520, ((itemCounter) * 100), 80, 80), buyButtonTex, myGUIStyle)) {
							kProductIDNonConsumable = item.definition.id;
							BuyProductID(item.definition.id);
							/*if(!string.IsNullOrEmpty(item.hasReceipt.ToString())){
								unlockedBinoculars = 1;
							}*/
						}
					}
				}
				if(itemCounter == 2){
					if(unlockedRosebush == 1){
						GUI.DrawTexture(new Rect(520, ((itemCounter) * 100), 80, 80), buyButtonGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
						GUI.DrawTexture(new Rect(570, ((itemCounter) * 100), 65, 65), checkMarkTex, ScaleMode.ScaleToFit, true, 1.0f);
					}else{
						if (GUI.Button (new Rect(520, ((itemCounter) * 100), 80, 80), buyButtonTex, myGUIStyle)) {
							kProductIDNonConsumable = item.definition.id;
							BuyProductID(item.definition.id);
							/*if(!string.IsNullOrEmpty(item.hasReceipt.ToString())){
								unlockedRosebush = 1;
							}*/
						}
					}
				}
				if(itemCounter == 3){
					if(unlockedCouch == 1){
						GUI.DrawTexture(new Rect(520, ((itemCounter) * 100), 80, 80), buyButtonGrayTex, ScaleMode.ScaleToFit, true, 1.0f);
						GUI.DrawTexture(new Rect(570, ((itemCounter) * 100), 65, 65), checkMarkTex, ScaleMode.ScaleToFit, true, 1.0f);
					}else{
						if (GUI.Button (new Rect(520, ((itemCounter) * 100), 80, 80), buyButtonTex, myGUIStyle)) {
							kProductIDNonConsumable = item.definition.id;
							BuyProductID(item.definition.id);
							/*if(!string.IsNullOrEmpty(item.hasReceipt.ToString())){
								unlockedCouch = 1;
							}*/
						}
					}
				}
			}
			if(itemCounter != 13){
				GUI.DrawTexture(new Rect(50, (itemCounter * 100) + 90, 550, 2), overlayTex, ScaleMode.ScaleToFit, true, 251.0f);
			}
			itemCounter++;
		}
		// End the scroll view that we began above.
		GUI.EndScrollView ();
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
				if (GUI.Button(new Rect((native_width / 2 - 128), 350, 256, 256), facebookLoginTex, myGUIStyle))
                {
					FBScript.CallFBLogin();
				};		
			}else{
				if(FBScript.fbLoggedIn == true && FBScript.fbPosted == false){
					GUI.Label(new Rect((native_width/2 - 230), 215, 460, 80), "Tell your friends all about it with Facebook!", headerGUIStyle);
					if (GUI.Button(new Rect((native_width / 2) - 128, 350, 256, 256), facebookShareTex, myGUIStyle))
                    {
						FBScript.BragAboutItem(itemString);
					};
				}else{
					GUI.Label(new Rect((native_width/2 - 230), 215, 460, 80), "Thanks for sharing it with your friends!", headerGUIStyle);
					GUI.DrawTexture(new Rect((native_width / 2) - 128, 350, 256, 64), facebookShareGrayTex, ScaleMode.ScaleToFit);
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
		GetComponent<AudioSource>().PlayOneShot(audioChaChing);
	}

	public void InitializePurchasing() 
	{
		// If we have already connected to Purchasing ...
		if (IsInitialized())
		{
			// ... we are done here.
			return;
		}

		// Create a builder, first passing in a suite of Unity provided stores.
		var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

		TextAsset purchaseItemsFile = Resources.Load("Data/IAPTemplate") as TextAsset;
		string purchaseItemsString = purchaseItemsFile.text;

		items = purchaseItemsString.Split ('\n');

		for(int i = 0; i < items.Length; i++){
			string[] itemAttributes = items [i].Split ('\t');
			/*itemAttributes [1] = itemAttributes [1];
			itemAttributes [1].Replace ("com.trickbow", "com.TrickBow.NoGirlsAllowed") = itemAttributes [1].Replace ("com.trickbow", "com.TrickBow.NoGirlsAllowed");
			item.title = itemAttributes[2];
			item.itemType = itemAttributes [3];
			item.blurb = itemAttributes [5];
			item.description = itemAttributes [6];*/
			if (itemAttributes [3] == "Consumable") {
				builder.AddProduct(itemAttributes[2], ProductType.Consumable, new IDs()
					{
						{itemAttributes [1], GooglePlay.Name},
						{itemAttributes [1].Replace ("com.trickbow", "com.TrickBow.NoGirlsAllowed") + "2", AppleAppStore.Name},
						{itemAttributes [1].Replace ("com.trickbow", "com.TrickBow.NoGirlsAllowed") + "2", MacAppStore.Name},
						{itemAttributes [1], WinRT.Name}
					});
			}
			if (itemAttributes [3] == "Non-Consumable") {
				builder.AddProduct(itemAttributes[2], ProductType.NonConsumable, new IDs()
					{
						{itemAttributes [1], GooglePlay.Name},
						{itemAttributes [1].Replace ("com.trickbow", "com.TrickBow.NoGirlsAllowed") + "2", AppleAppStore.Name},
						{itemAttributes [1].Replace ("com.trickbow", "com.TrickBow.NoGirlsAllowed") + "2", MacAppStore.Name},
						{itemAttributes [1], WinRT.Name}
					});
			}
			if (itemAttributes [3] == "Subscription") {
				builder.AddProduct(itemAttributes[2], ProductType.Subscription, new IDs()
					{
						{itemAttributes [1], GooglePlay.Name},
						{itemAttributes [1].Replace ("com.trickbow", "com.TrickBow.NoGirlsAllowed") + "2", AppleAppStore.Name},
						{itemAttributes [1].Replace ("com.trickbow", "com.TrickBow.NoGirlsAllowed") + "2", MacAppStore.Name},
						{itemAttributes [1], WinRT.Name}
					});
			}
		}

		// Add a product to sell / restore by way of its identifier, associating the general identifier with its store-specific identifiers.
		/*
		builder.AddProduct("100 Bucks", ProductType.Consumable, new IDs()
		{
			{"com.unity3d.unityiap.unityiapdemo.100goldcoins.v2.c", GooglePlay.Name},
			{"com.unity3d.unityiap.unityiapdemo.100goldcoins.6", AppleAppStore.Name},
			{"com.unity3d.unityiap.unityiapdemo.100goldcoins.mac", MacAppStore.Name},
			{"com.unity3d.unityiap.unityiapdemo.100goldcoins.win8", WinRT.Name}
		});
		// Continue adding the non-consumable product.
		builder.AddProduct(kProductIDNonConsumable, ProductType.NonConsumable, new IDs()
			{{ kProductNameAppleNonConsumable,       AppleAppStore.Name },
				{ kProductNameGooglePlayNonConsumable,  GooglePlay.Name },
			});*/
		// And finish adding the subscription product.
		//builder.AddProduct(kProductIDSubscription, ProductType.Subscription, new IDs(){{ kProductNameAppleSubscription,       AppleAppStore.Name },{ kProductNameGooglePlaySubscription,  GooglePlay.Name },});// Kick off the remainder of the set-up with an asynchrounous call, passing the configuration and this class' instance. Expect a response either in OnInitialized or OnInitializeFailed.
		UnityPurchasing.Initialize(this, builder);
	}


	private bool IsInitialized()
	{
		// Only say we are initialized if both the Purchasing references are set.
		return m_StoreController != null && m_StoreExtensionProvider != null;
	}


	public void BuyConsumable(string productID)
	{
		// Buy the consumable product using its general identifier. Expect a response either through ProcessPurchase or OnPurchaseFailed asynchronously.
		BuyProductID(productID);
	}


	public void BuyNonConsumable(string productID)
	{
		// Buy the non-consumable product using its general identifier. Expect a response either through ProcessPurchase or OnPurchaseFailed asynchronously.
		BuyProductID(productID);
	}


	public void BuySubscription(string productID)
	{
		// Buy the subscription product using its the general identifier. Expect a response either through ProcessPurchase or OnPurchaseFailed asynchronously.
		BuyProductID(productID);
	}


	void BuyProductID(string productId)
	{
		// If the stores throw an unexpected exception, use try..catch to protect my logic here.
		try
		{
			// If Purchasing has been initialized ...
			if (IsInitialized())
			{
				// ... look up the Product reference with the general product identifier and the Purchasing system's products collection.
				Product product = m_StoreController.products.WithID(productId);

				// If the look up found a product for this device's store and that product is ready to be sold ... 
				if (product != null && product.availableToPurchase)
				{
					Debug.Log (string.Format("Purchasing product asychronously: '{0}'", product.definition.id));// ... buy the product. Expect a response either through ProcessPurchase or OnPurchaseFailed asynchronously.
					m_StoreController.InitiatePurchase(product);
				}
				// Otherwise ...
				else
				{
					// ... report the product look-up failure situation  
					Debug.Log ("BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
				}
			}
			// Otherwise ...
			else
			{
				// ... report the fact Purchasing has not succeeded initializing yet. Consider waiting longer or retrying initiailization.
				Debug.Log("BuyProductID FAIL. Not initialized.");
			}
		}
		// Complete the unexpected exception handling ...
		catch (Exception e)
		{
			// ... by reporting any unexpected exception for later diagnosis.
			Debug.Log ("BuyProductID: FAIL. Exception during purchase. " + e);
		}
	}


	// Restore purchases previously made by this customer. Some platforms automatically restore purchases. Apple currently requires explicit purchase restoration for IAP.
	public void RestorePurchases()
	{
		// If Purchasing has not yet been set up ...
		if (!IsInitialized())
		{
			// ... report the situation and stop restoring. Consider either waiting longer, or retrying initialization.
			Debug.Log("RestorePurchases FAIL. Not initialized.");
			return;
		}

		// If we are running on an Apple device ... 
		if (Application.platform == RuntimePlatform.IPhonePlayer || 
			Application.platform == RuntimePlatform.OSXPlayer)
		{
			// ... begin restoring purchases
			Debug.Log("RestorePurchases started ...");

			// Fetch the Apple store-specific subsystem.
			var apple = m_StoreExtensionProvider.GetExtension<IAppleExtensions>();
			// Begin the asynchronous process of restoring purchases. Expect a confirmation response in the Action<bool> below, and ProcessPurchase if there are previously purchased products to restore.
			apple.RestoreTransactions((result) => {
				// The first phase of restoration. If no more responses are received on ProcessPurchase then no purchases are available to be restored.
				Debug.Log("RestorePurchases continuing: " + result + ". If no further messages, no purchases available to restore.");
			});
		}
		// Otherwise ...
		else
		{
			// We are not running on an Apple device. No work is necessary to restore purchases.
			Debug.Log("RestorePurchases FAIL. Not supported on this platform. Current = " + Application.platform);
		}
	}


	//  
	// --- IStoreListener
	//

	public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
	{
		// Purchasing has succeeded initializing. Collect our Purchasing references.
		Debug.Log("OnInitialized: PASS");

		// Overall Purchasing system, configured with products for this application.
		m_StoreController = controller;
		// Store specific subsystem, for accessing device-specific store features.
		m_StoreExtensionProvider = extensions;
	}


	public void OnInitializeFailed(InitializationFailureReason error)
	{
		// Purchasing set-up has not succeeded. Check error for reason. Consider sharing this reason with the user.
		Debug.Log("OnInitializeFailed InitializationFailureReason:" + error);
	}


	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args) 
	{
		FBScript.fbPosted = false;
		// A consumable product has been purchased by this user.
		if (String.Equals(args.purchasedProduct.definition.id, kProductIDConsumable, StringComparison.Ordinal))
		{
			Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));//If the consumable item has been successfully purchased, add 100 coins to the player's in-game score.
			//Process consumable purchase
			if(args.purchasedProduct.definition.id == "$1000"){
				PlayerPrefs.SetInt ("money", PlayerPrefs.GetInt ("money") + 1000);
			}
			else if(args.purchasedProduct.definition.id == "$5000"){
				PlayerPrefs.SetInt ("money", PlayerPrefs.GetInt ("money") + 5000);
			}
			else if(args.purchasedProduct.definition.id == "$10000"){
				PlayerPrefs.SetInt ("money", PlayerPrefs.GetInt ("money") + 10000);
			}
			else if(args.purchasedProduct.definition.id == "Card Combo Pack"){
				for(int cardCounter = 0; cardCounter < cardNameArray.Length; cardCounter++){
					PlayerPrefs.SetInt (cardNameArray[cardCounter], PlayerPrefs.GetInt (cardNameArray[cardCounter]) + 3);
				}
			}
			else if(args.purchasedProduct.definition.id == "3 Power Cards"){
				PlayerPrefs.SetInt ("PowerCard", PlayerPrefs.GetInt ("PowerCard") + 3);
			}
			else if(args.purchasedProduct.definition.id == "3 Health Cards"){
				PlayerPrefs.SetInt ("HealthCard", PlayerPrefs.GetInt ("HealthCard") + 3);
			}
			else if(args.purchasedProduct.definition.id == "3 Popularity Cards"){
				PlayerPrefs.SetInt ("PopCard", PlayerPrefs.GetInt ("PopCard") + 3);
			}
			else if(args.purchasedProduct.definition.id == "3 Time Cards"){
				PlayerPrefs.SetInt ("TimeCard", PlayerPrefs.GetInt ("TimeCard") + 3);
			}
			else if(args.purchasedProduct.definition.id == "3 Slow Cards"){
				PlayerPrefs.SetInt ("SlowCard", PlayerPrefs.GetInt ("SlowCard") + 3);
			}
			else if(args.purchasedProduct.definition.id == "3 Spread Cards"){
				PlayerPrefs.SetInt ("SpreadCard", PlayerPrefs.GetInt ("SpreadCard") + 3);
			}
			ShowSharingScreen(args.purchasedProduct.metadata.localizedTitle);

		}

		// Or ... a non-consumable product has been purchased by this user.
		else if (String.Equals(args.purchasedProduct.definition.id, kProductIDNonConsumable, StringComparison.Ordinal))
		{
			Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
		
			if(args.purchasedProduct.definition.id == "Binoculars"){
				PlayerPrefs.SetInt ("unlockedBinoculars", 1);
				unlockedBinoculars = 1;
			}
			else if(args.purchasedProduct.definition.id == "Unlock Premium Version"){
				PlayerPrefs.SetInt ("unlockedPremium", 1);
				unlockedPremium = 1;
			}
			else if(args.purchasedProduct.definition.id == "Rosebush"){
				PlayerPrefs.SetInt ("unlockedRosebush", 1);
				unlockedRosebush = 1;
			}
			else if(args.purchasedProduct.definition.id == "Busted-up Couch"){
				PlayerPrefs.SetInt ("unlockedCouch", 1);
				unlockedCouch = 1;
			}
			ShowSharingScreen(args.purchasedProduct.metadata.localizedTitle);
		
		}// Or ... a subscription product has been purchased by this user.
		else if (String.Equals(args.purchasedProduct.definition.id, kProductIDSubscription, StringComparison.Ordinal))
		{
			Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
			ShowSharingScreen(args.purchasedProduct.metadata.localizedTitle);
		}// Or ... an unknown product has been purchased by this user. Fill in additional products here.
		else 
		{
			Debug.Log(string.Format("ProcessPurchase: FAIL. Unrecognized product: '{0}'", args.purchasedProduct.definition.id));}// Return a flag indicating wither this product has completely been received, or if the application needs to be reminded of this purchase at next app launch. Is useful when saving purchased products to the cloud, and when that save is delayed.
		
		return PurchaseProcessingResult.Complete;
	}


	public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
	{
		// A product purchase attempt did not succeed. Check failureReason for more detail. Consider sharing this reason with the user.
		Debug.Log(string.Format("OnPurchaseFailed: FAIL. Product: '{0}', PurchaseFailureReason: {1}",product.definition.storeSpecificId, failureReason));
	}

}
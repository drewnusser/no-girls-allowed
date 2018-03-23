using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Facebook.Unity;

public class InAppPurchasesScene_Script : MonoBehaviour, IStoreListener {

	float native_width = 1280.0f;
	float native_height = 720.0f;
    private GUIStyle listStyle;
    private int selectedItemIndex;
	public Sprite moneyStackTex;
	public GUIStyle headerGUIStyle;
	public GUIStyle centerGUIStyle;
	public GUIStyle myGUIStyle;
	public Sprite buyButtonTex;
	public Sprite buyButtonGrayTex;
	public Sprite checkMarkTex;
	public Sprite binocularsTex;
	public Sprite couchTex;
	public Sprite rosebushTex;
	public Sprite premiumTex;
	public AudioClip audioChaChing;
	
	public Sprite cardIconTex;
	public Sprite powerCardTex;
	public Sprite popCardTex;
	public Sprite healthCardTex;
	public Sprite spreadCardTex;
	public Sprite timeCardTex;
	public Sprite slowCardTex;

	public Texture restorePurchasesTex;
	public Texture overlayTex;
    public Font myFont;
	public int unlockedPremium;
	public int unlockedRosebush;
	public int unlockedBinoculars;
	public int unlockedCouch;
	public GUISkin mySkin;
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
	GameObject newProduct;
	public GameObject productHolder;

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

	void OnEnable () {
		SceneManager.sceneLoaded += OnSceneLoaded;
    }

	void OnDisable(){
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}
	// Use this for initialization
	void OnSceneLoaded (Scene scene, LoadSceneMode mode) {
		Debug.Log("Scene Loaded: " + scene.name);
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
		// If we haven't set up the Unity Purchasing reference
		if (m_StoreController == null)
		{
			// Begin to configure our connection to Purchasing
			InitializePurchasing();
		}

		if(scene.name == "IAP"){
			SetupProductButtons();
		}

		headerGUIStyle.fontSize = 36;
		headerGUIStyle.alignment = TextAnchor.UpperCenter;

		FBConsole = GameObject.FindGameObjectWithTag("FacebookConsole");
		if(FB.IsInitialized){
			FBScript = FBConsole.GetComponent("InteractiveConsole") as InteractiveConsole;
		}
	}

	void SetupProductButtons(){
		float yPos = -0f;
		Sprite productImage;
		int buyButtonActive;
		string productTitle;
		string productDescription;
		IAPProduct_Script newProductScript;
		for (int i = 0; i < m_StoreController.products.all.Length; i++){
			Product item = m_StoreController.products.all [i];
			buyButtonActive = 1;
			productTitle = item.metadata.localizedTitle.Replace(" (No Girls Allowed)","") + " (" + item.metadata.localizedPriceString + ")";
			productDescription = item.metadata.localizedDescription.Replace("&#39;","'");
			newProduct = Instantiate(productHolder, new Vector3(0f, 0f, 0f), Quaternion.identity);
			newProduct.transform.SetParent(GameObject.Find("ProductContent").transform, false);
			newProduct.GetComponent<RectTransform>().localPosition += new Vector3(0f, yPos, 0f);
			newProductScript = newProduct.GetComponent<IAPProduct_Script>();
			productImage = premiumTex;
			switch(i){
			case 0:
				buyButtonActive -= unlockedPremium;
				productImage = premiumTex;
				break;
			case 1:
				buyButtonActive -= unlockedBinoculars;
				productImage = binocularsTex;
				break;
			case 2:
				buyButtonActive -= unlockedRosebush;
				productImage = rosebushTex;
				break;
			case 3:
				buyButtonActive -= unlockedCouch;
				productImage = couchTex;
				break;
			case 4:
				buyButtonActive = 1;
				productImage = cardIconTex;
				break;
			case 5:
				buyButtonActive = 1;
				productImage = powerCardTex;
				break;
			case 6: 
				buyButtonActive = 1;
				productImage = healthCardTex;
				break;
			case 7:
				buyButtonActive = 1;
				productImage = timeCardTex;
				break;
			case 8:
				buyButtonActive = 1;
				productImage = spreadCardTex;
				break;
			case 9:
				buyButtonActive = 1;
				productImage = slowCardTex;
				break;
			case 10:
				buyButtonActive = 1;
				productImage = popCardTex;
				break;
			case 11:
				buyButtonActive = 1;
				productImage = moneyStackTex;
				break;
			case 12:
				buyButtonActive = 1;
				productImage = moneyStackTex;
				break;
			case 13:
				buyButtonActive = 1;
				productImage = moneyStackTex;
				break;
			}
			newProductScript.SetupProduct(productImage, productTitle, productDescription, item.definition.id, yPos, buyButtonActive);
			Debug.Log(yPos);
			yPos -= 150f;
		}
	}

    void OnGUI () {
		float rx = Screen.width / native_width;
		float ry = Screen.height / native_height;
		GUI.matrix = Matrix4x4.TRS(new Vector3(0,0,0), Quaternion.identity, new Vector3(rx,ry,1));
		GUI.skin = mySkin;

		#if UNITY_IPHONE
		if(GUI.Button(new Rect(1030, 520, 300, 220), restorePurchasesTex, myGUIStyle)){
			RestorePurchases ();
		}
		#endif

		if(sharingActive){
			FBScript.bonusMoney = 0;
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


	public void BuyProductID(string productId)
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
		Debug.Log(args.purchasedProduct.definition.id + " has been purchased.");
		// A consumable product has been purchased by this user.
		if (String.Equals(args.purchasedProduct.definition.id, "$1000", StringComparison.Ordinal))
		{
			Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));//If the consumable item has been successfully purchased, add 100 coins to the player's in-game score.
			PlayerPrefs.SetInt ("money", PlayerPrefs.GetInt ("money") + 1000);
			ShowSharingScreen(args.purchasedProduct.metadata.localizedTitle);
		}
		else if (String.Equals(args.purchasedProduct.definition.id, "$5000", StringComparison.Ordinal))
		{
			Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));//If the consumable item has been successfully purchased, add 100 coins to the player's in-game score.
			PlayerPrefs.SetInt ("money", PlayerPrefs.GetInt ("money") + 5000);
			ShowSharingScreen(args.purchasedProduct.metadata.localizedTitle);
		}
		else if (String.Equals(args.purchasedProduct.definition.id, "$10000", StringComparison.Ordinal))
		{
			Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));//If the consumable item has been successfully purchased, add 100 coins to the player's in-game score.
			PlayerPrefs.SetInt ("money", PlayerPrefs.GetInt ("money") + 10000);
			ShowSharingScreen(args.purchasedProduct.metadata.localizedTitle);
		}
		else if(String.Equals(args.purchasedProduct.definition.id, "Card Combo Pack", StringComparison.Ordinal)){
			Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));//If the consumable item has been successfully purchased, add 100 coins to the player's in-game score.
			for(int cardCounter = 0; cardCounter < cardNameArray.Length; cardCounter++){
				PlayerPrefs.SetInt (cardNameArray[cardCounter], PlayerPrefs.GetInt (cardNameArray[cardCounter]) + 3);
			}
			ShowSharingScreen(args.purchasedProduct.metadata.localizedTitle);
		}
		else if(String.Equals(args.purchasedProduct.definition.id, "3 Power Cards", StringComparison.Ordinal)){
			Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));//If the consumable item has been successfully purchased, add 100 coins to the player's in-game score.
			PlayerPrefs.SetInt ("PowerCard", PlayerPrefs.GetInt ("PowerCard") + 3);
			ShowSharingScreen(args.purchasedProduct.metadata.localizedTitle);
		}
		else if(String.Equals(args.purchasedProduct.definition.id, "3 Health Cards", StringComparison.Ordinal)){
			Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));//If the consumable item has been successfully purchased, add 100 coins to the player's in-game score.
			PlayerPrefs.SetInt ("HealthCard", PlayerPrefs.GetInt ("HealthCard") + 3);
			ShowSharingScreen(args.purchasedProduct.metadata.localizedTitle);
		}
		else if(String.Equals(args.purchasedProduct.definition.id, "3 Popularity Cards", StringComparison.Ordinal)){
			Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));//If the consumable item has been successfully purchased, add 100 coins to the player's in-game score.
			PlayerPrefs.SetInt ("PopCard", PlayerPrefs.GetInt ("PopCard") + 3);
			ShowSharingScreen(args.purchasedProduct.metadata.localizedTitle);
		}
		else if(String.Equals(args.purchasedProduct.definition.id, "3 Time Cards", StringComparison.Ordinal)){
			Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));//If the consumable item has been successfully purchased, add 100 coins to the player's in-game score.
			PlayerPrefs.SetInt ("TimeCard", PlayerPrefs.GetInt ("TimeCard") + 3);
			ShowSharingScreen(args.purchasedProduct.metadata.localizedTitle);
		}
		else if(String.Equals(args.purchasedProduct.definition.id, "3 Slow Cards", StringComparison.Ordinal)){
			PlayerPrefs.SetInt ("SlowCard", PlayerPrefs.GetInt ("SlowCard") + 3);
			ShowSharingScreen(args.purchasedProduct.metadata.localizedTitle);
		}
		else if(String.Equals(args.purchasedProduct.definition.id, "3 Spread Cards", StringComparison.Ordinal)){
			PlayerPrefs.SetInt ("SpreadCard", PlayerPrefs.GetInt ("SpreadCard") + 3);
			ShowSharingScreen(args.purchasedProduct.metadata.localizedTitle);
		}			
		else if(String.Equals(args.purchasedProduct.definition.id, "Binoculars", StringComparison.Ordinal)){
			Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
			PlayerPrefs.SetInt ("unlockedBinoculars", 1);
			unlockedBinoculars = 1;
			ShowSharingScreen(args.purchasedProduct.metadata.localizedTitle);
			}
		else if(String.Equals(args.purchasedProduct.definition.id, "Unlock Premium Version", StringComparison.Ordinal)){
			Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
			PlayerPrefs.SetInt ("unlockedPremium", 1);
			unlockedPremium = 1;
			ShowSharingScreen(args.purchasedProduct.metadata.localizedTitle);
			}
		else if(String.Equals(args.purchasedProduct.definition.id, "Rosebush", StringComparison.Ordinal)){
			Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
			PlayerPrefs.SetInt ("unlockedRosebush", 1);
			unlockedRosebush = 1;
			ShowSharingScreen(args.purchasedProduct.metadata.localizedTitle);
			}
		else if(String.Equals(args.purchasedProduct.definition.id, "Busted-up Couch", StringComparison.Ordinal)){
			Debug.Log(string.Format("ProcessPurchase: PASS. Product: '{0}'", args.purchasedProduct.definition.id));
			PlayerPrefs.SetInt ("unlockedCouch", 1);
			unlockedCouch = 1;
			ShowSharingScreen(args.purchasedProduct.metadata.localizedTitle);
		}
		else 
		{
			Debug.Log(string.Format("ProcessPurchase: FAIL. Unrecognized product: '{0}'", args.purchasedProduct.definition.id));
		}// Return a flag indicating wither this product has completely been received, or if the application needs to be reminded of this purchase at next app launch. Is useful when saving purchased products to the cloud, and when that save is delayed.
		if(SceneManager.GetActiveScene().name == "IAP"){
			SetupProductButtons();
		}
		return PurchaseProcessingResult.Complete;
	}


	public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
	{
		// A product purchase attempt did not succeed. Check failureReason for more detail. Consider sharing this reason with the user.
		Debug.Log(string.Format("OnPurchaseFailed: FAIL. Product: '{0}', PurchaseFailureReason: {1}",product.definition.storeSpecificId, failureReason));
	}

}
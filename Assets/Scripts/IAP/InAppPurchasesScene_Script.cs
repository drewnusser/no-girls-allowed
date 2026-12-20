using UnityEngine;
using UnityEngine.Purchasing;
using System;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class InAppPurchasesScene_Script : MonoBehaviour
{
    private int selectedItemIndex;
	public Sprite moneyStackTex;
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

	private static StoreController m_StoreController;
	private static InAppPurchasesScene_Script instance;

	void Awake()
	{
		if (instance != null && instance != this)
		{
			Destroy(gameObject);
			return;
		}
		instance = this;

		unlockedPremium = PlayerPrefs.GetInt("unlockedPremium", 0);
		unlockedRosebush = PlayerPrefs.GetInt("unlockedRosebush", 0);
		unlockedBinoculars = PlayerPrefs.GetInt("unlockedBinoculars", 0);
		unlockedCouch = PlayerPrefs.GetInt("unlockedCouch", 0);
		username = PlayerPrefs.GetString("username", "");
		numPowerCards = PlayerPrefs.GetInt("PowerCard", 0);
		numPopCards = PlayerPrefs.GetInt("PopCard", 0);
		numHealthCards = PlayerPrefs.GetInt("HealthCard", 0);
		numSlowCards = PlayerPrefs.GetInt("SlowCard", 0);
		numSpreadCards = PlayerPrefs.GetInt("SpreadCard", 0);
		numTimeCards = PlayerPrefs.GetInt("TimeCard", 0);

		if (m_StoreController == null)
		{
			InitializePurchasing();
		}
	}

	void OnEnable()
	{
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	void OnDisable()
	{
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}

	void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		RefreshUnlockedState();
	}

	public void RefreshUnlockedState()
	{
		unlockedPremium = PlayerPrefs.GetInt("unlockedPremium", 0);
		unlockedRosebush = PlayerPrefs.GetInt("unlockedRosebush", 0);
		unlockedBinoculars = PlayerPrefs.GetInt("unlockedBinoculars", 0);
		unlockedCouch = PlayerPrefs.GetInt("unlockedCouch", 0);
		UpdateUIButtons();
	}

	public void UpdateUIButtons()
	{
		var buttons = FindObjectsOfType<IAPProduct_Script>();
		foreach (var btn in buttons)
		{
			btn.UpdateAvailability();
		}
	}

	public async void InitializePurchasing() 
	{
		if (m_StoreController != null)
		{
			return;
		}

		m_StoreController = UnityIAPServices.StoreController();

		m_StoreController.OnPurchasePending += OnPurchasePending;
		m_StoreController.OnPurchaseConfirmed += OnPurchaseConfirmed;
		m_StoreController.OnPurchaseFailed += OnPurchaseFailedHandler;
		m_StoreController.OnPurchaseDeferred += OnPurchaseDeferredHandler;

		m_StoreController.OnStoreConnected += OnStoreConnected;
		m_StoreController.OnStoreDisconnected += OnStoreDisconnectedHandler;

		m_StoreController.OnProductsFetched += OnProductsFetchedHandler;
		m_StoreController.OnProductsFetchFailed += OnProductsFetchFailedHandler;

		m_StoreController.OnPurchasesFetched += OnPurchasesFetchedHandler;
		m_StoreController.OnPurchasesFetchFailed += OnPurchasesFetchFailedHandler;

		await m_StoreController.Connect();
	}

	void OnStoreConnected()
	{
		Debug.Log("Unity IAP Store Connected");

		var products = new List<ProductDefinition>
		{
			new ProductDefinition("com.trickbow.ngapremium", ProductType.NonConsumable),
			new ProductDefinition("com.trickbow.ngabinoculars", ProductType.NonConsumable),
			new ProductDefinition("com.trickbow.ngarosebush", ProductType.NonConsumable),
			new ProductDefinition("com.trickbow.ngacouch", ProductType.NonConsumable),
			new ProductDefinition("com.trickbow.ngacardcombopack", ProductType.Consumable),
			new ProductDefinition("com.trickbow.ngapowercards", ProductType.Consumable),
			new ProductDefinition("com.trickbow.ngahealthcards", ProductType.Consumable),
			new ProductDefinition("com.trickbow.ngatimecards", ProductType.Consumable),
			new ProductDefinition("com.trickbow.ngaspreadcards", ProductType.Consumable),
			new ProductDefinition("com.trickbow.ngaslowcards", ProductType.Consumable),
			new ProductDefinition("com.trickbow.ngapopulatirycards", ProductType.Consumable),
			new ProductDefinition("com.trickbow.nga1000bucks", ProductType.Consumable),
			new ProductDefinition("com.trickbow.nga5000bucks", ProductType.Consumable),
			new ProductDefinition("com.trickbow.nga10000bucks", ProductType.Consumable)
		};

		m_StoreController.FetchProducts(products);
		m_StoreController.FetchPurchases();
	}

	void OnProductsFetchedHandler(List<Product> fetched)
	{
		Debug.Log($"Products fetched successfully: {fetched.Count} products");
		UpdateUIButtons();
	}

	void OnProductsFetchFailedHandler(ProductFetchFailed failure)
	{
		Debug.LogError($"Products fetch failed: {failure.FailureReason}");
	}

	void OnPurchasesFetchedHandler(Orders orders)
	{
		Debug.Log($"Purchases fetched: {orders.ConfirmedOrders.Count} confirmed");
		foreach (var confirmed in orders.ConfirmedOrders)
		{
			var item = confirmed.CartOrdered.Items();
			if (item.Count > 0)
			{
				GrantProductContent(item[0].Product.definition.id);
			}
		}
		RefreshUnlockedState();
	}

	void OnPurchasesFetchFailedHandler(PurchasesFetchFailureDescription failure)
	{
		Debug.LogError($"Purchases fetch failed: {failure.Message}");
	}

	void OnStoreDisconnectedHandler(StoreConnectionFailureDescription description)
	{
		Debug.LogWarning($"Store disconnected: {description.Message}");
	}

	void OnPurchasePending(PendingOrder pendingOrder)
	{
		var items = pendingOrder.CartOrdered.Items();
		if (items.Count > 0)
		{
			string productId = items[0].Product.definition.id;
			Debug.Log($"OnPurchasePending: Granting content for {productId}");
			GrantProductContent(productId);
		}
		m_StoreController.ConfirmPurchase(pendingOrder);
	}

	void OnPurchaseConfirmed(Order order)
	{
		switch (order)
		{
			case ConfirmedOrder confirmedOrder:
				var items = confirmedOrder.CartOrdered.Items();
				string pId = items.Count > 0 ? items[0].Product.definition.id : "Unknown";
				Debug.Log($"Purchase confirmed successfully for: {pId}");
				RefreshUnlockedState();
				break;
			case FailedOrder failedOrder:
				Debug.LogError($"Confirmation failed: {failedOrder.FailureReason} - {failedOrder.Details}");
				break;
		}
	}

	void OnPurchaseFailedHandler(FailedOrder failedOrder)
	{
		Debug.LogError($"Purchase failed: {failedOrder.FailureReason} - {failedOrder.Details}");
	}

	void OnPurchaseDeferredHandler(DeferredOrder deferredOrder)
	{
		Debug.Log("Purchase deferred (e.g. Ask-to-Buy / Parental Approval)");
	}

		public void GrantProductContent(string productId)
		{
			AudioSource audioSource = GetComponent<AudioSource>();
			if (audioSource == null)
			{
				audioSource = gameObject.AddComponent<AudioSource>();
			}

			if (productId == "com.trickbow.nga1000bucks" || productId == "$1000")
			{
				PlayerPrefs.SetInt("money", PlayerPrefs.GetInt("money", 0) + 1000);
				if (audioChaChing != null) audioSource.PlayOneShot(audioChaChing);
			}
			else if (productId == "com.trickbow.nga5000bucks" || productId == "$5000" || productId == "5000 In-App Bucks")
			{
				PlayerPrefs.SetInt("money", PlayerPrefs.GetInt("money", 0) + 5000);
				if (audioChaChing != null) audioSource.PlayOneShot(audioChaChing);
			}
			else if (productId == "com.trickbow.nga10000bucks" || productId == "$10000" || productId == "10000 In-App Bucks")
			{
				PlayerPrefs.SetInt("money", PlayerPrefs.GetInt("money", 0) + 10000);
				if (audioChaChing != null) audioSource.PlayOneShot(audioChaChing);
			}
			else if (productId == "com.trickbow.ngacardcombopack" || productId == "Card Combo Pack")
			{
				for (int cardCounter = 0; cardCounter < cardNameArray.Length; cardCounter++)
				{
					PlayerPrefs.SetInt(cardNameArray[cardCounter], PlayerPrefs.GetInt(cardNameArray[cardCounter], 0) + 3);
				}
				if (audioChaChing != null) audioSource.PlayOneShot(audioChaChing);
			}
			else if (productId == "com.trickbow.ngapowercards" || productId == "3 Power Cards")
			{
				PlayerPrefs.SetInt("PowerCard", PlayerPrefs.GetInt("PowerCard", 0) + 3);
				if (audioChaChing != null) audioSource.PlayOneShot(audioChaChing);
			}
			else if (productId == "com.trickbow.ngahealthcards" || productId == "3 Health Cards")
			{
				PlayerPrefs.SetInt("HealthCard", PlayerPrefs.GetInt("HealthCard", 0) + 3);
				if (audioChaChing != null) audioSource.PlayOneShot(audioChaChing);
			}
			else if (productId == "com.trickbow.ngapopulatirycards" || productId == "3 Popularity Cards")
			{
				PlayerPrefs.SetInt("PopCard", PlayerPrefs.GetInt("PopCard", 0) + 3);
				if (audioChaChing != null) audioSource.PlayOneShot(audioChaChing);
			}
			else if (productId == "com.trickbow.ngatimecards" || productId == "3 Time Cards")
			{
				PlayerPrefs.SetInt("TimeCard", PlayerPrefs.GetInt("TimeCard", 0) + 3);
				if (audioChaChing != null) audioSource.PlayOneShot(audioChaChing);
			}
			else if (productId == "com.trickbow.ngaslowcards" || productId == "3 Slow Cards")
			{
				PlayerPrefs.SetInt("SlowCard", PlayerPrefs.GetInt("SlowCard", 0) + 3);
				if (audioChaChing != null) audioSource.PlayOneShot(audioChaChing);
			}
			else if (productId == "com.trickbow.ngaspreadcards" || productId == "3 Spread Cards")
			{
				PlayerPrefs.SetInt("SpreadCard", PlayerPrefs.GetInt("SpreadCard", 0) + 3);
				if (audioChaChing != null) audioSource.PlayOneShot(audioChaChing);
			}
			else if (productId == "com.trickbow.ngabinoculars" || productId == "Binoculars")
			{
				PlayerPrefs.SetInt("unlockedBinoculars", 1);
				unlockedBinoculars = 1;
				if (audioChaChing != null) audioSource.PlayOneShot(audioChaChing);
			}
			else if (productId == "com.trickbow.ngapremium" || productId == "Unlock Premium Version")
			{
				PlayerPrefs.SetInt("unlockedPremium", 1);
				unlockedPremium = 1;
				if (audioChaChing != null) audioSource.PlayOneShot(audioChaChing);
			}
			else if (productId == "com.trickbow.ngarosebush" || productId == "Rosebush")
			{
				PlayerPrefs.SetInt("unlockedRosebush", 1);
				unlockedRosebush = 1;
				if (audioChaChing != null) audioSource.PlayOneShot(audioChaChing);
			}
			else if (productId == "com.trickbow.ngacouch" || productId == "Busted-up Couch")
			{
				PlayerPrefs.SetInt("unlockedCouch", 1);
				unlockedCouch = 1;
				if (audioChaChing != null) audioSource.PlayOneShot(audioChaChing);
			}
			PlayerPrefs.Save();
		}

		public bool IsInitialized()
		{
			return m_StoreController != null;
		}

		public void BuyProductID(string productId)
		{
			try
			{
				if (IsInitialized())
				{
					Product product = m_StoreController.GetProductById(productId);
					if (product != null && product.availableToPurchase)
					{
						Debug.Log(string.Format("Purchasing product asynchronously: '{0}'", product.definition.id));
						m_StoreController.PurchaseProduct(product);
					}
					else
					{
						Debug.Log(string.Format("Purchasing product by ID asynchronously: '{0}'", productId));
						m_StoreController.PurchaseProduct(productId);
					}
				}
				else
				{
					Debug.Log("BuyProductID FAIL. Not initialized.");
				}
			}
			catch (Exception e)
			{
				Debug.Log("BuyProductID: FAIL. Exception during purchase. " + e);
			}
		}

		public void RestorePurchases()
		{
			if (!IsInitialized())
			{
				Debug.Log("RestorePurchases FAIL. Not initialized.");
				return;
			}

			m_StoreController.RestoreTransactions((success, error) =>
			{
				if (success)
				{
					Debug.Log("RestoreTransactions succeeded. Purchases will be processed in OnPurchasePending.");
					RefreshUnlockedState();
				}
				else
				{
					Debug.Log("RestorePurchases failed: " + error);
				}
			});
		}
}

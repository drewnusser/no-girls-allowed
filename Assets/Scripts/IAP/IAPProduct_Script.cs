using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Purchasing;

public class IAPProduct_Script : MonoBehaviour {
	public GameObject buyButton;
	public Sprite buyButtonGreen;
	public Sprite buyButtonGray;
	public string itemDefinition;
	InAppPurchasesScene_Script IAPSceneScript;
	Button buyButtonComponent;
	Image buyButtonImage;

	void Awake() {
		Transform btnTransform = transform.Find("BuyButton");
		if (btnTransform != null) {
			buyButton = btnTransform.gameObject;
			buyButtonComponent = buyButton.GetComponent<Button>();
			buyButtonImage = buyButton.GetComponent<Image>();
			if (buyButtonComponent != null) {
				buyButtonComponent.onClick.RemoveAllListeners();
				buyButtonComponent.onClick.AddListener(BuyButtonOnClick);
			}
		}

		if (buyButtonGreen == null) {
			buyButtonGreen = Resources.Load<Sprite>("images/lemonadestand/buygreen");
		}
		if (buyButtonGray == null) {
			buyButtonGray = Resources.Load<Sprite>("images/lemonadestand/buygray");
		}
	}

	void Start() {
		FindIAPScript();
		UpdateAvailability();
	}

	void OnEnable() {
		UpdateAvailability();
	}

	void FindIAPScript() {
		if (IAPSceneScript == null) {
			var iapObj = GameObject.Find("IAPObject");
			if (iapObj != null) {
				IAPSceneScript = iapObj.GetComponent<InAppPurchasesScene_Script>();
			} else {
				IAPSceneScript = FindObjectOfType<InAppPurchasesScene_Script>();
			}
		}
	}

	public void UpdateAvailability() {
		if (buyButtonComponent == null && transform.Find("BuyButton") != null) {
			buyButtonComponent = transform.Find("BuyButton").GetComponent<Button>();
			buyButtonImage = transform.Find("BuyButton").GetComponent<Image>();
		}

		if (buyButtonComponent == null) return;

		bool isOwned = false;

		if (itemDefinition == "com.trickbow.ngapremium" || itemDefinition == "Unlock Premium Version") {
			isOwned = PlayerPrefs.GetInt("unlockedPremium", 0) == 1;
		} else if (itemDefinition == "com.trickbow.ngabinoculars" || itemDefinition == "Binoculars") {
			isOwned = PlayerPrefs.GetInt("unlockedBinoculars", 0) == 1;
		} else if (itemDefinition == "com.trickbow.ngarosebush" || itemDefinition == "Rosebush") {
			isOwned = PlayerPrefs.GetInt("unlockedRosebush", 0) == 1;
		} else if (itemDefinition == "com.trickbow.ngacouch" || itemDefinition == "Busted-up Couch") {
			isOwned = PlayerPrefs.GetInt("unlockedCouch", 0) == 1;
		}

		if (isOwned) {
			buyButtonComponent.interactable = false;
			if (buyButtonImage != null && buyButtonGray != null) {
				buyButtonImage.sprite = buyButtonGray;
				buyButtonImage.overrideSprite = buyButtonGray;
			}
		} else {
			buyButtonComponent.interactable = true;
			if (buyButtonImage != null && buyButtonGreen != null) {
				buyButtonImage.sprite = buyButtonGreen;
				buyButtonImage.overrideSprite = buyButtonGreen;
			}
		}
	}

	public void SetupProduct(Sprite productImage, string title, string description, string definition, float height, int active) {
		Transform titleObj = transform.Find("Title");
		if (titleObj != null) titleObj.GetComponent<Text>().text = title;

		Transform descObj = transform.Find("Description");
		if (descObj != null) descObj.GetComponent<Text>().text = description;

		Transform imgObj = transform.Find("Image");
		if (imgObj == null) imgObj = transform.Find("ProductImage");
		if (imgObj != null && productImage != null) imgObj.GetComponent<Image>().sprite = productImage;

		itemDefinition = definition;

		if (active == 1) {
			if (buyButtonComponent != null) buyButtonComponent.interactable = true;
			if (buyButtonImage != null && buyButtonGreen != null) {
				buyButtonImage.sprite = buyButtonGreen;
				buyButtonImage.overrideSprite = buyButtonGreen;
			}
		} else {
			if (buyButtonComponent != null) buyButtonComponent.interactable = false;
			if (buyButtonImage != null && buyButtonGray != null) {
				buyButtonImage.sprite = buyButtonGray;
				buyButtonImage.overrideSprite = buyButtonGray;
			}
		}
	}

	public void BuyButtonOnClick() {
		FindIAPScript();
		Debug.Log($"[IAPProduct_Script] Buy button clicked for: {itemDefinition}");
		if (IAPSceneScript != null && !string.IsNullOrEmpty(itemDefinition)) {
			IAPSceneScript.BuyProductID(itemDefinition);
		} else {
			Debug.LogWarning("[IAPProduct_Script] Cannot initiate purchase: IAPSceneScript or itemDefinition is null");
		}
	}
}


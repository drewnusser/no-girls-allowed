using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IAPProduct_Script : MonoBehaviour {
	public GameObject buyButton;
	public Sprite buyButtonGreen;
	public Sprite buyButtonGray;
	public string itemDefinition;
	InAppPurchasesScene_Script IAPSceneScript;
	Button buyButtonComponent;
	// Use this for initialization
	void Start () {
		buyButton = transform.Find("BuyButton").gameObject;
		buyButtonComponent = buyButton.GetComponent<Button>();
		buyButtonComponent.onClick.AddListener(BuyButtonOnClick);
		IAPSceneScript = GameObject.Find("IAPObject").GetComponent<InAppPurchasesScene_Script>();
	}

	public void SetupProduct(Sprite productImage, string title, string description, string definition, float height, int active){
		transform.Find("Title").GetComponent<Text>().text = title;
		transform.Find("Description").GetComponent<Text>().text = description;
		transform.Find("ProductImage").GetComponent<Image>().sprite = productImage;
		itemDefinition = definition;
		if(active == 1){
			transform.Find("BuyButton").gameObject.GetComponent<Button>().interactable = true;
			transform.Find("BuyButton").gameObject.GetComponent<Button>().image.overrideSprite = buyButtonGreen;
		}else{
			transform.Find("BuyButton").gameObject.GetComponent<Button>().interactable = false;
			transform.Find("BuyButton").gameObject.GetComponent<Button>().image.overrideSprite = buyButtonGray;
		}
	}

	void BuyButtonOnClick () {
		IAPSceneScript.BuyProductID(itemDefinition);
	}
}

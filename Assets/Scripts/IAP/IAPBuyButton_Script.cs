using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IAPBuyButton_Script : MonoBehaviour {
	InAppPurchasesScene_Script IAPSceneScript;
	// Use this for initialization
	void Start () {
		IAPSceneScript = GameObject.Find("IAPObject").GetComponent<InAppPurchasesScene_Script>();
	}
}

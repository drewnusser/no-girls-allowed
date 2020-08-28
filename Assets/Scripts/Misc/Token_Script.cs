using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Token_Script : MonoBehaviour {
	int tokenRandomizer;
	public string tokenString;
	GameObject cardDrawer;
	float startX;
	float endX;
	public GameObject particles;
	public float speed = 3f;
	private float target;
	public float tolerance = 1f;

	// Use this for initialization
	void Start () {
		cardDrawer = GameObject.Find("CardsPanel");
		startX = transform.position.x;
		endX = transform.position.x - 3;
		tokenRandomizer = Random.Range(1, 6);
		SetToken(tokenRandomizer);
	}
	
	// Update is called once per frame
	void Update () {
		if(transform.position.y > 20){
			Destroy(gameObject);
		}

		float curXPos = transform.position.x;
		if(isApproximate(curXPos, endX, tolerance)){
			target = startX;
		}
		else if(isApproximate(curXPos, startX, tolerance)){
			target = endX;
		}
		transform.position = Vector3.Lerp(transform.position, new Vector3(target, transform.position.y + 1, transform.position.z), speed * Time.deltaTime);

	}

	bool isApproximate(float a, float b, float tolerance){
		return Mathf.Abs (a - b) < tolerance;
	}


	void SetToken(int thisToken){
		switch(thisToken){
		case 1:
			GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("images/buttons/Tokens/PowerToken");
			tokenString = "PowerCard";
			break;
		case 2:
			GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("images/buttons/Tokens/TimeToken");
			tokenString = "TimeCard";
			break;
		case 3:
			GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("images/buttons/Tokens/SlowToken");
			tokenString = "SlowCard";
			break;
		case 4:
			GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("images/buttons/Tokens/PopToken");
			tokenString = "PopCard";
			break;
		case 5:
			GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("images/buttons/Tokens/SpreadToken");
			tokenString = "SpreadCard";
			break;
		case 6:
			GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("images/buttons/Tokens/HealthToken");
			tokenString = "HealthCard";
			break;
		}
	}

	void OnMouseDown(){
		Instantiate(particles, transform.position, Quaternion.identity);
		PlayerPrefs.SetInt(tokenString, PlayerPrefs.GetInt(tokenString) + 1);
		cardDrawer.GetComponent<CardPanel_Script>().UpdateCards();
		Destroy(gameObject);
	}
}
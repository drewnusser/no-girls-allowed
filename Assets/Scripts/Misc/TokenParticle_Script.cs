using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TokenParticle_Script : MonoBehaviour {
	public float startSpeed;
	float endY;
	float startTime;

	// Use this for initialization
	void Start () {
		if(Camera.main.orthographicSize <= 7.2){
			endY = 1.5f;
		}
		else{
			endY = 6f;
		}
		startTime = Time.time;
	}
	
	// Update is called once per frame
	void Update () {
		startSpeed *= 1.2f;
		transform.position = Vector3.Lerp(transform.position, new Vector3(25f, endY, transform.position.z), startSpeed * Time.deltaTime);
		transform.localScale = new Vector3(transform.localScale.x - .05f, transform.localScale.y - .05f, transform.localScale.z);
		GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 0.5f, 1f));
		if(Time.time - startTime >= 1.0f){
			Destroy(transform.parent.gameObject);
			Destroy(gameObject);
		}
	}
}

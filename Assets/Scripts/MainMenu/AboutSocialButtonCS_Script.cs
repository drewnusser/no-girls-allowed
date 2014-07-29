using UnityEngine;
using System.Collections;
using System;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

public class AboutSocialButtonCS_Script : MonoBehaviour {
	float native_width = 1280;
	float native_height = 720;
	float rx;
	float ry;
	bool dimSet;
	float xFrameOffset;
	float yFrameOffset;
	float[] xFrameOffsetArray = new float[]{0.0f,0.25f,0.5f,0.75f,0.0f,0.25f,0.5f,0.75f};
	float[] yFrameOffsetArray = new float[]{0.5f,0.5f,0.5f,0.5f,0.0f,0.0f,0.0f,0.0f};
	float nextFrameTime;
	float animationSpeed = 0.1f;
	int i;
	public Texture emailHolderTex;
	float emailHolderY = -1280.0f;
	public Texture whiteBGTex;
	public Texture sendTex;
	
	public Texture pauseBGTex;
	bool emailActive;
	bool emailSlidingDown;
	bool emailSlidingUp;
	public GUIStyle emailTextStyle;
	public GUIStyle headerTextStyle;
	string fromEmailString = "from@me.com";
	string subjectString = "About No Girls Allowed...";
	string bodyString = "Message text...";

	// Use this for initialization
	void Start () {
		headerTextStyle.fontSize = 100;
		headerTextStyle.alignment = TextAnchor.UpperCenter;
		emailTextStyle.fontSize = 34;
	}
	
	// Update is called once per frame
	void Update () {
		yFrameOffset = renderer.material.mainTextureOffset.y;
		xFrameOffset = renderer.material.mainTextureOffset.x;
		if(i <= 7 && Time.time > nextFrameTime){
			xFrameOffset = xFrameOffsetArray[i];
			yFrameOffset = yFrameOffsetArray[i];
			i++;
			if(i == 7){
				i = 0;		
			}
			nextFrameTime = Time.time + animationSpeed;
			renderer.material.SetTextureOffset("_MainTex", new Vector2(xFrameOffsetArray[i], yFrameOffsetArray[i]));
		}
		if(emailSlidingDown){
			if(emailHolderY < 0f){
				emailHolderY += 20.0f;
			}else{
				emailSlidingDown = false;
				emailActive = true;
			}
		}
		if(emailSlidingUp){
			if(emailHolderY > 1280.0f){
				emailHolderY -= 20.0f;
			}else{
				emailSlidingUp = false;
				emailActive = false;
			}
		}
	
	}

	void OnMouseDown(){
		if(!emailSlidingDown && !emailSlidingUp && !emailActive){
			if(gameObject.CompareTag("FacebookButton")){
				Application.OpenURL("https://www.facebook.com/TrickBow");
			}
			if(gameObject.CompareTag("TwitterButton")){
				Application.OpenURL("https://twitter.com/TrickBowGames");
			}
			if(gameObject.CompareTag("GoogleButton")){		
				Application.OpenURL("https://plus.google.com/+TrickbowProductions/posts");
			}
			if(gameObject.CompareTag("EmailButton")){
				//emailSlidingDown = true;
				Application.OpenURL("mailto:support@trickbow.com?subject=From No Girls Allowed&body=Dear Trick-Bow fellas:\n\n");
			}
		}
	}
}

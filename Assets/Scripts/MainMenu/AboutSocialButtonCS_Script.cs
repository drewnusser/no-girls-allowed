using UnityEngine;
using System.Collections;
using System;
using System.Net;
using System.Net.Mail;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

public class AboutSocialButtonCS_Script : MonoBehaviour {


	// Use this for initialization
	void Start () {

	}
	
	// Update is called once per frame
	void Update () {

	}

	public void HandleClick(){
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
			Application.OpenURL("mailto:support@trickbow.com?subject=From%20No%20Girls%20Allowed&body=Dear%20Trick-Bow%20fellas:%0A%0A");
		}
	}
}

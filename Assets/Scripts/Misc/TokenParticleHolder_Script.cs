using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TokenParticleHolder_Script : MonoBehaviour {
	public AudioClip chimes;
	// Use this for initialization
	void Start () {
		GetComponent<AudioSource>().PlayOneShot(chimes);
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IgnoreTimeScale : MonoBehaviour {
	private float lastTime;

	// Use this for initialization
	void Start () {
		lastTime = Time.realtimeSinceStartup;
	}
	
	// Update is called once per frame
	void Update () {
		float deltaTime = Time.realtimeSinceStartup - lastTime;

		lastTime = Time.realtimeSinceStartup;
	}
}

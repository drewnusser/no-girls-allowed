using UnityEngine;
using System.Collections;

public class Light_Script : MonoBehaviour {
	int i;
    float lightRandomizer;
    float nextFrameTime;
    float animationSpeed;
    Color myColor;
    string colorString;
    public bool glowing;
    public bool dimming;

	// Use this for initialization
	void Start () {
        SetColor();
        glowing = true;
	}
	
	// Update is called once per frame
	void Update () {
        if (i <= 15 && Time.time > nextFrameTime)
        {
            i++;
            if (i == 15)
            {
                i = 0;
            }
            nextFrameTime = Time.time + animationSpeed;
            //AdjustColor();
        }
	}

	public void SetColor()
    {
        lightRandomizer = Random.Range(0.0f, 4.0f);
        if (lightRandomizer < 1.0f)
        {
            myColor = Color.yellow;
            colorString = "yellow";
        }
        else if (lightRandomizer < 2.0f)
        {
            myColor = Color.red;
            colorString = "red";
        }
        else if (lightRandomizer < 3.0f)
        {
            myColor = Color.green;
            colorString = "green";
        }
        else
        {
            myColor = Color.blue;
            colorString = "blue";
        }
        GetComponent<Renderer>().material.color = myColor;
	}

    void AdjustColor() {
        if (colorString == "yellow") {
            if (GetComponent<Renderer>().material.color.g >= 255.0f)
            {
                glowing = false;
                dimming = true;
            }
            if (GetComponent<Renderer>().material.color.g <= 200.0f)
            {
                glowing = true;
                dimming = false;
            }
            if (glowing)
            {
                GetComponent<Renderer>().material.color = new Color(myColor.r, myColor.g + 1f, myColor.b, 1f);
            }
            if (dimming)
            {
                GetComponent<Renderer>().material.color = new Color(myColor.r, myColor.g - 1f, myColor.b, 1f);
            }
        }
        if (colorString == "red")
        {
            if (GetComponent<Renderer>().material.color.r >= 255.0f)
            {
                glowing = false;
                dimming = true;
            }
            if (GetComponent<Renderer>().material.color.r <= 200.0f)
            {
                glowing = true;
                dimming = false;
            }
            if (glowing)
            {
                GetComponent<Renderer>().material.color = new Color(myColor.r + 1f, myColor.g, myColor.b, 1f);
            }
            if (dimming)
            {
                GetComponent<Renderer>().material.color = new Color(myColor.r - 1f, myColor.g, myColor.b, 1f);
            }
        }
        if (colorString == "green")
        {
            if (GetComponent<Renderer>().material.color.g >= 255.0f)
            {
                glowing = false;
                dimming = true;
            }
            if (GetComponent<Renderer>().material.color.g <= 200.0f)
            {
                glowing = true;
                dimming = false;
            }
            if (glowing)
            {
                GetComponent<Renderer>().material.color = new Color(myColor.r, myColor.g + 1f, myColor.b, 1f);
            }
            if (dimming)
            {
                GetComponent<Renderer>().material.color = new Color(myColor.r, myColor.g - 1f, myColor.b, 1f);
            }
        }
        if (colorString == "blue")
        {
            if (GetComponent<Renderer>().material.color.b >= 255.0f)
            {
                glowing = false;
                dimming = true;
            }
            if (GetComponent<Renderer>().material.color.b <= 200.0f)
            {
                glowing = true;
                dimming = false;
            }
            if (glowing)
            {
                GetComponent<Renderer>().material.color = new Color(myColor.r, myColor.g, myColor.b + 1f, 1f);
            }
            if (dimming)
            {
                GetComponent<Renderer>().material.color = new Color(myColor.r, myColor.g, myColor.b - 1f, 1f);
            }
        }
        
    }
}

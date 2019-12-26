using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InsideFortQuitButton_Script : MonoBehaviour
{
    // Start is called before the first frame update
    public void ClickButton()
    {
        SceneManager.LoadScene("MainScreen");
    }
}

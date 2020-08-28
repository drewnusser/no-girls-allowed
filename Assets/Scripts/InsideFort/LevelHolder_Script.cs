using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelHolder_Script : MonoBehaviour
{
    TextMesh innerText;
    string myLevelNumber;
    InsideFort_Script insideFortScript;
    bool growing;
    bool shrinking;
    GameObject[] siblingLevels;
    public bool selected;
    Vector3 startSize;
    // Start is called before the first frame update
    void Start()
    {        
        insideFortScript = Camera.main.GetComponent<InsideFort_Script>();
        innerText = GetComponentInChildren<TextMesh>();
        myLevelNumber = innerText.text;
        startSize = transform.localScale;
        if(int.Parse(myLevelNumber) > PlayerPrefs.GetInt("level")){
            //gameObject.SetActive(false);
        }

        if(int.Parse(myLevelNumber) == PlayerPrefs.GetInt("level")){
            Select();
        }
        GetComponent<Button>().onClick.AddListener(HandleClick);
    }

    public void HandleClick(){
        PlayerPrefs.SetInt("currentlevel",int.Parse(myLevelNumber));
        if(GameObject.Find("LoadingImage")){
            GameObject.Find("LoadingImage").GetComponent<Animator>().SetTrigger("SlideIn");
        }else{
            SceneManager.LoadScene("Main");
        }
    }

    public void Select(){
        Camera.main.GetComponent<InsideFort_Script>().selectedLevel = int.Parse(GetComponentInChildren<TextMesh>().text);
        GetComponent<Animator>().SetBool("Selected", true);
        selected = true;
    }

    public void DeSelect(){
        GetComponent<Animator>().SetBool("Selected", false);
        selected = false;
        transform.localScale = startSize;
    }

}

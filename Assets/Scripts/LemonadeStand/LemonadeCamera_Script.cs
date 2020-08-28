using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LemonadeCamera_Script : MonoBehaviour
{
    int money;
    int highUnit;
    int highThrower;
    int highShooter;
    public bool weaponsActive;
    public bool recruitsActive;
    public bool infoActive;
    public bool upgradesActive;
    Vector3 zoomIntoPosition;
    public bool zoomedIn;
    public bool zoomedOut;
    public bool zoomingIn;
    public bool zoomingOut;
    GUIStyle myGUIStyle;
    GUIStyle smallGUIStyle;

    GameObject[] recruitButtonArray;
    GameObject[] weaponButtonArray;
    GameObject[] upgradeButtonArray;
    LemonadeZoomButton_Script zoomButtonScript;

    bool overlayActive;

    bool sharingActive;
    Texture closeBtnTex;
    Texture overlayTex;
    string itemString;
    int bonusMoney;
    GUIStyle username;

    public string weaponXmlText;
    TextAsset weaponXmlFile;
    public string recruitXmlText;
    TextAsset recruitXmlFile;
    public string upgradeXmlText;
    TextAsset upgradeXmlFile;

    int oldHighestUnit;
    int oldHighestShooter;
    int oldHighestThrower;
    string body;
    AudioClip audioChaChing;
    // Start is called before the first frame update
    void Start()
    {
        LoadXmlFiles();
        money = PlayerPrefs.GetInt("money");
        highUnit = PlayerPrefs.GetInt("highestUnit");
        highThrower = PlayerPrefs.GetInt("highestThrower");
        highShooter = PlayerPrefs.GetInt("highestShooter");        
        body = GameObject.Find("InfoPanel").transform.Find("Body").GetComponent<Text>().text;
    }

    // Update is called once per frame
    void Update()
    {
        
        if(!overlayActive){
            if(Input.GetKeyDown(KeyCode.Escape)) {
                if(zoomedIn == false){
                    if(weaponsActive){
                        GameObject.Find("WeaponsPanel").GetComponent<Animator>().SetTrigger("SlideOut");
                    }else if(recruitsActive){
                        GameObject.Find("RecruitsPanel").GetComponent<Animator>().SetTrigger("SlideOut");
                    }else if(infoActive){
                        GameObject.Find("InfoPanel").GetComponent<Animator>().SetTrigger("SlideOut");
                    }else if(upgradesActive){
                        GameObject.Find("UpgradesPanel").GetComponent<Animator>().SetTrigger("SlideOut");
                    }else{
                        SceneManager.LoadScene("InsideFort");
                    }
                }else{
                    ZoomOut();
                }
            }
        }
        
        if(GetComponent<Camera>().orthographicSize <= 1.2f){
            zoomingIn = false;
            zoomedIn = true;
        }
        
        if(GetComponent<Camera>().orthographicSize >= 3.4f){
            zoomingOut = false;
            zoomedOut = true;
            zoomedIn = false;
        }
        
        if(zoomingIn){
            transform.position = Vector3.Lerp(transform.position, zoomIntoPosition, Time.deltaTime * 10.0f);
            if(GetComponent<Camera>().orthographicSize > 1.2f){
                GetComponent<Camera>().orthographicSize -= .1f;
            }
        }
        if(zoomingOut){
            transform.position = Vector3.Lerp(transform.position, new Vector3(0f,0f,1f), Time.deltaTime * 10.0f);
            if(GetComponent<Camera>().orthographicSize < 3.5f){
                GetComponent<Camera>().orthographicSize += .1f;
            }
        }
    }

    public void LoadInsideFort(){
        SceneManager.LoadScene("InsideFort");
    }

    public void SlideRecruits(string direction){
        if(direction == "in"){
            recruitsActive = true;
            GameObject.Find("RecruitsPanel").GetComponent<Animator>().SetTrigger("SlideIn");
        }
        else{
            recruitsActive = false;
            GameObject.Find("RecruitsPanel").GetComponent<Animator>().SetTrigger("SlideOut");
        }
    }

    public void SlideWeapons(string direction){
        if(direction == "in"){
            weaponsActive = true;
            GameObject.Find("WeaponsPanel").GetComponent<Animator>().SetTrigger("SlideIn");
        }
        else{
            weaponsActive = false;
            GameObject.Find("WeaponsPanel").GetComponent<Animator>().SetTrigger("SlideOut");
        }
    }

    public void SlideUpgrades(string direction){
        if(direction == "in"){
            upgradesActive = true;
            GameObject.Find("UpgradesPanel").GetComponent<Animator>().SetTrigger("SlideIn");
        }
        else{
            upgradesActive = false;
            GameObject.Find("UpgradesPanel").GetComponent<Animator>().SetTrigger("SlideOut");
        }
    }

    public void SlideInfo(string direction){
        if(direction == "in"){
            infoActive = true;
            GameObject.Find("InfoPanel").transform.Find("Body").GetComponent<Text>().text = body;
            GameObject.Find("InfoPanel").transform.Find("Header").GetComponent<Image>().enabled = true;
            GameObject.Find("InfoPanel").GetComponent<Animator>().SetTrigger("SlideIn");
        }
        else{
            infoActive = false;
            GameObject.Find("InfoPanel").GetComponent<Animator>().SetTrigger("SlideOut");
        }
    }
    public void ResetParentPanel(GameObject parentPanel){
        parentPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f,0f);
        parentPanel.GetComponent<RectTransform>().localScale = new Vector3(1f,1f,1f);
    }

    void LoadXmlFiles(){
        weaponXmlFile = Resources.Load("Data/Weapons") as TextAsset;
        weaponXmlText = weaponXmlFile.text;
        recruitXmlFile = Resources.Load("Data/Boys") as TextAsset;
        recruitXmlText = recruitXmlFile.text;
        upgradeXmlFile = Resources.Load("Data/Upgrades") as TextAsset;
        upgradeXmlText = upgradeXmlFile.text;
    }
    public void ZoomToRecruitOrWeapon(Vector3 recruitPosition){
        //FBScript.fbPosted = false;
        zoomIntoPosition = recruitPosition;
        zoomingIn = true;
        
    }

    void ZoomOut(){
        int i = 0;
        zoomingOut = true;
        zoomedIn = false;
        
        if(weaponsActive == true){		
            for(i = 0; i < weaponButtonArray.Length; i++){
                zoomButtonScript = weaponButtonArray[i].GetComponent<LemonadeZoomButton_Script>();
                zoomButtonScript.ResetPosition();
                zoomButtonScript.DeactivateItems();
            }	
        }
        if(recruitsActive == true){		
            for(i = 0; i < recruitButtonArray.Length; i++){
                zoomButtonScript = recruitButtonArray[i].GetComponent<LemonadeZoomButton_Script>();
                zoomButtonScript.ResetPosition();
                zoomButtonScript.DeactivateItems();
            }	
        }
        if(upgradesActive == true){		
            for(i = 0; i < upgradeButtonArray.Length; i++){
                zoomButtonScript = upgradeButtonArray[i].GetComponent<LemonadeZoomButton_Script>();
                zoomButtonScript.ResetPosition();
                zoomButtonScript.DeactivateItems();
            }	
        }	
    }

    void GetMaxWeaponsAndRecruit(){
        oldHighestUnit = PlayerPrefs.GetInt("highestUnit");
        oldHighestShooter = PlayerPrefs.GetInt("highestShooter");
        oldHighestThrower = PlayerPrefs.GetInt("highestThrower");
    }
}

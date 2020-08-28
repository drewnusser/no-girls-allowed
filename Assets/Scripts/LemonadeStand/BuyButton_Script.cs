using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BuyButton_Script : MonoBehaviour
{
    string parentUnit;
    public Sprite buyGreen;
    public Sprite buyGray;
    bool grayedOut;
    int parentOrder;
    string stringToReplace;
    string itemType;
    string weaponType;
    string parentType;
    int money;
    int price;
    LemonadeCamera_Script lemonadeCameraScript;
    LemonadeZoomButton_Script lemonadeZoomButtonScript;
    GameObject[] unitHolderArray;
    LemonadeZoomButton_Script unitLemonadeZoomButtonScript;
    public AudioClip audioChaChing;
    // Start is called before the first frame update
    void Start()
    {
        lemonadeZoomButtonScript = transform.parent.GetComponentInChildren<LemonadeZoomButton_Script>();
        lemonadeCameraScript = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<LemonadeCamera_Script>();
        unitHolderArray = GameObject.FindGameObjectsWithTag("UnitHolder");
        GetComponent<Button>().onClick.AddListener(HandleClick);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateUnit(string currentUnit, string unitType, int currentOrder, int cost, string baseUnit){
        parentType = unitType;
        parentUnit = currentUnit;
        parentOrder = currentOrder;
        price = cost;
        weaponType = baseUnit;
    }
    

    public void GrayOutButton(){
        grayedOut = true;
        GetComponent<Image>().sprite = buyGray;
    }

    public void UnGrayButton(){
        grayedOut = false;
        GetComponent<Image>().sprite = buyGreen;
    }

    void HandleClick(){
        if(grayedOut == false){
            UnlockItem(parentType, parentOrder, parentUnit);
        }
    }

    void UnlockItem(string itemType, int itemOrder, string thisUnit){
        string bragString;
        if(itemType == "Recruit"){
            stringToReplace = "highestUnit";
        }
        else if(itemType == "Weapon"){
            if(weaponType == "Thrower"){
                stringToReplace = "highestThrower";
            }
            else{
                stringToReplace = "highestShooter";
            }
        }else if(itemType == "Upgrade"){
            if(weaponType == "Fort"){
                stringToReplace = "fortLevel";
            }
            else{
                stringToReplace = "popPointsLevel";
            }	
        }
        if(thisUnit == "Mikey"){
            bragString = "Crazy " + thisUnit;
        }else if(thisUnit == "Balloon"){
            bragString = "the Water " + thisUnit;
        }else if(thisUnit == "Diaper"){
            bragString = "the Dirty " + thisUnit;
        }else if(thisUnit == "Paintball"){
            bragString = "the " + thisUnit + " Gun";
        }else if(thisUnit == "Baseball"){
            bragString = "the Bambino";
        }else{
            bragString = "the " + thisUnit;
        }

        if(GameObject.Find("GPGHandler")){
            GameObject.Find("GPGHandler").GetComponent<GPGHandler_Script>().UnlockAchievement(GPGSIds.achievement_first_upgrade);
        }

        PlayerPrefs.SetInt("money", PlayerPrefs.GetInt("money") - price);
        PlayerPrefs.SetInt(stringToReplace, itemOrder);
        GetComponent<AudioSource>().PlayOneShot(audioChaChing);
        GameObject.Find("InfoPanel").transform.Find("Body").GetComponent<Text>().text = "Congratulations!\nYou unlocked " + bragString + "!";
        GameObject.Find("InfoPanel").transform.Find("Header").GetComponent<Image>().enabled = false;
        GameObject.Find("InfoPanel").GetComponent<Animator>().SetTrigger("SlideIn");
        Camera.main.GetComponent<LemonadeCamera_Script>().infoActive = true;
        GrayOutButton();
        for(int i = 0; i < unitHolderArray.Length; i++){
            LemonadeZoomButton_Script currentZoomScript = unitHolderArray[i].GetComponentInChildren<LemonadeZoomButton_Script>();
            currentZoomScript.PopulateStats(currentZoomScript.gameObject.tag);
            currentZoomScript.AddCheckAfterBuying(thisUnit);
        }
    }
}
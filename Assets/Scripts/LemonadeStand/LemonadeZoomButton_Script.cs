using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LemonadeZoomButton_Script : MonoBehaviour
{
    LemonadeCamera_Script lemonadeCameraScript;
    bool itemActive;
    bool lerpingOver;
    Vector2 startPosition;
    Vector2 newPosition;
    Text statsText;
    Text priceText;
    Text requiredText;
    Transform buyButton;
    Transform backButton;
    Transform checkMark;
    int health;
    int power;
    int speed;
    int cost;
    bool gotChildren;
    string unitType;
    int highUnit;
    int highThrower;
    int highShooter;
    int highFort;
    int highPopPoints;
    int money;
    BuyButton_Script buyButtonScript;
    string baseUnit;
    int weaponOrder;
    int recruitOrder;
    int upgradeOrder;
    int currentOrder;
    string thisUnit;
    string xmlText;
    Transform parentPanel;

    bool statsPopulated;
    // Start is called before the first frame update
    void Start()
    {
        highUnit = PlayerPrefs.GetInt("highestUnit");
        highShooter = PlayerPrefs.GetInt("highestShooter");
        highThrower = PlayerPrefs.GetInt("highestThrower");
        money = PlayerPrefs.GetInt("money");
        parentPanel = transform.parent.parent;
        startPosition = GetComponent<RectTransform>().anchoredPosition;

        lemonadeCameraScript = Camera.main.GetComponent<LemonadeCamera_Script>();
        GetComponent<Button>().onClick.AddListener(HandleClick);
        
        foreach (Transform child in transform.parent) {
            if(child.name == "Stats"){
                statsText = child.GetComponent<Text>();
            }
            if(child.name == "Price"){
                priceText = child.GetComponent<Text>();
            }
            if(child.name == "Required"){
                requiredText = child.GetComponent<Text>();
            }
            if(child.name == "BackButton"){
                backButton = child;
            }
            if(child.name == "BuyButton"){
                buyButton = child;
                buyButtonScript = buyButton.GetComponent<BuyButton_Script>();
            }
            if(child.name == "CheckMark"){
                checkMark = child;
                checkMark.GetComponent<Image>().enabled = false;
            }
        }
        DeactivateItems();
    }

    // Update is called once per frame
    void Update()
    {
        
        if(lerpingOver){
            if(GetComponent<RectTransform>().anchoredPosition.x != newPosition.x){
                GetComponent<RectTransform>().anchoredPosition = Vector2.Lerp(GetComponent<RectTransform>().anchoredPosition, newPosition, Time.deltaTime * 5.0f);
                parentPanel.GetComponent<RectTransform>().localScale = Vector3.Lerp(parentPanel.GetComponent<RectTransform>().localScale, new Vector3(3f,3f,1f), Time.deltaTime * 5.0f);
            }
            else{
                lerpingOver = false;
            }
        }
        
        highUnit = PlayerPrefs.GetInt("highestUnit");
        highShooter = PlayerPrefs.GetInt("highestShooter");
        highThrower = PlayerPrefs.GetInt("highestThrower");
        highFort = PlayerPrefs.GetInt("fortLevel");
        highPopPoints = PlayerPrefs.GetInt("popPointsLevel");
        money = PlayerPrefs.GetInt("money");
        
        if(statsPopulated == false){	
            PopulateStats(gameObject.tag);
            AddCheck();
            statsPopulated = true;
        }
    }
    public void DeactivateItems(){
        backButton.GetComponent<Image>().enabled = false;
        buyButton.GetComponent<Image>().enabled = false;
        priceText.enabled = false;
        statsText.enabled = false;
        requiredText.enabled = false;
        itemActive = false;
    }

    void HandleClick(){
        if(!itemActive){
            string currentUnit = gameObject.tag;
            statsPopulated = false;
            newPosition = new Vector2(GetComponent<RectTransform>().anchoredPosition.x - 78f, GetComponent<RectTransform>().anchoredPosition.y);
            lerpingOver = true;
            statsText.enabled = true;
            priceText.enabled = true;
            requiredText.enabled = true;
            parentPanel.Find("BackButton").GetComponent<Image>().enabled = false;
            backButton.GetComponent<Image>().enabled = true;
            buyButton.GetComponent<Image>().enabled = true;

            parentPanel.GetComponent<Animator>().SetBool(gameObject.tag, true);
            
            itemActive = true;
        }
    }

    public void ResetPosition(){
        lerpingOver = false;
        GetComponent<RectTransform>().anchoredPosition = startPosition;
        parentPanel.GetComponent<Animator>().SetBool(gameObject.tag, false);
        DeactivateItems();
    }

    public void PopulateStats(string currentUnit){
        // foreach (Transform child in transform.parent) {
        //     if(child.CompareTag("BuyButton")){
        //         buyButton = child;
        //         buyButtonScript = buyButton.GetComponent<BuyButton_Script>();
        //     }
        // }

        if(transform.parent.parent.name == "RecruitsPanel"){
            xmlText = lemonadeCameraScript.recruitXmlText;
            unitType = "Recruit";
        }
        if(transform.parent.parent.name == "WeaponsPanel"){
            xmlText = lemonadeCameraScript.weaponXmlText;
            unitType = "Weapon";
        }
        if(transform.parent.parent.name == "UpgradesPanel"){
            xmlText = lemonadeCameraScript.upgradeXmlText;
            unitType = "Upgrade";
        }
        
        TinyXmlReaderCS reader = new TinyXmlReaderCS(xmlText);
        
        if(unitType == "Recruit"){
            while (reader.Read()){
                if (reader.tagName == "boytype" && reader.isOpeningTag){
                    while(reader.Read("boytype")) // read as long as not encountering the closing tag for Skills
                    { 
                        if (reader.isOpeningTag)
                        {
                            if(reader.tagName == "name"){
                                thisUnit = reader.content;
                            }
                            if(thisUnit == currentUnit){
                                if(reader.tagName == "cost"){
                                    cost = int.Parse(reader.content);
                                }
                                if(reader.tagName == "health"){
                                    health = int.Parse(reader.content);
                                }
                                if(reader.tagName == "speed"){
                                    speed = int.Parse(reader.content);
                                }
                                if(unitType != "Cannon"){
                                    if(reader.tagName == "power"){
                                        power = int.Parse(reader.content);
                                    }
                                }else{
                                    power = health;
                                }
                                if(reader.tagName == "order"){
                                    recruitOrder = int.Parse(reader.content);
                                    currentOrder = recruitOrder;
                                    if(recruitOrder <= highUnit){
                                        buyButtonScript.GrayOutButton();
                                    }
                                    else if(recruitOrder > highUnit && recruitOrder != (highUnit + 1)){
                                        buyButtonScript.GrayOutButton();
                                    }
                                    else if(recruitOrder == (highUnit + 1) && money < cost){
                                        buyButtonScript.GrayOutButton();
                                    }
                                }
                                
                                statsText.text = "Health: " + health.ToString() + "\n";
                                statsText.text += "Power: " + power.ToString() + "\n";
                                statsText.text += "Speed: " + speed.ToString() + "\n";
                                priceText.text = "$" + cost.ToString();
                            }
                        }
                    }
                }
            }
        }
        
        if(unitType == "Weapon"){
            while (reader.Read()){
                if (reader.tagName == "weapontype" && reader.isOpeningTag){
                    while(reader.Read("weapontype")) // read as long as not encountering the closing tag for Skills
                    { 
                        if (reader.isOpeningTag)
                        {
                            if(reader.tagName == "name"){
                                thisUnit = reader.content;
                            }
                            if(thisUnit == currentUnit){
                                if(reader.tagName == "base"){
                                    baseUnit = reader.content;
                                }
                                if(reader.tagName == "cost"){
                                    cost = int.Parse(reader.content);
                                }
                                if(reader.tagName == "power"){
                                    power = int.Parse(reader.content);
                                }
                                if(reader.tagName == "order"){
                                    weaponOrder = int.Parse(reader.content);
                                    currentOrder = weaponOrder;
                                    if(baseUnit == "Shooter"){
                                        if(weaponOrder <= highShooter){
                                            buyButtonScript.GrayOutButton();
                                        }
                                        else if(weaponOrder > highShooter && weaponOrder != (highShooter + 1)){
                                            buyButtonScript.GrayOutButton();
                                        }
                                        else if(weaponOrder == (highShooter + 1) && money < cost){
                                            buyButtonScript.GrayOutButton();
                                        }
                                    }
                                    if(baseUnit == "Thrower"){
                                        if(weaponOrder <= highThrower){
                                            buyButtonScript.GrayOutButton();
                                        }
                                        else if(weaponOrder > highThrower && weaponOrder != (highThrower + 1)){
                                            buyButtonScript.GrayOutButton();
                                        }									
                                        else if(weaponOrder == (highThrower + 1) && money < cost){
                                            buyButtonScript.GrayOutButton();
                                        }
                                    }
                                }
                                
                                statsText.text = "Power: " + power.ToString() + "\n";
                                statsText.text += "Unit: " + baseUnit + "\n";
                                priceText.text = "$" + cost.ToString();
                            }
                        }
                    }
                }
            }
        }	
        if(unitType == "Upgrade"){
            while (reader.Read()){
                if (reader.tagName == "upgradetype" && reader.isOpeningTag){
                    while(reader.Read("upgradetype")) // read as long as not encountering the closing tag for Skills
                    { 
                        if (reader.isOpeningTag)
                        {
                            if(reader.tagName == "name"){
                                thisUnit = reader.content;
                            }
                            if(thisUnit == currentUnit){
                                if(reader.tagName == "base"){
                                    baseUnit = reader.content;
                                }
                                if(reader.tagName == "cost"){
                                    cost = int.Parse(reader.content);
                                }
                                if(reader.tagName == "points"){
                                    power = int.Parse(reader.content);
                                }
                                if(reader.tagName == "order"){
                                    upgradeOrder = int.Parse(reader.content);
                                    currentOrder = upgradeOrder;
                                    if(baseUnit == "Fort"){
                                        if(upgradeOrder <= highFort){
                                            buyButtonScript.GrayOutButton();
                                        }
                                        else if(upgradeOrder > highFort && upgradeOrder != (highFort + 1)){
                                            buyButtonScript.GrayOutButton();
                                        }
                                        else if(upgradeOrder == (highFort + 1) && money < cost){
                                            buyButtonScript.GrayOutButton();
                                        }
                                        statsText.text = "Fort Health: " + power.ToString() + "\n";									
                                    }
                                    if(baseUnit == "PopPoints"){
                                        if(upgradeOrder <= highPopPoints){
                                            buyButtonScript.GrayOutButton();
                                        }
                                        else if(upgradeOrder > highPopPoints && upgradeOrder != (highPopPoints + 1)){
                                            buyButtonScript.GrayOutButton();
                                        }									
                                        else if(upgradeOrder == (highPopPoints + 1) && money < cost){
                                            buyButtonScript.GrayOutButton();
                                        }
                                        statsText.text = "Popularity: " + power.ToString() + "\n";
                                    }
                                }
                                priceText.text = "$" + cost.ToString();
                            }
                        }
                    }
                }
            }
        }
        buyButtonScript.UpdateUnit(currentUnit, unitType, currentOrder, cost, baseUnit);
    }

    public void AddCheckAfterBuying(string thisOne){
        if(gameObject.tag == thisOne){
            Debug.Log(gameObject.tag + " " + thisOne);
            checkMark.GetComponent<Image>().enabled = true;
        }
    }

    void AddCheck(){
        if(unitType == "Weapon"){
            if(baseUnit == "Thrower"){
                if(money >= cost){
                    if(weaponOrder == highThrower + 1){
                        buyButtonScript.UnGrayButton();
                    }
                }
                if(weaponOrder <= highThrower){
                    checkMark.GetComponent<Image>().enabled = true;
                }
                else{
                    checkMark.GetComponent<Image>().enabled = false;
                }
            }
            if(baseUnit == "Shooter"){
                if(money >= cost){
                    if(weaponOrder == highShooter + 1){
                        buyButtonScript.UnGrayButton();
                    }
                }
                if(weaponOrder <= highShooter){
                    checkMark.GetComponent<Image>().enabled = true;
                }
                else{
                    checkMark.GetComponent<Image>().enabled = false;
                }
            }
        }
        if(unitType == "Recruit"){
            if(recruitOrder == highUnit + 1 && money >= cost){
                buyButtonScript.UnGrayButton();
            }
            if(recruitOrder <= highUnit){
                checkMark.GetComponent<Image>().enabled = true;
            }
            else{
                checkMark.GetComponent<Image>().enabled = false;
            }
        }
        if(unitType == "Upgrade"){
            if(baseUnit == "Fort"){
                if(money >= cost){
                    if(upgradeOrder == highFort + 1){
                        buyButtonScript.UnGrayButton();
                    }
                }
                if(upgradeOrder <= highFort){
                    checkMark.GetComponent<Image>().enabled = true;
                }
                else{
                    checkMark.GetComponent<Image>().enabled = false;
                }
            }
            if(baseUnit == "PopPoints"){
                if(money >= cost){
                    if(upgradeOrder == highPopPoints + 1){
                        buyButtonScript.UnGrayButton();
                    }
                }
                if(upgradeOrder <= highPopPoints){
                    checkMark.GetComponent<Image>().enabled = true;
                }
                else{
                    checkMark.GetComponent<Image>().enabled = false;
                }
            }
        }
    }
}

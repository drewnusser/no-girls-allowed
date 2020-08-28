using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GirlGenerator_Script : MonoBehaviour
{
    int level;
    string girlType;
    float randTrooperStart;
    float randGenTime;
    float nextGenTime;
    float randGirlGen;
    public GameObject girl;
    GameObject newGirl;
    Girl_Script girlScript;
    bool tutorial;
    string girl1;
    string girl2;
    string girl3;
    string girl4;
    string girl5;
    public string randomGirl;
    string[] girlStringArray;
    Texture[] walkingTexArray;
    Texture[] fightingTexArray;
    Texture[] fallingTexArray;
    Texture[] retreatTexArray;
    Texture[] flyingTexArray;
    bool girlsLoaded;

    TextAsset girlXmlFile;
    string girlXmlText;
    // Start is called before the first frame update
    void Start()
    {
        girlStringArray = new string[5];
        walkingTexArray = new Texture[5];
        fightingTexArray = new Texture[5];
        fallingTexArray = new Texture[5];
        retreatTexArray = new Texture[5];
        flyingTexArray = new Texture[5];
        level = PlayerPrefs.GetInt("currentlevel");
        if(level >= 20){
            level = 20;
        }
        StartCoroutine(GenerateGirls(level));
        StartCoroutine(LoadGirlXML());
        
    }

    // Update is called once per frame
    void Update()
    {
        if(level > 0 && girlsLoaded){
            if(Time.time > nextGenTime){
                GenerateGirl();
                randGenTime = Random.Range(4.0f, 10.0f);
                nextGenTime = Time.time + randGenTime;
            }
        }
    }

    IEnumerator GenerateGirls(int currentLevel){	
	string xmlText;
	TextAsset xmlFile;
	int newLevel = 0;
	
	xmlFile = Resources.Load("Data/Levels") as TextAsset;
	xmlText = xmlFile.text;
	//xmlText = System.IO.File.ReadAllText(Resources.Load("Data/Levels"));

	TinyXmlReaderCS reader = new TinyXmlReaderCS(xmlText);
	while (reader.Read()){
		if (reader.tagName == "level" && reader.isOpeningTag){
			while(reader.Read("level")) // read as long as not encountering the closing tag for Skills
			{ 
				if (reader.isOpeningTag)
				{
					if(reader.tagName == "number"){
						newLevel = int.Parse(reader.content);
					}
					if(newLevel == currentLevel){
						if(reader.tagName == "girl1"){
							girl1 = reader.content;
						}
						if(reader.tagName == "girl2"){
							girl2 = reader.content;
						}
						if(reader.tagName == "girl3"){
							girl3 = reader.content;
						}
						if(reader.tagName == "girl4"){
							girl4 = reader.content;
						}
						if(reader.tagName == "girl5"){
							girl5 = reader.content;
						}					
					}
				}
			}
		}
	}
	girlStringArray = new string[]{girl1, girl2, girl3, girl4, girl5};
	yield return null;
}

    public void GenerateGirl(){
        int girlInt = 0;
        randGirlGen = Random.Range(0.0f,10.0f);
        
        if(randGirlGen < 2f){
            randomGirl = girl1;
        }
        else if(randGirlGen < 4f){
            randomGirl = girl2;
        }
        else if(randGirlGen < 6f){
            randomGirl = girl3;
        }
        else if(randGirlGen < 8f){
            randomGirl = girl4;
        }
        else if(randGirlGen < 10f){
            randomGirl = girl5;
        }
        else{
            randomGirl = girl5;
        }
        if(randomGirl == "Trooper"){
            newGirl = Instantiate(girl, new Vector3(22f, 10f, -5f), Quaternion.identity);
        }else{
            newGirl = Instantiate(girl, new Vector3(23f, -3.0f, -5f), Quaternion.identity);
        }
        girlScript = newGirl.GetComponent<Girl_Script>();
        girlScript.SetGirl(randomGirl, girlXmlText);
        
        for(var i = 0; i < girlStringArray.Length; i++){
            if(girlStringArray[i] == randomGirl){
                girlInt = i;
            }
        }        
        girlScript.SetGirlImages(walkingTexArray[girlInt], fightingTexArray[girlInt], fallingTexArray[girlInt], retreatTexArray[girlInt], flyingTexArray[girlInt]);
    }


    IEnumerator LoadGirlXML(){
        girlXmlFile = Resources.Load("Data/Girls") as TextAsset;
        girlXmlText = girlXmlFile.text;
        for(var i = 0; i < girlStringArray.Length; i++){
            LoadGirlImages(girlStringArray[i], i, girlXmlText);
            if(i == (girlStringArray.Length - 1)){
                girlsLoaded = true;
            }
        }
        yield return null;
    }

    void LoadGirlImages(string girl, int girlInt, string xmlText){
        //xmlText = System.IO.File.ReadAllText(Resources.Load("Data/Levels"));
        TinyXmlReaderCS reader = new TinyXmlReaderCS(xmlText);
        string thisUnit = "";
        
        while (reader.Read())
        {
            if (reader.tagName == "girltype" && reader.isOpeningTag)
            {
                while(reader.Read("girltype")) // read as long as not encountering the closing tag for Skills
                { 
                    if (reader.isOpeningTag)
                    {
                        if(reader.tagName == "name"){
                            thisUnit = reader.content;
                        }
                        if(thisUnit == girl){
                            if(reader.tagName == "walkingTex"){
                                walkingTexArray[girlInt] = Resources.Load(reader.content) as Texture;
                            }
                            if(reader.tagName == "fightingTex"){
                                fightingTexArray[girlInt] = Resources.Load(reader.content) as Texture;
                            }
                            if(reader.tagName == "fallingTex"){
                                fallingTexArray[girlInt] = Resources.Load(reader.content) as Texture;
                            }
                            if(reader.tagName == "retreatTex"){
                                retreatTexArray[girlInt] = Resources.Load(reader.content) as Texture;
                            }
                            if(reader.tagName == "flyingTex"){
                                flyingTexArray[girlInt] = Resources.Load(reader.content) as Texture;
                            }
                        }
                    }
                }
            }
        }
    }
}

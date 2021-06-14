using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SeasonHandler : MonoBehaviour
{
    [SerializeField] AudioClip christmasAudio;
    [SerializeField] Sprite christmasTree;
    [SerializeField] Sprite christmasBG;
    [SerializeField] Sprite christmasFortFront;
    [SerializeField] Sprite christmasBush;
    [SerializeField] Sprite christmasInsideFort;
    [SerializeField] Sprite christmasLemonadeStand;
    [SerializeField] Sprite christmasLemonadeSalesman;
    [SerializeField] Sprite christmasLemonadePitcher;
    [SerializeField] Material christmasMainTrail;
    [SerializeField] Sprite christmasMainHills;
    [SerializeField] Material christmasMainTree;
    [SerializeField] Material christmasMainBush;
    [SerializeField] GameObject snowParticles;
    [SerializeField] Sprite autumnTree;
    [SerializeField] Sprite autumnBG;
    [SerializeField] Sprite autumnBush;
    [SerializeField] Material autumnMainTrail;
    [SerializeField] Sprite autumnMainHills;
    [SerializeField] Material autumnMainTree;
    [SerializeField] Material autumnMainBush;
    public bool isChristmas = false;


    void OnEnable()
    {
        isChristmas = DateTime.Now.Month < 3 || DateTime.Now.Month > 11;
        SceneManager.sceneLoaded += OnLevelFinishedLoading;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnLevelFinishedLoading;
    }
    void OnLevelFinishedLoading(Scene scene, LoadSceneMode mode)
    {
        int currentMonth = DateTime.Now.Month;
        // Load Christmas assets if it's between Dec and Feb
        if(currentMonth < 3 || currentMonth > 11){
            if(scene.name == "MainScreen"){
                GameObject.Find("MusicHolder").GetComponent<AudioSource>().clip = christmasAudio;
                GameObject.Find("MainMenuBG").GetComponent<Image>().sprite = christmasBG;
                GameObject.Find("Tree").GetComponent<Image>().sprite = christmasTree;
                GameObject.Find("FortFront").GetComponent<Image>().sprite = christmasFortFront;
                var bushes = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Bush");
                foreach(GameObject bush in bushes){
                    bush.GetComponent<Image>().sprite = christmasBush;
                }
            }
            if(scene.name == "InsideFort"){
                GameObject.Find("Background").GetComponent<Image>().sprite = christmasBG;
                GameObject.Find("Tree").GetComponent<Image>().sprite = christmasTree;
                GameObject.Find("InsideFort").GetComponent<Image>().sprite = christmasInsideFort;
            }
            if(scene.name == "LemonadeStand"){
                GameObject.Find("LemonadeStandBG").GetComponent<Image>().sprite = christmasBG;
                GameObject.Find("Salesman").GetComponent<Image>().sprite = christmasLemonadeSalesman;
                GameObject.Find("LemonadeStand").GetComponent<Image>().sprite = christmasLemonadeStand;
                GameObject.Find("Pitcher").GetComponent<Image>().sprite = christmasLemonadePitcher;
                var bushes = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Bush");
                foreach(GameObject bush in bushes){
                    bush.GetComponent<Image>().sprite = christmasBush;
                }                
            }
            if(scene.name == "IAP"){
                GameObject.Find("IAPBG").GetComponent<Image>().sprite = christmasBG;
                var bushes = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Bush");
                foreach(GameObject bush in bushes){
                    bush.GetComponent<Image>().sprite = christmasBush;
                }                
            }
            if(scene.name == "Main"){
                GameObject.Find("Tree").GetComponent<MeshRenderer>().material = christmasMainTree;
                GameObject.Find("Trail").GetComponent<MeshRenderer>().material = christmasMainTrail;
                GameObject.Find("Hills").GetComponent<SpriteRenderer>().sprite = christmasMainHills;
                GameObject.Find("Hills2").GetComponent<SpriteRenderer>().sprite = christmasMainHills;
                GameObject.Find("Hills2").GetComponent<SpriteRenderer>().color = new Color(194f, 255f, 251f, 255f);
                
                var bushes = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Bush");
                foreach(GameObject bush in bushes){
                    bush.GetComponent<MeshRenderer>().material = christmasMainBush;
                }
            }
        }
        // Load Autumn assets if it's between Sept and Nov
        else if(currentMonth > 8 && currentMonth < 12){
            if(scene.name == "MainScreen"){
                GameObject.Find("MainMenuBG").GetComponent<Image>().sprite = autumnBG;
                GameObject.Find("Tree").GetComponent<Image>().sprite = autumnTree;
                var bushes = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Bush");
                foreach(GameObject bush in bushes){
                    bush.GetComponent<Image>().sprite = autumnBush;
                }
            }
            if(scene.name == "InsideFort"){
                GameObject.Find("Background").GetComponent<Image>().sprite = autumnBG;
                GameObject.Find("Tree").GetComponent<Image>().sprite = autumnTree;
            }
            if(scene.name == "LemonadeStand"){
                GameObject.Find("LemonadeStandBG").GetComponent<Image>().sprite = autumnBG;
                var bushes = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Bush");
                foreach(GameObject bush in bushes){
                    bush.GetComponent<Image>().sprite = autumnBush;
                }                
            }
            if(scene.name == "IAP"){
                GameObject.Find("IAPBG").GetComponent<Image>().sprite = autumnBG;
                var bushes = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Bush");
                foreach(GameObject bush in bushes){
                    bush.GetComponent<Image>().sprite = autumnBush;
                }                
            }
            if(scene.name == "Main"){
                GameObject.Find("Tree").GetComponent<MeshRenderer>().material = autumnMainTree;
                GameObject.Find("Trail").GetComponent<MeshRenderer>().material = autumnMainTrail;
                GameObject.Find("Hills").GetComponent<SpriteRenderer>().sprite = autumnMainHills;
                GameObject.Find("Hills2").GetComponent<SpriteRenderer>().sprite = autumnMainHills;
                GameObject.Find("Hills2").GetComponent<SpriteRenderer>().color = new Color(141f, 178f, 34f, 255f);
                
                var bushes = Resources.FindObjectsOfTypeAll<GameObject>().Where(obj => obj.name == "Bush");
                foreach(GameObject bush in bushes){
                    bush.GetComponent<MeshRenderer>().material = autumnMainBush;
                }
            }
        }
    }
}

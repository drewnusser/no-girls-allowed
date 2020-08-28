using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InsideFortBackButton_Script : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void HandleClick(){
        GameObject.Find("WarPlan").GetComponent<RectTransform>().pivot = Vector2.Lerp(GetComponent<RectTransform>().pivot, new Vector2(0.5f, 0.5f), Time.deltaTime * 0.5f);
        GameObject.Find("WarPlan").GetComponent<Animator>().SetTrigger("ZoomOut");
        GameObject.Find("WarPlan").GetComponent<WarPlan_Script>().zoomedIn = false;
    }
}

using UnityEngine;
using System.Collections;
using com.shephertz.app42.paas.sdk.csharp;
using com.shephertz.app42.paas.sdk.csharp.game;


public class AppConstant : MonoBehaviour {
	
	public static string API_KEY = "4fdbd7888c5e1a31dd2313b9f37334a553ffc3ea7f4e4b04ca23b3883a20f50c";
	public static string SECRET_KEY = "d1354833e44d67c5834e70f1c47fdc7ecd58ab52c1b2384546dee21e96a156a8";
	public string GameName = "No Girls Allowed";
	private static string userName;
	public static bool isSaved = false;

	public static bool GetSaved(){
		return isSaved;
	}
	
	public static void SetSaved(bool saved){
		isSaved = saved;
	}
	
	public static ServiceAPI GetService(){
		return new ServiceAPI(API_KEY, SECRET_KEY);
	}
	
	public static ScoreBoardService GetScoreService(ServiceAPI sp){
		return sp.BuildScoreBoardService();
	}
	
}

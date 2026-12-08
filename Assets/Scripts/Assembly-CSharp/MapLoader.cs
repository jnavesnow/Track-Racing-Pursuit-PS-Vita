using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public class MapLoader : MonoBehaviour
{
	public string assetBundleUrl = "https://cdn2.mwogame.com/mwowebrbk/Levels/BattleMap_30.unity3d";

	private void Start()
	{
		StartCoroutine(LoadMap());
	}

	private IEnumerator LoadMap()
	{
		using (UnityWebRequest www = UnityWebRequest.GetAssetBundle(assetBundleUrl))
		{
		yield return www.SendWebRequest();
		if (!string.IsNullOrEmpty(www.error) || www.responseCode < 200 || www.responseCode >= 300)
		{
			Debug.LogError("Error while downloading Asset Bundle: " + www.error);
			yield break;
		}
		AssetBundle content = DownloadHandlerAssetBundle.GetContent(www);
		if (content != null)
		{
			string[] allScenePaths = content.GetAllScenePaths();
			if (allScenePaths.Length != 0)
			{
				SceneManager.LoadScene(Path.GetFileNameWithoutExtension(allScenePaths[0]));
			}
			else
			{
				Debug.LogError("No scenes found in asset bundle.");
			}
			content.Unload(unloadAllLoadedObjects: false);
		}
		}
	}
}


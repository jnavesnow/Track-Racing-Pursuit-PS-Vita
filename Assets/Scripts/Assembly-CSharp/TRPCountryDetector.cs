using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class TRPCountryDetector : MonoBehaviour
{
	[Serializable]
	private class CountryResponse
	{
		public bool ok;

		public bool success;

		public string country;

		public string code;

		public string error;
	}

	public static TRPCountryDetector Instance;

	[Header("API")]
	public string countryUrl = "https://kiskofa2006.serv00.net/games/TRP/country_get.php";

	[Header("Debug")]
	public string currentCountryCode = "XX";

	private bool started;

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			currentCountryCode = NormalizeCode(PlayerPrefs.GetString("CountryCode", "XX"));
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private void Start()
	{
		if (!started)
		{
			started = true;
			StartCoroutine(DetectCountryRoutine());
		}
	}

	public void RefreshCountry()
	{
		StartCoroutine(DetectCountryRoutine());
	}

	public static string GetSavedCountryCode()
	{
		return NormalizeCode(PlayerPrefs.GetString("CountryCode", "XX"));
	}

	public static string NormalizeCode(string code)
	{
		if (string.IsNullOrEmpty(code))
		{
			return "XX";
		}
		code = code.Trim().ToUpper();
		if (code.Length != 2)
		{
			return "XX";
		}
		return code;
	}

	private IEnumerator DetectCountryRoutine()
	{
		using (WebReq req = WebReq.Get(VitaNet.Url(countryUrl)))
		{
		req.timeout = 10;
		yield return req.SendWebRequest();
		if (!string.IsNullOrEmpty(req.error) || req.responseCode < 200 || req.responseCode >= 300)
		{
			Debug.LogWarning("Country detect failed: " + req.error);
			yield break;
		}
		string text = req.downloadHandler.text;
		Debug.Log("country_get: " + text);
		CountryResponse countryResponse = null;
		try
		{
			countryResponse = JsonUtility.FromJson<CountryResponse>(text);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("Country parse error: " + ex);
		}
		if (countryResponse == null)
		{
			yield break;
		}
		string code = ((!string.IsNullOrEmpty(countryResponse.country)) ? countryResponse.country : countryResponse.code);
		code = (currentCountryCode = NormalizeCode(code));
		PlayerPrefs.SetString("CountryCode", code);
		PlayerPrefs.Save();
		Debug.Log("Detected country code: " + code);
		}
	}
}


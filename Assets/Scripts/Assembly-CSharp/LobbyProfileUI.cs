using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.UI;

public class LobbyProfileUI : MonoBehaviour
{
	[Serializable]
	private class ApiResponse<T>
	{
		public bool ok;

		public T data;

		public string error;
	}

	[Serializable]
	private class ProfileData
	{
		public string username;

		public string displayName;

		public int money;

		public int rank;

		public bool revoUnlocked;

		public string carSet;

		public string country;
	}

	[Serializable]
	private class DisplayNameData
	{
		public string displayName;
	}

	[Serializable]
	private class IpWhoIsResponse
	{
		public bool success;

		public string ip;

		public string country;

		public string country_code;
	}

	private const string API_BASE = "https://kiskofa2006.serv00.net/games/TRP";

	private const string PROFILE_GET = "/profile_get.php";

	private const string DISPLAY_NAME_SET = "/display_name_set.php";

	private const string COUNTRY_FALLBACK_URL = "https://ipwho.is/";

	[Header("Text/UI")]
	public Component nicknameText;

	public Component moneyText;

	public Component statusText;

	public Component renameInputField;

	public UnityEngine.UI.Button renameButton;

	[Header("Rank")]
	public Text rankText;

	public bool hideRankWhenLoggedOut = true;

	[Header("Country Flag")]
	public Image countryFlagImage;

	public string fallbackCountryCode = "XX";

	public bool allowClientCountryFallback = true;

	private bool isBusy;

	private bool countryDetectBusy;

	private bool keyboardBusy;

	private bool keyboardTriggerAttached;

	private Coroutine refreshRetryRoutine;

	private void Start()
	{
		ApplyCachedUi();
		RefreshCountryFlag();
		if (renameButton != null)
		{
			renameButton.onClick.RemoveAllListeners();
			renameButton.onClick.AddListener(OnRenamePressed);
		}
		AttachNicknameKeyboard();
		TryRefreshProfile();
		if (allowClientCountryFallback)
		{
			TryDetectCountryFallback(overwriteUnknownOnly: false);
		}
	}

	private void OnEnable()
	{
		AttachNicknameKeyboard();
		ApplyCachedUi();
		RefreshCountryFlag();
		TryRefreshProfile();
		if (allowClientCountryFallback)
		{
			TryDetectCountryFallback(overwriteUnknownOnly: false);
		}
	}

	private void OnDisable()
	{
		if (refreshRetryRoutine != null)
		{
			StopCoroutine(refreshRetryRoutine);
			refreshRetryRoutine = null;
		}
	}

	public void OnLoggedIn()
	{
		if (base.gameObject.activeInHierarchy && !isBusy)
		{
			ApplyCachedUi();
			RefreshCountryFlag();
			StartCoroutine(ProfileGetRoutine());
		}
	}

	public void OnLoggedOut()
	{
		StopAllCoroutines();
		isBusy = false;
		countryDetectBusy = false;
		if (refreshRetryRoutine != null)
		{
			StopCoroutine(refreshRetryRoutine);
			refreshRetryRoutine = null;
		}
		ApplyLoggedOutUi();
	}

	private void TryRefreshProfile()
	{
		if (!base.gameObject.activeInHierarchy || isBusy)
		{
			return;
		}
		if (!string.IsNullOrEmpty(LoaderHud.AuthToken))
		{
			StartCoroutine(ProfileGetRoutine());
			return;
		}
		if (refreshRetryRoutine != null)
		{
			StopCoroutine(refreshRetryRoutine);
		}
		refreshRetryRoutine = StartCoroutine(DelayedRefreshRetry());
	}

	private IEnumerator DelayedRefreshRetry()
	{
		for (float waited = 0f; waited < 3f; waited += 0.25f)
		{
			if (!base.gameObject.activeInHierarchy)
			{
				yield break;
			}
			if (!string.IsNullOrEmpty(LoaderHud.AuthToken))
			{
				refreshRetryRoutine = null;
				if (!isBusy)
				{
					StartCoroutine(ProfileGetRoutine());
				}
				yield break;
			}
			yield return new WaitForSeconds(0.25f);
		}
		refreshRetryRoutine = null;
	}

	private void Update()
	{
		if (keyboardBusy)
		{
			return;
		}
		UnityEngine.UI.InputField field = renameInputField as UnityEngine.UI.InputField;
		if (field == null || !field.isFocused)
		{
			return;
		}
		if (VitaInput.touchCount > 0 || VitaInput.GetKeyDown(KeyCode.Mouse0))
		{
			OpenNicknameKeyboard();
		}
	}

	private void AttachNicknameKeyboard()
	{
		if (keyboardTriggerAttached)
		{
			return;
		}
		UnityEngine.UI.InputField field = renameInputField as UnityEngine.UI.InputField;
		if (field == null)
		{
			return;
		}

		EventTrigger trigger = field.GetComponent<EventTrigger>();
		if (trigger == null)
		{
			trigger = field.gameObject.AddComponent<EventTrigger>();
		}
		if (trigger.triggers == null)
		{
			trigger.triggers = new List<EventTrigger.Entry>();
		}
		AddKeyboardTrigger(trigger, EventTriggerType.PointerClick);
		AddKeyboardTrigger(trigger, EventTriggerType.Select);
		keyboardTriggerAttached = true;
	}

	private void AddKeyboardTrigger(EventTrigger trigger, EventTriggerType type)
	{
		EventTrigger.Entry entry = new EventTrigger.Entry();
		entry.eventID = type;
		entry.callback.AddListener(delegate(BaseEventData data)
		{
			OpenNicknameKeyboard();
		});
		trigger.triggers.Add(entry);
	}

	private void OpenNicknameKeyboard()
	{
		if (keyboardBusy)
		{
			return;
		}
		UnityEngine.UI.InputField field = renameInputField as UnityEngine.UI.InputField;
		if (field == null)
		{
			return;
		}

		string current = GetText(renameInputField);
		if (string.IsNullOrEmpty(current))
		{
			current = PlayerPrefs.GetString("DisplayName", "");
		}
		if (string.IsNullOrEmpty(current))
		{
			current = PlayerPrefs.GetString("name3", "");
		}
		if (string.IsNullOrEmpty(current))
		{
			current = "VitaRacer";
		}
		field.text = current;
		field.DeactivateInputField();
		keyboardBusy = VitaNativeKeyboard.Open(current, delegate(string result, bool done)
		{
			keyboardBusy = false;
			SetText(renameInputField, result ?? string.Empty);
			if (done)
			{
				OnRenamePressed();
			}
		});
	}

	public void OnRenamePressed()
	{
		if (!isBusy)
		{
			if (string.IsNullOrEmpty(LoaderHud.AuthToken))
			{
				SetText(statusText, "Login required");
				return;
			}
			string newName = GetText(renameInputField).Trim();
			StartCoroutine(RenameRoutine(newName));
		}
	}

	private IEnumerator ProfileGetRoutine()
	{
		if (isBusy)
		{
			yield break;
		}
		if (string.IsNullOrEmpty(LoaderHud.AuthToken))
		{
			ApplyCachedUi();
			RefreshCountryFlag();
			if (allowClientCountryFallback)
			{
				TryDetectCountryFallback(overwriteUnknownOnly: false);
			}
			yield break;
		}
		isBusy = true;
		SetText(statusText, "Loading...");
		using (WebReq req = WebReq.Get(VitaNet.Url(API_BASE + "/profile_get.php")))
		{
		req.timeout = 10;
		req.SetRequestHeader("Authorization", "Bearer " + LoaderHud.AuthToken);
		yield return req.SendWebRequest();
		string text = ((req.downloadHandler != null) ? req.downloadHandler.text : "");
		Debug.Log("profile_get http=" + req.responseCode + " body=" + text);
		if (!string.IsNullOrEmpty(req.error) || req.responseCode < 200 || req.responseCode >= 300)
		{
			SetText(statusText, "Load failed");
			isBusy = false;
			if (allowClientCountryFallback)
			{
				TryDetectCountryFallback(overwriteUnknownOnly: false);
			}
			yield break;
		}
		ApiResponse<ProfileData> apiResponse;
		try
		{
			apiResponse = JsonUtility.FromJson<ApiResponse<ProfileData>>(text);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("profile_get parse error: " + ex);
			SetText(statusText, "Bad JSON");
			isBusy = false;
			if (allowClientCountryFallback)
			{
				TryDetectCountryFallback(overwriteUnknownOnly: false);
			}
			yield break;
		}
		if (apiResponse == null || !apiResponse.ok || apiResponse.data == null)
		{
			SetText(statusText, "Server error");
			isBusy = false;
			if (allowClientCountryFallback)
			{
				TryDetectCountryFallback(overwriteUnknownOnly: false);
			}
			yield break;
		}
		string text2 = ((!string.IsNullOrEmpty(apiResponse.data.displayName)) ? apiResponse.data.displayName : apiResponse.data.username);
		if (string.IsNullOrEmpty(text2))
		{
			text2 = "Guest";
		}
		int money = apiResponse.data.money;
		int num = ((apiResponse.data.rank > 0) ? apiResponse.data.rank : 0);
		Debug.Log("ProfileGetRoutine server money = " + money + " rank = " + num);
		PlayerPrefs.SetString("DisplayName", text2);
		PlayerPrefs.SetString("name3", text2);
		PlayerPrefs.SetInt("Money", money);
		PlayerPrefs.SetInt("Rank", num);
		PlayerPrefs.SetInt("RevoUnlocked", apiResponse.data.revoUnlocked ? 1 : 0);
		PlayerPrefs.SetString("CarSet", apiResponse.data.carSet ?? "");
		string text3 = NormalizeCountryCode(apiResponse.data.country);
		string text4 = NormalizeCountryCode(PlayerPrefs.GetString("CountryCode", fallbackCountryCode));
		string text5 = ((!IsUnknownCountry(text3)) ? text3 : (IsUnknownCountry(text4) ? fallbackCountryCode : text4));
		PlayerPrefs.SetString("CountryCode", text5);
		PlayerPrefs.Save();
		Debug.Log("Server country = " + text3 + " | Final country = " + text5);
		try
		{
			LoaderHud.ApplyDisplayNameEverywhere(text2);
		}
		catch
		{
			try
			{
				PhotonNetwork.playerName = text2;
			}
			catch
			{
			}
		}
		SetText(nicknameText, SafePhotonName(text2));
		SetText(moneyText, "$" + money);
		RefreshRankText(num);
		SetText(renameInputField, text2);
		SetText(statusText, "");
		RefreshCountryFlag();
		isBusy = false;
		if (allowClientCountryFallback && IsUnknownCountry(text5))
		{
			TryDetectCountryFallback(overwriteUnknownOnly: true);
		}
		}
	}

	private IEnumerator RenameRoutine(string newName)
	{
		if (string.IsNullOrEmpty(LoaderHud.AuthToken))
		{
			SetText(statusText, "Login required");
			yield break;
		}
		newName = newName.Trim();
		if (string.IsNullOrEmpty(newName))
		{
			SetText(statusText, "Empty name");
			yield break;
		}
		if (newName.Length < 3 || newName.Length > 16)
		{
			SetText(statusText, "3-16 chars");
			yield break;
		}
		isBusy = true;
		SetText(statusText, "Saving...");
		string s = "{\"displayName\":\"" + EscapeJson(newName) + "\"}";
		using (WebReq req = new WebReq(VitaNet.Url(API_BASE + "/display_name_set.php"), "POST"))
		{
		req.timeout = 10;
		req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(s));
		req.downloadHandler = new DownloadHandlerBuffer();
		req.SetRequestHeader("Content-Type", "application/json; charset=utf-8");
		req.SetRequestHeader("Authorization", "Bearer " + LoaderHud.AuthToken);
		yield return req.SendWebRequest();
		string text = ((req.downloadHandler != null) ? req.downloadHandler.text : "");
		Debug.Log("display_name_set http=" + req.responseCode + " body=" + text);
		if (!string.IsNullOrEmpty(req.error) || req.responseCode < 200 || req.responseCode >= 300)
		{
			SetText(statusText, "Rename failed");
			isBusy = false;
			yield break;
		}
		ApiResponse<DisplayNameData> apiResponse;
		try
		{
			apiResponse = JsonUtility.FromJson<ApiResponse<DisplayNameData>>(text);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("display_name_set parse error: " + ex);
			SetText(statusText, "Bad JSON");
			isBusy = false;
			yield break;
		}
		if (apiResponse == null || !apiResponse.ok || apiResponse.data == null || string.IsNullOrEmpty(apiResponse.data.displayName))
		{
			SetText(statusText, "Server error");
			isBusy = false;
			yield break;
		}
		string displayName = apiResponse.data.displayName;
		PlayerPrefs.SetString("DisplayName", displayName);
		PlayerPrefs.SetString("name3", displayName);
		PlayerPrefs.Save();
		try
		{
			LoaderHud.ApplyDisplayNameEverywhere(displayName);
		}
		catch
		{
			try
			{
				PhotonNetwork.playerName = displayName;
			}
			catch
			{
			}
		}
		SetText(nicknameText, SafePhotonName(displayName));
		SetText(renameInputField, displayName);
		SetText(statusText, "Saved");
		RefreshCountryFlag();
		isBusy = false;
		}
	}

	private void ApplyCachedUi()
	{
		string text = PlayerPrefs.GetString("DisplayName", "");
		int num = PlayerPrefs.GetInt("Money", 0);
		int rank = PlayerPrefs.GetInt("Rank", 0);
		Debug.Log("ApplyCachedUi savedMoney = " + num + " savedRank = " + rank);
		if (VitaCompat.IsNullOrWhiteSpace(text))
		{
			text = PlayerPrefs.GetString("name3", "");
		}
		if (VitaCompat.IsNullOrWhiteSpace(text))
		{
			try
			{
				if (!string.IsNullOrEmpty(PhotonNetwork.playerName))
				{
					text = PhotonNetwork.playerName;
				}
			}
			catch
			{
			}
		}
		if (VitaCompat.IsNullOrWhiteSpace(text))
		{
			text = "Guest";
		}
		SetText(nicknameText, SafePhotonName(text));
		SetText(moneyText, "$" + num);
		RefreshRankText(rank);
		SetText(renameInputField, text);
		SetText(statusText, "");
		RefreshCountryFlag();
	}

	private void ApplyLoggedOutUi()
	{
		SetText(nicknameText, "Guest");
		SetText(moneyText, "$0");
		SetText(statusText, "");
		SetText(renameInputField, "");
		if (rankText != null)
		{
			if (hideRankWhenLoggedOut)
			{
				rankText.text = "";
			}
			else
			{
				rankText.text = "Rank: -";
			}
		}
		RefreshCountryFlag();
	}

	private void RefreshRankText(int rank)
	{
		if (!(rankText == null))
		{
			if (rank <= 0)
			{
				rankText.text = "Rank: -";
			}
			else
			{
				rankText.text = "Rank: " + rank;
			}
		}
	}

	private void RefreshCountryFlag()
	{
		if (!(countryFlagImage == null))
		{
			string countryCode = NormalizeCountryCode(PlayerPrefs.GetString("CountryCode", fallbackCountryCode));
			Sprite sprite = LoadFlagSprite(countryCode);
			countryFlagImage.sprite = sprite;
			countryFlagImage.enabled = sprite != null;
		}
	}

	private Sprite LoadFlagSprite(string countryCode)
	{
		string text = NormalizeCountryCode(countryCode).ToLower();
		Sprite sprite = Resources.Load<Sprite>("Flags/" + text);
		if (sprite == null)
		{
			sprite = Resources.Load<Sprite>("Flags/" + fallbackCountryCode.ToLower());
		}
		return sprite;
	}

	private string NormalizeCountryCode(string code)
	{
		if (string.IsNullOrEmpty(code))
		{
			return fallbackCountryCode;
		}
		code = code.Trim().ToUpper();
		if (code.Length != 2)
		{
			return fallbackCountryCode;
		}
		return code;
	}

	private bool IsUnknownCountry(string code)
	{
		code = NormalizeCountryCode(code);
		return string.Equals(code, fallbackCountryCode, StringComparison.OrdinalIgnoreCase);
	}

	private void TryDetectCountryFallback(bool overwriteUnknownOnly)
	{
		if (!allowClientCountryFallback || !base.gameObject.activeInHierarchy || countryDetectBusy)
		{
			return;
		}
		if (overwriteUnknownOnly)
		{
			string code = NormalizeCountryCode(PlayerPrefs.GetString("CountryCode", fallbackCountryCode));
			if (!IsUnknownCountry(code))
			{
				return;
			}
		}
		StartCoroutine(DetectCountryFromIpApiRoutine(overwriteUnknownOnly));
	}

	private IEnumerator DetectCountryFromIpApiRoutine(bool overwriteUnknownOnly)
	{
		countryDetectBusy = true;
		using (WebReq req = WebReq.Get(VitaNet.Url("https://ipwho.is/")))
		{
			req.timeout = 8;
			yield return req.SendWebRequest();
			if (!string.IsNullOrEmpty(req.error) || req.responseCode < 200 || req.responseCode >= 300)
			{
				Debug.LogWarning("Country fallback failed: " + req.error);
				countryDetectBusy = false;
				yield break;
			}
			string text = ((req.downloadHandler != null) ? req.downloadHandler.text : "");
			Debug.Log("country fallback json: " + text);
			IpWhoIsResponse ipWhoIsResponse;
			try
			{
				ipWhoIsResponse = JsonUtility.FromJson<IpWhoIsResponse>(text);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Country fallback parse error: " + ex);
				countryDetectBusy = false;
				yield break;
			}
			if (ipWhoIsResponse == null)
			{
				countryDetectBusy = false;
				yield break;
			}
			if (!ipWhoIsResponse.success)
			{
				Debug.LogWarning("Country fallback returned success=false");
				countryDetectBusy = false;
				yield break;
			}
			string text2 = NormalizeCountryCode(ipWhoIsResponse.country_code);
			Debug.Log("Detected fallback country code: " + text2);
			if (IsUnknownCountry(text2))
			{
				countryDetectBusy = false;
				yield break;
			}
			string code = NormalizeCountryCode(PlayerPrefs.GetString("CountryCode", fallbackCountryCode));
			if (overwriteUnknownOnly && !IsUnknownCountry(code))
			{
				countryDetectBusy = false;
				yield break;
			}
			PlayerPrefs.SetString("CountryCode", text2);
			PlayerPrefs.Save();
			RefreshCountryFlag();
			Debug.Log("Client fallback country detected and applied: " + text2);
		}
		countryDetectBusy = false;
	}

	private string SafePhotonName(string fallback)
	{
		try
		{
			if (!string.IsNullOrEmpty(PhotonNetwork.playerName))
			{
				return PhotonNetwork.playerName;
			}
		}
		catch
		{
		}
		return fallback;
	}

	private static string EscapeJson(string s)
	{
		if (s == null)
		{
			return "";
		}
		return s.Replace("\\", "\\\\").Replace("\"", "\\\"");
	}

	private static string GetText(Component c)
	{
		if (c == null)
		{
			return "";
		}
		PropertyInfo property = c.GetType().GetProperty("text", BindingFlags.Instance | BindingFlags.Public);
		if (property != null && property.PropertyType == typeof(string))
		{
			return (string)property.GetValue(c, null);
		}
		FieldInfo field = c.GetType().GetField("text", BindingFlags.Instance | BindingFlags.Public);
		if (field != null && field.FieldType == typeof(string))
		{
			return (string)field.GetValue(c);
		}
		return "";
	}

	private static void SetText(Component c, string value)
	{
		if (c == null)
		{
			return;
		}
		PropertyInfo property = c.GetType().GetProperty("text", BindingFlags.Instance | BindingFlags.Public);
		if (property != null && property.CanWrite && property.PropertyType == typeof(string))
		{
			property.SetValue(c, value, null);
			return;
		}
		FieldInfo field = c.GetType().GetField("text", BindingFlags.Instance | BindingFlags.Public);
		if (field != null && field.FieldType == typeof(string))
		{
			field.SetValue(c, value);
		}
	}
}


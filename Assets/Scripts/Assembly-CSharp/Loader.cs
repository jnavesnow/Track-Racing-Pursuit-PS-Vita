using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using EVP;

public class Loader : GuiClasses
{
	[Serializable]
	private class DisplayNameData
	{
		public string displayName;
	}

	[Serializable]
	private class ApiResponse<T>
	{
		public bool ok;

		public T data;

		public string error;
	}

	[Serializable]
	private class FriendsData
	{
		public string[] friends;
	}

	[Serializable]
	private class AddRemoveData
	{
		public bool added;

		public bool removed;
	}

	private const string API_BASE = "https://kiskofa2006.serv00.net/games/TRP";

	private const string FRIENDS_GET = "/friends_get.php";

	private const string FRIENDS_ADD = "/friends_add.php";

	private const string FRIENDS_REMOVE = "/friends_remove.php";

	private const string DISPLAY_NAME_SET = "/display_name_set.php";

	private string _displayNameEdit;

	private string _displayNameStatus = "";

	private float _displayNameStatusUntil;

	private List<FriendInfo> m_emptyFriends = new List<FriendInfo>();

	public HashSet<string> friends = new HashSet<string>();

	private bool offlineBan;

	internal MyCor mapLoading = new MyCor();

	public int? m_serverRegion;

	internal const Contr controls = Contr.keys;

	public string url;

	public bool vkSite;

	public bool kongregate;

	public static Uri url2 = new Uri("https://Unkonwn.com");

	public bool bots;

	public ConsoleWindow consoleWindow;

	public Settings m_settings;

	public InputManager m_Inputmanager;

	public GuiSkins m_guiSkins;

	public Res m_res;

	internal GUISkin defSkin;

	public static bool onValidateTest;

	internal int appId;

	public bool menuLoaded;

	private Vector2 oldTouch;

	public static Vector2 touchDelta;

	public static int errorCount;

	internal string[] linksButtons = new string[0];

	public static bool settingsLoaded;

	public int daysElapsed;

	internal bool ownSite;

	private static string parsedText = string.Empty;

	private static string[] parsedTextSplit = new string[0];

	public static Dictionary<string, string> webSettings = new Dictionary<string, string>();

	private string log = "";

	public List<FriendInfo> Friends => PhotonNetwork.Friends ?? m_emptyFriends;

	public int serverRegion
	{
		get
		{
			int? num = m_serverRegion;
			if (!num.HasValue)
			{
				int? num2 = (m_serverRegion = PlayerPrefs.GetInt("serverRegion2", -1));
				return num2.Value;
			}
			return num.GetValueOrDefault();
		}
		set
		{
			int? num = (m_serverRegion = value);
			PlayerPrefs.SetInt("serverRegion2", num.Value);
		}
	}

	public string playerName
	{
		get
		{
			return LoaderHud.DecorateNameIfAdmin(Filter(PlayerPrefs.GetString("name3")));
		}
		set
		{
			string text = Filter(value);
			text = text.Replace("-ADMIN-", "").Trim();
			PlayerPrefs.SetString("name3", text);
		}
	}

	public float deltaTime => Time.unscaledDeltaTime;

	public int startDay
	{
		get
		{
			return PlayerPrefs.GetInt("startDay");
		}
		set
		{
			PlayerPrefs.SetInt("startDay", value);
		}
	}

	private static int curDay => (int)(DateTime.Now.Ticks / 864000000000L);

	public int playCount
	{
		get
		{
			return PlayerPrefs.GetInt("playCount" + ((!bs.android) ? string.Empty : (bs.settings.version + string.Empty)));
		}
		set
		{
			PlayerPrefs.SetInt("playCount" + ((!bs.android) ? string.Empty : (bs.settings.version + string.Empty)), value);
		}
	}

	internal static string http => "https";

	public void ChangeDisplayName(string newName)
	{
		if (string.IsNullOrEmpty(LoaderHud.AuthToken))
		{
			Debug.LogWarning("Not logged in.");
		}
		else
		{
			StartCoroutine(ChangeDisplayNameServer(newName));
		}
	}

	private IEnumerator ChangeDisplayNameServer(string newName)
	{
		string text = API_BASE + "/display_name_set.php";
		string json = "{\"displayName\":\"" + EscapeJson(newName) + "\"}";
		using (WebReq req = CreateJsonPost(text, json))
		{
		AddAuthHeader(req);
		yield return req.SendWebRequest();
		string text2 = ((req.downloadHandler != null) ? req.downloadHandler.text : "");
		if (!string.IsNullOrEmpty(req.error) || req.responseCode < 200 || req.responseCode >= 300)
		{
			Debug.LogWarning("display_name_set failed: " + req.error + "\n" + text2);
			yield break;
		}
		ApiResponse<DisplayNameData> apiResponse;
		try
		{
			apiResponse = JsonUtility.FromJson<ApiResponse<DisplayNameData>>(text2);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("display_name_set JSON parse error: " + ex?.ToString() + "\nBODY:\n" + text2);
			yield break;
		}
		if (apiResponse == null || !apiResponse.ok)
		{
			Debug.LogWarning("display_name_set server error: " + ((apiResponse != null) ? apiResponse.error : "null"));
			yield break;
		}
		string displayName = apiResponse.data.displayName;
		PlayerPrefs.SetString("DisplayName", displayName);
		PlayerPrefs.SetString("name3", displayName);
		PlayerPrefs.Save();
		LoaderHud.ApplyDisplayNameEverywhere(displayName);
		Debug.Log("Display name updated to: " + PhotonNetwork.playerName);
		}
	}

	private static void AddAuthHeader(WebReq req)
	{
		if (!string.IsNullOrEmpty(LoaderHud.AuthToken))
		{
			req.SetRequestHeader("Authorization", "Bearer " + LoaderHud.AuthToken);
		}
	}

	private static WebReq CreateJsonPost(string url, string json)
	{
		WebReq unityWebRequest = new WebReq(VitaNet.Url(url), "POST");
		unityWebRequest.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
		unityWebRequest.downloadHandler = new DownloadHandlerBuffer();
		unityWebRequest.SetRequestHeader("Content-Type", "application/json; charset=utf-8");
		return unityWebRequest;
	}

	private static string EscapeJson(string s)
	{
		if (s == null)
		{
			return "";
		}
		return s.Replace("\\", "\\\\").Replace("\"", "\\\"");
	}

	public void OnSessionAuthed()
	{
		LoadFriends();
		RefreshFriends();
		LobbyProfileUI lobbyProfileUI = UnityEngine.Object.FindObjectOfType<LobbyProfileUI>();
		if (lobbyProfileUI != null)
		{
			lobbyProfileUI.OnLoggedIn();
		}
	}

	private void OnJoinedLobby()
	{
		RefreshFriends();
		LobbyProfileUI lobbyProfileUI = UnityEngine.Object.FindObjectOfType<LobbyProfileUI>();
		if (lobbyProfileUI != null)
		{
			lobbyProfileUI.OnLoggedIn();
		}
	}

	public void FriendsWindow()
	{
		GUILayout.Label("Your name is: " + PhotonNetwork.playerName);
		if (GUILayout.Button("Add Friend", GUILayout.ExpandWidth(expand: false)))
		{
			string s = "";
			bs.win.ShowWindow(delegate
			{
				GUILayout.BeginHorizontal();
				Label("Name:");
				s = GuiClasses.VitaTextField("add_friend", s, 0);
				GUILayout.EndHorizontal();
				if (Button("Add"))
				{
					bs._Loader.AddFriend(s);
					bs.win.Back();
				}
			});
		}
		foreach (FriendInfo item in Friends.OrderByDescending((FriendInfo a) => a.IsOnline))
		{
			if (Button(item.Name + ((!item.IsOnline) ? "(Offline)" : "")))
			{
				bs._Loader.FriendWindow(item);
			}
		}
	}

	private void LoadFriends()
	{
		friends = new HashSet<string>();
		if (!string.IsNullOrEmpty(LoaderHud.AuthToken))
		{
			StartCoroutine(FetchFriendsFromServer());
		}
	}

	private IEnumerator FetchFriendsFromServer()
	{
		string uri = API_BASE + "/friends_get.php";
		using (WebReq req = WebReq.Get(VitaNet.Url(uri)))
		{
		AddAuthHeader(req);
		yield return req.SendWebRequest();
		string text = ((req.downloadHandler != null) ? req.downloadHandler.text : "");
		if (!string.IsNullOrEmpty(req.error) || req.responseCode < 200 || req.responseCode >= 300)
		{
			Debug.LogWarning("friends_get failed: " + req.error + " http=" + req.responseCode + "\n" + text);
			yield break;
		}
		ApiResponse<FriendsData> apiResponse;
		try
		{
			apiResponse = JsonUtility.FromJson<ApiResponse<FriendsData>>(text);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("friends_get JSON parse error: " + ex?.ToString() + "\nBODY:\n" + text);
			yield break;
		}
		if (apiResponse == null || !apiResponse.ok)
		{
			Debug.LogWarning("friends_get server error: " + ((apiResponse != null) ? apiResponse.error : "null") + "\nBODY:\n" + text);
			yield break;
		}
		string[] source = ((apiResponse.data != null && apiResponse.data.friends != null) ? apiResponse.data.friends : new string[0]);
		friends = new HashSet<string>(source.Select(Filter));
		RefreshFriends();
		}
	}

	public void AddFriend(string s)
	{
		s = Filter(s);
		if (!string.IsNullOrEmpty(s) && !(s == "-"))
		{
			StartCoroutine(AddFriendServer(s));
		}
	}

	private IEnumerator AddFriendServer(string name)
	{
		if (string.IsNullOrEmpty(LoaderHud.AuthToken))
		{
			Debug.LogWarning("friends_add: no token (not logged in)");
			yield break;
		}
		string text = API_BASE + "/friends_add.php";
		string json = "{\"name\":\"" + EscapeJson(name) + "\"}";
		using (WebReq req = CreateJsonPost(text, json))
		{
		AddAuthHeader(req);
		yield return req.SendWebRequest();
		string text2 = ((req.downloadHandler != null) ? req.downloadHandler.text : "");
		if (!string.IsNullOrEmpty(req.error) || req.responseCode < 200 || req.responseCode >= 300)
		{
			Debug.LogWarning("friends_add failed: " + req.error + " http=" + req.responseCode + "\n" + text2);
			yield break;
		}
		ApiResponse<AddRemoveData> apiResponse;
		try
		{
			apiResponse = JsonUtility.FromJson<ApiResponse<AddRemoveData>>(text2);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("friends_add JSON parse error: " + ex?.ToString() + "\nBODY:\n" + text2);
			yield break;
		}
		if (apiResponse == null || !apiResponse.ok)
		{
			Debug.LogWarning("friends_add server error: " + ((apiResponse != null) ? apiResponse.error : "null") + "\nBODY:\n" + text2);
			yield break;
		}
		friends.Add(name);
		RefreshFriends();
		}
	}

	public void RemoveFriend(string s)
	{
		s = Filter(s);
		if (!string.IsNullOrEmpty(s) && !(s == "-"))
		{
			StartCoroutine(RemoveFriendServer(s));
		}
	}

	private IEnumerator RemoveFriendServer(string name)
	{
		if (string.IsNullOrEmpty(LoaderHud.AuthToken))
		{
			Debug.LogWarning("friends_remove: no token (not logged in)");
			yield break;
		}
		string text = API_BASE + "/friends_remove.php";
		string json = "{\"name\":\"" + EscapeJson(name) + "\"}";
		using (WebReq req = CreateJsonPost(text, json))
		{
		AddAuthHeader(req);
		yield return req.SendWebRequest();
		string text2 = ((req.downloadHandler != null) ? req.downloadHandler.text : "");
		if (!string.IsNullOrEmpty(req.error) || req.responseCode < 200 || req.responseCode >= 300)
		{
			Debug.LogWarning("friends_remove failed: " + req.error + " http=" + req.responseCode + "\n" + text2);
			yield break;
		}
		ApiResponse<AddRemoveData> apiResponse;
		try
		{
			apiResponse = JsonUtility.FromJson<ApiResponse<AddRemoveData>>(text2);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("friends_remove JSON parse error: " + ex?.ToString() + "\nBODY:\n" + text2);
			yield break;
		}
		if (apiResponse == null || !apiResponse.ok)
		{
			Debug.LogWarning("friends_remove server error: " + ((apiResponse != null) ? apiResponse.error : "null") + "\nBODY:\n" + text2);
			yield break;
		}
		friends.Remove(name);
		RefreshFriends();
		}
	}

	public void RefreshFriends()
	{
		if (PhotonNetwork.connectionStateDetailed == PeerState.JoinedLobby && friends != null && friends.Count > 0)
		{
			PhotonNetwork.FindFriends(friends.ToArray());
		}
	}

	public void FriendWindow(FriendInfo f)
	{
		bs.win.ShowWindow(delegate
		{
			bool flag = bs._Loader.friends.Contains(f.Name);
			Label("Name: " + f.Name);
			Label("Status: " + (f.IsOnline ? "Online" : "Offline"));
			if (f.IsInRoom)
			{
				GUILayout.BeginHorizontal();
				Label("Room:" + f.Room);
				if (flag && Button("Join"))
				{
					PhotonNetwork.GetRoomList().FirstOrDefault((RoomInfo a) => a.name == f.Room);
					bs._Loader.LoadLevel(host: false);
				}
				GUILayout.EndHorizontal();
			}
			if (!flag)
			{
				if (Button("Add to friends"))
				{
					AddFriend(f.Name);
				}
			}
			else if (Button("Remove from friends"))
			{
				RemoveFriend(f.Name);
			}
		});
	}

	public static string Removehtmlcode(string a)
	{
		a = a.Replace('\n', ' ');
		string text = "";
		bool flag = false;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < a.Length; i++)
		{
			if (a.Substring(i, 1) == "<")
			{
				flag = true;
			}
			if (a.Substring(i, 1) == ">" && flag)
			{
				flag = false;
				text = "";
				stringBuilder.Append("<");
			}
			if (flag)
			{
				text += a.Substring(i, 1);
			}
			if (!flag)
			{
				stringBuilder.Append(a.Substring(i, 1));
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			stringBuilder.Append(text);
		}
		return stringBuilder.ToString();
	}

	public void LoadLevel(bool host)
	{
		if (!mapLoading.ended)
		{
			Debug.LogWarning("level already loading");
		}
	}

	public void InitUrl()
	{
		Url((!bs.isDebug) ? Application.absoluteURL : "https://test.com");
		ExternalEval("u.getUnity().SendMessage('Loader', 'Url',typeof GetUrl==='undefined'?document.location.toString(): GetUrl());");
		if (bs.isDebug)
		{
			StartCoroutine(bs.AddMethod(1f, delegate
			{
				web.LogEvent(EventGroup.Site, GetHostName());
			}));
		}
	}

	public static string GetHostName()
	{
		string[] array = url2.Host.Split('.');
		if (array.Length > 2)
		{
			return array[array.Length - 2];
		}
		return array[0];
	}

	private void ExternalEval(string P0)
	{
		ext.ExternalEval(P0);
	}

	public void Url(string s)
	{
		url = s.ToLower();
		vkSite = s.Contains("vk.com");
		kongregate = s.Contains("kongregate.com");
		bs._Loader.RefreshAds();
		if (vkSite)
		{
			bs.curDict = 1;
		}
		Uri.TryCreate(url, UriKind.Absolute, out url2);
	}

	public void Awake()
	{
		if (UnityEngine.Object.FindObjectsOfType(typeof(Loader)).Length > 1)
		{
			UnityEngine.Object.DestroyImmediate(base.gameObject);
			return;
		}
		InitValues();
		onValidateTest = true;
		if (UnityEngine.Object.FindObjectOfType<Game>() == null)
		{
			UnityEngine.Object.DontDestroyOnLoad(this);
		}
		MonoBehaviour.print("Loader Awake");
		if (Application.platform == RuntimePlatform.PSP2 && UnityEngine.Object.FindObjectOfType<VitaMenuCursor>() == null)
		{
			GameObject cursorObject = new GameObject("VitaMenuCursor");
			cursorObject.AddComponent<VitaMenuCursor>();
			UnityEngine.Object.DontDestroyOnLoad(cursorObject);
		}
		bs.hostRoom = new Room(bs._Loader.playerName + "'s room", null);
		Application.RegisterLogCallback(OnLogCallBack);
	}

	public override void OnEditorGui()
	{
	}

	public void OnValidate()
	{
		if (UnityEngine.Object.FindObjectsOfType(typeof(Loader)).Length > 1)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (Application.isPlaying && !onValidateTest)
		{
			MonoBehaviour.print("RESTART!!!!!!! " + Application.loadedLevelName);
			Application.LoadLevel(Application.loadedLevelName);
		}
		onValidateTest = true;
		InitValues();
	}

	private void InitValues()
	{
		web.corObj = (bs._Loader = this);
		bsInput.Input2 = m_Inputmanager;
		bs.settings = m_settings;
		bs.guiSkins = m_guiSkins;
		bs.settings.InitSettings();
		bs.res = m_res;
		bs._AutoQuality = GetComponent<AutoQuality>();
	}

	public void Start()
	{
		InitUrl();
		StartCoroutine(LoadSettings());
		web.Download("scripts/count.php?platform=" + bs.platformPrefix + "&version=" + bs.settings.version, delegate
		{
		}, false);
		LoadFriends();
	}

	public static string Filter(string textField)
	{
		string text = "qwertyuiopasdfghjklzxcvbnm1234567890яшертыуиопжасдфгхйклцзьчвбнмэщ";
		List<char> list = new List<char>(text.ToCharArray());
		list.AddRange(text.ToUpper().ToCharArray());
		char[] array = textField.ToCharArray();
		for (int i = 0; i < textField.Length; i++)
		{
			if (!list.Contains(textField[i]))
			{
				array[i] = '-';
			}
		}
		return new string(array);
	}

	public void Connect()
	{
		MonoBehaviour.print("Connect");
		if (bs.settings.offline && bs._Game != null)
		{
			PhotonNetwork.offlineMode = true;
			bs._Loader.HostRoom();
		}
		else if (bs.settings.useLan)
		{
			PhotonNetwork.ConnectToMaster("127.0.0.1", 5055, string.Empty, "asd");
		}
		else
		{
			Connect2();
		}
	}

	public void Connect2()
	{
		if (!menuLoaded)
		{
			if (bs.settings.offline && (bool)bs._Game)
			{
				PhotonNetwork.offlineMode = true;
				bs._Loader.HostRoom();
				return;
			}
			if (bs.settings.useLan)
			{
				PhotonNetwork.ConnectToMaster("127.0.0.1", 5055, "", "asd");
				return;
			}
		}
		string gameVersion = (bs.settings.old ? "eddy5" : (((!menuLoaded || offlineBan) ? "testoffline" : "test") + bs.settings.photonVersion));
		PhotonNetwork.PhotonServerSettings.AppID = bs.settings.serv.appIds[Mathf.Max(appId, 0) % bs.settings.serv.appIds.Length];
		if (serverRegion == -1)
		{
			PhotonNetwork.ConnectToBestCloudServer(gameVersion);
		}
		else
		{
			PhotonNetwork.ConnectToRegion((CloudRegionCode)serverRegion, gameVersion);
		}
	}

	public void FullScreen(bool fullscreen = true)
	{
		if (!bs.highQuality)
		{
			Screen.fullScreen = fullscreen;
		}
		else
		{
			Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, fullscreen);
		}
	}

	public void UpdateValues()
	{
		Camera cam = null;
		if (bs._MainCamera != null)
		{
			cam = bs._MainCamera.GetComponent<Camera>();
		}
		if (cam == null)
		{
			cam = Camera.main;
		}
		if (cam == null)
		{
			return;
		}
		bs.CameraMain = cam;
		bs.CameraMainTransform = cam.transform;
	}

	public void RefreshAds()
	{
		if ((bool)bs._LoaderHud && (bool)bs._LoaderHud.ads)
		{
			bs._LoaderHud.ads.SetActive(!bs._Loader.vkSite && !Application.isEditor && !bs.android);
		}
	}

	private void OnGUI()
	{
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.label);
		gUIStyle.fontSize = 16;
		gUIStyle.normal.textColor = Color.black;
		gUIStyle.wordWrap = true;
		GUI.Label(new Rect(10f, 30f, 200f, 150f), log, gUIStyle);
		PlayerPrefs.GetInt("Money", 0);
	}

	public void Update()
	{
		UpdateValues();
		if (bsInput.Input2.GetKeyDown(KeyCode.Escape) || bsInput.Input2.GetKeyDown(KeyCode.M))
		{
			if (!bs.win.enabled && (bool)bs._GameGui)
			{
				bs.win.ShowWindow(bs._GameGui.Menu);
			}
			else
			{
				bs.win.Back();
			}
		}
		if (bsInput.Input2.GetKeyDown(KeyCode.F12) || bsInput.Input2.GetKeyDown(KeyCode.F11))
		{
			FullScreen();
		}
		StringBuilder stringBuilder = new StringBuilder("version:" + bs.settings.version);
		if (!bs._Loader.ownSite)
		{
			stringBuilder.Append("a");
		}
		if (bs._Paypal.demo)
		{
			stringBuilder.Append("t");
		}
		if (errorCount > 0)
		{
			stringBuilder.Append(" e:" + errorCount);
		}
		if (bs.isDebug)
		{
			stringBuilder.Append(" Debug");
		}
		bs.LogScreen(stringBuilder.ToString());
		if (bsInput.Input2.GetKey((!bs.android) ? KeyCode.F4 : KeyCode.Alpha4) && bsInput.Input2.GetKeyDown((!bs.android) ? KeyCode.F6 : KeyCode.Alpha6))
		{
			consoleWindow.enabled = !consoleWindow.enabled;
		}
		bs.sbuilder.Append(bs.sbuilder2);
		log = bs.sbuilder.ToString();
		bs.sbuilder = new StringBuilder();
		UpdateInput();
		TakeScreenshot();
	}

	private static void TakeScreenshot()
	{
		if (Application.isEditor)
		{
			Action action = delegate
			{
				ScreenCapture.CaptureScreenshot("screenshots/" + DateTime.Now.Ticks + ".png");
			};
			if (VitaInput.GetKeyDown(KeyCode.Mouse3))
			{
				action();
			}
		}
	}

	private void UpdateInput()
	{
		if (VitaInput.touchCount > 0)
		{
			Vector2 vector = Vector2.zero;
			if (oldTouch != Vector2.zero)
			{
				vector = VitaInput.touches[0].position - oldTouch;
			}
			oldTouch = VitaInput.touches[0].position;
			touchDelta = vector;
		}
		else
		{
			oldTouch = Vector2.zero;
		}
	}

	public Vector2 getMouseDelta(bool returnMouse = true)
	{
		if (VitaInput.touchCount > 0)
		{
			return touchDelta / 10f;
		}
		if (returnMouse)
		{
			return new Vector2(VitaInput.GetAxis("Mouse X"), VitaInput.GetAxis("Mouse Y"));
		}
		return Vector2.zero;
	}

	public void FixedUpdate()
	{
		bs.sbuilder2 = new StringBuilder();
	}

	public static void OnLogCallBack(string condition, string stacktrace, LogType type)
	{
		if (type == LogType.Exception)
		{
			errorCount++;
		}
	}

	public void HostRoom()
	{
		RoomOptions roomOptions = new RoomOptions();
		roomOptions.maxPlayers = (byte)bs.hostRoom.maxPlayers2;
		bs.hostRoom.gravity = -12f;
		bs.hostRoom.version = 10;
		bs.hostRoom.collFix = bs.hostRoom.gameType == GameType.pursuitRace;
		bs.hostRoom.android = bs.android;
		bs.hostRoom.gameSpeed = Game.HostSpeedSetting;
		roomOptions.customRoomProperties = bs.hostRoom.customProperties;
		roomOptions.customRoomPropertiesForLobby = bs.hostRoom.customProperties.Keys.Select((object a) => a.ToString()).ToArray();
		PhotonNetwork.CreateRoom(base.room.name + " " + UnityEngine.Random.Range(0, 9), roomOptions, TypedLobby.Default);
	}

	public static void OpenUrl(string url)
	{
		ext.ExternalEval("window.top.location = '" + url + "';");
		Application.OpenURL(url);
	}

	public void SettingsWindow()
	{
		bs.win.SetupWindow(420f, 700f);
		AudioListener.volume = HorizontalSlider("Volume", AudioListener.volume, 0f, 1f);
		if (!bs.android && Button("Full Screen(f12)"))
		{
			bs._Loader.FullScreen();
		}
		if (Button("Quality Settings"))
		{
			bs.win.ShowWindow(bs._AutoQuality.DrawSetQuality);
		}
		if (Button("Setup Keyboard"))
		{
			bs.win.ShowWindow(KeyboardSetup);
		}
		// Classic: handling preset recreating the old version's looser drift (see VehicleController).
		bool classic = VehicleController.ClassicSetting;
		if (Button("Car Physics: " + (classic ? "Classic (drift)" : "New")))
		{
			classic = !classic;
			VehicleController.ClassicSetting = classic;
			if (bs._Player != null && bs._Player.m_Car != null)
			{
				bs._Player.m_Car.SetClassicPhysics(classic);
			}
		}
		// Grip / traction for either physics mode: 50%..150% in 10% steps, Default = 100%.
		float grip = VehicleController.GripSetting;
		Label("Grip: " + Mathf.RoundToInt(grip * 100f) + "%" + (Mathf.Abs(grip - 1f) < 0.01f ? " (default)" : string.Empty));
		float newGrip = grip;
		GUILayout.BeginHorizontal();
		if (Button("- Less"))
		{
			newGrip = grip - 0.1f;
		}
		if (Button("Default"))
		{
			newGrip = 1f;
		}
		if (Button("+ More"))
		{
			newGrip = grip + 0.1f;
		}
		GUILayout.EndHorizontal();
		newGrip = Mathf.Clamp(Mathf.Round(newGrip * 10f) / 10f, VehicleController.GripMin, VehicleController.GripMax);
		if (Mathf.Abs(newGrip - grip) > 0.001f)
		{
			VehicleController.GripSetting = newGrip;
			if (bs._Player != null && bs._Player.m_Car != null)
			{
				bs._Player.m_Car.SetGrip(newGrip);
			}
			VitaNetLog.Write("physics: grip set to " + Mathf.RoundToInt(newGrip * 100f) + "%");
		}
		// Game speed: a room property, so it is the same for everyone in the room.
		// In a room only the host can change it; in the menu it sets the speed you host with.
		bool inRoom = PhotonNetwork.inRoom && !PhotonNetwork.offlineMode;
		bool canSetSpeed = !inRoom || PhotonNetwork.isMasterClient;
		float speed = inRoom ? base.room.gameSpeed : Game.HostSpeedSetting;
		string speedText = Mathf.RoundToInt(speed * 100f) + "%" + (Mathf.Abs(speed - 1f) < 0.01f ? " (default)" : string.Empty);
		Label("Game Speed: " + speedText + (inRoom ? (canSetSpeed ? " (everyone in room)" : " (set by host)") : " (rooms you host)"));
		if (canSetSpeed)
		{
			float newSpeed = speed;
			GUILayout.BeginHorizontal();
			if (Button("- Slower"))
			{
				newSpeed = speed - 0.1f;
			}
			if (Button("Default"))
			{
				newSpeed = 1f;
			}
			if (Button("+ Faster"))
			{
				newSpeed = speed + 0.1f;
			}
			GUILayout.EndHorizontal();
			newSpeed = Mathf.Clamp(Mathf.Round(newSpeed * 10f) / 10f, RoomInfo.GameSpeedMin, RoomInfo.GameSpeedMax);
			if (Mathf.Abs(newSpeed - speed) > 0.001f)
			{
				Game.HostSpeedSetting = newSpeed;
				if (PhotonNetwork.inRoom || PhotonNetwork.offlineMode)
				{
					if (base.room != null)
					{
						base.room.gameSpeed = newSpeed;
					}
				}
				VitaNetLog.Write("game speed set to " + Mathf.RoundToInt(newSpeed * 100f) + "%" + (inRoom ? " (room)" : ""));
			}
		}
		if ((bool)bs._LoaderHud && Button("Logout"))
		{
			LoaderHud.AuthToken = "";
			FieldInfo field = typeof(LoaderHud).GetField("sessionAuthed", BindingFlags.Static | BindingFlags.NonPublic);
			if (field != null)
			{
				field.SetValue(null, false);
			}
			if (friends != null)
			{
				friends.Clear();
			}
			PlayerPrefs.DeleteKey("Money");
			PlayerPrefs.DeleteKey("RevoUnlocked");
			PlayerPrefs.DeleteKey("CarSet");
			PlayerPrefs.DeleteKey("name3");
			PlayerPrefs.DeleteKey("DisplayName");
			PlayerPrefs.Save();
			LobbyProfileUI lobbyProfileUI = UnityEngine.Object.FindObjectOfType<LobbyProfileUI>();
			if (lobbyProfileUI != null)
			{
				lobbyProfileUI.OnLoggedOut();
			}
			_displayNameEdit = null;
			bs._LoaderHud.SetScreen(bs._LoaderHud.EnterNick);
			bs.win.CloseWindow();
		}
		else
		{
			GUILayout.Space(10f);
			if (VitaInput.GetKey(KeyCode.LeftShift) || Application.isEditor || bs.settings.m_isDebug)
			{
				bs.settings.m_isDebug = GUILayout.Toggle(bs.settings.m_isDebug, "Debug");
			}
			bs.curDict = Toolbar(bs.curDict, bs.settings.assetDictionaries.Select((TextAsset a) => a.name).ToArray(), true, false, 99, -1, true, "Language");
		}
	}

	protected void KeyboardSetup()
	{
		bs.win.SetupWindow(700f, 600f);
		GUILayoutOption gUILayoutOption = GUILayout.Height(32f);
		GUIStyle keyboard = bs.guiSkins.keyboard;
		GUILayout.BeginHorizontal();
		GUILayout.BeginVertical();
		GUILayout.Label(string.Empty, keyboard, gUILayoutOption);
		foreach (KeyValue key in bsInput.inputManger.keys)
		{
			GUILayout.Label(bs.Tr(key.descr) + ":", keyboard, gUILayoutOption);
		}
		GUILayout.EndVertical();
		for (int i = 0; i < 2; i++)
		{
			GUILayout.BeginVertical();
			GUILayout.Label(string.Empty, keyboard, gUILayoutOption);
			foreach (KeyValue key2 in bsInput.inputManger.keys)
			{
				if (i < key2.keyCodeAlt.Length && GUILayout.Button(string.Concat(key2.keyCodeAlt[i], string.Empty), keyboard, gUILayoutOption))
				{
					FetchKey(key2, i);
				}
			}
			GUILayout.EndVertical();
		}
		GUILayout.EndHorizontal();
	}

	private void FetchKey(KeyValue a, int i)
	{
		StartCoroutine(bs.AddMethod(() => bsInput.Input2.anyKeyDown, delegate
		{
			a.keyCodeAlt[i] = FetchKey();
			a.Save();
		}));
	}

	private KeyCode FetchKey()
	{
		if (bsInput.Input2.GetKeyDown(KeyCode.Escape))
		{
			return KeyCode.None;
		}
		for (int i = 0; i < 429; i++)
		{
			if (bsInput.Input2.GetKeyDown((KeyCode)i))
			{
				return (KeyCode)i;
			}
		}
		return KeyCode.None;
	}

	public IEnumerator LoadSettings()
	{
		WebReq www = WebReq.WWW(VitaNet.Url(web.mainSite + "cops.txt" + ((!bs.isDebug) ? string.Empty : ("?" + UnityEngine.Random.value))));
		yield return www;
		if (string.IsNullOrEmpty(www.error) && !string.IsNullOrEmpty(www.text))
		{
			bs.settings.settingsTxt = www.text;
		}
		string[] array = SplitSpecial(bs.settings.settingsTxt);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = SplitOnce(array[i]);
			if (array2.Length > 1)
			{
				webSettings[array2[0].Trim()] = array2[1].Trim();
			}
		}
		if (tryGet("minVer" + bs.platformPrefix) && bs.settings.version < int.Parse(parsedText))
		{
			ext.Block(" min Vel");
		}
		if (tryGet("update" + bs.platformPrefix))
		{
			int.Parse(parsedText);
		}
		if (tryGet("buttons_" + bs.platformPrefix))
		{
			MonoBehaviour.print("Prased buttons");
			linksButtons = parsedTextSplit;
		}
		if (!bs.isDebug)
		{
			yield return new WaitForSeconds(3f);
		}
		if (tryGet("blocksites") && ContainsSite())
		{
			ext.Block(" block Sites");
		}
		tryGet("warntext");
		if (tryGet("runJs") && ContainsSite())
		{
			StartCoroutine(RunJs());
		}
		if (tryGet("warnsites"))
		{
			ContainsSite();
		}
		if (tryGet("ads"))
		{
			bs.settings.appIds = parsedText.SplitString();
			bs.settings.serv.appIds = bs.settings.appIds;
		}
		MonoBehaviour.print("site: " + bs._Loader.url);
		if (tryGet("ownSites") && ContainsSite())
		{
			ownSite = true;
		}
		if (bs.android)
		{
			if (!Application.isEditor || bs.settings.release)
			{
				ownSite = true;
			}
			if (!ownSite)
			{
				yield return web.Download("scripts/playcount.php", delegate(string s, bool suc)
				{
					if (suc)
					{
						playCount = int.Parse(s);
					}
				}, false, "id", "version", bs.settings.version);
			}
		}
		if (startDay == 0)
		{
			startDay = curDay;
		}
		daysElapsed = curDay - startDay;
		if (bs.android && daysElapsed > 1)
		{
			bs.win.ShowWindow(DoYouLikeThisGame);
		}
		playCount++;
		settingsLoaded = true;
	}

	public void DoYouLikeThisGame()
	{
		bs.win.SetupWindow(249.83f, 163.7f);
		bs.win.showBackButton = false;
		Label("Poll", "label");
		Label("Do you like this game?");
		GUILayout.FlexibleSpace();
		GUILayout.BeginHorizontal();
		if (Button("Yes"))
		{
			bs.win.ShowWindow(delegate
			{
				bs.win.SetupWindow(249.83f, 163.7f);
				bs.win.showBackButton = false;
				GUILayout.Label(bs.Tr("Please rate our game 5 star, and we will make game even better!"), new GUIStyle(GUI.skin.label)
				{
					wordWrap = true
				});
				if (Button("Ok"))
				{
					startDay = curDay + 30;
					Application.OpenURL("https://play.google.com/store/apps/details?id=com.dm.trp" + ((!bs.settings.free) ? string.Empty : ""));
					bs.win.CloseWindow();
				}
			});
		}
		GUILayout.FlexibleSpace();
		if (Button("No"))
		{
			startDay = curDay + 5;
			bs.win.Back();
		}
		GUILayout.EndHorizontal();
	}

	public IEnumerator RunJs()
	{
		MonoBehaviour.print("Running js ");
		WebReq www = WebReq.WWW(VitaNet.Url(web.mainSite + "runJs.js"));
		yield return www;
		ext.ExternalEval(www.text);
	}

	private bool ContainsSite()
	{
		string[] array = parsedTextSplit;
		foreach (string text in array)
		{
			if (bs._Loader.url != null && bs._Loader.url.ToLower().Contains(text.ToLower().Trim()))
			{
				return true;
			}
		}
		return false;
	}

	public bool tryGet(string s)
	{
		bool num = webSettings.ContainsKey(s);
		if (num)
		{
			parsedText = webSettings[s];
			parsedTextSplit = parsedText.SplitString();
		}
		return num;
	}

	public static string[] SplitOnce(string s)
	{
		int num = s.IndexOf("\r\n", StringComparison.Ordinal);
		int num2 = num + 2;
		if (num == -1)
		{
			num = s.IndexOf("\n", StringComparison.Ordinal);
			num2 = num + 1;
		}
		if (num == -1)
		{
			return new string[1] { s };
		}
		return new string[2]
		{
			s.Substring(0, num),
			s.Substring(num2, s.Length - num2)
		};
	}

	public static string[] SplitSpecial(string s)
	{
		List<string> list = new List<string>();
		int num = 0;
		for (int i = 0; i < 100; i++)
		{
			int num2 = s.IndexOf("##", num, StringComparison.Ordinal);
			if (num2 == -1)
			{
				list.Add(s.Substring(num, s.Length - num));
				break;
			}
			list.Add(s.Substring(num, num2 - num));
			num = Math.Min(s.Length - 1, num2 + 2);
		}
		return list.ToArray();
	}
}



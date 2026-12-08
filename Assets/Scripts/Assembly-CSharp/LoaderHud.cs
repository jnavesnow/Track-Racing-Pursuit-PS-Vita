using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

public class LoaderHud : bs
{
	[Serializable]
	private class LoginRegReq
	{
		public string username;

		public string password;

		public string displayName;
	}

	[Serializable]
	private class ProfileSetReq
	{
		public int money;

		public bool revoUnlocked;

		public string carSet;
	}

	[Serializable]
	private class PurchaseReq
	{
		public string item;
	}

	[Serializable]
	private class GuestLoginReq
	{
		public string displayName;
	}

	[Serializable]
	private class ApiUser
	{
		public int id;

		public string username;

		public string displayName;

		public int money;

		public bool revoUnlocked;

		public string carSet;
	}

	[Serializable]
	private class ApiUserWrap
	{
		[Serializable]
		public class ApiData
		{
			public string token;

			public ApiUser user;
		}

		public bool ok;

		public ApiData data;

		public string error;
	}

	[Serializable]
	private class ApiRespPurchase
	{
		[Serializable]
		public class PurchaseData
		{
			public int money;

			public bool revoUnlocked;
		}

		public bool ok;

		public PurchaseData data;

		public string error;
	}

	[Serializable]
	private class ProfileGetResp
	{
		[Serializable]
		public class ProfileData
		{
			public string username;

			public string displayName;

			public int money;

			public int rank;

			public bool revoUnlocked;

			public string carSet;

			public string country;
		}

		public bool ok;

		public ProfileData data;

		public string error;
	}

	private const string API_BASE = "https://kiskofa2006.serv00.net/games/TRP";

	public static string AuthToken = "";

	private const string PREFS_AUTH_TOKEN = "AuthToken";

	private const string PREFS_AUTH_USER = "AuthUser";

	private const string PREFS_AUTH_IS_ACCOUNT = "AuthIsAccount";

	private const string PREFS_NAME_KEY = "DisplayName";

	private static bool sessionAuthed = false;

	private bool authBusy;

	private string authUser = "";

	private string authPassword = "";

	private string authPassword2 = "";

	private string authStatus = "";

	private int authTab;

	private string guestNick = "";

	private int _lastMoneySynced = int.MinValue;

	private int _lastRevoSynced = int.MinValue;

	private string _lastCarSetSynced = "\u0001";

	private float _nextProfileSyncAt;

	private const float PROFILE_SYNC_COOLDOWN = 1f;

	private const string ADMIN_USER = "kiskofa2006";

	private const string ADMIN_SUFFIX = "-ADMIN-";

	private static bool sessionAccountLogin = false;

	private static string sessionAccountUsername = "";

	public Button singlePlayer;

	public Button multiplayer;

	public Button browseServers;

	public Button EnterNickOk;

	public Button joinRace;

	public Button joinDeatmatch;

	public Button hostGame;

	public Button joinSurvival;

	public Button getOnAndroid;

	public Button friends;

	public Button shop;

	public new Button settings;

	public Button leaderboard;

	public InputField enterNickField;

	public Transform mainTransform;

	public Transform mainMenu;

	public Transform EnterNick;

	public Transform multiplayerScene;

	public Transform leaderboardScene;

	public Transform current;

	public EasyFontTextMesh version;

	public EasyFontTextMesh playerCount;

	public GameObject androdOnly;

	public Camera mainCam;

	public GameObject ads;

	public GameObject leaderboardCanvas;

	private string buttonLink;

	private bool vitaNameHookAdded;

	private bool vitaNameFinishing;

	private bool roomLoadPending;

	private bool browseServersPending;

	private int connectionFailures;

	private static readonly int[] ConnectionRegionFallback = new int[] { -1, 0, 2 };

	public float startTime;

	public static bool IsAdminNow()
	{
		if (sessionAccountLogin && !string.IsNullOrEmpty(sessionAccountUsername))
		{
			return string.Equals(sessionAccountUsername, "kiskofa2006", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static string DecorateNameIfAdmin(string raw)
	{
		if (VitaCompat.IsNullOrWhiteSpace(raw))
		{
			return raw;
		}
		raw = raw.Trim();
		if (!IsAdminNow())
		{
			return raw;
		}
		return raw + "-ADMIN-";
	}

	public static bool IsAdminAccountNow_Public()
	{
		if (sessionAccountLogin && !string.IsNullOrEmpty(sessionAccountUsername))
		{
			return string.Equals(sessionAccountUsername, "kiskofa2006", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static string DecorateIfAdmin_Public(string raw)
	{
		if (VitaCompat.IsNullOrWhiteSpace(raw))
		{
			return raw;
		}
		raw = raw.Trim();
		if (!IsAdminAccountNow_Public())
		{
			return raw;
		}
		return raw + "-ADMIN-";
	}

	public static void ApplyDisplayNameEverywhere(string rawName)
	{
		if (!VitaCompat.IsNullOrWhiteSpace(rawName))
		{
			rawName = rawName.Trim();
			PlayerPrefs.SetString("DisplayName", rawName);
			PlayerPrefs.SetString("name3", rawName);
			PlayerPrefs.Save();
			string playerName = DecorateIfAdmin_Public(rawName);
			if (bs._Loader != null)
			{
				bs._Loader.playerName = playerName;
			}
			PhotonNetwork.playerName = playerName;
		}
	}

	private static bool IsAdminAccountNow()
	{
		if (sessionAccountLogin && !string.IsNullOrEmpty(sessionAccountUsername))
		{
			return string.Equals(sessionAccountUsername, "kiskofa2006", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static string DecorateIfAdmin(string raw)
	{
		if (VitaCompat.IsNullOrWhiteSpace(raw))
		{
			return raw;
		}
		raw = raw.Trim();
		if (!IsAdminAccountNow())
		{
			return raw;
		}
		return raw + "-ADMIN-";
	}

	private void ApplyNameForSession(string rawName)
	{
		if (!VitaCompat.IsNullOrWhiteSpace(rawName))
		{
			rawName = rawName.Trim();
			SaveDisplayName(rawName);
			PlayerPrefs.SetString("name3", rawName);
			PlayerPrefs.Save();
			string playerName = DecorateIfAdmin(rawName);
			if (bs._Loader != null)
			{
				bs._Loader.playerName = playerName;
			}
			PhotonNetwork.playerName = playerName;
		}
	}

	public void Awake()
	{
		bs._LoaderHud = this;
		Camera[] allCameras = Camera.allCameras;
		foreach (Camera camera in allCameras)
		{
			camera.gameObject.SetActive(mainCam == camera);
		}
	}

	public void Start()
	{
		bs._Loader.RefreshAds();
		bs._Loader.menuLoaded = true;
		string text = PlayerPrefs.GetString("DisplayName", "");
		if (VitaCompat.IsNullOrWhiteSpace(text))
		{
			text = PlayerPrefs.GetString("name3", "");
		}
		if (VitaCompat.IsNullOrWhiteSpace(text))
		{
			text = DefaultNickname();
			ApplyNameForSession(text);
		}
		guestNick = text.Trim();
		if (bs._Loader != null)
		{
			bs._Loader.playerName = guestNick;
		}
		PhotonNetwork.playerName = guestNick;
		if (enterNickField != null)
		{
			enterNickField.Text = guestNick;
			enterNickField.a = delegate
			{
				ApplyNameForSession(enterNickField.Text);
			};
		}
		version.Text = "version:" + bs.settings.version + " " + bs.settings.versionDate;
		if ((bool)androdOnly)
		{
			androdOnly.SetActive(bs.android && !bs.settings.release);
		}
		if (bs.android)
		{
			GameObject[] array = GameObject.FindGameObjectsWithTag(Tag.PCOnly);
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(value: false);
			}
		}
		singlePlayer.click += singlePlayer_click;
		multiplayer.click += multiplayer_click;
		browseServers.click += browseServers_click;
		joinDeatmatch.click += join_click;
		joinSurvival.click += join_click;
		joinRace.click += join_click;
		settings.click += settings_click;
		getOnAndroid.click += downloadAndroid;
		friends.click += friends_click;
		hostGame.click += hostGame_click;
		shop.click += shop_click;
		if (leaderboard != null)
		{
			leaderboard.click += leaderboard_click;
		}
		StartCoroutine(bs.AddMethod(() => Loader.settingsLoaded, delegate
		{
			if (bs._Loader.linksButtons.Length != 0)
			{
				int num = UnityEngine.Random.Range(0, bs._Loader.linksButtons.Length / 2) * 2;
				getOnAndroid.text = bs._Loader.linksButtons[num];
				buttonLink = bs._Loader.linksButtons[num + 1];
			}
		}));
		_lastMoneySynced = PlayerPrefs.GetInt("Money", 0);
		_lastRevoSynced = PlayerPrefs.GetInt("RevoUnlocked", 0);
		_lastCarSetSynced = PlayerPrefs.GetString("CarSet", "");
		if (!sessionAuthed)
		{
			if (Application.platform == RuntimePlatform.PSP2)
			{
				// The Vita system keyboard is unreliable in this build. Use the
				// saved/default name and go straight to the main menu.
				ApplyNameForSession(guestNick);
				FinishVitaNameEntry();
			}
			else
			{
				ShowAuthGate();
			}
		}
	}

	private static string DefaultNickname()
	{
		string device = string.Empty;
		try
		{
			device = SystemInfo.deviceName ?? string.Empty;
		}
		catch
		{
		}
		device = Loader.Filter(device).Trim('-');
		if (device.Length < 3 || device.Length > 14)
		{
			return "VitaRacer";
		}
		return device;
	}

	private void SaveDisplayName(string name)
	{
		if (!VitaCompat.IsNullOrWhiteSpace(name))
		{
			PlayerPrefs.SetString("DisplayName", name.Trim());
			PlayerPrefs.Save();
		}
	}

	private void SaveAuthSession(string token, string username, bool isAccount)
	{
		AuthToken = token ?? "";
		PlayerPrefs.SetString("AuthToken", AuthToken);
		PlayerPrefs.SetString("AuthUser", username ?? "");
		PlayerPrefs.SetInt("AuthIsAccount", isAccount ? 1 : 0);
		PlayerPrefs.Save();
	}

	private void ClearSavedAuth()
	{
		PlayerPrefs.DeleteKey("AuthToken");
		PlayerPrefs.DeleteKey("AuthUser");
		PlayerPrefs.DeleteKey("AuthIsAccount");
		PlayerPrefs.Save();
	}

	public void Logout()
	{
		AuthToken = "";
		sessionAuthed = false;
		sessionAccountLogin = false;
		sessionAccountUsername = "";
		ClearSavedAuth();
		if (PhotonNetwork.connected)
		{
			PhotonNetwork.Disconnect();
		}
		bs.win.CloseWindow();
		if (Application.platform == RuntimePlatform.PSP2)
		{
			ShowVitaNameEntry();
		}
		else
		{
			ShowAuthGate();
		}
	}

	private void NotifyLoaderAuthed()
	{
		if (bs._Loader != null)
		{
			bs._Loader.OnSessionAuthed();
		}
	}

	private void ShowVitaNameEntry()
	{
		SetScreen(EnterNick);
		if (enterNickField == null)
		{
			return;
		}
		string nick = PlayerPrefs.GetString("DisplayName", "");
		if (VitaCompat.IsNullOrWhiteSpace(nick))
		{
			nick = PlayerPrefs.GetString("name3", "");
		}
		if (VitaCompat.IsNullOrWhiteSpace(nick))
		{
			nick = DefaultNickname();
		}
		enterNickField.Text = nick;
		enterNickField.a = delegate
		{
			ApplyNameForSession(enterNickField.Text);
			FinishVitaNameEntry();
		};
		if (EnterNickOk != null && !vitaNameHookAdded)
		{
			EnterNickOk.click += OnEnterNickOk;
			vitaNameHookAdded = true;
		}
		if (!enterNickField.IsKeyboardOpen)
		{
			enterNickField.ShowTouchKeyboard();
		}
	}

	private void OnEnterNickOk()
	{
		if (vitaNameFinishing || enterNickField == null)
		{
			return;
		}
		ApplyNameForSession(enterNickField.Text);
		FinishVitaNameEntry();
	}

	private void FinishVitaNameEntry()
	{
		if (vitaNameFinishing)
		{
			return;
		}
		vitaNameFinishing = true;
		sessionAuthed = true;
		SetScreen(mainMenu);
		bs.win.CloseWindow();
		NotifyLoaderAuthed();
		vitaNameFinishing = false;
	}

	private void ShowAuthGate()
	{
		SetScreen(EnterNick);
		string rememberedUser = PlayerPrefs.GetString("AuthUser", "");
		bool rememberedIsAccount = PlayerPrefs.GetInt("AuthIsAccount", 0) == 1;
		bool hasRememberedToken = !string.IsNullOrEmpty(PlayerPrefs.GetString("AuthToken", ""));
		if (VitaCompat.IsNullOrWhiteSpace(authUser) && !VitaCompat.IsNullOrWhiteSpace(rememberedUser))
		{
			authUser = rememberedUser;
		}
		bs.win.ShowWindow(delegate
		{
			bs._LoaderGui.SetupWindow(460f, 360f);
			bs._LoaderGui.Label("<b>Account</b> â€” Login / Register / Guest");
			GUILayout.Space(8f);
			if (rememberedIsAccount && !VitaCompat.IsNullOrWhiteSpace(rememberedUser))
			{
				bs._LoaderGui.Label("Last account: " + rememberedUser);
				GUI.enabled = !authBusy;
				if (hasRememberedToken && bs._LoaderGui.Button("Continue as " + rememberedUser))
				{
					TryRememberedLogin();
				}
				GUI.enabled = true;
				GUILayout.Space(6f);
			}
			string[] texts = new string[3] { "Login", "Register", "Guest" };
			authTab = bs._LoaderGui.Toolbar(authTab, texts);
			GUILayout.Space(8f);
			GUI.enabled = !authBusy;
			if (authTab == 0)
			{
				bs._LoaderGui.Label("Username");
				authUser = GuiClasses.VitaTextField("auth_user", authUser, 32);
				bs._LoaderGui.Label("Password");
				authPassword = GuiClasses.VitaPasswordField("auth_pass", authPassword, 64);
				GUILayout.Space(8f);
				if (bs._LoaderGui.Button("Login"))
				{
					DoLogin(authUser, authPassword);
				}
			}
			else if (authTab == 1)
			{
				bs._LoaderGui.Label("Username (3â€“16, letters/digits/_)");
				authUser = GuiClasses.VitaTextField("auth_user", authUser, 32);
				bs._LoaderGui.Label("Password");
				authPassword = GuiClasses.VitaPasswordField("auth_pass", authPassword, 64);
				bs._LoaderGui.Label("Repeat Password");
				authPassword2 = GuiClasses.VitaPasswordField("auth_pass2", authPassword2, 64);
				GUILayout.Space(8f);
				if (bs._LoaderGui.Button("Create Account"))
				{
					if (!Regex.IsMatch(authUser ?? "", "^[A-Za-z0-9_]{3,16}$"))
					{
						authStatus = "Invalid username";
					}
					else if ((authPassword ?? "").Length < 4)
					{
						authStatus = "Password too short";
					}
					else if (authPassword != authPassword2)
					{
						authStatus = "Passwords do not match";
					}
					else
					{
						DoRegister(authUser, authPassword);
					}
				}
			}
			else
			{
				bs._LoaderGui.Label("Play without creating an account (local save).");
				GUILayout.Space(8f);
				if (bs._LoaderGui.Button("Continue as Guest"))
				{
					AuthToken = "";
					ShowGuestNickname();
				}
			}
			GUI.enabled = true;
			if (rememberedIsAccount && !VitaCompat.IsNullOrWhiteSpace(rememberedUser))
			{
				GUILayout.Space(8f);
				if (bs._LoaderGui.Button("Forget saved account"))
				{
					ClearSavedAuth();
					authUser = "";
					authPassword = "";
					authStatus = "Saved account removed.";
				}
			}
			GUILayout.FlexibleSpace();
			if (!string.IsNullOrEmpty(authStatus))
			{
				GUILayout.Label(authStatus);
			}
			GUILayout.Space(6f);
			GUILayout.Label("<size=10>Your nickname will be used in multiplayer.</size>");
		});
	}

	private void ShowGuestNickname()
	{
		SetScreen(EnterNick);
		bs.win.ShowWindow(delegate
		{
			bs._LoaderGui.SetupWindow(360f, 170f);
			bs._LoaderGui.Label("Choose a nickname");
			GUILayout.Space(6f);
			if (VitaCompat.IsNullOrWhiteSpace(guestNick))
			{
				guestNick = DefaultNickname();
			}
			guestNick = GuiClasses.VitaTextField("guest_nick", guestNick, 16);
			GUILayout.Space(10f);
			if (bs._LoaderGui.Button("OK"))
			{
				if (VitaCompat.IsNullOrWhiteSpace(guestNick))
				{
					guestNick = DefaultNickname();
				}
				SaveDisplayName(guestNick);
				DoGuestLogin(guestNick);
			}
		});
	}

	private void FinishAuthAndEnterMenu(string rawDisplayNameHint)
	{
		string text = rawDisplayNameHint;
		if (VitaCompat.IsNullOrWhiteSpace(text))
		{
			text = PlayerPrefs.GetString("DisplayName", "");
		}
		if (VitaCompat.IsNullOrWhiteSpace(text) && bs._Loader != null)
		{
			text = bs._Loader.playerName;
		}
		if (VitaCompat.IsNullOrWhiteSpace(text) || text == "Player")
		{
			text = "Guest " + UnityEngine.Random.Range(1000, 10000);
		}
		ApplyNameForSession(text);
		sessionAuthed = true;
		SetScreen(mainMenu);
		bs.win.CloseWindow();
		NotifyLoaderAuthed();
	}

	private IEnumerator PostJson(string url, string json, Action<string> onDone, Action<string> onErr)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string> { { "Content-Type", "application/json" } };
		if (!string.IsNullOrEmpty(AuthToken))
		{
			dictionary["Authorization"] = "Bearer " + AuthToken;
		}
		WebReq req = WebReq.WWW(VitaNet.Url(url), Encoding.UTF8.GetBytes(json), dictionary);
		yield return req;
		if (!string.IsNullOrEmpty(req.error))
		{
			onErr?.Invoke(req.error);
		}
		else
		{
			onDone?.Invoke(req.text);
		}
	}

	private void TryRememberedLogin()
	{
		string text = PlayerPrefs.GetString("AuthToken", "");
		if (string.IsNullOrEmpty(text))
		{
			authStatus = "No saved session.";
			return;
		}
		AuthToken = text;
		authBusy = true;
		authStatus = "Signing in...";
		StartCoroutine(PostJson(API_BASE + "/profile_get.php", "{}", delegate(string txt)
		{
			ProfileGetResp profileGetResp = null;
			try
			{
				profileGetResp = JsonUtility.FromJson<ProfileGetResp>(txt);
			}
			catch
			{
				profileGetResp = null;
			}
			if (profileGetResp == null || !profileGetResp.ok || profileGetResp.data == null)
			{
				AuthToken = "";
				ClearSavedAuth();
				authStatus = "Saved session expired. Please log in again.";
				authBusy = false;
			}
			else
			{
				sessionAccountLogin = PlayerPrefs.GetInt("AuthIsAccount", 0) == 1;
				sessionAccountUsername = (sessionAccountLogin ? (profileGetResp.data.username ?? "") : "");
				PlayerPrefs.SetInt("Money", profileGetResp.data.money);
				PlayerPrefs.SetInt("RevoUnlocked", profileGetResp.data.revoUnlocked ? 1 : 0);
				PlayerPrefs.SetString("CarSet", profileGetResp.data.carSet ?? "");
				PlayerPrefs.Save();
				_lastMoneySynced = PlayerPrefs.GetInt("Money", 0);
				_lastRevoSynced = PlayerPrefs.GetInt("RevoUnlocked", 0);
				_lastCarSetSynced = PlayerPrefs.GetString("CarSet", "");
				string text2 = profileGetResp.data.displayName;
				if (VitaCompat.IsNullOrWhiteSpace(text2))
				{
					text2 = profileGetResp.data.username;
				}
				authBusy = false;
				FinishAuthAndEnterMenu(text2);
			}
		}, delegate
		{
			AuthToken = "";
			ClearSavedAuth();
			authStatus = "Saved session failed. Please log in again.";
			authBusy = false;
		}));
	}

	private void DoRegister(string username, string password)
	{
		authBusy = true;
		authStatus = "Registering...";
		string json = JsonUtility.ToJson(new LoginRegReq
		{
			username = username,
			password = password,
			displayName = username
		});
		StartCoroutine(PostJson(API_BASE + "/register.php", json, delegate(string txt)
		{
			ApiUserWrap apiUserWrap = null;
			try
			{
				apiUserWrap = JsonUtility.FromJson<ApiUserWrap>(txt);
			}
			catch
			{
				apiUserWrap = null;
			}
			if (apiUserWrap == null || !apiUserWrap.ok || apiUserWrap.data == null || apiUserWrap.data.user == null)
			{
				authStatus = ((apiUserWrap != null && !string.IsNullOrEmpty(apiUserWrap.error)) ? apiUserWrap.error : "Register failed");
				authBusy = false;
			}
			else
			{
				sessionAccountLogin = true;
				sessionAccountUsername = ((!VitaCompat.IsNullOrWhiteSpace(apiUserWrap.data.user.username)) ? apiUserWrap.data.user.username : username);
				SaveAuthSession(apiUserWrap.data.token, sessionAccountUsername, isAccount: true);
				PlayerPrefs.SetInt("Money", apiUserWrap.data.user.money);
				PlayerPrefs.SetInt("RevoUnlocked", apiUserWrap.data.user.revoUnlocked ? 1 : 0);
				PlayerPrefs.SetString("CarSet", apiUserWrap.data.user.carSet ?? "");
				PlayerPrefs.Save();
				_lastMoneySynced = PlayerPrefs.GetInt("Money", 0);
				_lastRevoSynced = PlayerPrefs.GetInt("RevoUnlocked", 0);
				_lastCarSetSynced = PlayerPrefs.GetString("CarSet", "");
				string text = apiUserWrap.data.user.displayName;
				if (VitaCompat.IsNullOrWhiteSpace(text))
				{
					text = username;
				}
				authStatus = "Registered.";
				authBusy = false;
				FinishAuthAndEnterMenu(text);
			}
		}, delegate(string err)
		{
			authStatus = "Error: " + err;
			authBusy = false;
		}));
	}

	private void DoLogin(string username, string password)
	{
		authBusy = true;
		authStatus = "Logging in...";
		string json = JsonUtility.ToJson(new LoginRegReq
		{
			username = username,
			password = password
		});
		StartCoroutine(PostJson(API_BASE + "/login.php", json, delegate(string txt)
		{
			ApiUserWrap apiUserWrap = null;
			try
			{
				apiUserWrap = JsonUtility.FromJson<ApiUserWrap>(txt);
			}
			catch
			{
				apiUserWrap = null;
			}
			if (apiUserWrap == null || !apiUserWrap.ok || apiUserWrap.data == null || apiUserWrap.data.user == null)
			{
				authStatus = ((apiUserWrap != null && !string.IsNullOrEmpty(apiUserWrap.error)) ? apiUserWrap.error : "Login failed");
				authBusy = false;
			}
			else
			{
				sessionAccountLogin = true;
				sessionAccountUsername = ((!VitaCompat.IsNullOrWhiteSpace(apiUserWrap.data.user.username)) ? apiUserWrap.data.user.username : username);
				SaveAuthSession(apiUserWrap.data.token, sessionAccountUsername, isAccount: true);
				PlayerPrefs.SetInt("Money", apiUserWrap.data.user.money);
				PlayerPrefs.SetInt("RevoUnlocked", apiUserWrap.data.user.revoUnlocked ? 1 : 0);
				PlayerPrefs.SetString("CarSet", apiUserWrap.data.user.carSet ?? "");
				PlayerPrefs.Save();
				_lastMoneySynced = PlayerPrefs.GetInt("Money", 0);
				_lastRevoSynced = PlayerPrefs.GetInt("RevoUnlocked", 0);
				_lastCarSetSynced = PlayerPrefs.GetString("CarSet", "");
				string text = apiUserWrap.data.user.displayName;
				if (VitaCompat.IsNullOrWhiteSpace(text))
				{
					text = username;
				}
				authStatus = "Logged in.";
				authBusy = false;
				FinishAuthAndEnterMenu(text);
			}
		}, delegate(string err)
		{
			authStatus = "Error: " + err;
			authBusy = false;
		}));
	}

	private void DoGuestLogin(string displayName)
	{
		authBusy = true;
		authStatus = "Joining as Guest...";
		string json = JsonUtility.ToJson(new GuestLoginReq
		{
			displayName = displayName
		});
		StartCoroutine(PostJson(API_BASE + "/guest_login.php", json, delegate(string txt)
		{
			ApiUserWrap apiUserWrap = null;
			try
			{
				apiUserWrap = JsonUtility.FromJson<ApiUserWrap>(txt);
			}
			catch
			{
				apiUserWrap = null;
			}
			if (apiUserWrap == null || !apiUserWrap.ok || apiUserWrap.data == null || apiUserWrap.data.user == null)
			{
				authStatus = ((apiUserWrap != null && !string.IsNullOrEmpty(apiUserWrap.error)) ? apiUserWrap.error : "Guest login failed");
				authBusy = false;
			}
			else
			{
				sessionAccountLogin = false;
				sessionAccountUsername = "";
				AuthToken = apiUserWrap.data.token;
				ClearSavedAuth();
				PlayerPrefs.SetInt("Money", apiUserWrap.data.user.money);
				PlayerPrefs.SetInt("RevoUnlocked", apiUserWrap.data.user.revoUnlocked ? 1 : 0);
				PlayerPrefs.SetString("CarSet", apiUserWrap.data.user.carSet ?? "");
				PlayerPrefs.Save();
				_lastMoneySynced = PlayerPrefs.GetInt("Money", 0);
				_lastRevoSynced = PlayerPrefs.GetInt("RevoUnlocked", 0);
				_lastCarSetSynced = PlayerPrefs.GetString("CarSet", "");
				string rawDisplayNameHint = ((!VitaCompat.IsNullOrWhiteSpace(displayName)) ? displayName : ((!VitaCompat.IsNullOrWhiteSpace(apiUserWrap.data.user.displayName) && apiUserWrap.data.user.displayName != "Player") ? apiUserWrap.data.user.displayName : ("Guest " + UnityEngine.Random.Range(1000, 10000))));
				authBusy = false;
				FinishAuthAndEnterMenu(rawDisplayNameHint);
			}
		}, delegate(string err)
		{
			authStatus = "Error: " + err;
			authBusy = false;
		}));
	}

	public static void SaveProfileToServer()
	{
		if (!string.IsNullOrEmpty(AuthToken) && !(bs._LoaderHud == null))
		{
			string json = JsonUtility.ToJson(new ProfileSetReq
			{
				money = PlayerPrefs.GetInt("Money", 0),
				revoUnlocked = (PlayerPrefs.GetInt("RevoUnlocked", 0) == 1),
				carSet = PlayerPrefs.GetString("CarSet", "")
			});
			bs._LoaderHud.StartCoroutine(bs._LoaderHud.PostJson(API_BASE + "/profile_set.php", json, delegate
			{
			}, delegate(string err)
			{
				Debug.LogWarning("Profile sync failed: " + err);
			}));
		}
	}

	private void shop_click()
	{
		bs._LoaderGui.ShowPopupQuick("Shop is not available in this build.");
	}

	private void downloadAndroid()
	{
		string text = buttonLink;
		getOnAndroid.GetComponent<EasyFontTextMesh>().Text = text;
		Loader.OpenUrl("https://play.google.com/store/apps/details?id=com.dm.trp");
	}

	private void friends_click()
	{
		bs.win.ShowWindow(bs._Loader.FriendsWindow);
	}

	private void settings_click()
	{
		bs.win.ShowWindow(bs._Loader.SettingsWindow);
	}

	private void hostGame_click()
	{
		bs._LoaderGui.HostGame();
	}

	private void leaderboard_click()
	{
		if (leaderboardScene == null)
		{
			Debug.LogWarning("LoaderHud: leaderboardScene is not assigned.");
			return;
		}
		bs.win.CloseWindow();
		if (leaderboardCanvas != null)
		{
			leaderboardCanvas.SetActive(value: true);
		}
		SetScreen(leaderboardScene);
	}

	private void FindRoom()
	{
	}

	private void JoinRoom()
	{
	}

	private void JoinButton()
	{
	}

	private RoomInfo GetRoom(GameType gameType)
	{
		IOrderedEnumerable<RoomInfo> source = from a in PhotonNetwork.GetRoomList()
			where !a.privateRoom && LoaderGui.ValidateRoom(a) && a.playerCount < 8
			orderby a.playerCount descending
			select a;
		if (bs.android && !Application.isEditor)
		{
			source = source.OrderBy((RoomInfo a) => a.maxPlayers);
		}
		return source.FirstOrDefault((RoomInfo a) => a.gameType == gameType);
	}

	private void browseServers_click()
	{
		if (bs.win != null)
		{
			bs.win.CloseWindow();
		}
		browseServersPending = true;
		SetScreen(multiplayerScene);
		if (!PhotonNetwork.connected && !PhotonNetwork.connecting)
		{
			ConnectForMultiplayer();
		}
		bs.win.ShowWindow(bs._LoaderGui.SelectServer);
	}

	private void ConnectForMultiplayer()
	{
		try
		{
			PhotonNetwork.offlineMode = false;
			bs._Loader.appId = 0;
			bs._Loader.Connect();
		}
		catch (Exception ex)
		{
			Debug.LogError("LoaderHud: multiplayer connect failed: " + ex.Message);
		}
	}

	private void multiplayer_click()
	{
		if (bs.win != null)
		{
			bs.win.CloseWindow();
		}
		SetScreen(multiplayerScene);
		ConnectForMultiplayer();
	}

	public void OnJoinedLobby()
	{
		bs._Loader.RefreshFriends();
		if (browseServersPending)
		{
			browseServersPending = false;
			bs.win.ShowWindow(bs._LoaderGui.SelectServer);
		}
	}

	public void OnReceivedRoomListUpdate()
	{
		if (browseServersPending && PhotonNetwork.connectedAndReady)
		{
			browseServersPending = false;
			bs.win.ShowWindow(bs._LoaderGui.SelectServer);
		}
	}

	public void OnConnectedToPhoton()
	{
		connectionFailures = 0;
		if (bs._Loader != null)
		{
			bs._Loader.m_serverRegion = null;
		}
		SetScreen(multiplayerScene);
		LobbyChatShow(on: true);
	}

	public void OnFailedToConnectToPhoton()
	{
		OnConnectionFailed();
	}

	internal void OnConnectionFailed()
	{
		connectionFailures++;
		int num = ConnectionRegionFallback[Mathf.Min(connectionFailures / 3, ConnectionRegionFallback.Length - 1)];
		if (bs._Loader != null)
		{
			bs._Loader.m_serverRegion = num;
		}
		Debug.LogWarning("OnFailedToConnectToPhoton; retry " + connectionFailures + " region=" + num);
		if (VitaNet.Active)
		{
			// Back off instead of retrying ~3 times a second forever (battery/Wi-Fi on Vita).
			StartCoroutine(RetryConnectLater(Mathf.Min(connectionFailures, 5) * 1f));
			return;
		}
		StartCoroutine(bs.AddMethod(() => PhotonNetwork.connectionState == ConnectionState.Disconnected, delegate
		{
			bs._Loader.appId++;
			bs._Loader.Connect2();
		}));
	}

	private IEnumerator RetryConnectLater(float delay)
	{
		yield return new WaitForSeconds(delay);
		while (PhotonNetwork.connectionState != ConnectionState.Disconnected)
		{
			yield return null;
		}
		if (PhotonNetwork.offlineMode || PhotonNetwork.connected)
		{
			yield break;
		}
		// Stay on the first AppID: that's where PC players are (cops.txt is gone, so
		// nobody gets a different list), and two of the later IDs are archived.
		bs._Loader.appId = 0;
		bs._Loader.Connect2();
	}

	private void singlePlayer_click()
	{
		StartCoroutine(StartTraining());
	}

	private IEnumerator StartTraining()
	{
		// Clear any room left over from a previous host/join attempt before
		// switching to offline mode. Photon rejects CreateRoom while still in a
		// room, which is what made Training -> Host fail after returning to menu.
		if (PhotonNetwork.inRoom)
		{
			PhotonNetwork.LeaveRoom();
			float wait = 0f;
			while (PhotonNetwork.inRoom && wait < 2f)
			{
				wait += Time.unscaledDeltaTime;
				yield return null;
			}
		}

		PhotonNetwork.playerName = bs._Loader.playerName;
		PhotonNetwork.offlineMode = true;
		bs.hostRoom = new Room(bs._Loader.playerName + "'s training", null);
		bs.hostRoom.gameType = GameType.survival;
		bs.hostRoom.maxPlayers2 = 1;
		bs.hostRoom.privateRoom = true;
		bs.hostRoom.version = bs.settings.mpVersion;
		bs._LoaderGui.ShowWindow(bs._LoaderGui.SelectMapWindow);
	}

	public void OnPhotonJoinRoomFailed()
	{
		MonoBehaviour.print("OnPhotonJoinRoomFailed");
	}

	public void OnJoinedRoom()
	{
		if (roomLoadPending)
		{
			return;
		}
		roomLoadPending = true;
		PhotonNetwork.isMessageQueueRunning = false;
		string text = "City";
		object value;
		// The Vita build ships City only. Other platforms still honour the room's
		// requested map for cross-platform multiplayer compatibility.
		if (Application.platform != RuntimePlatform.PSP2 && PhotonNetwork.room != null && PhotonNetwork.room.customProperties != null && PhotonNetwork.room.customProperties.TryGetValue("map", out value) && value is string)
		{
			text = (string)value;
		}
		StartCoroutine(LoadRoomScene(text));
	}

	private IEnumerator LoadRoomScene(string scene)
	{
		yield return null;
		string target = (Application.platform == RuntimePlatform.PSP2 || string.IsNullOrEmpty(scene)) ? "City" : scene;
		try
		{
			Application.LoadLevel(target);
		}
		catch (Exception)
		{
			roomLoadPending = false;
			if (target != "City")
			{
				Application.LoadLevel("City");
			}
		}
	}

	private void join_click()
	{
		GameType gameType = ((!(Button.clicked == joinRace)) ? ((Button.clicked == joinSurvival) ? GameType.survival : GameType.DeathMatch) : GameType.pursuitRace);
		RoomInfo roomInfo = GetRoom(gameType);
		if (roomInfo == null)
		{
			bs._LoaderGui.ShowPopupQuick("No rooms found.");
			return;
		}
		bs.settings.mpVersion = roomInfo.version;
		string[] cars = new string[2] { "racer", "revo" };
		int carIdx = 0;
		bs._LoaderGui.ShowWindow(delegate
		{
			bs._LoaderGui.SetupWindow(400f, 260f);
			bs._LoaderGui.Label("Choose your car to join:");
			GUILayout.Space(8f);
			carIdx = bs._LoaderGui.Toolbar(carIdx, cars);
			string text = cars[carIdx];
			int num = PlayerPrefs.GetInt("Money", 0);
			bool flag = PlayerPrefs.GetInt("RevoUnlocked", 0) == 1;
			GUILayout.Space(6f);
			bs._LoaderGui.Label($"Cash: ${num}");
			if (text == "revo" && !flag)
			{
				bs._LoaderGui.Label($"Revo is locked. Price: ${50}");
				if (bs._LoaderGui.Button($"Buy for ${50}"))
				{
					if (num >= 50)
					{
						PlayerPrefs.SetInt("Money", num - 50);
						PlayerPrefs.SetInt("RevoUnlocked", 1);
						PlayerPrefs.Save();
						SaveProfileToServer();
						bs._LoaderGui.ShowPopupQuick("Revo purchased!");
					}
					else
					{
						bs._LoaderGui.ShowPopupQuick("Not enough cash!");
					}
				}
			}
			GUILayout.FlexibleSpace();
			GUILayout.BeginHorizontal();
			if (bs._LoaderGui.Button("Cancel"))
			{
				bs._LoaderGui.Back();
			}
			GUILayout.FlexibleSpace();
			GUI.enabled = !(text == "revo") || PlayerPrefs.GetInt("RevoUnlocked", 0) != 0;
			if (bs._LoaderGui.Button("Join"))
			{
				PlayerPrefs.SetString("CarSet", text);
				PlayerPrefs.Save();
				SaveProfileToServer();
				PhotonNetwork.JoinRoom(roomInfo.name);
				bs._LoaderGui.CloseWindow();
			}
			GUI.enabled = true;
			GUILayout.EndHorizontal();
		});
	}

	public void Update()
	{
		if (!sessionAuthed && !authBusy && !bs.win.enabled)
		{
			if (Application.platform == RuntimePlatform.PSP2)
			{
				if (current != EnterNick)
				{
					SetScreen(EnterNick);
				}
				if (enterNickField != null && !enterNickField.IsKeyboardOpen)
				{
					enterNickField.ShowTouchKeyboard();
				}
			}
			else
			{
				if (current != EnterNick)
				{
					SetScreen(EnterNick);
				}
				ShowAuthGate();
			}
		}
		if (getOnAndroid != null)
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				getOnAndroid.gameObject.SetActive(value: false);
			}
			else
			{
				getOnAndroid.gameObject.SetActive(value: true);
				getOnAndroid.enabled = true;
			}
		}
		if (multiplayerScene == current)
		{
			bool active = GetRoom(GameType.survival) != null && !bs.android;
			bool active2 = GetRoom(GameType.pursuitRace) != null;
			bool active3 = GetRoom(GameType.DeathMatch) != null;
			joinSurvival.gameObject.SetActive(active);
			joinRace.gameObject.SetActive(active2);
			joinDeatmatch.gameObject.SetActive(active3);
			friends.GetComponent<EasyFontTextMesh>().Text = bs.Tr("Friends Online: ") + bs._Loader.Friends.Count((FriendInfo a) => a.IsOnline) + "/" + bs._Loader.Friends.Count;
		}
		else
		{
			joinSurvival.gameObject.SetActive(value: true);
			joinRace.gameObject.SetActive(value: true);
			joinDeatmatch.gameObject.SetActive(value: true);
		}
		if (PhotonNetwork.connected)
		{
			int countOfPlayers = PhotonNetwork.countOfPlayers;
			int countOfRooms = PhotonNetwork.countOfRooms;
			playerCount.Text = "Players:" + countOfPlayers + " Rooms:" + countOfRooms;
		}
		int num = 3;
		mainTransform.position = Vector3.Lerp(mainTransform.position, current.position, Time.deltaTime * (float)num);
		Vector3 vector = Vector3.one / 2f;
		if (!bs.android)
		{
			vector = VitaInput.mousePosition;
			vector.x /= Screen.width;
			vector.y /= Screen.height;
		}
		mainTransform.rotation = Quaternion.Slerp(mainTransform.rotation, current.rotation * Quaternion.Euler((vector.y - 0.5f) * 7f, (vector.x - 0.5f) * 7f, 0f), Time.deltaTime * (float)num);
		if (!string.IsNullOrEmpty(AuthToken))
		{
			int num2 = PlayerPrefs.GetInt("Money", 0);
			int num3 = PlayerPrefs.GetInt("RevoUnlocked", 0);
			string text = PlayerPrefs.GetString("CarSet", "");
			if ((num2 != _lastMoneySynced || num3 != _lastRevoSynced || text != _lastCarSetSynced) && Time.time >= _nextProfileSyncAt)
			{
				SaveProfileToServer();
				_lastMoneySynced = num2;
				_lastRevoSynced = num3;
				_lastCarSetSynced = text;
				_nextProfileSyncAt = Time.time + 1f;
			}
		}
		if (VitaInput.GetKeyDown(KeyCode.Escape))
		{
			if (current == leaderboardScene)
			{
				if (leaderboardCanvas != null)
				{
					leaderboardCanvas.SetActive(value: false);
				}
				bs.win.CloseWindow();
				SetScreen(mainMenu);
			}
			else if (current != EnterNick)
			{
				bs.win.CloseWindow();
				SetScreen(mainMenu);
			}
		}
	}

	private void OnApplicationPause(bool pause)
	{
		if (pause)
		{
			SaveProfileToServer();
		}
	}

	private void OnApplicationQuit()
	{
		SaveProfileToServer();
	}

	public void SetScreen(Transform screen)
	{
		if (screen == null)
		{
			Debug.LogWarning("LoaderHud.SetScreen called with null screen");
			return;
		}
		MonoBehaviour.print(screen.name);
		if (screen == mainMenu)
		{
			Game.RestoreOverlayCameras();
			roomLoadPending = false;
			browseServersPending = false;
			if (leaderboardCanvas != null)
			{
				leaderboardCanvas.SetActive(value: false);
			}
			if (bs._Loader != null)
			{
				PhotonNetwork.playerName = bs._Loader.playerName;
			}
			PhotonNetwork.offlineMode = false;
			if (PhotonNetwork.connected)
			{
				PhotonNetwork.Disconnect();
			}
			PlayerPrefs.DeleteKey("CarSet");
			SaveProfileToServer();
			LobbyChatShow(on: false);
		}
		current = screen;
	}

	private void LobbyChatShow(bool on)
	{
		LobbyChat lobbyChat = UnityEngine.Object.FindObjectOfType<LobbyChat>();
		if (!(lobbyChat == null))
		{
			if (on)
			{
				lobbyChat.ShowNow();
			}
			else
			{
				lobbyChat.HideNow();
			}
		}
	}
}


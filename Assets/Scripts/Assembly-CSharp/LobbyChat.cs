using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Photon;
using UnityEngine;

public class LobbyChat : Photon.MonoBehaviour
{
	private class PendingEcho
	{
		public string key;

		public float expiresAt;
	}

	[Serializable]
	private class PostReq
	{
		public string room;

		public string sender;

		public string msg;
	}

	[Serializable]
	private class GetResp
	{
		[Serializable]
		public class Item
		{
			public int id;

			public int ts;

			public string sender;

			public string msg;
		}

		public bool ok;

		public Item[] items;
	}

	[Header("Show control")]
	public bool startHidden = true;

	public bool onlyShowInScene;

	public string lobbySceneName = "Lobby";

	[Header("Layout (pixels)")]
	public float left = 18f;

	public float bottom = 18f;

	public float width = 460f;

	public float height = 250f;

	[Header("Chat behavior")]
	public int maxMessages = 80;

	public int maxChars = 160;

	public float spamCooldown = 0.35f;

	public bool enterToSend = true;

	[Header("Server TXT history")]
	public bool useServerHistory = true;

	public string serverBase = "https://kiskofa2006.serv00.net/games/TRP/chat";

	public string roomName = "lobby";

	public int initialFetch = 35;

	public float pollInterval = 1f;

	[Header("Style")]
	public int fontSize = 14;

	public float inputHeight = 24f;

	public float sendButtonWidth = 64f;

	private const byte ChatEventCode = 73;

	private static readonly List<string> _messages = new List<string>(256);

	private static readonly HashSet<int> _seenServerIds = new HashSet<int>();

	private static readonly Queue<int> _seenServerIdQueue = new Queue<int>();

	private const int SeenServerIdCacheLimit = 1200;

	private static readonly HashSet<string> _seenRealtimeLines = new HashSet<string>();

	private static readonly Queue<string> _seenRealtimeQueue = new Queue<string>();

	private const int SeenRealtimeCacheLimit = 400;

	private static readonly Dictionary<string, PendingEcho> _pending = new Dictionary<string, PendingEcho>();

	private static readonly Queue<string> _pendingQueue = new Queue<string>();

	private const int PendingLimit = 500;

	private const float PendingTTL = 12f;

	private bool _bootstrapping;

	private readonly List<string> _pendingRealtimeLines = new List<string>(64);

	private Vector2 _scroll;

	private string _input = "";

	private float _nextSendTime;

	private float _nextPollAt;

	private bool _forcedVisible;

	private bool _show = true;

	private int _lastServerId;

	private bool _pollInFlight;

	private bool _initialInFlight;

	private static LobbyChat _instance;

	private void Awake()
	{
		if (_instance != null && _instance != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		_instance = this;
		if (startHidden)
		{
			_forcedVisible = false;
			_show = false;
		}
		else
		{
			_forcedVisible = true;
			_show = true;
		}
	}

	private void OnEnable()
	{
		PhotonNetwork.OnEventCall = (PhotonNetwork.EventCallback)Delegate.Remove(PhotonNetwork.OnEventCall, new PhotonNetwork.EventCallback(OnPhotonEvent));
		PhotonNetwork.OnEventCall = (PhotonNetwork.EventCallback)Delegate.Combine(PhotonNetwork.OnEventCall, new PhotonNetwork.EventCallback(OnPhotonEvent));
	}

	private void OnDisable()
	{
		PhotonNetwork.OnEventCall = (PhotonNetwork.EventCallback)Delegate.Remove(PhotonNetwork.OnEventCall, new PhotonNetwork.EventCallback(OnPhotonEvent));
	}

	private void OnDestroy()
	{
		if (_instance == this)
		{
			_instance = null;
		}
		PhotonNetwork.OnEventCall = (PhotonNetwork.EventCallback)Delegate.Remove(PhotonNetwork.OnEventCall, new PhotonNetwork.EventCallback(OnPhotonEvent));
	}

	private void Update()
	{
		if (onlyShowInScene && Application.loadedLevelName != lobbySceneName)
		{
			_show = false;
			return;
		}
		if (startHidden && !_forcedVisible)
		{
			_show = false;
			return;
		}
		_show = true;
		CleanupPendingEchoes();
		if (_show && useServerHistory && !_bootstrapping && !_pollInFlight && Time.unscaledTime >= _nextPollAt)
		{
			_nextPollAt = Time.unscaledTime + pollInterval;
			StartCoroutine(ServerPollNew());
		}
	}

	private void OnGUI()
	{
		if (!_show)
		{
			return;
		}
		GUI.skin.label.fontSize = fontSize;
		GUI.skin.textField.fontSize = fontSize;
		GUI.skin.button.fontSize = fontSize;
		GUI.skin.box.fontSize = fontSize;
		float x = left;
		float y = (float)Screen.height - height - bottom;
		GUILayout.BeginArea(new Rect(x, y, width, height), GUI.skin.box);
		float num = height - (inputHeight + 18f);
		_scroll = GUILayout.BeginScrollView(_scroll, GUILayout.Height(num));
		for (int i = 0; i < _messages.Count; i++)
		{
			GUILayout.Label(_messages[i]);
		}
		GUILayout.EndScrollView();
		GUILayout.BeginHorizontal();
		// On the Vita, tapping the field opens the system keyboard; Done sends.
		_input = GuiClasses.VitaTextField("TRP_LobbyChat_Input", _input, Mathf.Max(1, maxChars), GUILayout.Height(inputHeight));
		bool typedAndDone = GuiClasses.VitaTextSubmitted("TRP_LobbyChat_Input");
		bool num2 = GUILayout.Button("Send", GUILayout.Width(sendButtonWidth), GUILayout.Height(inputHeight)) || GuiClasses.VitaClickLastControl() || typedAndDone;
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
		if (num2)
		{
			TrySend();
		}
		if (enterToSend && Event.current.type == EventType.KeyDown)
		{
			if (Event.current.keyCode == KeyCode.Return)
			{
				TrySend();
				Event.current.Use();
			}
			else if (Event.current.keyCode == KeyCode.Escape)
			{
				GUI.FocusControl(null);
				Event.current.Use();
			}
		}
	}

	public void ShowNow()
	{
		_forcedVisible = true;
		_show = true;
		StopAllCoroutines();
		_pollInFlight = false;
		_initialInFlight = false;
		if (useServerHistory)
		{
			ClearLocalChat();
			_lastServerId = 0;
			_nextPollAt = 0f;
			_bootstrapping = true;
			_pendingRealtimeLines.Clear();
			StartCoroutine(ServerFetchInitial());
		}
	}

	public void HideNow()
	{
		_forcedVisible = false;
		_show = false;
		GUI.FocusControl(null);
	}

	public void ClearLocalChat()
	{
		_messages.Clear();
		_seenServerIds.Clear();
		_seenServerIdQueue.Clear();
		_seenRealtimeLines.Clear();
		_seenRealtimeQueue.Clear();
		_pending.Clear();
		_pendingQueue.Clear();
		_pendingRealtimeLines.Clear();
		_scroll = Vector2.zero;
	}

	private void TrySend()
	{
		if (Time.unscaledTime < _nextSendTime)
		{
			return;
		}
		_nextSendTime = Time.unscaledTime + spamCooldown;
		if (VitaCompat.IsNullOrWhiteSpace(_input))
		{
			return;
		}
		string text = SanitizeMsg(_input);
		if (text.Length == 0)
		{
			_input = "";
			return;
		}
		string myDisplayName = GetMyDisplayName();
		string line = myDisplayName + ": " + text;
		AddPendingEcho(myDisplayName, text);
		AddRealtimeLine(line);
		if (useServerHistory)
		{
			StartCoroutine(ServerPost(myDisplayName, text));
		}
		RaisePhotonIfInRoom(myDisplayName, text);
		_input = "";
		_scroll.y = 999999f;
	}

	private void RaisePhotonIfInRoom(string sender, string msg)
	{
		if (PhotonNetwork.connected && PhotonNetwork.inRoom)
		{
			object[] eventContent = new object[2] { sender, msg };
			PhotonNetwork.RaiseEvent(73, eventContent, true, null);
		}
	}

	private void OnPhotonEvent(byte eventCode, object content, int senderId)
	{
		if (eventCode != 73 || !PhotonNetwork.inRoom)
		{
			return;
		}
		try
		{
			if (PhotonNetwork.player != null && senderId == PhotonNetwork.player.ID)
			{
				return;
			}
		}
		catch
		{
		}
		object[] array = content as object[];
		if (array != null && array.Length >= 2)
		{
			string s = ((array[0] != null) ? array[0].ToString() : "Player");
			string s2 = ((array[1] != null) ? array[1].ToString() : "");
			s = SanitizeName(s);
			s2 = SanitizeMsg(s2);
			AddRealtimeLine(s + ": " + s2);
		}
	}

	private IEnumerator ServerFetchInitial()
	{
		if (_initialInFlight)
		{
			yield break;
		}
		_initialInFlight = true;
		string url = serverBase + "/chat_get_txt.php?room=" + WWW.EscapeURL(roomName) + "&after=0&limit=" + initialFetch;
		WebReq w = WebReq.WWW(VitaNet.Url(url));
		yield return w;
		_initialInFlight = false;
		if (!string.IsNullOrEmpty(w.error) || string.IsNullOrEmpty(w.text))
		{
			FinishBootstrap();
			yield break;
		}
		GetResp getResp;
		try
		{
			getResp = JsonUtility.FromJson<GetResp>(w.text);
		}
		catch
		{
			FinishBootstrap();
			yield break;
		}
		if (getResp == null || !getResp.ok || getResp.items == null)
		{
			FinishBootstrap();
			yield break;
		}
		Array.Sort(getResp.items, CompareByIdAsc);
		for (int i = 0; i < getResp.items.Length; i++)
		{
			GetResp.Item item = getResp.items[i];
			if (item != null)
			{
				if (item.id > _lastServerId)
				{
					_lastServerId = item.id;
				}
				string text = SanitizeName(item.sender ?? "Player");
				string text2 = SanitizeMsg(item.msg ?? "");
				string line = text + ": " + text2;
				if (IsPendingEcho(text, text2))
				{
					RememberServerId(item.id);
				}
				else
				{
					AddServerLineById(item.id, line);
				}
			}
		}
		FinishBootstrap();
	}

	private IEnumerator ServerPollNew()
	{
		if (_pollInFlight)
		{
			yield break;
		}
		_pollInFlight = true;
		int num = _lastServerId;
		if (num < 0)
		{
			num = 0;
		}
		string url = serverBase + "/chat_get_txt.php?room=" + WWW.EscapeURL(roomName) + "&after=" + num + "&limit=40";
		WebReq w = WebReq.WWW(VitaNet.Url(url));
		yield return w;
		_pollInFlight = false;
		if (!string.IsNullOrEmpty(w.error) || string.IsNullOrEmpty(w.text))
		{
			yield break;
		}
		GetResp getResp;
		try
		{
			getResp = JsonUtility.FromJson<GetResp>(w.text);
		}
		catch
		{
			yield break;
		}
		if (getResp == null || !getResp.ok || getResp.items == null)
		{
			yield break;
		}
		Array.Sort(getResp.items, CompareByIdAsc);
		for (int i = 0; i < getResp.items.Length; i++)
		{
			GetResp.Item item = getResp.items[i];
			if (item != null)
			{
				if (item.id > _lastServerId)
				{
					_lastServerId = item.id;
				}
				string text = SanitizeName(item.sender ?? "Player");
				string text2 = SanitizeMsg(item.msg ?? "");
				string line = text + ": " + text2;
				if (IsPendingEcho(text, text2))
				{
					RememberServerId(item.id);
				}
				else
				{
					AddServerLineById(item.id, line);
				}
			}
		}
	}

	private IEnumerator ServerPost(string sender, string msg)
	{
		string url = serverBase + "/chat_post_txt.php";
		string s = JsonUtility.ToJson(new PostReq
		{
			room = roomName,
			sender = sender,
			msg = msg
		});
		yield return WebReq.WWW(headers: new Dictionary<string, string> { { "Content-Type", "application/json" } }, url: VitaNet.Url(url), postData: Encoding.UTF8.GetBytes(s));
	}

	private void OnLeftRoom()
	{
		StopAllCoroutines();
		_pollInFlight = false;
		_initialInFlight = false;
		_bootstrapping = false;
		_pendingRealtimeLines.Clear();
		_nextPollAt = Time.unscaledTime + 9999f;
		_lastServerId = 0;
	}

	private void OnDisconnectedFromPhoton()
	{
		StopAllCoroutines();
		_pollInFlight = false;
		_initialInFlight = false;
		_bootstrapping = false;
		_pendingRealtimeLines.Clear();
		_nextPollAt = Time.unscaledTime + 9999f;
		_lastServerId = 0;
	}

	private void FinishBootstrap()
	{
		_bootstrapping = false;
		for (int i = 0; i < _pendingRealtimeLines.Count; i++)
		{
			AddRealtimeLineImmediate(_pendingRealtimeLines[i]);
		}
		_pendingRealtimeLines.Clear();
		_nextPollAt = Time.unscaledTime + pollInterval;
	}

	private static int CompareByIdAsc(GetResp.Item a, GetResp.Item b)
	{
		int num = a?.id ?? 0;
		int value = b?.id ?? 0;
		return num.CompareTo(value);
	}

	private void RememberServerId(int id)
	{
		if (id > 0 && !_seenServerIds.Contains(id))
		{
			_seenServerIds.Add(id);
			_seenServerIdQueue.Enqueue(id);
			while (_seenServerIdQueue.Count > 1200)
			{
				int item = _seenServerIdQueue.Dequeue();
				_seenServerIds.Remove(item);
			}
		}
	}

	private void AddServerLineById(int id, string line)
	{
		if (string.IsNullOrEmpty(line))
		{
			return;
		}
		if (id > 0)
		{
			if (_seenServerIds.Contains(id))
			{
				return;
			}
			RememberServerId(id);
		}
		_messages.Add(line);
		TrimMessages();
		_scroll.y = 999999f;
	}

	private void AddRealtimeLine(string line)
	{
		if (!string.IsNullOrEmpty(line))
		{
			if (_bootstrapping)
			{
				_pendingRealtimeLines.Add(line);
			}
			else
			{
				AddRealtimeLineImmediate(line);
			}
		}
	}

	private void AddRealtimeLineImmediate(string line)
	{
		if (!string.IsNullOrEmpty(line) && !_seenRealtimeLines.Contains(line))
		{
			_seenRealtimeLines.Add(line);
			_seenRealtimeQueue.Enqueue(line);
			while (_seenRealtimeQueue.Count > 400)
			{
				string item = _seenRealtimeQueue.Dequeue();
				_seenRealtimeLines.Remove(item);
			}
			_messages.Add(line);
			TrimMessages();
			_scroll.y = 999999f;
		}
	}

	private void TrimMessages()
	{
		while (_messages.Count > maxMessages)
		{
			_messages.RemoveAt(0);
		}
	}

	private string MakeEchoKey(string sender, string msg)
	{
		sender = SanitizeName(sender);
		msg = SanitizeMsg(msg);
		return sender + "\n" + msg;
	}

	private void AddPendingEcho(string sender, string msg)
	{
		string text = MakeEchoKey(sender, msg);
		float expiresAt = Time.unscaledTime + 12f;
		PendingEcho value;
		if (_pending.TryGetValue(text, out value))
		{
			value.expiresAt = expiresAt;
			return;
		}
		value = new PendingEcho
		{
			key = text,
			expiresAt = expiresAt
		};
		_pending[text] = value;
		_pendingQueue.Enqueue(text);
		while (_pendingQueue.Count > 500)
		{
			string key = _pendingQueue.Dequeue();
			_pending.Remove(key);
		}
	}

	private bool IsPendingEcho(string sender, string msg)
	{
		string key = MakeEchoKey(sender, msg);
		PendingEcho value;
		if (_pending.TryGetValue(key, out value))
		{
			if (Time.unscaledTime > value.expiresAt)
			{
				_pending.Remove(key);
				return false;
			}
			_pending.Remove(key);
			return true;
		}
		return false;
	}

	private void CleanupPendingEchoes()
	{
		int num = 0;
		while (_pendingQueue.Count > 0 && num < 8)
		{
			num++;
			string key = _pendingQueue.Peek();
			PendingEcho value;
			if (!_pending.TryGetValue(key, out value))
			{
				_pendingQueue.Dequeue();
				continue;
			}
			if (Time.unscaledTime > value.expiresAt)
			{
				_pending.Remove(key);
				_pendingQueue.Dequeue();
				continue;
			}
			break;
		}
	}

	private string GetMyDisplayName()
	{
		if (bs._Loader != null && !string.IsNullOrEmpty(bs._Loader.playerName))
		{
			return SanitizeName(bs._Loader.playerName);
		}
		if (!string.IsNullOrEmpty(PhotonNetwork.playerName))
		{
			return SanitizeName(PhotonNetwork.playerName);
		}
		string text = PlayerPrefs.GetString("DisplayName", "");
		if (!string.IsNullOrEmpty(text))
		{
			return SanitizeName(text);
		}
		return "Player";
	}

	private string SanitizeMsg(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		s = s.Trim();
		s = s.Replace("\r", "").Replace("\n", " ").Replace("\t", " ");
		s = s.Replace("<", "‹").Replace(">", "›").Replace("|", "/");
		if (s.Length > maxChars)
		{
			s = s.Substring(0, maxChars);
		}
		return s;
	}

	private string SanitizeName(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "Player";
		}
		s = s.Trim();
		s = s.Replace("\r", "").Replace("\n", " ").Replace("\t", " ");
		s = s.Replace("<", "‹").Replace(">", "›").Replace("|", "/");
		if (s.Length > 24)
		{
			s = s.Substring(0, 24);
		}
		return s;
	}
}



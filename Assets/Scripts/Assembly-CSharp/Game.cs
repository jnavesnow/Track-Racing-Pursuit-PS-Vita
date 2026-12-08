using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Game : GuiClasses
{
	private static readonly List<Camera> disabledOverlayCameras = new List<Camera>();

	private int lastPrepSecondShown = -1;

	private bool prepGoShown;

	private float overlayCameraRefreshAt = -1f;

	public Transform disabled;

	public Team[] teams = new Team[2];

	public List<CheckPoint> checkPoints = new List<CheckPoint>();

	internal Skidmarks skidmarks;

	public Bounds bounds;

	public bool newModels;

	internal Spawn[] spawns;

	internal Spawn[] raceSpawns;

	public List<Player> bots = new List<Player>();

	internal GameState gameState = GameState.started;

	internal float spTime;

	internal float stateChangeTime = -99999f;

	internal Player playerWin;

	private float fieldOfView;

	internal float timeCountMatch;

	internal Team winTeam;

	public Dictionary<int, PlayerView> playerViews = new Dictionary<int, PlayerView>();

	public Dictionary<int, Player> players = new Dictionary<int, Player>();

	public List<Player> playersList = new List<Player>();

	public CameraControl MainCamera;

	private int roomi;

	private List<Item> items = new List<Item>();

	public List<Item> disabledItems = new List<Item>();

	public bool editControls;

	public HashSet<int> allies = new HashSet<int>();

	public HashSet<int> allyVisible = new HashSet<int>();

	private Player m_playerPrefab;

	private PlayerView m_playerViewPrefab;

	public int roundEarnings;

	private const float PREP_TIME = 3f;

	public Team redTeam => teams[1];

	public Team blueTeam => teams[0];

	internal bool easy => dif == Dif.Easy;

	internal bool norm => dif == Dif.Normal;

	internal bool hard => dif == Dif.Hard;

	public Dif dif
	{
		get
		{
			if (!base.online && spTime < 1f)
			{
				return Dif.Easy;
			}
			if (!(spTime < 6f))
			{
				return Dif.Hard;
			}
			return Dif.Normal;
		}
	}

	public bool startedOrFinnished => gameState != GameState.none;

	public bool started => gameState == GameState.started;

	internal bool finnish => gameState == GameState.finnish;

	internal bool none => gameState == GameState.none;

	public Dictionary<int, Player> photonPlayers => players;

	public List<Player> listOfPlayers => playersList;

	public IEnumerable<Player> listOfPlayersActive => playersList.Where((Player a) => a.active);

	private static GameObject LoadResourceObject(params string[] names)
	{
		for (int i = 0; i < names.Length; i++)
		{
			GameObject gameObject = Resources.Load(names[i]) as GameObject;
			if (gameObject != null)
			{
				return gameObject;
			}
		}
		Debug.LogError("Game: missing resource: " + string.Join(", ", names));
		return null;
	}

	private Player playerPrefab
	{
		get
		{
			if (m_playerPrefab == null)
			{
				GameObject gameObject = LoadResourceObject("Player", "player");
				if (gameObject != null)
				{
					m_playerPrefab = gameObject.GetComponent<Player>();
					if (m_playerPrefab == null)
					{
						Debug.LogError("Game: Player prefab has no Player component.");
					}
				}
			}
			return m_playerPrefab;
		}
	}

	private PlayerView playerViewPrefab
	{
		get
		{
			if (m_playerViewPrefab == null)
			{
				GameObject gameObject = LoadResourceObject("PlayerView", "playerview");
				if (gameObject != null)
				{
					m_playerViewPrefab = gameObject.GetComponent<PlayerView>();
					if (m_playerViewPrefab == null)
					{
						Debug.LogError("Game: PlayerView prefab has no PlayerView component.");
					}
				}
			}
			return m_playerViewPrefab;
		}
	}

	public void Awake()
	{
		InitValues();
		bs._Loader.UpdateValues();
		base.enabled = bs._Loader.menuLoaded;
		bounds = GetLevelBounds();
		if (!base.online && PhotonNetwork.room != null)
		{
			PhotonNetwork.room.gameType = GameType.survival;
		}
		spawns = (from a in UnityEngine.Object.FindObjectsOfType<Spawn>()
			where !a.race && bounds.Contains(a.pos)
			select a).ToArray();
		raceSpawns = (from a in UnityEngine.Object.FindObjectsOfType<Spawn>()
			where a.race
			select a).ToArray();
		skidmarks = GetComponentInChildren<Skidmarks>();
		if (!bs._Loader.menuLoaded)
		{
			base.room.gameType = bs.settings.gameType;
			bs._Loader.Connect();
		}
		newModels = LoadResourceObject("racer", "revo") != null;
	}

	public void OnValidate()
	{
		InitValues();
	}

	private void InitValues()
	{
		bs._Game = this;
		bs._MainCamera = MainCamera;
	}

	public void Start()
	{
		MonoBehaviour.print("Game Start");
		RefreshMainCamera();
		if (bs.android)
		{
			base.room.collFix = false;
		}
		if (!base.online)
		{
			base.room.matchTime = 900f;
		}
		Loader.errorCount = 0;
		SetPlayerName();
		PhotonNetwork.isMessageQueueRunning = true;
		for (int i = 0; i < 2; i++)
		{
			teams[i] = new Team
			{
				team = (TeamEnum)i
			};
		}
		CreatePlayer();
		ResetCheckPoints();
		if (base.survival)
		{
			SpawnBots();
		}
		if (!base.survival)
		{
			bs._Hud.centerText("Press shift to use nitro");
		}
		else
		{
			bs._Hud.centerText("Escape cops as long as possible");
		}
		bs._AutoQuality.OnLevelWasLoaded2();
		PhotonNetwork.player.url = bs._Loader.url;
		OnPhotonCustomRoomPropertiesChanged();
		fieldOfView = bs.CameraMain.fieldOfView;
		HideOverlayCameras();
		overlayCameraRefreshAt = Time.time + 2f;
		roundEarnings = 0;
		timeCountMatch = base.room.matchTime;
	}

	private void CreatePlayer()
	{
		GameObject viewObject = PhotonNetwork.Instantiate("PlayerView", Vector3.zero, Quaternion.identity, 0);
		GameObject playerObject = PhotonNetwork.Instantiate("Player", Vector3.zero, Quaternion.identity, 0);
		if (viewObject == null || playerObject == null)
		{
			Debug.LogError("Game: could not instantiate Player/PlayerView resources.");
			return;
		}
		bs._PlayerView = viewObject.GetComponent<PlayerView>();
		bs._Player = playerObject.GetComponent<Player>();
		if (bs._PlayerView == null || bs._Player == null)
		{
			Debug.LogError("Game: instantiated player object is missing its network component.");
			return;
		}
		bs._Player.pv = bs._PlayerView;
		bs._PlayerView.playerName = bs._Loader.playerName;
		bs._PlayerView.pl = bs._Player;
		bs._PlayerView.version = bs.settings.version;
		bs._Player.SetPv2();
		bs._Player.isAndroid = bs.android;
		string text = PlayerPrefs.GetString("CarSet", string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			bs._Player.carSet = text;
			Debug.Log("[CreatePlayer] carSet from prefs = " + bs._Player.carSet);
		}
		if (Paypal.haveCar)
		{
			bs._Player.carSet = "revo";
		}
		bs._PlayerView.SetPl2();
		if (base.survival)
		{
			bs._Game.gameState = GameState.started;
		}
		bs._Player.InitNetwork();
		bs._PlayerView.InitNetwork();
	}

	public void ResetCheckPoints()
	{
		if (bs._Loader.RaceOrPursuit)
		{
			checkPoints = (from a in UnityEngine.Object.FindObjectsOfType<CheckPoint>()
				orderby a.name
				select a).ToList();
		}
		if (items == null || items.Count == 0)
		{
			items = (from a in UnityEngine.Object.FindObjectsOfType<Item>()
				orderby UnityEngine.Random.value
				select a).ToList();
		}
		if (!bs.isMaster || !bs._Loader.dm)
		{
			return;
		}
		int num = 0;
		for (int num2 = 1; num2 <= 4; num2++)
		{
			for (int num3 = 0; num3 < 7; num3++)
			{
				if (num < items.Count)
				{
					items[num].SetItem(num2);
					num++;
				}
			}
		}
		for (; num < items.Count; num++)
		{
			items[num].SetItem(0);
		}
	}

	[PunRPC]
	public void SetTimeScale(float TimeScale)
	{
		Time.timeScale = TimeScale;
		Time.fixedDeltaTime = 0.02f * Time.timeScale;
	}

	public void ResetGame()
	{
	}

	[PunRPC]
	public void SetGameState(int state)
	{
		stateChangeTime = Time.time;
		bs._Game.gameState = (GameState)state;
		CheckPoint.lastCheckPoint = null;
		MonoBehaviour.print("SetGameState " + bs._Game.gameState);
		if (bs._Game.gameState == GameState.started)
		{
			SetTimeScale(RoomSpeed);
			SetTimeCount(base.room.matchTime);
			playerWin = null;
			winTeam = null;
			bs.PlayOneShotGui(bs.res.start);
		}
		if (bs._Game.gameState == GameState.none)
		{
			SetTimeScale(RoomSpeed);
			winTeam = null;
			playerWin = null;
			ResetCheckPoints();
			Player.firstBlood = false;
			roundEarnings = 0;
			if (bs._GameGui != null)
			{
				bs._GameGui.ResetEndRoundReward();
			}
			lastPrepSecondShown = -1;
			prepGoShown = false;
			SetTimeCount(base.room.matchTime + 3f);
			if (bs.isMaster)
			{
				foreach (Player item in playersList.OrderBy((Player a) => UnityEngine.Random.value))
				{
					if (!item.bot2)
					{
						bool flag = false;
						if (!base.online)
						{
							flag = item.bot;
						}
						item.CallRPC(item.SetTeam, (!flag) ? 1 : 0);
						item.CallRPC(item.Reset);
					}
				}
			}
			spTime = 0f;
			ResetScore();
			if (bs._Loader.dm)
			{
				bs.PlayOneShotGui(bs.res.prepare.Random());
			}
		}
		if (bs._Game.gameState == GameState.finnish)
		{
			SetTimeCount(0f);
			if (bs.isMaster && redTeam.count > 0 && blueTeam.count > 0)
			{
				Team team = ((!redTeam.players.All((Player a) => a.dead)) ? redTeam : blueTeam);
				CallRPC(SetTeamScore, (int)team.team, team.score + 1);
			}
			StartCoroutine(bs.AddMethod(2f, delegate
			{
				if (finnish)
				{
					ShowScoreBoard();
				}
			}));
			if (!base.online && Time.timeSinceLevelLoad > 5f)
			{
				if (!bs._Player.dead)
				{
					bs.PlayOneShotGui(bs.res.victoryWin, 3f);
					bs._Hud.centerText(bs._Player.pv.playerName + " Win!");
				}
			}
			else if (PhotonNetwork.playerList.Length > 1)
			{
				if (!base.survival)
				{
					playerWin = GetPlayers().FirstOrDefault();
				}
				if (playerWin != null)
				{
					bs._Hud.centerText(playerWin.pv.playerName + " Win Race!");
				}
				if (playerWin == bs._Player)
				{
					bs.PlayOneShotGui(bs.res.victoryWin, 3f);
				}
			}
			if (bs._GameGui != null)
			{
				bs._GameGui.OnRoundFinished();
			}
			if (!bs.isMaster)
			{
				return;
			}
			StartCoroutine(bs.AddMethod(5f, delegate
			{
				if (finnish)
				{
					CallRPC(SetGameState, 0);
				}
			}));
		}
		else if (bs.win.act == new Action(bs._GameGui.ScoreBoard))
		{
			bs.win.Back();
		}
	}

	public void ResetScore()
	{
		foreach (Player players in playersList)
		{
			players.pv.ResetScore();
		}
	}

	public IOrderedEnumerable<Player> GetPlayers(bool cops = true, bool bots = true)
	{
		IEnumerable<Player> source = bs._Game.playersList.Where((Player a) => a.active);
		if (!cops)
		{
			source = source.Where((Player a) => !a.cop);
		}
		if (!bots)
		{
			source = source.Where((Player a) => !a.bot2);
		}
		if (base.survival)
		{
			return from a in source
				orderby a.cop, a.pv.score descending, a.distWent descending
				select a;
		}
		return from a in source
			orderby a.pv.score descending, a.distWent descending
			select a;
	}

	private static void RefreshMainCamera()
	{
		Camera main = null;
		if (bs._MainCamera != null)
		{
			main = bs._MainCamera.GetComponent<Camera>();
		}
		if (main == null)
		{
			main = Camera.main;
		}
		if (main != null)
		{
			bs.CameraMain = main;
			bs.CameraMainTransform = main.transform;
			main.enabled = true;
		}
	}

	private static void HideOverlayCameras()
	{
		RefreshMainCamera();
		Camera[] cameras = UnityEngine.Object.FindObjectsOfType<Camera>();
		for (int i = 0; i < cameras.Length; i++)
		{
			Camera cam = cameras[i];
			if (cam == null || cam == bs.CameraMain || (bs._MainCamera != null && (cam == bs._MainCamera.MapCamera || cam.transform == bs._MainCamera.transform)))
			{
				continue;
			}
			if (cam.enabled && cam.rect.width >= 0.99f && cam.rect.height >= 0.99f && (cam.clearFlags == CameraClearFlags.Skybox || cam.clearFlags == CameraClearFlags.SolidColor))
			{
				cam.enabled = false;
				if (!disabledOverlayCameras.Contains(cam))
				{
					disabledOverlayCameras.Add(cam);
				}
			}
		}
	}

	public static void RestoreOverlayCameras()
	{
		for (int i = 0; i < disabledOverlayCameras.Count; i++)
		{
			Camera cam = disabledOverlayCameras[i];
			if (cam != null)
			{
				cam.enabled = true;
			}
		}
		disabledOverlayCameras.Clear();
	}

	private void OnDestroy()
	{
		RestoreOverlayCameras();
		// Back in the menu the game always runs at 1x.
		Time.timeScale = 1f;
		Time.fixedDeltaTime = 0.02f;
	}

	// Game speed you host with (Settings); the room property is what everyone uses.
	public static float HostSpeedSetting
	{
		get { return Mathf.Clamp(PlayerPrefs.GetFloat("RoomSpeed", 1f), RoomInfo.GameSpeedMin, RoomInfo.GameSpeedMax); }
		set { PlayerPrefs.SetFloat("RoomSpeed", Mathf.Clamp(value, RoomInfo.GameSpeedMin, RoomInfo.GameSpeedMax)); PlayerPrefs.Save(); }
	}

	public float RoomSpeed
	{
		get { return (base.room != null) ? base.room.gameSpeed : 1f; }
	}

	// Keeps Time.timeScale at the room's speed (0 = paused is left alone).
	private void ApplyRoomSpeed()
	{
		float want = RoomSpeed;
		if (Time.timeScale > 0f && Mathf.Abs(Time.timeScale - want) > 0.001f)
		{
			SetTimeScale(want);
			VitaNetLog.Write("game speed applied: x" + want.ToString("0.0"));
		}
	}

	public void Update()
	{
		if (bs.CameraMain == null || bs._Player == null)
		{
			return;
		}
		if (overlayCameraRefreshAt > 0f && Time.time >= overlayCameraRefreshAt)
		{
			overlayCameraRefreshAt = -1f;
			HideOverlayCameras();
		}
		bs.CameraMain.fieldOfView = Mathf.Min(bs.CameraMain.fieldOfView * 1.5f, Mathf.Lerp(bs.CameraMain.fieldOfView, fieldOfView + Mathf.Max(0f, bs._Player.avrVel) * 0.2f + Mathf.Max(0f, bs._Player.velm - bs._Player.avrVel) * 0.5f, Time.deltaTime * 3f));
		if (base.online && listOfPlayers.Where((Player a) => a != null).Count((Player a) => !a.enabled) > 2 && Time.timeSinceLevelLoad > 5f)
		{
			Debug.LogException(new Exception("server sync error"));
		}
		if (KeyDebug(KeyCode.T, "Die"))
		{
			bs._Player.SetLife(-100f, 0);
		}
		if (KeyDebug(KeyCode.Y, "plusbots"))
		{
			spTime += 2f;
		}
		if (KeyDebug(KeyCode.R, "Restart level"))
		{
			CallRPC(SetGameState, 0);
		}
		if (KeyDebug(KeyCode.Q, "Center text test"))
		{
			bs._Hud.centerText("Test" + UnityEngine.Random.value);
		}
		if (bsInput.Input2.GetKeyDown(KeyCode.B))
		{
			ToggleWindow(AllyWindow);
		}
		if (Loader.errorCount > 100 && !bs.isDebug && Application.platform != RuntimePlatform.PSP2)
		{
			LeaveRoom();
		}
		UpdateBots();
		if (bsInput.Input2.GetKeyUp(KeyCode.Return))
		{
			bs._ChatGui.EnableChat();
		}
		// PSP2: Cross is the accelerator (aliased to C), so the camera is on Select:
		// tap Select = next camera, hold Select = flip/reset the car (the old Select
		// action). The D-pad is left to menu navigation; the scoreboard is in the
		// Start menu. See InputManager.InitDict for the full Vita layout.
		if (Application.platform == RuntimePlatform.PSP2)
		{
			UpdateVitaSelect();
		}
		else if (bsInput.Input2.GetKeyDown(KeyCode.C))
		{
			MainCamera.Next();
		}
		for (int num = 0; num < 4; num++)
		{
			if (KeyDebug((KeyCode)(282 + num)))
			{
				CallRPC((Action<float>)SetTimeScale, (float)num);
			}
		}
		if (bsInput.Input2.GetKeyDown(KeyCode.Tab))
		{
			ShowScoreBoard();
		}
		UpdateGameState();
		ApplyRoomSpeed();
		if (SecureInt.detected)
		{
			ext.Block(" hack");
		}
		SetSecure("life", (int)bs._Player.life);
		SetSecure("bullets", (int)bs._Player.curWeapon.bullets);
		SetSecure("bullets2", (int)bs._Player.machineGun.bullets);
	}

	public void OnPhotonCustomRoomPropertiesChanged()
	{
		Physics.gravity = new Vector3(0f, base.room.gravity, 0f);
	}

	[PunRPC]
	public void SetTimeCount(float time)
	{
		timeCountMatch = time;
	}

	[PunRPC]
	public void SetSpTime(float time)
	{
		spTime = time;
	}

	private const float VitaSelectHoldSeconds = 0.5f;

	private float vitaSelectDownAt = -1f;

	private bool vitaSelectFlipped;

	private static bool vitaFlipRequested;

	// Player.Update consumes this (hold Select on the Vita = flip/reset car).
	public static bool ConsumeVitaFlip()
	{
		bool result = vitaFlipRequested;
		vitaFlipRequested = false;
		return result;
	}

	private void UpdateVitaSelect()
	{
		// While a window (Start menu, scoreboard...) is open, Select does nothing.
		bool select = UnityEngine.Input.GetKey(KeyCode.JoystickButton6) && bs.win.act == null;
		if (select)
		{
			if (vitaSelectDownAt < 0f)
			{
				vitaSelectDownAt = Time.unscaledTime;
				vitaSelectFlipped = false;
			}
			else if (!vitaSelectFlipped && Time.unscaledTime - vitaSelectDownAt >= VitaSelectHoldSeconds)
			{
				vitaSelectFlipped = true;
				vitaFlipRequested = true;
			}
		}
		else if (vitaSelectDownAt >= 0f)
		{
			if (!vitaSelectFlipped && MainCamera != null)
			{
				MainCamera.Next();
			}
			vitaSelectDownAt = -1f;
		}
	}

	public void ShowScoreBoard()
	{
		ToggleWindow(bs._GameGui.ScoreBoard);
	}

	public override void OnPlConnected()
	{
		if (base.pursuit)
		{
			CallRPC(SetTeamScore, 0, teams[0].score);
			CallRPC(SetTeamScore, 1, teams[1].score);
		}
		CallRPC(SetGameState, (int)gameState);
		CallRPC(SetTimeCount, timeCountMatch);
		CallRPC(SetSpTime, spTime);
		base.OnPlConnected();
	}

	[PunRPC]
	internal void SetTeamScore(int id, int score)
	{
		(winTeam = teams[id]).score = score;
	}

	public void OnLeftRoom()
	{
		if (bs._Loader.menuLoaded)
		{
			Application.LoadLevel(0);
		}
	}

	public void OnJoinedRoom()
	{
		MonoBehaviour.print("OnJoinedRoom");
		base.enabled = true;
	}

	private void OnReceivedRoomListUpdate()
	{
	}

	private void OnJoinedLobby()
	{
		MonoBehaviour.print("OnJoinedLobby");
		OnPhotonJoinRoomFailed();
	}

	private void OnPhotonJoinRoomFailed()
	{
		PhotonNetwork.JoinOrCreateRoom("room2" + roomi, new RoomOptions
		{
			maxPlayers = 10,
			customRoomProperties = base.room.customProperties
		}, TypedLobby.Default);
		roomi++;
	}

	private static void SetPlayerName()
	{
		PhotonNetwork.playerName = ((!PhotonNetwork.isMasterClient) ? "Client" : "Host") + PhotonNetwork.player.ID;
		if (!bs.isDebug || bs._Loader.menuLoaded)
		{
			if (string.IsNullOrEmpty(bs._Loader.playerName))
			{
				bs.win.ShowWindow(bs._GameGui.EnterPlayerNickName);
			}
			else
			{
				PhotonNetwork.playerName = bs._Loader.playerName;
			}
		}
	}

	private void UpdateBots()
	{
		if (!base.survival)
		{
			return;
		}
		for (int i = 0; i < bots.Count; i++)
		{
			bool flag = (float)i <= Mathf.Min(spTime, 15f / (float)Mathf.Max(1, PhotonNetwork.playerList.Length)) && !bs._Player.cop;
			if (bots[i].active != flag)
			{
				bots[i].CallRPC(bots[i].SetActive, flag);
			}
		}
	}

	private void OnApplicationPause(bool pause)
	{
		// Vita3K/PS Vita can deliver a pause when the window loses focus. Leaving
		// the offline training room here sends the game back to the menu and
		// caused the Training -> Host crash, so ignore pause-driven leaves.
		if (!pause || Application.platform == RuntimePlatform.PSP2)
		{
			return;
		}
		MonoBehaviour.print("OnPause");
		LeaveRoom();
	}

	public void LeaveRoom()
	{
		PhotonNetwork.LeaveRoom();
	}

	public override void OnEditorGui()
	{
	}

	private void UpdateGameState()
	{
		float num = Time.deltaTime / Mathf.Max(Time.timeScale, 0.0001f);
		if (bs._Game.gameState == GameState.started || bs._Game.gameState == GameState.none)
		{
			timeCountMatch -= num;
		}
		if (bs.isMaster)
		{
			if (base.pursuit && bs._Game.started && Time.time - stateChangeTime > 5f && bs._Game.playersList.Count > 1 && redTeam.players.All((Player a) => a.dead))
			{
				CallRPC(SetTimeCount, 0f);
				CallRPC(SetGameState, 2);
				return;
			}
			if (bs._Game.gameState == GameState.started && timeCountMatch <= 0f)
			{
				timeCountMatch = 0f;
				CallRPC(SetTimeCount, 0f);
				CallRPC(SetGameState, 2);
				return;
			}
			if (bs._Game.gameState == GameState.none && timeCountMatch <= base.room.matchTime)
			{
				timeCountMatch = base.room.matchTime;
				CallRPC(SetTimeCount, base.room.matchTime);
				CallRPC(SetGameState, 1);
				return;
			}
		}
		if (bs._Game.gameState == GameState.started && timeCountMatch < 0f)
		{
			timeCountMatch = 0f;
		}
		else if (bs._Game.gameState == GameState.none && timeCountMatch < base.room.matchTime)
		{
			timeCountMatch = base.room.matchTime;
		}
		spTime += Time.deltaTime / 60f;
	}

	public void AllyWindow()
	{
		bs.win.SetupWindow(400f, 700f);
		bs.win.showBackButton = false;
		Label("If you ally with player, player will see where you are");
		foreach (Player item in listOfPlayers.Where((Player a) => a != bs._Player))
		{
			bool flag = allies.Contains(item.playerId);
			bool flag2 = GUILayout.Toggle(flag, bs.Tr("ally with ") + item.playerName);
			if (VitaClickLastControl())
			{
				flag2 = !flag2;
			}
			if (flag2 != flag && (!flag2 || allies.Count < 4))
			{
				CallRPC(SetAlly, base.myId, item.playerId, flag2);
				if (!flag2 && allyVisible.Contains(item.playerId))
				{
					CallRPC(SetAlly, item.playerId, base.myId, p3: false);
				}
			}
		}
		if (BackButton())
		{
			bs.win.Back();
		}
	}

	[PunRPC]
	public void SetAlly(int from, int to, bool b)
	{
		if (from == base.myId)
		{
			if (b)
			{
				allies.Add(to);
			}
			else
			{
				allies.Remove(to);
			}
		}
		Player player = bs._Game.players[from];
		if (to == base.myId)
		{
			if (b)
			{
				allyVisible.Add(from);
				bs._Hud.centerText(string.Format(bs.Tr("To ally with {0} press b"), player.playerName), 4);
				player.replay.ally = true;
				player.RefreshText();
			}
			else
			{
				allyVisible.Remove(from);
				player.replay.ally = false;
				player.RefreshText();
			}
		}
		bs._ChatGui.Chat(player.replay.playerName + bs.Tr((!b) ? " UnAllied with " : " Allied with ") + bs._Game.photonPlayers[to].replay.playerName);
	}

	private void SpawnBots()
	{
		for (int i = 0; i < ((!base.online) ? 10 : 5); i++)
		{
			GameObject viewObject = PhotonNetwork.Instantiate("PlayerView", Vector3.zero, Quaternion.identity, 0);
			GameObject playerObject = PhotonNetwork.Instantiate("Player", Vector3.zero, Quaternion.identity, 0);
			if (viewObject == null || playerObject == null)
			{
				Debug.LogError("Game: could not instantiate bot Player/PlayerView resources.");
				return;
			}
			PlayerView component = viewObject.GetComponent<PlayerView>();
			Player component2 = playerObject.GetComponent<Player>();
			if (component == null || component2 == null)
			{
				Debug.LogError("Game: bot object is missing Player/PlayerView component.");
				continue;
			}
			component2.pv = component;
			component.pl = component2;
			component2.SetPv2();
			component.SetPl2();
			component2.bot2 = true;
			component2.teamEnum = TeamEnum.Blue;
			bots.Add(component2);
			component.playerName = "Cop " + i;
			component2.InitNetwork();
			component.InitNetwork();
			component2.CallRPC(component2.SetActive, p: false);
		}
	}

	public override void OnSceneGui(SceneView sc)
	{
	}

	public static Bounds GetLevelBounds()
	{
		// The source scene names the bounds object "bounds" but its custom tag
		// was lost during the Unity 6 -> 2017 downgrade. Use the object name so
		// an undefined tag lookup cannot stall the IL2CPP player on PSP2.
		GameObject gameObject = GameObject.Find("bounds");
		if ((bool)gameObject)
		{
			Renderer renderer = gameObject.GetComponent<Renderer>();
			if (renderer != null)
			{
				return renderer.bounds;
			}
		}
		Bounds result = default(Bounds);
		MeshCollider[] array = UnityEngine.Object.FindObjectsOfType<MeshCollider>();
		foreach (MeshCollider meshCollider in array)
		{
			result.Encapsulate(meshCollider.bounds);
		}
		return result;
	}
}

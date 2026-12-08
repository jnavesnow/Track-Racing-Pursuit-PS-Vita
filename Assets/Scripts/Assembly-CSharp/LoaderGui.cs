using System.Linq;
using System.Text;
using UnityEngine;

public class LoaderGui : GuiClasses
{
	public string search = string.Empty;

	private string[] _maps = new string[1] { "City" };

	private int _mapIdx;

	private string[] _cars = new string[2] { "racer", "revo" };

	private int _carIdx;

	public void Awake()
	{
		base.enabled = false;
		OnValidate();
	}

	public void OnValidate()
	{
		bs._LoaderGui = this;
	}

	public void Start()
	{
	}

	public void ShowPopup(string s)
	{
		ShowWindow(delegate
		{
			Label(s);
			if (Button("Ok"))
			{
				Back();
			}
		});
		StartCoroutine(bs.AddMethod(1f, delegate
		{
			Back();
		}));
	}

	public void ShowPopupQuick(string s)
	{
		ShowWindow(delegate
		{
			Label(s);
		});
		StartCoroutine(bs.AddMethod(1f, delegate
		{
			Back();
		}));
	}

	public void ServerList()
	{
	}

	public void browseServers()
	{
	}

	public void SelectServer()
	{
		SetupWindow(600f, 600f);
		IOrderedEnumerable<RoomInfo> source = from a in PhotonNetwork.GetRoomList()
			orderby a.version descending, a.playerCount == a.maxPlayers
			select a;
		if (bs.android)
		{
			source = source.ThenBy((RoomInfo a) => a.gameType == GameType.survival).ThenBy((RoomInfo a) => a.maxPlayers);
		}
		source = source.ThenByDescending((RoomInfo a) => a.playerCount);
		search = TextField("Search:", search);
		foreach (RoomInfo item in source)
		{
			if ((!string.IsNullOrEmpty(search) && !item.name.ToLower().Contains(search.ToLower())) || (string.IsNullOrEmpty(search) && item.privateRoom))
			{
				continue;
			}
			GUI.enabled = ValidateRoom(item);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append($"({item.gameType}) {item.name} {item.playerCount}/{item.maxPlayers}");
			if (item.version != bs.settings.mpVersion)
			{
				stringBuilder.Append("             (version:" + item.version + ")");
			}
			if (Button(stringBuilder.ToString()))
			{
				string[] cars = new string[2] { "racer", "revo" };
				int carIdx = 0;
				ShowWindow(delegate
				{
					SetupWindow(400f, 260f);
					Label("Choose your car to join:");
					GUILayout.Space(8f);
					carIdx = Toolbar(carIdx, cars);
					string text = cars[carIdx];
					int num = PlayerPrefs.GetInt("Money", 0);
					bool flag = PlayerPrefs.GetInt("RevoUnlocked", 0) == 1;
					GUILayout.Space(6f);
					Label($"Cash: ${num}");
					if (text == "revo" && !flag)
					{
						Label($"Revo is locked. Price: ${100}");
						if (Button($"Buy for ${100}"))
						{
							if (num >= 100)
							{
								PlayerPrefs.SetInt("Money", num - 100);
								PlayerPrefs.SetInt("RevoUnlocked", 1);
								PlayerPrefs.Save();
								LoaderHud.SaveProfileToServer();
								ShowPopupQuick("Revo purchased!");
							}
							else
							{
								ShowPopupQuick("Not enough cash!");
							}
						}
					}
					GUILayout.FlexibleSpace();
					GUILayout.BeginHorizontal();
					if (Button("Back"))
					{
						Back();
					}
					GUILayout.FlexibleSpace();
					GUI.enabled = !(text == "revo") || PlayerPrefs.GetInt("RevoUnlocked", 0) != 0;
					if (Button("Join"))
					{
						PlayerPrefs.SetString("CarSet", text);
						PlayerPrefs.Save();
						LoaderHud.SaveProfileToServer();
						bs.settings.mpVersion = item.version;
						PhotonNetwork.JoinRoom(item.name);
						CloseWindow();
					}
					GUI.enabled = true;
					GUILayout.EndHorizontal();
				});
			}
			GUI.enabled = true;
		}
	}

	public static bool ValidateRoom(RoomInfo a)
	{
		if (a.playerCount < Mathf.Min(a.maxPlayers, (a.gameType != GameType.survival) ? 99 : 4))
		{
			return a.version <= bs.settings.mpVersion;
		}
		return false;
	}

	public void HostGame()
	{
		ShowWindow(HostGameWindow);
	}

	public void HostGameWindow()
	{
		SetupWindow(600f, 600f);
		bool flag = Button("Next");
		if (Button("Back"))
		{
			CloseWindow();
		}
		bs.hostRoom.name = TextField("Room Name:", bs.hostRoom.name);
		bs.hostRoom.privateRoom = Toggle(bs.hostRoom.privateRoom, "Private Room");
		bs.hostRoom.lifeDef = HorizontalSlider("Life:", bs.hostRoom.lifeDef, 30f, 300f);
		GameType gameType = (GameType)Toolbar((int)bs.hostRoom.gameType, GameType2.names, true, false, 99, 2, true, "Game Type");
		if (gameType != bs.hostRoom.gameType)
		{
			bs.hostRoom.gameType = gameType;
			bs.hostRoom.matchTime = ((!base.survival) ? 180 : 600);
		}
		bs.hostRoom.maxPlayers2 = (int)HorizontalSlider("Max Players", bs.hostRoom.maxPlayers2, 1f, (!base.survival) ? 10 : 4, flag);
		bs.hostRoom.matchTime = HorizontalSlider("Match Time", bs.hostRoom.matchTime, 1f, ((!base.survival) ? 5f : 15f) * 60f, flag, time: true);
		Label("Game Type Description:");
		Label(bs.hostRoom.gameType.ToString());
		if (flag)
		{
			ShowWindow(SelectMapWindow);
		}
	}

	public void SelectMapWindow()
	{
		SetupWindow(450f, 320f);
		GUI.enabled = true;
		Label("Step 2: Pick map & car");
		GUILayout.Space(8f);
		Label("Map:");
		_mapIdx = Toolbar(_mapIdx, _maps);
		GUILayout.Space(8f);
		Label("Car:");
		_carIdx = Toolbar(_carIdx, _cars);
		string text = _cars[_carIdx];
		int num = PlayerPrefs.GetInt("Money", 0);
		bool flag = PlayerPrefs.GetInt("RevoUnlocked", 0) == 1;
		GUILayout.Space(6f);
		Label($"Cash: ${num}");
		if (text == "revo" && !flag)
		{
			Label($"Revo is locked. Price: ${100}");
			if (Button($"Buy Revo for ${100}"))
			{
				if (num >= 100)
				{
					PlayerPrefs.SetInt("Money", num - 100);
					PlayerPrefs.SetInt("RevoUnlocked", 1);
					PlayerPrefs.Save();
					ShowPopupQuick("Revo purchased!");
				}
				else
				{
					ShowPopupQuick("Not enough cash!");
				}
			}
		}
		GUILayout.Space(12f);
		bool hostClicked = false;
		GUILayout.BeginHorizontal();
		if (Button("Back"))
		{
			Back();
		}
		GUILayout.FlexibleSpace();
		GUI.enabled = !(text == "revo") || flag;
		if (Button("Host"))
		{
			PlayerPrefs.SetString("CarSet", text);
			bs.settings.mpVersion = ((_maps[_mapIdx] == "City") ? 10 : 9);
			try
			{
				bs.hostRoom.customProperties["map"] = _maps[_mapIdx];
			}
			catch
			{
			}
			hostClicked = true;
		}
		GUI.enabled = true;
		GUILayout.EndHorizontal();
		if (hostClicked)
		{
			if (!PhotonNetwork.offlineMode && !PhotonNetwork.connectedAndReady)
			{
				// Online host without a Photon connection: CreateRoom would fail
				// silently and the window would just close. Say why instead.
				Debug.LogWarning("Host: not connected to Photon (state=" + PhotonNetwork.connectionStateDetailed + ")");
				ShowWindow(delegate
				{
					SetupWindow(560f, VitaNet.Active ? 380f : 260f);
					Label("Not connected to the multiplayer server.");
					Label("Check Wi-Fi and try again, or use Training for offline play.");
					if (VitaNet.Active)
					{
						Label(VitaNetLog.Summary());
						Label("Full log: ux0:data/ABCD12345/net_log.txt");
					}
					if (Button("Ok"))
					{
						Back();
					}
				});
				return;
			}
			bs._Loader.HostRoom();
			CloseWindow();
			return;
		}
		GUILayout.Space(6f);
		Label("Cars must exist in Resources/ with these names.");
	}
}


using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public class GameGui : GuiClasses
{
	[Serializable]
	private class ReportPlayerReq
	{
		public string reportedUsername;

		public string reportedDisplayName;

		public string reason;

		public string roomName;
	}

	[Serializable]
	private class ProfileSetReq
	{
		public int money;

		public bool revoUnlocked;

		public string carSet;
	}

	private const string API_BASE = "https://kiskofa2006.serv00.net/games/TRP";

	private string reportReason = "";

	private Player reportTargetPlayer;

	private bool sendingReport;

	private string reportStatus = "";

	private GUILayoutOption h;

	private Player[] players;

	private bool endRoundRewardGiven;

	private bool endRoundSaveDone;

	private IEnumerator SendPlayerReport(string reportedUsername, string reportedDisplayName, string reason)
	{
		if (sendingReport)
		{
			yield break;
		}
		if (string.IsNullOrEmpty(LoaderHud.AuthToken))
		{
			reportStatus = "Not logged in.";
			yield break;
		}
		sendingReport = true;
		reportStatus = "Sending...";
		string s = JsonUtility.ToJson(new ReportPlayerReq
		{
			reportedUsername = reportedUsername,
			reportedDisplayName = reportedDisplayName,
			reason = reason,
			roomName = ((base.room != null) ? base.room.name : "")
		});
		Dictionary<string, string> headers = new Dictionary<string, string>
		{
			{ "Content-Type", "application/json" },
			{
				"Authorization",
				"Bearer " + LoaderHud.AuthToken
			}
		};
		WebReq www = WebReq.WWW(VitaNet.Url(API_BASE + "/report_player.php"), Encoding.UTF8.GetBytes(s), headers);
		yield return www;
		if (!string.IsNullOrEmpty(www.error))
		{
			reportStatus = "Report failed.";
			Debug.LogWarning("GameGui: report failed -> " + www.error);
		}
		else
		{
			reportStatus = "Report sent.";
			Debug.Log("GameGui: report sent for " + reportedUsername);
		}
		sendingReport = false;
	}

	private IEnumerator SyncProfile()
	{
		if (!string.IsNullOrEmpty(LoaderHud.AuthToken))
		{
			string s = JsonUtility.ToJson(new ProfileSetReq
			{
				money = PlayerPrefs.GetInt("Money", 0),
				revoUnlocked = (PlayerPrefs.GetInt("RevoUnlocked", 0) == 1),
				carSet = PlayerPrefs.GetString("CarSet", "")
			});
			Dictionary<string, string> headers = new Dictionary<string, string>
			{
				{ "Content-Type", "application/json" },
				{
					"Authorization",
					"Bearer " + LoaderHud.AuthToken
				}
			};
			WebReq www = WebReq.WWW(VitaNet.Url(API_BASE + "/profile_set.php"), Encoding.UTF8.GetBytes(s), headers);
			yield return www;
			if (!string.IsNullOrEmpty(www.error))
			{
				Debug.LogWarning("GameGui: Sync profile failed -> " + www.error);
			}
			else
			{
				Debug.Log("GameGui: Profile synced OK. Money=" + PlayerPrefs.GetInt("Money", 0));
			}
		}
	}

	public void Awake()
	{
		OnValidate();
	}

	public void OnValidate()
	{
		bs._GameGui = this;
	}

	public void LabelCenter(string s, int size = 18)
	{
		GUILayout.Label(bs.Tr(s), GUI.skin.FindStyle("label"));
	}

	public void EnterPlayerNickName()
	{
		GUILayout.Label("Enter name/Введите ник:");
		bs._Loader.playerName = VitaTextField("player_name", bs._Loader.playerName, 12);
		if (GUILayout.Button("On-Screen Keyboard") || VitaClickLastControl())
		{
			string current = bs._Loader.playerName;
			VitaNativeKeyboard.Open(current, delegate(string result, bool done)
			{
				bs._Loader.playerName = result ?? string.Empty;
				if (done && bs._Loader.playerName.Length > 0)
				{
					PhotonNetwork.playerName = bs._Loader.playerName;
					Back();
				}
			});
		}
		if (Button("Ok") && bs._Loader.playerName.Length > 0)
		{
			PhotonNetwork.playerName = bs._Loader.playerName;
			Back();
		}
	}

	public void ResetEndRoundReward()
	{
		endRoundRewardGiven = false;
		endRoundSaveDone = false;
	}

	private void GiveEndRoundDoubleMoneyIfNeeded()
	{
		if (!endRoundRewardGiven && base.online && bs._Game.finnish && (bool)bs._Game.playerWin && !(bs._Game.playerWin != bs._Player))
		{
			int num = Mathf.Max(0, bs._Game.roundEarnings);
			if (num <= 0)
			{
				endRoundRewardGiven = true;
				return;
			}
			int num2 = PlayerPrefs.GetInt("Money", 0);
			int num3 = num;
			int value = num2 + num3;
			PlayerPrefs.SetInt("Money", value);
			PlayerPrefs.Save();
			endRoundRewardGiven = true;
			bs._Hud.centerText("Win bonus +$" + num3);
			Debug.Log("[GameGui] End round bonus applied: +" + num3 + " | roundEarnings=" + num + " | newMoney=" + value);
		}
	}

	public void OnRoundFinished()
	{
		if (!endRoundSaveDone && base.online)
		{
			GiveEndRoundDoubleMoneyIfNeeded();
			if (string.IsNullOrEmpty(LoaderHud.AuthToken))
			{
				endRoundSaveDone = true;
				Debug.LogWarning("[GameGui] Round finished but no auth token, skip save.");
			}
			else
			{
				endRoundSaveDone = true;
				Debug.Log("[GameGui] OnRoundFinished -> saving profile, money=" + PlayerPrefs.GetInt("Money", 0));
				StartCoroutine(SyncProfile());
			}
		}
	}

	public void ScoreBoard()
	{
		SetupWindow(500f, 700f);
		Label("Scoreboard", "label");
		Label(Trs("Server Name: ") + base.room.name);
		if (base.online && bs._Game.finnish && (bool)bs._Game.playerWin)
		{
			GUILayout.Box("***<size=30>" + bs._Game.playerWin.pv.playerName + " Win + 2x money</size>***");
		}
		players = bs._Game.GetPlayers().ToArray();
		GUILayout.BeginHorizontal();
		h = GUILayout.Height(20f);
		base.skin.label.alignment = TextAnchor.MiddleLeft;
		GetValue((Player a) => a.replay.getText(), "Name");
		if (!bs._Loader.dm)
		{
			GetValue((Player a) => a.pv.scoreInt.ToString(), "Score");
		}
		GetValue((Player a) => a.pv.kills.ToString(), "Kills");
		if (bs._Loader.dm)
		{
			GetValue((Player a) => a.pv.deaths.ToString(), "Deaths");
		}
		GetValue((Player a) => a.pv.totalScore.ToString(), "Total Score");
		if (base.online)
		{
			GetValue((Player a) => ((int)((!a.IsMine) ? (a.ping * 1000f) : ((float)PhotonNetwork.GetPing()))).ToString(), "ping");
		}
		if (bs.isDebug)
		{
			GetValue((Player a) => a.pv.version.ToString(), "Ver");
			GetValue((Player a) => a.photonView.owner.url, "url");
		}
		GUILayout.BeginVertical();
		Label(string.Empty);
		Player[] array = players;
		foreach (Player player in array)
		{
			GUILayout.BeginHorizontal();
			if (GUILayout.Button(bs.Tr("View Profile"), h, GUILayout.ExpandWidth(expand: false)) || VitaClickLastControl())
			{
				bs._Loader.FriendWindow(new FriendInfo
				{
					Name = player.replay.playerName,
					IsOnline = true
				});
			}
			if (GUILayout.Button(bs.Tr("Report"), h, GUILayout.ExpandWidth(expand: false)) || VitaClickLastControl())
			{
				reportTargetPlayer = player;
				reportReason = "";
				reportStatus = "";
				bs.win.ShowWindow(ReportPlayerWindow);
			}
			GUILayout.EndHorizontal();
		}
		GUILayout.EndVertical();
		GUILayout.EndHorizontal();
	}

	public void ReportPlayerWindow()
	{
		SetupWindow(500f, 350f);
		string text = ((reportTargetPlayer != null && reportTargetPlayer.pv != null) ? reportTargetPlayer.pv.playerName : "Unknown");
		Label("Report Player", "label");
		Label("Player: " + text);
		Label("Reason:");
		reportReason = GUILayout.TextArea(reportReason ?? "", 300, GUILayout.Height(120f));
		GUILayout.Space(10f);
		if (!string.IsNullOrEmpty(reportStatus))
		{
			Label(reportStatus);
		}
		GUILayout.BeginHorizontal();
		GUI.enabled = !sendingReport;
		if (Button("Send Report"))
		{
			string text2 = (reportReason ?? "").Trim();
			if (reportTargetPlayer == null)
			{
				reportStatus = "No target selected.";
			}
			else if (reportTargetPlayer == bs._Player)
			{
				reportStatus = "You cannot report yourself.";
			}
			else if (text2.Length < 3)
			{
				reportStatus = "Write a reason.";
			}
			else
			{
				string text3 = ((reportTargetPlayer.pv != null) ? reportTargetPlayer.pv.playerName : "Unknown");
				StartCoroutine(SendPlayerReport(text3, text3, text2));
			}
		}
		GUI.enabled = true;
		if (Button("Back"))
		{
			reportReason = "";
			reportStatus = "";
			reportTargetPlayer = null;
			Back();
		}
		GUILayout.EndHorizontal();
	}

	private void GetValue(Func<Player, string> ac, string title)
	{
		GUILayout.BeginVertical();
		GUILayout.Label(bs.Tr(title), new GUIStyle(GUI.skin.label)
		{
			wordWrap = false
		});
		Player[] array = players;
		foreach (Player arg in array)
		{
			GUILayout.Label(ac(arg), h);
		}
		GUILayout.EndVertical();
	}

	public void Menu()
	{
		bs.win.SetupWindow(400f, 600f);
		bs.win.showBackButton = false;
		Label(string.Format("Cash: ${0}", PlayerPrefs.GetInt("Money", 0)));
		if (Button("Resume"))
		{
			bs._Game.editControls = false;
			Back();
		}
		if (bs._Game.editControls)
		{
			bs.win.style = GUIStyle.none;
			Label("Now Drag and Scale Icons, press back button when done");
			GUILayout.BeginHorizontal();
			bool flag = false;
			if (Button("Bigger") || (flag = Button("Smaller")))
			{
				foreach (KeyHudBool value in bsInput.Input2.dict.Values)
				{
					value.scale += ((!flag) ? 0.2f : (-0.2f));
					value.UpdateScale();
				}
			}
			GUILayout.EndHorizontal();
			return;
		}
		if (bs.android && Button("Edit Controls"))
		{
			bs._Game.editControls = true;
		}
		if (Button("ScoreBoard"))
		{
			bs._Game.ShowScoreBoard();
		}
		if (Application.platform == RuntimePlatform.PSP2 && online && Button("Chat"))
		{
			CloseWindow();
			bs._ChatGui.EnableChat();
		}
		if (bs._Loader.dm && Button("Ally"))
		{
			bs.win.ShowWindow(bs._Game.AllyWindow);
		}
		bs._Loader.SettingsWindow();
		if (bs.isDebug)
		{
			base.room.gravity = 0f - HorizontalSlider("gravity", 0f - base.room.gravity, 9.81f, 20f);
			base.room.collFix = GUILayout.Toggle(base.room.collFix, "Coll Fix");
			if (VitaClickLastControl())
			{
				base.room.collFix = !base.room.collFix;
			}
		}
		if (Button("Quit"))
		{
			PlayerPrefs.Save();
			StartCoroutine(SyncProfile());
			bs._Game.LeaveRoom();
			if (PhotonNetwork.connected || PhotonNetwork.offlineMode)
			{
				PhotonNetwork.offlineMode = false;
				PhotonNetwork.Disconnect();
			}
		}
	}

	private static void Divider()
	{
		GUILayout.Label(string.Empty, "Divider");
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoneyLeaderboardGUI : MonoBehaviour
{
	[Serializable]
	public class Entry
	{
		public int rank;

		public string name;

		public int money;
	}

	[Serializable]
	public class Wrap
	{
		public bool ok;

		public string error;

		public Entry[] data;
	}

	[Header("Backend")]
	public string leaderboardUrl = "https://kiskofa2006.serv00.net/cops/scripts/top_money.php?limit=100";

	[Header("UI")]
	public Rect windowRect = new Rect(20f, 70f, 520f, 520f);

	private bool showWindow;

	private Vector2 scroll;

	private bool loading;

	private string status = "";

	private List<Entry> entries = new List<Entry>();

	private void OnGUI()
	{
		if (!string.IsNullOrEmpty(LoaderHud.AuthToken) && showWindow)
		{
			windowRect = GUI.Window(GetInstanceID(), windowRect, DrawWindow, "Top Money");
		}
	}

	public void ToggleWindow()
	{
		if (!string.IsNullOrEmpty(LoaderHud.AuthToken))
		{
			showWindow = !showWindow;
			if (showWindow && entries.Count == 0 && !loading)
			{
				StartCoroutine(LoadTop());
			}
		}
	}

	public void OpenWindow()
	{
		if (!string.IsNullOrEmpty(LoaderHud.AuthToken))
		{
			showWindow = true;
			if (entries.Count == 0 && !loading)
			{
				StartCoroutine(LoadTop());
			}
		}
	}

	public void CloseWindow()
	{
		showWindow = false;
	}

	public void RefreshNow()
	{
		if (!loading)
		{
			StartCoroutine(LoadTop());
		}
	}

	private void DrawWindow(int id)
	{
		GUILayout.BeginVertical();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Refresh", GUILayout.Width(90f)))
		{
			StartCoroutine(LoadTop());
		}
		GUILayout.FlexibleSpace();
		if (GUILayout.Button("X", GUILayout.Width(30f)))
		{
			showWindow = false;
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(6f);
		if (loading)
		{
			GUILayout.Label("Loading...");
		}
		else if (!string.IsNullOrEmpty(status))
		{
			GUILayout.Label(status);
		}
		GUILayout.Space(6f);
		GUILayout.BeginHorizontal();
		GUILayout.Label("#", GUILayout.Width(40f));
		GUILayout.Label("Name", GUILayout.Width(260f));
		GUILayout.Label("Money", GUILayout.Width(120f));
		GUILayout.EndHorizontal();
		GUILayout.Box("", GUILayout.ExpandWidth(expand: true), GUILayout.Height(1f));
		scroll = GUILayout.BeginScrollView(scroll, GUILayout.ExpandHeight(expand: true));
		for (int i = 0; i < entries.Count; i++)
		{
			Entry entry = entries[i];
			GUILayout.BeginHorizontal();
			GUILayout.Label(entry.rank.ToString(), GUILayout.Width(40f));
			GUILayout.Label(string.IsNullOrEmpty(entry.name) ? "Unknown" : entry.name, GUILayout.Width(260f));
			GUILayout.Label(entry.money.ToString(), GUILayout.Width(120f));
			GUILayout.EndHorizontal();
		}
		GUILayout.EndScrollView();
		GUILayout.EndVertical();
		GUI.DragWindow(new Rect(0f, 0f, 10000f, 20f));
	}

	private IEnumerator LoadTop()
	{
		loading = true;
		status = "";
		entries.Clear();
		WebReq www = WebReq.WWW(VitaNet.Url(leaderboardUrl));
		yield return www;
		loading = false;
		if (!string.IsNullOrEmpty(www.error))
		{
			status = "Error: " + www.error;
			yield break;
		}
		string text = www.text;
		try
		{
			Wrap wrap = JsonUtility.FromJson<Wrap>(text);
			if (wrap != null && wrap.ok && wrap.data != null)
			{
				entries.AddRange(wrap.data);
				for (int i = 0; i < entries.Count; i++)
				{
					if (entries[i].rank <= 0)
					{
						entries[i].rank = i + 1;
					}
				}
				status = "Loaded " + entries.Count + " players.";
				yield break;
			}
			if (wrap != null && !wrap.ok)
			{
				status = ((!string.IsNullOrEmpty(wrap.error)) ? wrap.error : "Server returned ok=false");
				yield break;
			}
		}
		catch
		{
		}
		status = "Bad JSON format. Make server return: {\"ok\":true,\"data\":[...]}";
	}
}

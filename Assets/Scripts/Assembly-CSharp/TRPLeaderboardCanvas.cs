using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class TRPLeaderboardCanvas : MonoBehaviour
{
	[Serializable]
	public class Entry
	{
		public int rank;

		public string name;

		public int money;

		public string country;
	}

	[Serializable]
	public class Wrap
	{
		public bool ok;

		public string error;

		public Entry[] data;
	}

	public string leaderboardUrl = "https://kiskofa2006.serv00.net/games/TRP/top_money.php?limit=30";

	[Header("UI")]
	public RectTransform contentRoot;

	public TRPLeaderboardRow rowPrefab;

	public Text statusText;

	[Header("Layout")]
	public float startY = -10f;

	public float rowHeight = 50f;

	public int maxRows = 30;

	private bool loading;

	private bool loadedOnce;

	private void Start()
	{
		if (!loadedOnce)
		{
			StartCoroutine(LoadTop());
		}
	}

	private IEnumerator LoadTop()
	{
		if (loading)
		{
			yield break;
		}
		loading = true;
		loadedOnce = true;
		if (statusText != null)
		{
			statusText.text = "Loading leaderboard...";
		}
		ClearRows();
		using (WebReq req = WebReq.Get(VitaNet.Url(leaderboardUrl)))
		{
		req.timeout = 10;
		yield return req.SendWebRequest();
		if (!string.IsNullOrEmpty(req.error) || req.responseCode < 200 || req.responseCode >= 300)
		{
			if (statusText != null)
			{
				statusText.text = "Load failed";
			}
			loading = false;
			yield break;
		}
		string text = req.downloadHandler.text;
		Wrap wrap = null;
		try
		{
			wrap = JsonUtility.FromJson<Wrap>(text);
		}
		catch (Exception ex)
		{
			Debug.LogWarning("Leaderboard parse error: " + ex);
		}
		if (wrap == null || !wrap.ok || wrap.data == null)
		{
			if (statusText != null)
			{
				statusText.text = "Bad server data";
			}
			loading = false;
			yield break;
		}
		int num = Mathf.Min(wrap.data.Length, maxRows);
		for (int i = 0; i < num; i++)
		{
			Entry entry = wrap.data[i];
			TRPLeaderboardRow tRPLeaderboardRow = UnityEngine.Object.Instantiate(rowPrefab, contentRoot, worldPositionStays: false);
			tRPLeaderboardRow.gameObject.SetActive(value: true);
			tRPLeaderboardRow.name = "Row_" + (i + 1);
			RectTransform component = tRPLeaderboardRow.GetComponent<RectTransform>();
			if (component != null)
			{
				component.anchorMin = new Vector2(0f, 1f);
				component.anchorMax = new Vector2(0f, 1f);
				component.pivot = new Vector2(0f, 1f);
				component.localScale = Vector3.one;
				component.localRotation = Quaternion.identity;
				component.anchoredPosition = new Vector2(0f, startY - (float)i * rowHeight);
				component.sizeDelta = new Vector2(contentRoot.rect.width, rowHeight);
			}
			tRPLeaderboardRow.SetData((entry.rank > 0) ? entry.rank : (i + 1), string.IsNullOrEmpty(entry.name) ? "Unknown" : entry.name, countryCode: string.IsNullOrEmpty(entry.country) ? "XX" : entry.country, money: entry.money);
		}
		float y = Mathf.Max(contentRoot.rect.height, (float)num * rowHeight + 20f);
		contentRoot.sizeDelta = new Vector2(contentRoot.sizeDelta.x, y);
		if (statusText != null)
		{
			statusText.text = "Loaded";
		}
		loading = false;
		}
	}

	private void ClearRows()
	{
		if (!(contentRoot == null))
		{
			for (int num = contentRoot.childCount - 1; num >= 0; num--)
			{
				UnityEngine.Object.Destroy(contentRoot.GetChild(num).gameObject);
			}
		}
	}
}


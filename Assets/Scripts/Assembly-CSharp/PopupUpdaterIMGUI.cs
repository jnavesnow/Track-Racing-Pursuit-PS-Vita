using System.Collections;
using UnityEngine;

public class PopupUpdaterIMGUI : MonoBehaviour
{
	[Header("CURRENT version (set this in Inspector)")]
	public string currentVersion = "4.07";

	[Header("LATEST version (server plain text like: 4.08)")]
	public string latestVersionTxtUrl = "https://mainserver.serv00.net/version.txt";

	[Header("Download link (opens browser)")]
	public string downloadUrl = "https://mainserver.serv00.net/pc/YourGame.zip";

	[Header("Disable these while popup open")]
	public GameObject[] disableWhileOpen;

	[Header("Popup behavior")]
	public bool forceUpdate = true;

	public bool showEvenIfNoUpdate;

	private string _latest = "";

	private bool _showPopup;

	private string _status = "";

	private Rect _win;

	private int _winId;

	private void Awake()
	{
		_winId = GetInstanceID();
		_win = new Rect(0f, 0f, 520f, 240f);
		_showPopup = false;
	}

	private void Start()
	{
		StartCoroutine(CheckUpdate());
	}

	private IEnumerator CheckUpdate()
	{
		_status = "Checking update...";
		_latest = currentVersion;
		string text = latestVersionTxtUrl;
		if (!string.IsNullOrEmpty(text))
		{
			string text2 = ((int)(Time.realtimeSinceStartup * 1000f)).ToString();
			text = ((text.IndexOf("?") < 0) ? (text + "?t=" + text2) : (text + "&t=" + text2));
		}
		if (string.IsNullOrEmpty(latestVersionTxtUrl))
		{
			_status = "No latestVersionTxtUrl set.";
		}
		else
		{
			WebReq www = WebReq.WWW(VitaNet.Url(text));
			yield return www;
			if (string.IsNullOrEmpty(www.error))
			{
				string text3 = ((www.text == null) ? "" : www.text.Trim());
				text3 = text3.Replace("\r", "").Replace("\n", "").Trim();
				if (!string.IsNullOrEmpty(text3))
				{
					_latest = text3;
					_status = "Latest version: v" + _latest;
				}
				else
				{
					_status = "version.txt is empty (using current).";
				}
			}
			else
			{
				_status = "Update check failed: " + www.error;
			}
		}
		bool flag = IsNewer(_latest, currentVersion);
		_showPopup = showEvenIfNoUpdate || flag;
		SetDisabled(_showPopup);
	}

	private void OnGUI()
	{
		if (_showPopup)
		{
			_win.x = ((float)Screen.width - _win.width) * 0.5f;
			_win.y = ((float)Screen.height - _win.height) * 0.35f;
			_win = GUI.Window(_winId, _win, DrawWindow, "Update");
		}
	}

	private void DrawWindow(int id)
	{
		GUI.Label(new Rect(20f, 35f, _win.width - 40f, 22f), "A newer version is available!");
		GUI.Label(new Rect(20f, 60f, _win.width - 40f, 22f), "Latest:  v" + _latest);
		GUI.Label(new Rect(20f, 82f, _win.width - 40f, 22f), "Current: v" + currentVersion);
		GUI.Label(new Rect(20f, 110f, _win.width - 40f, 40f), _status);
		if (GUI.Button(new Rect(20f, 160f, 230f, 40f), "Newest: v" + _latest))
		{
			OpenDownload();
		}
		if (GUI.Button(new Rect(270f, 160f, 230f, 40f), "Download"))
		{
			OpenDownload();
		}
		if (!forceUpdate && GUI.Button(new Rect(_win.width - 110f, 15f, 90f, 22f), "Later"))
		{
			HidePopup();
		}
		GUI.DragWindow(new Rect(0f, 0f, _win.width, 28f));
	}

	private void OpenDownload()
	{
		if (!string.IsNullOrEmpty(downloadUrl))
		{
			Application.OpenURL(downloadUrl);
		}
	}

	private void HidePopup()
	{
		_showPopup = false;
		SetDisabled(popupOpen: false);
	}

	private void SetDisabled(bool popupOpen)
	{
		if (disableWhileOpen == null)
		{
			return;
		}
		for (int i = 0; i < disableWhileOpen.Length; i++)
		{
			if (disableWhileOpen[i] != null)
			{
				disableWhileOpen[i].SetActive(!popupOpen);
			}
		}
	}

	private static bool IsNewer(string latest, string current)
	{
		if (string.IsNullOrEmpty(latest) || string.IsNullOrEmpty(current))
		{
			return false;
		}
		string[] array = latest.Split('.');
		string[] array2 = current.Split('.');
		int num = Mathf.Max(array.Length, array2.Length);
		for (int i = 0; i < num; i++)
		{
			int result = 0;
			int result2 = 0;
			if (i < array.Length)
			{
				int.TryParse(array[i], out result);
			}
			if (i < array2.Length)
			{
				int.TryParse(array2[i], out result2);
			}
			if (result > result2)
			{
				return true;
			}
			if (result < result2)
			{
				return false;
			}
		}
		return false;
	}
}

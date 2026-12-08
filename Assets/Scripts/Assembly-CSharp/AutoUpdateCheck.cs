using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Net;
using Ionic.Zip;
using UnityEngine;

public class AutoUpdateCheck : bs
{
	private WebClient client;

	internal float downloadProgress;

	internal string _downloaded = "0MB";

	internal string _filesize = "0MB";

	private bool showUpdatePopup;

	private string updatePopupText = "";

	private Rect updatePopupRect = new Rect(20f, 20f, 380f, 100f);

	public int curSize
	{
		get
		{
			return PlayerPrefs.GetInt("update", 0);
		}
		set
		{
			PlayerPrefs.SetInt("update", value);
		}
	}

	private void OnGUI()
	{
		if (showUpdatePopup)
		{
			float num = 380f;
			float num2 = 100f;
			float num3 = ((float)Screen.width - num) / 2f;
			float num4 = ((float)Screen.height - num2) / 2f;
			GUI.Box(new Rect(num3, num4, num, num2), "Updater");
			GUI.Label(new Rect(num3 + 15f, num4 + 30f, num - 30f, num2 - 40f), updatePopupText);
		}
	}

	private IEnumerator Start()
	{
		if (!bs.standAlone)
		{
			yield break;
		}
		Uri url = new Uri("https://oldtube.serv00.net/tm/dl/setupTRP.zip");
		client = new WebClient();
		UnityEngine.Debug.LogWarning("Checking for update...");
		client.OpenReadCompleted += Client_OpenReadCompleted;
		client.OpenReadAsync(url);
		while (client.IsBusy)
		{
			yield return null;
		}
		int bytes_total = 0;
		if (client.ResponseHeaders != null)
		{
			int.TryParse(client.ResponseHeaders["Content-Length"], out bytes_total);
		}
		if (bytes_total > 0 && curSize == bytes_total)
		{
			UnityEngine.Debug.LogWarning("No new update available.");
			yield break;
		}
		client.DownloadProgressChanged += ClientOnDownloadProgressChanged;
		string tempPath = Path.GetTempPath();
		string zipFile = Path.Combine(tempPath, "setupTRP.zip");
		string executablePath = Path.Combine(tempPath, "setupTRP.exe");
		showUpdatePopup = true;
		updatePopupText = "Starting update download...";
		UnityEngine.Debug.LogWarning("Downloading update from: " + url);
		client.DownloadFileAsync(url, zipFile);
		while (client.IsBusy)
		{
			updatePopupText = $"Downloading update {Mathf.RoundToInt(downloadProgress * 100f)}%\nSize: {_downloaded}/{_filesize}";
			yield return null;
		}
		if (!File.Exists(zipFile) || new FileInfo(zipFile).Length < 1024)
		{
			updatePopupText = "Update failed: zip file missing or too small.";
			UnityEngine.Debug.LogError(updatePopupText);
			yield break;
		}
		updatePopupText = "Extracting update...";
		yield return null;
		try
		{
			using (ZipFile zipFile2 = ZipFile.Read(zipFile))
			{
			foreach (ZipEntry item in zipFile2)
			{
				item.Extract(tempPath, ExtractExistingFileAction.OverwriteSilently);
			}
			}
		}
		catch (Exception ex)
		{
			updatePopupText = "Update failed while extracting.";
			UnityEngine.Debug.LogError("Extract failed: " + ex);
			yield break;
		}
		if (bytes_total > 0)
		{
			curSize = bytes_total;
			PlayerPrefs.Save();
		}
		updatePopupText = "Starting installer...";
		yield return null;
		if (File.Exists(executablePath) && new FileInfo(executablePath).Length > 1024000)
		{
			try
			{
				Process process = new Process();
				process.StartInfo.FileName = executablePath;
				process.StartInfo.Verb = "runas";
				process.StartInfo.Arguments = "/SILENT";
				process.Start();
				showUpdatePopup = false;
				Application.Quit();
				yield break;
			}
			catch (Exception ex2)
			{
				updatePopupText = "Could not start installer.";
				UnityEngine.Debug.LogError("Installer start failed: " + ex2);
				yield break;
			}
		}
		updatePopupText = "Update failed: setupTRP.exe not found.";
		UnityEngine.Debug.LogError(updatePopupText + " Path: " + executablePath);
	}

	private void ClientOnDownloadProgressChanged(object sender, DownloadProgressChangedEventArgs e)
	{
		if (e.TotalBytesToReceive > 0)
		{
			downloadProgress = (float)e.BytesReceived / (float)e.TotalBytesToReceive;
		}
		else
		{
			downloadProgress = 0f;
		}
		_downloaded = FormatBytes(e.BytesReceived);
		_filesize = FormatBytes(e.TotalBytesToReceive);
	}

	private string FormatBytes(long bytes)
	{
		if (bytes < 0)
		{
			return "?MB";
		}
		return ((float)bytes / 1048576f).ToString("0.00") + "MB";
	}

	private void Client_OpenReadCompleted(object sender, OpenReadCompletedEventArgs e)
	{
		UnityEngine.Debug.LogWarning("Update check error: " + e.Error);
		if (!e.Cancelled && e.Result != null)
		{
			e.Result.Close();
		}
	}
}


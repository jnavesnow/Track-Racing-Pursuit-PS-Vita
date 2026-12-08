using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class web : bs
{
	private static string m_mainSite = "://kiskofa2006.serv00.net/tm/";

	public new static MonoBehaviour corObj;

	private static HashSet<string> eventsCommited = new HashSet<string>();

	internal static string mainSite => http + m_mainSite;

	internal static string http => "https";

	public static WebReq Download(string s, Action<string, bool> a, bool post, params object[] prms)
	{
		if (!s.StartsWith("http", StringComparison.OrdinalIgnoreCase))
		{
			s = mainSite + s;
		}
		if (s.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
		{
			s = "https://" + s.Substring("http://".Length);
		}
		s = VitaNet.Url(s);
		if (bs.settings.disPlayerPrefs2)
		{
			a?.Invoke(string.Empty, arg2: false);
			return null;
		}
		s = Uri.EscapeUriString(s);
		StringBuilder stringBuilder = new StringBuilder();
		WebReq wWW;
		if (prms != null && prms.Length != 0)
		{
			WWWForm wWWForm = new WWWForm();
			for (int i = 0; i < prms.Length; i += 2)
			{
				if (post)
				{
					if (prms[i + 1] is byte[])
					{
						wWWForm.AddBinaryData(prms[i].ToString(), (byte[])prms[i + 1]);
					}
					else
					{
						wWWForm.AddField(prms[i].ToString(), prms[i + 1].ToString());
					}
				}
				stringBuilder.Append((i == 0) ? "?" : "&");
				stringBuilder.Append(string.Concat(prms[i], "=", WWW.EscapeURL(prms[i + 1].ToString())));
			}
			wWW = ((!post) ? WebReq.WWW(s + stringBuilder) : WebReq.WWW(s, wWWForm));
		}
		else
		{
			wWW = WebReq.WWW(s);
		}
		string text = ((!post) ? wWW.url : (wWW.url + stringBuilder));
		MonoBehaviour.print(text);
		corObj.StartCoroutine(DownloadCor(a, wWW, text));
		return wWW;
	}

	private static IEnumerator DownloadCor(Action<string, bool> a, WebReq w, string url)
	{
		yield return w;
		if (string.IsNullOrEmpty(w.error))
		{
			string text = w.text.Trim();
			if ((!text.StartsWith("<") || !text.EndsWith(">")) && !bs.settings.offline)
			{
				a?.Invoke(w.text, arg2: true);
				yield break;
			}
		}
		a?.Invoke((w.error != null) ? w.error : ("Failed to Parse" + w.text), arg2: false);
		Debug.LogWarning(w.error + w.text + "\n" + w.url);
	}

	private static void LogEvent(string gr, string name)
	{
		if (!eventsCommited.Contains(name))
		{
			string text = ((gr == "Site") ? (gr + "/" + bs.platformPrefix + "/" + name) : (bs.platformPrefix + bs.settings.version + "/" + gr + "/" + name));
			Download(mainSite + "scripts/count.php", null, false, "submit", text);
			eventsCommited.Add(name);
		}
	}

	public static void LogEvent(string name)
	{
		LogEvent(EventGroup.Other.ToString(), name);
	}

	public static void LogEvent(EventGroup eg, string name)
	{
		LogEvent(eg.ToString(), name);
	}
}

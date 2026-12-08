using System.Text;
using UnityEngine;

public class ChatGui : GuiClasses
{
	private string chatInput = string.Empty;

	private bool firstTimeChat;

	public Chat chatOutput = new Chat();

	public new bool enabled
	{
		get
		{
			return base.enabled;
		}
		set
		{
			base.enabled = value;
		}
	}

	public void Awake()
	{
		OnValidate();
	}

	public void OnValidate()
	{
		bs._ChatGui = this;
	}

	public void OnGUI()
	{
		GUILayout.BeginArea(Rect.MinMaxRect(0.003f * (float)Screen.width, 0.13f * (float)Screen.height, Screen.width, Screen.height));
		GUI.SetNextControlName("Chat");
		chatInput = GUILayout.TextField(chatInput);
		GUI.FocusControl("Chat");
		if (Event.current.keyCode == KeyCode.Return && chatInput.Length > 0)
		{
			enabled = false;
			if (chatInput.Length > 0)
			{
				CallRPC(Chat, bs._Player.pv.playerName + ": " + chatInput);
			}
			chatInput = string.Empty;
		}
		else if (Event.current.keyCode == KeyCode.Return && Event.current.isKey)
		{
			enabled = false;
		}
		GUILayout.EndArea();
	}

	[PunRPC]
	public void Chat(string Obj)
	{
		if (!firstTimeChat)
		{
			firstTimeChat = true;
			bs._Hud.centerText(bs.Tr("press enter to reply"), 2);
		}
		if (!chatOutput.text.EndsWith(Obj + "\r\n"))
		{
			chatOutput.chat(Obj);
		}
		bs._Game.audio.PlayOneShot(bs.res.chat);
	}

	public static string Removehtmlcode(string a)
	{
		a = a.Replace('\n', ' ');
		string text = "";
		bool flag = false;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < a.Length; i++)
		{
			if (a.Substring(i, 1) == "<")
			{
				flag = true;
			}
			if (a.Substring(i, 1) == ">" && flag)
			{
				flag = false;
				text = "";
				stringBuilder.Append("<");
			}
			if (flag)
			{
				text += a.Substring(i, 1);
			}
			if (!flag)
			{
				stringBuilder.Append(a.Substring(i, 1));
			}
		}
		stringBuilder.Append(text);
		return stringBuilder.ToString();
	}

	public void EnableChat()
	{
		if (Application.platform == RuntimePlatform.PSP2)
		{
			// Vita: system keyboard (opened from the Start menu's Chat button).
			VitaNativeKeyboard.Open(string.Empty, delegate(string text, bool done)
			{
				if (done && !string.IsNullOrEmpty(text) && bs._Player != null)
				{
					CallRPC(Chat, bs._Player.pv.playerName + ": " + text);
				}
			});
			return;
		}
		if (bs.android)
		{
			MonoBehaviour.print("Adnroid Chat");
			TouchScreenKeyboard t = TouchScreenKeyboard.Open(string.Empty);
			StartCoroutine(bs.AddMethod(() => t.done || t.wasCanceled, delegate
			{
				if (t.done && t.text.Length > 0)
				{
					CallRPC(Chat, bs._Player.pv.playerName + ": " + t.text);
				}
			}));
		}
		else
		{
			enabled = true;
		}
	}
}

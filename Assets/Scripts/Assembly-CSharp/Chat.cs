using System;
using System.Text;

public class Chat
{
	public string text = string.Empty;

	public int seconds = 20;

	public bs b => bs._Game;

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
		if (!string.IsNullOrEmpty(text))
		{
			stringBuilder.Append(text);
		}
		return stringBuilder.ToString();
	}

	public void chat(string Obj)
	{
		string text = Obj + "\r\n";
		if (!this.text.EndsWith(text))
		{
			this.text += text;
			ClearChat();
		}
	}

	private void ClearChat()
	{
		if (text.SplitString().Length > 5)
		{
			text = RemoveFirstLine(text);
			return;
		}
		b.StartCoroutine(bs.AddMethod(seconds, delegate
		{
			text = RemoveFirstLine(text);
		}));
	}

	public string RemoveFirstLine(string s)
	{
		int num = s.IndexOf("\r\n", StringComparison.Ordinal) + 2;
		return s.Substring(num, s.Length - num);
	}
}

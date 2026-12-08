using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public class ConsoleWindow : GuiClasses
{
	private static string search = string.Empty;

	public static bs[] list;

	private static BindingFlags flags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy;

	private static MemberInfo selected;

	private static string value = string.Empty;

	private static object valueObject;

	public void OnEnable()
	{
		list = UnityEngine.Object.FindObjectsOfType<bs>();
	}

	public void OnGUI()
	{
		GUI.depth = -999;
		GUILayout.BeginArea(new Rect(0f, 0f, Screen.width, Screen.height), base.skin.window);
		BeginScrollView();
		DrawConsole();
		if (GUILayout.Button("close"))
		{
			base.enabled = false;
		}
		GUILayout.EndScrollView();
		GUILayout.EndArea();
	}

	public static void DrawConsole()
	{
		GUI.SetNextControlName("a");
		search = GUILayout.TextField(search);
		string[] ss = search.Split('.');
		if (ss[0].Length < 2)
		{
			return;
		}
		foreach (bs item in list.Where((bs a) => a != null && a.name.ToLower().Contains(ss[0])))
		{
			Queue<string> queue = new Queue<string>(ss);
			queue.Dequeue();
			GUILayout.Label(string.Concat(item.name, "(", item.GetType(), ")_________________________"));
			if (queue.Count > 0)
			{
				Mfsa(queue, item);
			}
		}
	}

	private static void Mfsa(Queue<string> q, object m)
	{
		string text = q.Dequeue();
		if (text.Length < 2 || m == null)
		{
			return;
		}
		Type type = m.GetType();
		foreach (MemberInfo item in type.GetFields(flags).Cast<MemberInfo>().Concat(type.GetProperties(flags)))
		{
			if (!item.Name.ToLower().Contains(text))
			{
				continue;
			}
			if (q.Count > 0)
			{
				Mfsa(q, item.GetValue(m));
				continue;
			}
			GUILayout.BeginHorizontal();
			GUILayout.Label(item.Name);
			if (selected == item)
			{
				value = GUILayout.TextField(value);
				if (Event.current.keyCode == KeyCode.Return)
				{
					item.SetValue(m, (valueObject is int) ? ((object)int.Parse(value)) : ((valueObject is float) ? ((object)float.Parse(value)) : ((!(valueObject is bool)) ? value : ((object)bool.Parse(value)))));
					selected = null;
				}
			}
			else if (GUILayout.Button(string.Concat(item.GetValue(m), string.Empty), GUI.skin.textField))
			{
				selected = item;
				value = (valueObject = item.GetValue(m)).ToString();
			}
			GUILayout.EndHorizontal();
		}
	}
}

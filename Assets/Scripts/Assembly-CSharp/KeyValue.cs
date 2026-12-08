using System;
using UnityEngine;

[Serializable]
public class KeyValue
{
	public string descr;

	public KeyCode main;

	public KeyCode[] keyCodeAlt;

	public void Load()
	{
		for (int i = 0; i < keyCodeAlt.Length; i++)
		{
			keyCodeAlt[i] = (KeyCode)PlayerPrefs.GetInt(string.Concat(main, string.Empty, i), (int)keyCodeAlt[i]);
		}
	}

	public void Save()
	{
		for (int i = 0; i < keyCodeAlt.Length; i++)
		{
			PlayerPrefs.SetInt(string.Concat(main, string.Empty, i), (int)keyCodeAlt[i]);
		}
	}
}

using System.Diagnostics;
using UnityEngine;

public static class MyDebug
{
	[Conditional("UNITY_EDITOR")]
	public static void LogWarning(string s)
	{
		UnityEngine.Debug.LogWarning(s);
	}

	[Conditional("UNITY_EDITOR")]
	public static void LogError(string s)
	{
		UnityEngine.Debug.LogError(s);
	}

	[Conditional("UNITY_EDITOR")]
	public static void Log(string s)
	{
		UnityEngine.Debug.Log(s);
	}
}

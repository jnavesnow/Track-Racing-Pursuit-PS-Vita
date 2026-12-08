using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class ext
{
	public static string[] SplitString(this string text)
	{
		return text.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
	}

	public static T Random<T>(this IList<T> ts)
	{
		if (ts.Count == 0)
		{
			return default(T);
		}
		return ts[UnityEngine.Random.Range(0, ts.Count)];
	}

	public static T2 TryGet<T, T2>(this Dictionary<T, T2> dict, T key, T2 def)
	{
		T2 value;
		if (dict.TryGetValue(key, out value))
		{
			return value;
		}
		return dict[key] = def;
	}

	public static T2 TryGet<T, T2>(this Dictionary<T, T2> dict, T key)
	{
		T2 value;
		if (dict.TryGetValue(key, out value))
		{
			return value;
		}
		return default(T2);
	}

	public static void SetDirty(this MonoBehaviour g)
	{
	}

	public static Vector3 ClampAngle(Vector3 angle)
	{
		return new Vector3(ClampAngle(angle.x), ClampAngle(angle.y), ClampAngle(angle.z));
	}

	public static float ClampAngle(float angle)
	{
		if (angle > 180f)
		{
			angle -= 360f;
		}
		return angle;
	}

	public static void Block(string s = "")
	{
		foreach (GameObject item in from a in UnityEngine.Object.FindObjectsOfType<GameObject>()
			where a.transform.root == a.transform
			select a)
		{
			UnityEngine.Object.Destroy(item);
		}
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<Camera>();
		web.corObj = gameObject.AddComponent<MonoBehaviour>();
		if (!SecureInt.detected)
		{
			web.LogEvent("Site Blocked" + s + Loader.GetHostName());
		}
	}

	public static void ExternalEval(string p)
	{
		Application.ExternalEval(p);
	}
}


using System;
using UnityEngine;

public class ResEditor : bs
{
	public GameObject bag;

	public UnityEngine.Object assetFolder;

	public UnityEngine.Object[] scenesToBuild;

	public GameObject[] components;

	private MonoBehaviour o;

	private Vector2 scroll;

	internal bool audioOnly;

	public bool autorun;

	private static bool Clip(object value)
	{
		try
		{
			if (((AudioSource)value).clip == null)
			{
				throw new Exception();
			}
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}
}

using System;
using System.Diagnostics;
using Photon;
using UnityEngine;

public class AssetDictTest : Photon.MonoBehaviour
{
	public TextAsset AssetDictionary;

	public void Start()
	{
	}

	public void Update()
	{
		if (VitaInput.GetKeyDown(KeyCode.A))
		{
			Test();
		}
	}

	private void Test()
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		UnityEngine.MonoBehaviour.print(AssetDictionary.text.Split(new string[2] { "; \r\n", ";\r\n" }, StringSplitOptions.RemoveEmptyEntries).Length);
		UnityEngine.MonoBehaviour.print(stopwatch.Elapsed.TotalMilliseconds);
	}
}

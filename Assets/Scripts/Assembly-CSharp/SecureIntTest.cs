using System;
using UnityEngine;

public class SecureIntTest : MonoBehaviour
{
	public void Awake()
	{
		SecureInt.started = true;
	}

	public void Start()
	{
	}

	public void Update()
	{
		MonoBehaviour.print(Math.Sqrt(-0.10000000149011612));
	}
}

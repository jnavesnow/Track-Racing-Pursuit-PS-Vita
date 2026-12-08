using System;
using UnityEngine;

[Serializable]
public class Scale : MonoBehaviour
{
	public float scale;

	[HideInInspector]
	[SerializeField]
	private float[] minsize;

	[SerializeField]
	[HideInInspector]
	private float[] maxsize;

	[SerializeField]
	[HideInInspector]
	private Vector3[] worldvelocity;

	[HideInInspector]
	[SerializeField]
	private Vector3[] localvelocity;

	[SerializeField]
	[HideInInspector]
	private Vector3[] rndvelocity;

	[SerializeField]
	[HideInInspector]
	private Vector3[] scaleBackUp;

	[HideInInspector]
	[SerializeField]
	private bool firstUpdate;

	public Scale()
	{
		scale = 1f;
		firstUpdate = true;
	}

	public virtual void UpdateScale()
	{
		firstUpdate = false;
	}

	public virtual void Main()
	{
	}
}

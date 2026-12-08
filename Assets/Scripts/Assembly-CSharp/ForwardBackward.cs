using UnityEngine;

public class ForwardBackward : MonoBehaviour
{
	public static ForwardBackward instance;

	public float vertical;

	private void Start()
	{
		instance = this;
	}

	private void Update()
	{
	}

	public void SetFB(float val)
	{
		vertical = val;
	}
}

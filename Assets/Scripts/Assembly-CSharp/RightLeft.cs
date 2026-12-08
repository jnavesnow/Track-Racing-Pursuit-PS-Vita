using UnityEngine;

public class RightLeft : MonoBehaviour
{
	public static RightLeft instance;

	public float horizontal;

	private void Start()
	{
		instance = this;
	}

	private void Update()
	{
	}

	public void SetFB(float val)
	{
		horizontal = val;
	}
}

using UnityEngine;

public class BSPMarkSurfaces
{
	public int[] markSurfaces;

	public void PrintInfo()
	{
		Debug.Log("MarkSurfaces:\r\n");
		int[] array = markSurfaces;
		foreach (int num in array)
		{
			Debug.Log(num.ToString());
		}
	}
}

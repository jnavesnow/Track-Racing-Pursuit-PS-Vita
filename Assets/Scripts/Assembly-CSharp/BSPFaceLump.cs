using UnityEngine;

public class BSPFaceLump
{
	public BSPFace[] faces;

	public void PrintInfo()
	{
		Debug.Log("Faces:\r\n");
		BSPFace[] array = faces;
		for (int i = 0; i < array.Length; i++)
		{
			Debug.Log(array[i].ToString());
		}
	}
}

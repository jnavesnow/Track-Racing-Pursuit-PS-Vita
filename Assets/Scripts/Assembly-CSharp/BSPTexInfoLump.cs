using UnityEngine;

public class BSPTexInfoLump
{
	public BSPTexInfo[] texinfo;

	public void PrintInfo()
	{
		Debug.Log("TexInfos:\r\n");
		BSPTexInfo[] array = texinfo;
		for (int i = 0; i < array.Length; i++)
		{
			Debug.Log(array[i].ToString());
		}
	}
}

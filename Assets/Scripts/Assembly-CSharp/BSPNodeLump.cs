using UnityEngine;

public class BSPNodeLump
{
	public BSPNode[] nodes;

	public void PrintInfo()
	{
		BSPNode[] array = nodes;
		for (int i = 0; i < array.Length; i++)
		{
			Debug.Log(array[i].ToString());
		}
	}
}

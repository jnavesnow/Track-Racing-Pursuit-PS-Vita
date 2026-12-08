using UnityEngine;

public class BSPLeafLump
{
	public BSPLeaf[] leafs;

	public int numLeafs;

	public void GetLeafInfo(int leaf)
	{
		Debug.Log("Leaf " + leaf + " " + leafs[leaf].ToString());
	}

	public void PrintInfo()
	{
		Debug.Log("Leafs:\r\n");
		BSPLeaf[] array = leafs;
		for (int i = 0; i < array.Length; i++)
		{
			Debug.Log(array[i].ToString());
		}
	}
}

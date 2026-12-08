using UnityEngine;

public class BSPEdgeLump
{
	public BSPEdge[] edges;

	public int[] SURFEDGES;

	public void PrintInfo()
	{
		Debug.Log("Edges:\r\n");
		BSPEdge[] array = edges;
		for (int i = 0; i < array.Length; i++)
		{
			Debug.Log(array[i].ToString());
		}
		Debug.Log("Ledges:\r\n");
		int[] sURFEDGES = SURFEDGES;
		for (int i = 0; i < sURFEDGES.Length; i++)
		{
			Debug.Log(((short)sURFEDGES[i]).ToString());
		}
	}
}

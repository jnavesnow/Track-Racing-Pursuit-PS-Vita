using UnityEngine;

public class BSPModelLump
{
	public BSPModel[] models;

	public void PrintInfo()
	{
		Debug.Log("Models:\r\n");
		BSPModel[] array = models;
		foreach (BSPModel bSPModel in array)
		{
			Debug.Log("Model - Leafs: " + bSPModel.numLeafs + " Nodes: " + bSPModel.nodes[0] + ", " + bSPModel.nodes[1] + ", " + bSPModel.nodes[2] + ", " + bSPModel.nodes[3]);
		}
	}
}

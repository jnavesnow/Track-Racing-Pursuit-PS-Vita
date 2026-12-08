using UnityEngine;

public class BSPModel
{
	private Vector3 nMins;

	private Vector3 nMaxs;

	private Vector3 vOrigin;

	public int[] nodes;

	public int numLeafs;

	private int indexOfFirstFace;

	private int numberOfFaces;

	public int node => nodes[0];

	public BSPModel(Vector3 mins, Vector3 maxs, Vector3 origin, int[] nodes, int numLeafs, int firstFace, int numFaces)
	{
		nMins = mins;
		nMaxs = maxs;
		vOrigin = origin;
		this.nodes = nodes;
		this.numLeafs = numLeafs;
		indexOfFirstFace = firstFace;
		numberOfFaces = numFaces;
	}
}

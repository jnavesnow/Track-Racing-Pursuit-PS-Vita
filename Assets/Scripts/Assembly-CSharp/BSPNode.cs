using UnityEngine;

public class BSPNode
{
	public uint planeNum;

	public int[] children = new int[2];

	public Vector3 bbMin;

	public Vector3 bbMax;

	public ushort first_face;

	public ushort num_faces;

	public static int Size => 24;

	public BSPNode(uint planeNum, short child1, short child2, Point3s BBMin, Point3s BBMax, ushort FirstFace, ushort NumberFaces)
	{
		this.planeNum = planeNum;
		children[0] = child1;
		children[1] = child2;
		bbMin = new Vector3(-BBMin.x, BBMin.z, -BBMin.y);
		bbMax = new Vector3(-BBMax.x, BBMax.z, -BBMax.y);
		first_face = FirstFace;
		num_faces = NumberFaces;
	}

	public BSPNode()
	{
	}

	public BSPNode(Point3s BBMin)
	{
	}

	public override string ToString()
	{
		return "Node - Plane#: " + planeNum + " Children: " + children[0] + " / " + children[1] + "\r\n";
	}
}

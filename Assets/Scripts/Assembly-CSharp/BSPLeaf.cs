using System.Collections;
using UnityEngine;

public class BSPLeaf
{
	public int ContentsType;

	public int VisOffset;

	public Vector3 mins;

	public Vector3 maxs;

	public int FirstMarkSurface;

	public int NumMarkSurfaces;

	public byte[] AmbientLevels;

	public BitArray pvs;

	public BSPLeaf(int type, int vislist, Vector3 Mins, Vector3 Maxs, ushort lface_index, ushort num_lfaces, byte[] ambientLevels)
	{
		ContentsType = type;
		VisOffset = vislist;
		mins = Mins;
		maxs = Maxs;
		FirstMarkSurface = lface_index;
		NumMarkSurfaces = num_lfaces;
		AmbientLevels = ambientLevels;
	}

	private Vector3 SwizVert(Vector3 vert)
	{
		float x = 0f - vert.x;
		float z = vert.z;
		float z2 = 0f - vert.y;
		return new Vector3(x, z, z2);
	}

	public override string ToString()
	{
		return "Type: " + ContentsType + " Vislist: " + VisOffset + " Mins/Maxs: " + mins.ToString() + " / " + maxs.ToString();
	}
}

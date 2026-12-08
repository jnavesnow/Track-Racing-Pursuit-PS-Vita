using UnityEngine;

public class BSPVertexLump
{
	public Vector3[] verts;

	private int vert_count;

	public void PrintInfo()
	{
		Vector3[] array = verts;
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 vector = array[i];
			Debug.Log(vector.ToString());
		}
	}

	public Vector3 ConvertScaleVertex(Vector3 vert)
	{
		vert.Scale(new Vector3(0.03f, 0.03f, 0.03f));
		float x = 0f - vert.x;
		float z = vert.z;
		float z2 = 0f - vert.y;
		return new Vector3(x, z, z2);
	}
}

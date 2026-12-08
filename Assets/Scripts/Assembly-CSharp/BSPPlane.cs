using UnityEngine;

public class BSPPlane
{
	public Vector3 normal;

	public float distance;

	public int type;

	public Plane plane;

	public BSPPlane(Vector3 normal, float distance, int type)
	{
		this.normal = -normal;
		this.distance = distance;
		this.type = type;
		Swizzle();
		plane = new Plane(this.normal, this.distance);
	}

	public override string ToString()
	{
		return "Normal: " + plane.normal.ToString() + " D: " + plane.distance;
	}

	private void Swizzle()
	{
		float x = 0f - normal.x;
		float z = normal.z;
		float z2 = 0f - normal.y;
		normal = new Vector3(x, z, z2);
	}
}

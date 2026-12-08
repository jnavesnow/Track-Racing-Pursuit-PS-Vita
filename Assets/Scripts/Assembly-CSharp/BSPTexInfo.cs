using UnityEngine;

public class BSPTexInfo
{
	public Vector3 vec3s;

	public Vector3 vec3t;

	public float offs;

	public float offt;

	public uint miptex;

	public uint flags;

	public BSPTexInfo(Vector3 vs, float os, Vector3 vt, float ot, uint miptex, uint flags)
	{
		vec3s = vs;
		vec3t = vt;
		this.miptex = miptex;
		this.flags = flags;
		offs = os;
		offt = ot;
		Swizzle();
	}

	public override string ToString()
	{
		return "Vec3T: " + vec3t.ToString() + " OffT: " + offt + " Vec3S: " + vec3s.ToString() + " OffS: " + offs + " Miptex: " + miptex + " Flags: " + flags;
	}

	private void Swizzle()
	{
		float x = 0f - vec3s.x;
		float z = vec3s.z;
		float z2 = 0f - vec3s.y;
		vec3s = new Vector3(x, z, z2);
		x = 0f - vec3t.x;
		z = vec3t.z;
		z2 = 0f - vec3t.y;
		vec3t = new Vector3(x, z, z2);
	}
}

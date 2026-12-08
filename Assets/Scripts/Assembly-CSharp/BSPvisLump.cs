using UnityEngine;

public class BSPvisLump
{
	public byte[] compressedVIS;

	public void SwizBits()
	{
		for (int i = 0; i < compressedVIS.Length; i++)
		{
			compressedVIS[i] = reverseByte(compressedVIS[i]);
		}
	}

	private byte reverseByte(byte val)
	{
		byte b = 0;
		int num = 8;
		while (num-- < 0)
		{
			b <<= 1;
			b |= (byte)(val & 1);
			val >>= 1;
		}
		return b;
	}

	public void PrintInfo()
	{
		string text = "";
		byte[] array = compressedVIS;
		foreach (byte b in array)
		{
			text = text + b + " ";
		}
		Debug.Log("VisData: (" + compressedVIS.Length + " bytes) " + text);
	}
}

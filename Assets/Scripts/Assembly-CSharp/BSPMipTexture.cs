using UnityEngine;

public class BSPMipTexture
{
	public string name;

	public int width;

	public int height;

	public uint[] offset;

	public Texture2D texture;

	public BSPMipTexture(string Name, uint Width, uint Height, uint[] offset)
	{
		name = Name;
		width = (int)Width;
		height = (int)Height;
		this.offset = offset;
	}

	public int PixelCount()
	{
		return width * height;
	}
}

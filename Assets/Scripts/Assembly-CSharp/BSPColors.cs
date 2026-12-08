using System.IO;
using UnityEngine;

public class BSPColors
{
	public Color32[] colors = new Color32[256];

	private BinaryReader colorLump;

	public Texture2D debugTex;

	public BSPColors()
	{
		colorLump = new BinaryReader(File.Open("Assets/Resources/id1/palette.lmp", FileMode.Open));
		RipColors();
		colorLump.BaseStream.Dispose();
	}

	private void RipColors()
	{
		for (int i = 0; i < 256; i++)
		{
			colors[i] = new Color32(colorLump.ReadByte(), colorLump.ReadByte(), colorLump.ReadByte(), 0);
		}
	}

	private void DebugTex()
	{
		debugTex = new Texture2D(16, 16);
		debugTex.SetPixels32(colors);
		debugTex.Apply();
	}
}

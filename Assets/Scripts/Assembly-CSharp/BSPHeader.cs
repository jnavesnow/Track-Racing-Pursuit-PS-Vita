using System.IO;
using UnityEngine;

public class BSPHeader
{
	public class HeaderEntry
	{
		public int offset;

		public int length;

		public string lump_type;

		public HeaderEntry(int offset, int length, string lumpType)
		{
			this.offset = offset;
			this.length = length;
			lump_type = lumpType;
		}

		public HeaderEntry()
		{
		}

		public override string ToString()
		{
			return "Offset: " + offset + " Length: " + length + "\r\n";
		}
	}

	private string[] Lump_type = new string[16]
	{
		"LUMP_ENTITIES", "LUMP_PLANES", "LUMP_TEXTURES", "LUMP_VERTICES", "LUMP_VISIBILITY", "LUMP_NODES", "LUMP_TEXINFO", "LUMP_FACES", "LUMP_LIGHTING", "LUMP_CLIPNODES",
		"LUMP_LEAVES", "LUMP_MARKSURFACES", "LUMP_EDGES", "LUMP_SURFEDGES", "LUMP_MODELS", "HEADER_LUMPS"
	};

	public HeaderEntry[] directory = new HeaderEntry[16];

	public int version;

	public BSPHeader(BinaryReader map)
	{
		map.BaseStream.Position = 0L;
		version = map.ReadInt32();
		if (version != 30)
		{
			Debug.LogError("Bsp is wrong type");
		}
		for (int i = 0; i < 16; i++)
		{
			directory[i] = new HeaderEntry(map.ReadInt32(), map.ReadInt32(), Lump_type[i]);
		}
	}

	public void PrintInfo()
	{
		for (int i = 0; i < 15; i++)
		{
			Debug.Log("Lump " + i + " " + directory[i].ToString());
		}
	}
}

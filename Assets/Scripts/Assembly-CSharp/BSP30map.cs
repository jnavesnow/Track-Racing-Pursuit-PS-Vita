using System.Collections;
using System.Collections.Generic;
using System.IO;
using CustomExtensions;
using UnityEngine;

public class BSP30map
{
	private BspInfo bspInfo;

	private int NumTexLoadFromWad;

	private BinaryReader BSPfile;

	public BSPHeader header;

	public BSPColors palette;

	public BSPEntityLump entityLump;

	public BSPFaceLump facesLump;

	public BSPEdgeLump edgeLump;

	public byte[] lightlump;

	public BSPVertexLump vertLump;

	public BSPTexInfoLump texinfoLump;

	public BSPMipTexture[] miptexLump;

	public BSPMarkSurfaces markSurfacesLump;

	public BSPvisLump visLump;

	public BSPLeafLump leafLump;

	public BSPPlaneLump planeLump;

	public BSPNodeLump nodeLump;

	public BSPModelLump modelLump;

	private EntityParser myParser;

	public BSP30map(MemoryStream ms)
	{
		BSPfile = new BinaryReader(ms);
		header = new BSPHeader(BSPfile);
		bspInfo = new BspInfo();
		ReadEntities();
		ReadFaces();
		ReadEdges();
		ReadVerts();
		ReadTexinfo();
		ReadLightLump();
		ReadTextures();
		ReadMarkSurfaces();
		ReadLeafs();
		ReadPlanes();
		ReadNodes();
		ReadModels();
		ReadVisData();
		Debug.Log("data start ");
		Debug.Log("Entity char length " + entityLump.rawEntities.Length);
		Debug.Log("number of Faces " + bspInfo.mapNum_faces);
		Debug.Log("lightmap length " + bspInfo.mapNum_lighting);
		Debug.Log("number of verts " + bspInfo.mapNum_verts);
		Debug.Log("number of Faces " + bspInfo.mapNum_faces);
		Debug.Log("textures " + bspInfo.mapNum_textures);
		Debug.Log("marksurf " + markSurfacesLump.markSurfaces.Length);
		Debug.Log("VisData Length: " + bspInfo.mapNum_visability);
		Debug.Log("leaf limp  Length: " + leafLump.numLeafs);
		Debug.Log("plane Length: " + planeLump.planes.Length);
		Debug.Log("node lump Length: " + nodeLump.nodes.Length);
		Debug.Log("models " + modelLump.models.Length);
		Debug.Log("data end ");
		bspInfo.mapNum_clipnodes = header.directory[9].length / 8;
		ReadPVS();
		BSPfile.BaseStream.Dispose();
		if (NumTexLoadFromWad > 0)
		{
			Debug.Log("Reading in textures from wad");
			findNullTextures();
		}
	}

	private void ReadPVS()
	{
		for (int i = 1; i < leafLump.numLeafs; i++)
		{
			List<byte> list = new List<byte>();
			int num = leafLump.leafs[i].VisOffset;
			if (num == -1)
			{
				continue;
			}
			int num2 = 0;
			while (num2 < Mathf.FloorToInt((modelLump.models[0].numLeafs + 7) / 8))
			{
				if (num > visLump.compressedVIS.Length)
				{
					Debug.Log("somthing wrong here");
				}
				if (visLump.compressedVIS[num] != 0)
				{
					list.Add(visLump.compressedVIS[num++]);
					num2++;
					continue;
				}
				int num3 = visLump.compressedVIS[num + 1];
				num += 2;
				while (num3 != 0)
				{
					list.Add(0);
					num2++;
					num3--;
				}
			}
			leafLump.leafs[i].pvs = new BitArray(list.ToArray());
		}
	}

	private void ReadNodes()
	{
		nodeLump = new BSPNodeLump();
		BSPfile.BaseStream.Position = header.directory[5].offset;
		int num = header.directory[5].length / BSPNode.Size;
		bspInfo.mapNum_nodes = num;
		nodeLump.nodes = new BSPNode[num];
		for (int i = 0; i < num; i++)
		{
			nodeLump.nodes[i] = new BSPNode(BSPfile.ReadUInt32(), BSPfile.ReadInt16(), BSPfile.ReadInt16(), BSPfile.ReadPoint3s(), BSPfile.ReadPoint3s(), BSPfile.ReadUInt16(), BSPfile.ReadUInt16());
		}
	}

	public void findNullTextures()
	{
		TexInfoClass[] array = new TexInfoClass[NumTexLoadFromWad];
		int num = 0;
		for (int i = 0; i < miptexLump.Length; i++)
		{
			if (miptexLump[i].texture == null)
			{
				array[num] = new TexInfoClass(miptexLump[i].name, i);
				num++;
			}
		}
		myParser = new EntityParser(entityLump.rawEntities);
		Dictionary<string, string> dictionary = myParser.ReadEntity();
		if (dictionary.ContainsKey("wad"))
		{
			string[] array2 = dictionary["wad"].Split(';');
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = array2[j].Substring(array2[j].LastIndexOf("\\") + 1);
				if (array2[j].Length > 3)
				{
					Debug.Log(array2[j].ToString());
					LoadTextureFromWad(array2[j], array);
				}
			}
		}
		else
		{
			Debug.Log("no textures to load from wad, or no wad key found in bsp");
		}
	}

	private void ReadPlanes()
	{
		planeLump = new BSPPlaneLump();
		BSPfile.BaseStream.Position = header.directory[1].offset;
		int num = header.directory[1].length / 20;
		bspInfo.mapNum_planes = num;
		planeLump.planes = new BSPPlane[num];
		for (int i = 0; i < num; i++)
		{
			planeLump.planes[i] = new BSPPlane(BSPfile.ReadVector3(), BSPfile.ReadSingle(), BSPfile.ReadInt32());
		}
	}

	private void ReadVerts()
	{
		vertLump = new BSPVertexLump();
		BSPfile.BaseStream.Position = header.directory[3].offset;
		int num = header.directory[3].length / 12;
		bspInfo.mapNum_verts = num;
		vertLump.verts = new Vector3[num];
		for (int i = 0; i < num; i++)
		{
			vertLump.verts[i] = BSPfile.ReadVector3();
		}
	}

	private void ReadEntities()
	{
		BSPfile.BaseStream.Position = header.directory[0].offset;
		entityLump = new BSPEntityLump(BSPfile.ReadChars(header.directory[0].length));
	}

	private void ReadEdges()
	{
		edgeLump = new BSPEdgeLump();
		BSPfile.BaseStream.Position = header.directory[12].offset;
		int num = header.directory[12].length / 4;
		bspInfo.mapNum_edges = num;
		edgeLump.edges = new BSPEdge[num];
		for (int i = 0; i < num; i++)
		{
			edgeLump.edges[i] = new BSPEdge(BSPfile.ReadUInt16(), BSPfile.ReadUInt16());
		}
		int num2 = header.directory[13].length / 4;
		BSPfile.BaseStream.Position = header.directory[13].offset;
		bspInfo.mapNum_surfedges = num2;
		edgeLump.SURFEDGES = new int[num2];
		for (int j = 0; j < num2; j++)
		{
			edgeLump.SURFEDGES[j] = BSPfile.ReadInt32();
		}
	}

	private void ReadFaces()
	{
		facesLump = new BSPFaceLump();
		BSPfile.BaseStream.Position = header.directory[7].offset;
		int num = header.directory[7].length / 20;
		bspInfo.mapNum_faces = num;
		facesLump.faces = new BSPFace[num];
		for (int i = 0; i < num; i++)
		{
			facesLump.faces[i] = new BSPFace(BSPfile.ReadUInt16(), BSPfile.ReadUInt16(), BSPfile.ReadUInt32(), BSPfile.ReadUInt16(), BSPfile.ReadUInt16(), BSPfile.ReadBytes(4), BSPfile.ReadUInt32(), header.directory[8].length);
		}
		Debug.Log("faces read");
	}

	private void ReadTexinfo()
	{
		texinfoLump = new BSPTexInfoLump();
		BSPfile.BaseStream.Position = header.directory[6].offset;
		int num = header.directory[6].length / 40;
		texinfoLump.texinfo = new BSPTexInfo[num];
		for (int i = 0; i < num; i++)
		{
			texinfoLump.texinfo[i] = new BSPTexInfo(BSPfile.ReadVector3(), BSPfile.ReadSingle(), BSPfile.ReadVector3(), BSPfile.ReadSingle(), BSPfile.ReadUInt32(), BSPfile.ReadUInt32());
		}
	}

	private void LoadTextureFromWad(string WadFileName, TexInfoClass[] TexturesToLoad)
	{
		if (File.Exists("Wad/" + WadFileName))
		{
			BinaryReader binaryReader = new BinaryReader(File.Open("Wad/" + WadFileName, FileMode.Open));
			string text = new string(binaryReader.ReadChars(4));
			if (text != "WAD3" && text != "WAD2")
			{
				Debug.LogError("Wad file wrong type");
				return;
			}
			uint num = binaryReader.ReadUInt32();
			binaryReader.BaseStream.Position = binaryReader.ReadUInt32();
			TexInfoClass[] array = new TexInfoClass[num];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new TexInfoClass();
				array[i].IndexOfMipTex = (int)binaryReader.ReadUInt32();
				binaryReader.BaseStream.Position += 12L;
				array[i].TextureName = binaryReader.LoadCleanString(16);
			}
			for (int j = 0; j < TexturesToLoad.Length; j++)
			{
				for (int k = 0; k < array.Length; k++)
				{
					if (TexturesToLoad[j].TextureName == array[k].TextureName)
					{
						miptexLump[TexturesToLoad[j].IndexOfMipTex] = ReadInTexture(array[k].IndexOfMipTex, binaryReader, WadFileName);
						if (miptexLump[TexturesToLoad[j].IndexOfMipTex].texture != null)
						{
							TexturesToLoad[j].TextureName = null;
						}
						break;
					}
				}
			}
			binaryReader.Close();
		}
		else
		{
			Debug.LogError("Error wad file " + WadFileName.ToString() + " not found");
		}
	}

	public BSPMipTexture ReadInTexture(long Texoffset, BinaryReader stream, string wadname)
	{
		stream.BaseStream.Position = Texoffset;
		BSPMipTexture bSPMipTexture = new BSPMipTexture(stream.LoadCleanString(16), stream.ReadUInt32(), stream.ReadUInt32(), stream.ReadUInt32Array(4));
		if (bSPMipTexture.offset[0] == 0)
		{
			Debug.Log("Error Error");
			bSPMipTexture.texture = null;
			return bSPMipTexture;
		}
		bSPMipTexture.texture = new Texture2D(bSPMipTexture.width, bSPMipTexture.height);
		stream.BaseStream.Position = bSPMipTexture.width * bSPMipTexture.height / 64 + bSPMipTexture.offset[3] + Texoffset + 2;
		byte[] colourArray = stream.ReadBytes(768);
		stream.BaseStream.Position = Texoffset + bSPMipTexture.offset[0];
		int count = bSPMipTexture.height * bSPMipTexture.width;
		byte[] pixelArray = stream.ReadBytes(count);
		bSPMipTexture.texture = MakeTexture2D(bSPMipTexture.height, bSPMipTexture.width, colourArray, pixelArray);
		return bSPMipTexture;
	}

	private Texture2D MakeTexture2D(int height, int width, byte[] colourArray, byte[] pixelArray)
	{
		if (width * height != pixelArray.Length || colourArray.Length != 768)
		{
			Debug.LogError("(Method MakeTexture2D) something wrong with array sizes");
			return null;
		}
		Color[] array = new Color[256];
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new Color32(colourArray[num], colourArray[num + 1], colourArray[num + 2], byte.MaxValue);
			num += 3;
		}
		int num2 = height * width;
		Color[] array2 = new Color[num2];
		for (int j = 0; j < num2; j++)
		{
			array2[j] = default(Color);
			int num3 = pixelArray[j];
			if (num3 < 0 || num3 > 255)
			{
				Debug.LogError("something wrong here chap!!!");
			}
			array2[j] = array[num3];
		}
		Texture2D texture2D = new Texture2D(width, height);
		texture2D.SetPixels(array2);
		texture2D.filterMode = FilterMode.Point;
		texture2D.Apply();
		return texture2D;
	}

	private void ReadTextures()
	{
		BSPfile.BaseStream.Position = header.directory[2].offset;
		int num = (int)BSPfile.ReadUInt32();
		miptexLump = new BSPMipTexture[num];
		int[] array = new int[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = header.directory[2].offset + BSPfile.ReadInt32();
		}
		for (int j = 0; j < num; j++)
		{
			int num2 = array[j];
			BSPfile.BaseStream.Position = num2;
			miptexLump[j] = new BSPMipTexture(BSPfile.LoadCleanString(16), BSPfile.ReadUInt32(), BSPfile.ReadUInt32(), BSPfile.ReadUInt32Array(4));
			if (miptexLump[j].offset[0] == 0)
			{
				NumTexLoadFromWad++;
				miptexLump[j].texture = null;
				continue;
			}
			Debug.Log("starting to read in texture " + miptexLump[j].name.ToString());
			miptexLump[j].texture = new Texture2D(miptexLump[j].width, miptexLump[j].height);
			Debug.Log((miptexLump[j].width * miptexLump[j].height / 64).ToString() + (miptexLump[j].offset[3] + num2 + 2));
			BSPfile.BaseStream.Position = miptexLump[j].width * miptexLump[j].height / 64 + miptexLump[j].offset[3] + num2 + 2;
			Color[] array2 = new Color[256];
			for (int k = 0; k < 256; k++)
			{
				array2[k] = new Color32(BSPfile.ReadByte(), BSPfile.ReadByte(), BSPfile.ReadByte(), 0);
			}
			BSPfile.BaseStream.Position = num2 + miptexLump[j].offset[0];
			int num3 = miptexLump[j].height * miptexLump[j].width;
			Color[] array3 = new Color[num3];
			for (int l = 0; l < num3; l++)
			{
				array3[l] = default(Color);
				int num4 = BSPfile.ReadByte();
				if (num4 < 0 || num4 > 255)
				{
					Debug.LogError("something wrong here chap!!!");
				}
				array3[l] = array2[num4];
			}
			miptexLump[j].texture.SetPixels(array3);
			miptexLump[j].texture.filterMode = FilterMode.Bilinear;
			miptexLump[j].texture.Apply();
		}
		Debug.Log("finished reading textures");
	}

	private void ReadMarkSurfaces()
	{
		markSurfacesLump = new BSPMarkSurfaces();
		int num = header.directory[11].length / 2;
		bspInfo.mapNum_marksurfaces = num;
		markSurfacesLump.markSurfaces = new int[num];
		BSPfile.BaseStream.Position = header.directory[11].offset;
		for (int i = 0; i < num; i++)
		{
			markSurfacesLump.markSurfaces[i] = BSPfile.ReadUInt16();
		}
	}

	private void ReadVisData()
	{
		bspInfo.mapNum_visability = header.directory[4].length;
		visLump = new BSPvisLump();
		BSPfile.BaseStream.Position = header.directory[4].offset;
		visLump.compressedVIS = BSPfile.ReadBytes(header.directory[4].length);
	}

	private void ReadModels()
	{
		modelLump = new BSPModelLump();
		BSPfile.BaseStream.Position = header.directory[14].offset;
		int num = header.directory[14].length / 64;
		bspInfo.mapNum_models = num;
		modelLump.models = new BSPModel[num];
		for (int i = 0; i < num; i++)
		{
			modelLump.models[i] = new BSPModel(BSPfile.ReadVector3(), BSPfile.ReadVector3(), BSPfile.ReadVector3(), BSPfile.ReadInt32Array(4), BSPfile.ReadInt32(), BSPfile.ReadInt32(), BSPfile.ReadInt32());
		}
	}

	private void ReadLeafs()
	{
		leafLump = new BSPLeafLump();
		int num = header.directory[10].length / 28;
		bspInfo.mapNum_leafs = num;
		leafLump.leafs = new BSPLeaf[num];
		leafLump.numLeafs = num;
		BSPfile.BaseStream.Position = header.directory[10].offset;
		for (int i = 0; i < num; i++)
		{
			leafLump.leafs[i] = new BSPLeaf(BSPfile.ReadInt32(), BSPfile.ReadInt32(), BSPfile.ReadBBoxshort(), BSPfile.ReadBBoxshort(), BSPfile.ReadUInt16(), BSPfile.ReadUInt16(), BSPfile.ReadBytes(4));
		}
	}

	private void ReadLightLump()
	{
		bspInfo.mapNum_lighting = header.directory[8].length;
		BSPfile.BaseStream.Position = header.directory[8].offset;
		if (header.directory[8].length != 0)
		{
			lightlump = BSPfile.ReadBytes(header.directory[8].length);
		}
	}
}

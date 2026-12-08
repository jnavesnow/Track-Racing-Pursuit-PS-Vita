using System.IO;
using UnityEngine;

public class GenerateMapVis : MonoBehaviour
{
	public Texture2D missingtexture;

	public string mapName;

	public int currentLeaf;

	public int model1tLeaf;

	public bool renderlights = true;

	private BSP30map map;

	private int faceCount;

	private GameObject[][] leafRoots;

	private bool lockpvs;

	private int lastpvs;

	public bool RenderAllFaces;

	public void Load(MemoryStream ms)
	{
		map = new BSP30map(ms);
		if (map == null)
		{
			Debug.LogError("Problem Loading map!!!");
		}
		GenerateVisArrays();
		GenerateVisObjects();
		Renderer[] array = Object.FindObjectsOfType<Renderer>();
		foreach (Renderer renderer in array)
		{
			if ((bool)renderer.sharedMaterial.mainTexture && renderer.sharedMaterial.mainTexture.name != "sky")
			{
				renderer.gameObject.AddComponent<MeshCollider>();
			}
			else
			{
				Object.Destroy(renderer);
			}
		}
	}

	private void Update2()
	{
		if (!lockpvs)
		{
			int num = WalkBSP();
			if (num != lastpvs)
			{
				currentLeaf = num;
			}
			RenderPVS(num);
			lastpvs = num;
		}
		if (RenderAllFaces)
		{
			RenderPVS(0);
		}
		if (VitaInput.GetKeyDown(KeyCode.Z))
		{
			lockpvs = !lockpvs;
			Debug.Log("PVS lock: " + lockpvs);
		}
	}

	private void RenderPVS(int leaf)
	{
		for (int i = 0; i < leafRoots.Length; i++)
		{
			GameObject[] array = leafRoots[i];
			for (int j = 0; j < array.Length; j++)
			{
				array[j].GetComponent<Renderer>().enabled = false;
			}
		}
		if (leaf == 0)
		{
			for (int k = 0; k < leafRoots.Length; k++)
			{
				GameObject[] array = leafRoots[k];
				foreach (GameObject gameObject in array)
				{
					gameObject.GetComponent<Renderer>().enabled = true;
					if (gameObject.GetComponent<Renderer>().material.mainTexture.name == "sky")
					{
						gameObject.GetComponent<Renderer>().enabled = false;
					}
				}
			}
			return;
		}
		for (int l = 0; l < map.leafLump.leafs[leaf].pvs.Length; l++)
		{
			if (!map.leafLump.leafs[leaf].pvs[l])
			{
				continue;
			}
			GameObject[] array = leafRoots[l + 1];
			foreach (GameObject gameObject2 in array)
			{
				gameObject2.GetComponent<Renderer>().enabled = true;
				if (gameObject2.GetComponent<Renderer>().material.mainTexture.name == "sky")
				{
					gameObject2.GetComponent<Renderer>().enabled = false;
				}
			}
		}
	}

	private int BSPlookup(int node)
	{
		if (!map.planeLump.planes[map.nodeLump.nodes[node].planeNum].plane.GetSide(base.transform.position))
		{
			return map.nodeLump.nodes[node].children[0];
		}
		return map.nodeLump.nodes[node].children[1];
	}

	private int WalkBSP(int headnode = 0)
	{
		int num;
		for (num = BSPlookup(headnode); num >= 0; num = BSPlookup(num))
		{
		}
		return -(num + 1);
	}

	private void GenerateVisArrays()
	{
		leafRoots = new GameObject[map.leafLump.numLeafs][];
		for (int i = 0; i < map.leafLump.numLeafs; i++)
		{
			leafRoots[i] = new GameObject[map.leafLump.leafs[i].NumMarkSurfaces];
		}
	}

	private void GenerateVisObjects()
	{
		for (int i = 0; i < map.leafLump.numLeafs; i++)
		{
			for (int j = 0; j < map.leafLump.leafs[i].NumMarkSurfaces; j++)
			{
				leafRoots[i][j] = GenerateFaceObject(map.facesLump.faces[map.markSurfacesLump.markSurfaces[map.leafLump.leafs[i].FirstMarkSurface + j]]);
				faceCount++;
			}
		}
	}

	private GameObject GenerateFaceObject(BSPFace face)
	{
		GameObject gameObject = new GameObject("BSPface " + faceCount);
		gameObject.transform.parent = base.gameObject.transform;
		Mesh mesh = new Mesh();
		mesh.name = "BSPmesh";
		Vector3[] array = new Vector3[face.numberEdges];
		int num = (int)face.firstEdgeIndex;
		for (int i = 0; i < face.numberEdges; i++)
		{
			if (map.edgeLump.SURFEDGES[face.firstEdgeIndex + i] < 0)
			{
				array[i] = map.vertLump.ConvertScaleVertex(map.vertLump.verts[map.edgeLump.edges[Mathf.Abs(map.edgeLump.SURFEDGES[num])].vert1]);
			}
			else
			{
				array[i] = map.vertLump.ConvertScaleVertex(map.vertLump.verts[map.edgeLump.edges[map.edgeLump.SURFEDGES[num]].vert2]);
			}
			num++;
		}
		int[] array2 = new int[(face.numberEdges - 2) * 3];
		int num2 = 1;
		for (int j = 1; j < array.Length - 1; j++)
		{
			array2[num2 - 1] = 0;
			array2[num2] = j;
			array2[num2 + 1] = j + 1;
			num2 += 3;
		}
		float num3 = map.miptexLump[map.texinfoLump.texinfo[face.texinfo_id].miptex].width;
		float num4 = map.miptexLump[map.texinfoLump.texinfo[face.texinfo_id].miptex].height;
		Vector2[] array3 = new Vector2[face.numberEdges];
		for (int k = 0; k < face.numberEdges; k++)
		{
			array3[k] = new Vector2((Vector3.Dot(array[k], map.texinfoLump.texinfo[face.texinfo_id].vec3s) + map.texinfoLump.texinfo[face.texinfo_id].offs) / num3, (Vector3.Dot(array[k], map.texinfoLump.texinfo[face.texinfo_id].vec3t) + map.texinfoLump.texinfo[face.texinfo_id].offt) / num4);
		}
		mesh.vertices = array;
		mesh.triangles = array2;
		mesh.uv = array3;
		mesh.RecalculateNormals();
		gameObject.AddComponent<MeshFilter>();
		gameObject.GetComponent<MeshFilter>().mesh = mesh;
		gameObject.AddComponent<MeshRenderer>();
		if (face.texinfo_id >= 0 && renderlights && face.lightmapOffset < map.lightlump.Length)
		{
			Material material = new Material(Shader.Find("Legacy Shaders/Lightmapped/Diffuse"));
			Vertex[] array4 = new Vertex[array.Length];
			float num5 = 100000f;
			float num6 = -10000f;
			float num7 = 100000f;
			float num8 = -10000f;
			float num9 = map.miptexLump[map.texinfoLump.texinfo[face.texinfo_id].miptex].height;
			float num10 = map.miptexLump[map.texinfoLump.texinfo[face.texinfo_id].miptex].width;
			for (int l = 0; l < array.Length; l++)
			{
				Vertex vertex = new Vertex(array[l]);
				vertex.u = array[l].x * map.texinfoLump.texinfo[face.texinfo_id].vec3s.x + array[l].y * map.texinfoLump.texinfo[face.texinfo_id].vec3s.y + array[l].z * map.texinfoLump.texinfo[face.texinfo_id].vec3s.z + map.texinfoLump.texinfo[face.texinfo_id].offs;
				vertex.v = array[l].x * map.texinfoLump.texinfo[face.texinfo_id].vec3t.x + array[l].y * map.texinfoLump.texinfo[face.texinfo_id].vec3t.y + array[l].z * map.texinfoLump.texinfo[face.texinfo_id].vec3t.z + map.texinfoLump.texinfo[face.texinfo_id].offt;
				vertex.u /= num10;
				vertex.v /= num9;
				vertex.lu = vertex.u;
				vertex.lv = vertex.v;
				num5 = ((vertex.u < num5) ? vertex.u : num5);
				num6 = ((vertex.u > num6) ? vertex.u : num6);
				num7 = ((vertex.v < num7) ? vertex.v : num7);
				num8 = ((vertex.v > num8) ? vertex.v : num8);
				array4[l] = vertex;
			}
			int num11 = (int)(Mathf.Ceil(num6 * num10 / 16f) - Mathf.Floor(num5 * num10 / 16f) + 1f);
			int num12 = (int)(Mathf.Ceil(num8 * num9 / 16f) - Mathf.Floor(num7 * num9 / 16f) + 1f);
			float num13 = 1E-06f;
			float num14 = num6 - num5;
			num14 = ((!(num14 > num13)) ? 1f : (1f / num14));
			float num15 = num8 - num7;
			num15 = ((!(num15 > num13)) ? 1f : (1f / num15));
			for (int m = 0; m < array4.Length; m++)
			{
				array4[m].lu = (array4[m].lu - num5) * num14;
				array4[m].lv = (array4[m].lv - num7) * num15;
			}
			Texture2D texture2D = new Texture2D(num11, num12);
			Color[] array5 = new Color[num11 * num12];
			int num16 = (int)face.lightmapOffset;
			for (int n = 0; n < num11 * num12; n++)
			{
				if (num16 + 3 > map.lightlump.Length)
				{
					break;
				}
				array5[n] = new Color32(map.lightlump[num16], map.lightlump[num16 + 1], map.lightlump[num16 + 2], 100);
				num16 += 3;
			}
			texture2D.SetPixels(array5);
			texture2D.wrapMode = TextureWrapMode.Clamp;
			texture2D.Apply();
			Texture2D value = texture2D;
			Vector2[] array6 = new Vector2[array4.Length];
			for (int num17 = 0; num17 < array4.Length; num17++)
			{
				array6[num17] = new Vector2(array4[num17].lu, array4[num17].lv);
			}
			mesh.uv = array6;
			if (map.miptexLump[map.texinfoLump.texinfo[face.texinfo_id].miptex].texture == null)
			{
				material.mainTexture = missingtexture;
			}
			else
			{
				material.mainTexture = map.miptexLump[map.texinfoLump.texinfo[face.texinfo_id].miptex].texture;
				material.mainTexture.name = map.miptexLump[map.texinfoLump.texinfo[face.texinfo_id].miptex].name;
			}
			material.SetTexture("_LightMap", value);
			material.mainTexture.filterMode = FilterMode.Bilinear;
			gameObject.GetComponent<Renderer>().material = material;
		}
		else if (map.miptexLump[map.texinfoLump.texinfo[face.texinfo_id].miptex].texture == null)
		{
			gameObject.GetComponent<Renderer>().material.mainTexture = missingtexture;
			Debug.LogError(map.miptexLump[map.texinfoLump.texinfo[face.texinfo_id].miptex].name.ToString() + "not loaded");
		}
		else
		{
			gameObject.GetComponent<Renderer>().material.mainTexture = map.miptexLump[map.texinfoLump.texinfo[face.texinfo_id].miptex].texture;
			gameObject.GetComponent<Renderer>().material.mainTexture.name = map.miptexLump[map.texinfoLump.texinfo[face.texinfo_id].miptex].name;
		}
		gameObject.isStatic = true;
		gameObject.layer = LayerMask.NameToLayer("level");
		return gameObject;
	}
}

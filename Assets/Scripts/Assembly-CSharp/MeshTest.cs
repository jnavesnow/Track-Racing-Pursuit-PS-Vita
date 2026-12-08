using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;

public class MeshTest : bs
{
	public new class Tr
	{
		public int[] ind;

		public int[] pointers;

		public int group;

		public bool went;
	}

	public MeshFilter mf;

	public List<Renderer> meshList;

	private Dictionary<int, List<Tr>> lab;

	internal Vector3[] vertices;

	internal Vector3[] oldVertices;

	internal Vector3[] normals;

	internal Vector2[] uvs;

	internal Vector4[] tangents;

	private List<Tr> flat = new List<Tr>();

	internal List<Element> elements = new List<Element>();

	private Color32[] color32s;

	private Vector3 lossyScale;

	private bool changed;

	public IEnumerator Start()
	{
		Start2();
		yield return null;
		yield return null;
		if (mf != null && bs.res != null)
		{
			ResetColor();
		}
	}

	public void Reset(bool local)
	{
		if (!changed)
		{
			return;
		}
		changed = false;
		if (oldVertices != null)
		{
			Vector3[] array = (Vector3[])oldVertices.Clone();
			mf.mesh.vertices = array;
			vertices = array;
			foreach (Element element in elements)
			{
				element.detached = false;
			}
		}
		ResetColor();
	}

	public void Damage(Vector3 nwPoint)
	{
		changed = true;
		nwPoint = mf.transform.InverseTransformPoint(nwPoint);
		if (color32s == null)
		{
			color32s = mf.mesh.colors32;
		}
		for (int i = 0; i < 3; i++)
		{
			Vector3 vector = nwPoint + Random.insideUnitSphere;
			Vector3 onUnitSphere = Random.onUnitSphere;
			float num = 99999f;
			Vector3 vector2 = nwPoint;
			for (int j = 0; j < vertices.Length; j++)
			{
				if ((vertices[j] - vector).magnitude < num)
				{
					nwPoint = vertices[j];
					num = (vertices[j] - vector).magnitude;
				}
				float num2 = 0.7f - (vertices[j] - vector2).magnitude * lossyScale.x;
				if (num2 > 0f && oldVertices[j] == vertices[j])
				{
					vertices[j] += Mathf.Sqrt(num2) * onUnitSphere * 0.2f / lossyScale.x;
				}
				if (num2 > 0f && j < color32s.Length)
				{
					byte b = (byte)Mathf.Max((float)(int)color32s[j].r - 10000f * num2, 0f);
					color32s[j] = new Color32(b, b, b, b);
				}
			}
		}
		mf.mesh.colors32 = color32s;
		mf.mesh.vertices = vertices;
	}

	public void Hit(Vector3 point, [Optional] Vector3 vel, float cnt = 10f, int max = 20)
	{
		if (cnt < 0f)
		{
			return;
		}
		changed = true;
		Vector3 po = mf.transform.InverseTransformPoint(point);
		foreach (Element item in elements.OrderBy((Element a) => (a.b.center - po).magnitude).Take(max))
		{
			if (item.detached || item.list.Count <= 10)
			{
				continue;
			}
			item.GenerateVertex();
			Mesh mesh = new Mesh();
			mesh.vertices = item.vertex.ToArray();
			mesh.triangles = item.nwlist.ToArray();
			mesh.uv = item.uvs.ToArray();
			mesh.tangents = item.tangents.ToArray();
			mesh.normals = item.normals.ToArray();
			mesh.RecalculateBounds();
			float num = mesh.bounds.size.magnitude * lossyScale.x;
			cnt -= num;
			if (cnt < 0f)
			{
				break;
			}
			GameObject obj = new GameObject();
			obj.transform.position = mf.transform.position;
			obj.transform.rotation = mf.transform.rotation;
			obj.AddComponent<MeshRenderer>().sharedMaterial = mf.GetComponent<Renderer>().sharedMaterials[item.materialGroup % mf.GetComponent<Renderer>().sharedMaterials.Length];
			obj.AddComponent<MeshFilter>().mesh = mesh;
			obj.transform.localScale = lossyScale;
			BoxCollider boxCollider = obj.AddComponent<BoxCollider>();
			obj.GetComponent<Collider>().material = new PhysicMaterial();
			obj.gameObject.layer = Layer.particles;
			GameObject gameObject = new GameObject("oskolok");
			gameObject.AddComponent<Oskolok2>();
			Transform transform = gameObject.transform;
			transform.position = boxCollider.bounds.center;
			obj.transform.parent = transform;
			gameObject.AddComponent<Rigidbody>();
			SetRandomVel(point, vel, gameObject);
			if (num < 1f && bs._AutoQuality.destrQuality >= 2)
			{
				for (int num2 = 0; num2 < ((!(num < 0.3f)) ? 1 : 2); num2++)
				{
					SetRandomVel(point, vel, Object.Instantiate(gameObject, transform.position, transform.rotation));
				}
			}
			foreach (int item2 in item.list)
			{
				vertices[item2] = Vector3.zero;
			}
			item.detached = true;
		}
		mf.mesh.vertices = vertices;
	}

	private void SetRandomVel(Vector3 point, Vector3 vel, GameObject g2)
	{
		Rigidbody component = g2.GetComponent<Rigidbody>();
		component.velocity = (bs.ZeroY(point - base.pos).normalized + Vector3.up + Random.insideUnitSphere) * 5f + vel;
		component.angularVelocity = Random.insideUnitSphere * 3f;
	}

	private void ResetColor()
	{
		color32s = new Color32[mf.mesh.colors32.Length];
		for (int i = 0; i < color32s.Length; i++)
		{
			color32s[i] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}
		mf.mesh.colors32 = color32s;
	}

	public void Start2()
	{
		if (mf == null)
		{
			mf = GetComponent<MeshFilter>();
		}
		if (meshList.Count > 0)
		{
			List<CombineInstance> list = new List<CombineInstance>();
			MeshRenderer component = mf.GetComponent<MeshRenderer>();
			IEnumerable<Renderer> enumerable = new Renderer[1] { mf.GetComponent<Renderer>() }.Concat(meshList);
			component.sharedMaterials = enumerable.SelectMany((Renderer a) => a.sharedMaterials).ToArray();
			foreach (Renderer item2 in enumerable)
			{
				Mesh sharedMesh = item2.GetComponent<MeshFilter>().sharedMesh;
				for (int num = 0; num < sharedMesh.subMeshCount; num++)
				{
					list.Add(new CombineInstance
					{
						transform = base.transform.worldToLocalMatrix * item2.transform.localToWorldMatrix,
						mesh = sharedMesh,
						subMeshIndex = num
					});
				}
			}
			mf.mesh.CombineMeshes(list.ToArray(), mergeSubMeshes: false);
			foreach (Renderer mesh in meshList)
			{
				Object.Destroy(mesh.gameObject);
			}
		}
		if (Application.platform == RuntimePlatform.PSP2)
		{
			// Hit()/Damage() rewrite this mesh's vertex/colour buffers at runtime.
			// Without the dynamic hint the Vita GPU can still be reading the
			// previous frame's buffer while it is overwritten -> texture flicker
			// on impacts (e.g. police rams).
			mf.mesh.MarkDynamic();
		}
		lossyScale = mf.transform.lossyScale;
		elements.Clear();
		lab = new Dictionary<int, List<Tr>>();
		vertices = mf.mesh.vertices;
		oldVertices = (Vector3[])vertices.Clone();
		normals = mf.mesh.normals;
		tangents = mf.mesh.tangents;
		uvs = mf.mesh.uv;
		for (int num2 = 0; num2 < mf.mesh.subMeshCount; num2++)
		{
			int[] indices = mf.mesh.GetIndices(num2);
			for (int num3 = 0; num3 < indices.Length; num3 += 3)
			{
				Tr tr = new Tr();
				tr.ind = new int[3]
				{
					indices[num3],
					indices[num3 + 1],
					indices[num3 + 2]
				};
				tr.pointers = new int[3]
				{
					num3,
					num3 + 1,
					num3 + 2
				};
				tr.group = num2;
				Tr item = tr;
				flat.Add(item);
				for (int num4 = 0; num4 < 3; num4++)
				{
					List<Tr> value;
					if (!lab.TryGetValue(indices[num3 + num4], out value))
					{
						List<Tr> list2 = (lab[indices[num3 + num4]] = new List<Tr>());
						value = list2;
					}
					value.Add(item);
				}
			}
		}
		foreach (Tr item3 in flat)
		{
			if (!item3.went)
			{
				Element element = new Element();
				element.MeshTest = this;
				elements.Add(element);
				Color32 color = new Color32((byte)(Random.value * 255f), (byte)(Random.value * 255f), (byte)(Random.value * 255f), byte.MaxValue);
				Go(item3, color, element, 0);
			}
		}
	}

	private void Go(Tr tr, Color32 color, Element element, int depth)
	{
		if (tr.went)
		{
			return;
		}
		tr.went = true;
		element.materialGroup = tr.group;
		element.pointers.AddRange(tr.pointers);
		element.list.AddRange(tr.ind);
		int[] ind = tr.ind;
		foreach (int num in ind)
		{
			element.b.Encapsulate(vertices[num]);
		}
		ind = tr.ind;
		foreach (int key in ind)
		{
			List<Tr> value;
			if (!lab.TryGetValue(key, out value))
			{
				continue;
			}
			foreach (Tr item in value)
			{
				Go(item, color, element, depth + 1);
			}
		}
	}
}


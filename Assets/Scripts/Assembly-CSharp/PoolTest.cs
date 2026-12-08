using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PoolTest : bs
{
	public GameObject[] prefabs;

	public void Start()
	{
		List<CombineInstance> list = new List<CombineInstance>();
		base.gameObject.GetComponent<MeshRenderer>().materials = prefabs.Select((GameObject a) => a.GetComponent<Renderer>().material).ToArray();
		GameObject[] array = prefabs;
		foreach (GameObject gameObject in array)
		{
			list.Add(new CombineInstance
			{
				transform = base.transform.worldToLocalMatrix * gameObject.transform.localToWorldMatrix,
				mesh = gameObject.GetComponent<MeshFilter>().sharedMesh
			});
		}
		base.gameObject.GetComponent<MeshFilter>().mesh.CombineMeshes(list.ToArray(), mergeSubMeshes: false);
	}
}

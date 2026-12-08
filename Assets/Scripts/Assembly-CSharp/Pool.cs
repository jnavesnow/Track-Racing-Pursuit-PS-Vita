using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;

public class Pool : bs
{
	private readonly Dictionary<Transform, List<Transform>> gs = new Dictionary<Transform, List<Transform>>();

	public void Awake()
	{
		bs._Pool = this;
		base.transform.parent = null;
	}

	public Transform Load2(Object prefab, [Optional] Vector3 p, [Optional] Quaternion q)
	{
		return Load(((GameObject)prefab).transform, p, q);
	}

	public Transform Load(Transform prefab, Vector3 p, Quaternion q)
	{
		if (bs.settings.disablePool)
		{
			return Object.Instantiate(prefab, p, q);
		}
		List<Transform> list = gs.TryGet(prefab);
		if (list == null)
		{
			List<Transform> list2 = new List<Transform>();
			gs[prefab] = list2;
			list = list2;
		}
		Transform transform = list.FirstOrDefault((Transform a) => a.parent == base.transform);
		if (transform == null)
		{
			transform = Object.Instantiate(prefab, p, q);
			list.Add(transform.transform);
			return transform;
		}
		transform.parent = null;
		transform.position = p;
		transform.rotation = q;
		transform.gameObject.SetActive(value: true);
		return transform;
	}

	public void Save(GameObject g)
	{
		Save(g.transform);
	}

	public void Save(Transform g)
	{
		if ((bool)this)
		{
			g.parent = base.transform;
			g.gameObject.SetActive(value: false);
		}
	}
}

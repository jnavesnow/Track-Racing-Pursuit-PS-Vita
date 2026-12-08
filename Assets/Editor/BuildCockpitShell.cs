using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Cockpit view showed the sky through the roof: the car bodies are single-sided,
// outward-facing meshes and nothing inside the cars covers the roof (interior
// meshes stop at the window line). For each player car this builds an
// inward-facing copy of the opaque body parts (dark headliner material) as an
// inactive child "CockpitShell"; CameraControl enables it on your own car while
// the driver camera is active.
public static class BuildCockpitShell
{
	private static readonly string[] Cars = { "racer", "revo", "police" };
	private const string MeshDir = "Assets/Mesh/Cockpit";
	private const string MatPath = "Assets/Material/CockpitHeadliner.mat";

	public static void Run()
	{
		if (!AssetDatabase.IsValidFolder(MeshDir)) AssetDatabase.CreateFolder("Assets/Mesh", "Cockpit");
		Material mat = AssetDatabase.LoadAssetAtPath<Material>(MatPath);
		if (mat == null)
		{
			mat = new Material(Shader.Find("Legacy Shaders/Diffuse"));
			mat.color = new Color(0.16f, 0.16f, 0.17f, 1f);
			AssetDatabase.CreateAsset(mat, MatPath);
		}
		foreach (string car in Cars)
		{
			string path = "Assets/Resources/" + car + ".prefab";
			GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
			GameObject inst = (GameObject)Object.Instantiate(prefab);
			inst.name = prefab.name;
			try
			{
				Transform old = FindDeep(inst.transform, "CockpitShell");
				if (old != null) Object.DestroyImmediate(old.gameObject);

				MeshRenderer body = null;
				float best = 0f;
				foreach (MeshRenderer r in inst.GetComponentsInChildren<MeshRenderer>(true))
				{
					MeshFilter f = r.GetComponent<MeshFilter>();
					if (f == null || f.sharedMesh == null) continue;
					Vector3 s = Vector3.Scale(f.sharedMesh.bounds.size, r.transform.lossyScale);
					float v = Mathf.Abs(s.x * s.y * s.z);
					if (v > best) { best = v; body = r; }
				}
				if (body == null) { Debug.LogWarning("[Cockpit] " + car + ": no body renderer"); continue; }
				Mesh src = body.GetComponent<MeshFilter>().sharedMesh;
				Material[] mats = body.sharedMaterials;

				List<int> tris = new List<int>();
				List<string> used = new List<string>();
				for (int i = 0; i < src.subMeshCount; i++)
				{
					Material m = (i < mats.Length) ? mats[i] : null;
					bool transparent = m != null && (m.renderQueue >= 2450 || m.shader.name.Contains("Transparent"));
					if (transparent) continue;
					int[] t = src.GetTriangles(i);
					for (int k = 0; k + 2 < t.Length; k += 3)
					{
						tris.Add(t[k]); tris.Add(t[k + 2]); tris.Add(t[k + 1]);
					}
					used.Add(i + ":" + (m != null ? m.name : "null"));
				}
				Vector3[] n = src.normals;
				for (int i = 0; i < n.Length; i++) n[i] = -n[i];
				Mesh shell = new Mesh();
				shell.name = car + "_cockpit_shell";
				if (src.vertexCount > 65000) shell.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
				shell.vertices = src.vertices;
				if (n.Length == src.vertexCount) shell.normals = n;
				if (src.uv != null && src.uv.Length == src.vertexCount) shell.uv = src.uv;
				shell.SetTriangles(tris, 0);
				shell.RecalculateBounds();
				string meshPath = MeshDir + "/" + car + "_cockpit_shell.asset";
				AssetDatabase.DeleteAsset(meshPath);
				AssetDatabase.CreateAsset(shell, meshPath);

				// The ripped prefabs are not real prefab connections (m_PrefabInternal 0), so
				// ReplacePrefab writes nothing. The inactive "CockpitShell" child (MeshFilter with
				// this mesh, MeshRenderer with CockpitHeadliner.mat, no shadows) is added to the
				// prefab YAML by Tools/VitaCockpit/inject_shell.py instead.
				Debug.Log("[Cockpit] " + car + ": body=" + body.name + " tris=" + tris.Count / 3 + " submeshes=" + string.Join(",", used.ToArray()));
			}
			finally
			{
				Object.DestroyImmediate(inst);
			}
		}
		AssetDatabase.SaveAssets();
	}

	private static Transform FindDeep(Transform t, string name)
	{
		if (t.name == name) return t;
		foreach (Transform c in t)
		{
			Transform r = FindDeep(c, name);
			if (r != null) return r;
		}
		return null;
	}
}

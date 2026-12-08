using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// AssetRipper un-batched the City road objects into one mesh per material. Only the
// first piece of each object came out intact; the other pieces (concrete ramps, kerbs,
// bridge decks...) have junk vertices, and the GameObjects named after them draw the
// wrong part of a static-batch "Combined Mesh" through an offset transform. So those
// surfaces were drawn wrong and had no collision.
//
// The static-batch meshes still hold every piece intact, in world space. For each
// piece GameObject this finds its submesh there (same vertex count, matching vertices),
// converts it back to the GameObject's local space, assigns it to the MeshFilter and,
// for drivable road objects, adds a MeshCollider with the same mesh.
public static class FixSplitColliders
{
	private const string ScenePath = "Assets/City.unity";
	private const string OutDir = "Assets/Mesh/Rebatched";
	private static readonly Regex PieceName = new Regex(@"^(?<obj>(?:Part_\d+|Test_track|Building_\d+|Ramp|Dock|Ground\d|Ad|Ad_support|Model\.2|Unity_Palm)_\d{4})_\d+$");
	private static readonly Regex SolidObject = new Regex(@"^(Part_\d+|Test_track|Building_\d+|Ramp|Dock|Ground\d)_\d{4}$");
	private const float Cell = 0.05f;

	private class Sub
	{
		public Mesh mesh;
		public int index;
		public int[] tris;
		public int[] used;
		public HashSet<long> cells;
	}

	private static long Key(Vector3 v)
	{
		int x = Mathf.RoundToInt(v.x / Cell), y = Mathf.RoundToInt(v.y / Cell), z = Mathf.RoundToInt(v.z / Cell);
		return ((long)(x & 0x1FFFFF) << 42) | ((long)(y & 0x1FFFFF) << 21) | (long)(z & 0x1FFFFF);
	}

	private static List<Sub> LoadBatchSubmeshes()
	{
		List<Sub> list = new List<Sub>();
		foreach (string p in Directory.GetFiles("Assets/Mesh", "Combined Mesh*.asset"))
		{
			Mesh m = AssetDatabase.LoadAssetAtPath<Mesh>(p.Replace('\\', '/'));
			if (m == null || m.vertexCount == 0) continue;
			Vector3[] v = m.vertices;
			for (int s = 0; s < m.subMeshCount; s++)
			{
				int[] t = m.GetTriangles(s);
				int[] used = t.Distinct().OrderBy(x => x).ToArray();
				HashSet<long> cells = new HashSet<long>();
				foreach (int i in used) cells.Add(Key(v[i]));
				list.Add(new Sub { mesh = m, index = s, tris = t, used = used, cells = cells });
			}
		}
		Debug.Log("[Rebatch] batch submeshes=" + list.Count);
		return list;
	}

	private static Mesh Extract(Sub sub, Matrix4x4 worldToLocal, string name)
	{
		Vector3[] v = sub.mesh.vertices;
		Vector3[] n = sub.mesh.normals;
		Vector2[] uv = sub.mesh.uv;
		Dictionary<int, int> remap = new Dictionary<int, int>();
		List<Vector3> nv = new List<Vector3>();
		List<Vector3> nn = new List<Vector3>();
		List<Vector2> nuv = new List<Vector2>();
		foreach (int i in sub.used)
		{
			remap[i] = nv.Count;
			nv.Add(worldToLocal.MultiplyPoint3x4(v[i]));
			if (n != null && n.Length == v.Length) nn.Add(worldToLocal.MultiplyVector(n[i]).normalized);
			if (uv != null && uv.Length == v.Length) nuv.Add(uv[i]);
		}
		// A mirrored transform flips winding when going back to local space.
		bool flip = worldToLocal.determinant < 0f;
		List<int> t = new List<int>(sub.tris.Length);
		for (int i = 0; i + 2 < sub.tris.Length; i += 3)
		{
			t.Add(remap[sub.tris[i]]);
			t.Add(remap[sub.tris[flip ? i + 2 : i + 1]]);
			t.Add(remap[sub.tris[flip ? i + 1 : i + 2]]);
		}
		Mesh m = new Mesh();
		m.name = name;
		if (nv.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
		m.SetVertices(nv);
		if (nn.Count == nv.Count) m.SetNormals(nn);
		if (nuv.Count == nv.Count) m.SetUVs(0, nuv);
		m.SetTriangles(t, 0);
		m.RecalculateBounds();
		return m;
	}

	public static void Run()
	{
		if (!AssetDatabase.IsValidFolder(OutDir)) AssetDatabase.CreateFolder("Assets/Mesh", "Rebatched");
		List<Sub> subs = LoadBatchSubmeshes();
		var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
		int fixedCount = 0, collidersAdded = 0;
		foreach (MeshFilter mf in Resources.FindObjectsOfTypeAll<MeshFilter>())
		{
			GameObject go = mf.gameObject;
			if (go.scene != scene || !go.activeInHierarchy) continue;
			Match m = PieceName.Match(go.name);
			if (!m.Success) continue;
			Mesh piece = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Mesh/" + go.name + ".asset");
			if (piece == null) { Debug.LogWarning("[Rebatch] no piece asset for " + go.name); continue; }
			Matrix4x4 l2w = go.transform.localToWorldMatrix;
			Vector3[] pv = piece.vertices;
			Sub best = null;
			int bestHits = 0;
			foreach (Sub s in subs)
			{
				if (s.used.Length != pv.Length) continue;
				int hits = 0;
				for (int i = 0; i < pv.Length; i++) if (s.cells.Contains(Key(l2w.MultiplyPoint3x4(pv[i])))) hits++;
				if (hits > bestHits) { bestHits = hits; best = s; }
			}
			string was = mf.sharedMesh != null ? mf.sharedMesh.name : "null";
			if (best == null || bestHits < Mathf.Max(3, pv.Length / 5))
			{
				Debug.LogWarning("[Rebatch] " + go.name + ": no matching batch submesh (best hits " + bestHits + "/" + pv.Length + "), left as " + was);
				continue;
			}
			string path = OutDir + "/" + go.name + ".asset";
			AssetDatabase.DeleteAsset(path);
			Mesh fixedMesh = Extract(best, go.transform.worldToLocalMatrix, go.name);
			AssetDatabase.CreateAsset(fixedMesh, path);
			mf.sharedMesh = fixedMesh;
			EditorUtility.SetDirty(mf);
			fixedCount++;
			string col = "";
			if (SolidObject.IsMatch(m.Groups["obj"].Value))
			{
				MeshCollider mc = go.GetComponent<MeshCollider>();
				if (mc == null) mc = go.AddComponent<MeshCollider>();
				mc.sharedMesh = fixedMesh;
				mc.convex = false;
				// Same layer as the parent road object so wheels/raycasts treat it the same.
				if (go.transform.parent != null) go.layer = go.transform.parent.gameObject.layer;
				EditorUtility.SetDirty(mc);
				collidersAdded++;
				col = " +collider layer=" + go.layer;
			}
			Debug.Log("[Rebatch] " + go.name + ": " + was + " -> " + best.mesh.name + "#" + best.index + " (match " + bestHits + "/" + pv.Length + ", tris " + best.tris.Length / 3 + ")" + col);
		}
		EditorSceneManager.MarkSceneDirty(scene);
		EditorSceneManager.SaveScene(scene);
		AssetDatabase.SaveAssets();
		Debug.Log("[Rebatch] fixed=" + fixedCount + " collidersAdded=" + collidersAdded);
	}
}

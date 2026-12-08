using System;
using InfiniteTerrain.Components;
using InfiniteTerrain.Libs;
using UnityEngine;

namespace InfiniteTerrain.Core
{
	public class TerrainGenerator : MonoBehaviour
	{
		public Transform target;

		public UnityEngine.Object terrainPlane;

		public int buffer;

		public float detailScale;

		public float heightScale;

		public float planeSize = 60f;

		private int planeCount;

		private int tileX;

		private int tileZ;

		private Tile[,] terrainTiles;

		private bool isInitialized;

		private void Start()
		{
			planeCount = buffer * 2 + 1;
		}

		private void Update()
		{
			if (target == null)
			{
				GameObject gameObject = GameObject.Find("racer");
				if (gameObject != null)
				{
					target = gameObject.transform;
					Debug.Log("Target 'racer' found and set.");
					tileX = Mathf.RoundToInt(target.position.x / planeSize);
					tileZ = Mathf.RoundToInt(target.position.z / planeSize);
					Generate();
					isInitialized = true;
				}
			}
			if (isInitialized)
			{
				int num = Mathf.RoundToInt(target.position.x / planeSize);
				int num2 = Mathf.RoundToInt(target.position.z / planeSize);
				if (num != tileX)
				{
					Cull(num - tileX, 0);
					tileX = num;
				}
				if (num2 != tileZ)
				{
					Cull(0, num2 - tileZ);
					tileZ = num2;
				}
			}
		}

		public void Generate(float detailScale, float heightScale)
		{
			this.detailScale = detailScale;
			this.heightScale = heightScale;
			Generate();
		}

		public void Generate()
		{
			if (terrainTiles != null)
			{
				Tile[,] array = terrainTiles;
				int upperBound = array.GetUpperBound(0);
				int upperBound2 = array.GetUpperBound(1);
				for (int i = array.GetLowerBound(0); i <= upperBound; i++)
				{
					for (int j = array.GetLowerBound(1); j <= upperBound2; j++)
					{
						UnityEngine.Object.Destroy(array[i, j].gameObject);
					}
				}
			}
			terrainTiles = new Tile[planeCount, planeCount];
			for (int k = 0; k < planeCount; k++)
			{
				for (int l = 0; l < planeCount; l++)
				{
					terrainTiles[k, l] = GenerateTile(tileX - buffer + k, tileZ - buffer + l);
				}
			}
		}

		private Tile GenerateTile(int x, int z)
		{
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(terrainPlane, new Vector3((float)x * planeSize, 0f, (float)z * planeSize), Quaternion.identity);
			gameObject.SetActive(value: true);
			gameObject.transform.localScale = new Vector3(planeSize * 0.1f, 1f, planeSize * 0.1f);
			gameObject.transform.parent = base.transform;
			Mesh mesh = gameObject.GetComponent<MeshFilter>().mesh;
			Vector3[] vertices = mesh.vertices;
			for (int i = 0; i < vertices.Length; i++)
			{
				Vector3 vector = gameObject.transform.position + vertices[i] * planeSize / 10f;
				float num = SimplexNoise.Noise(vector.x * detailScale, vector.z * detailScale);
				vertices[i].y = num * heightScale;
			}
			mesh.vertices = vertices;
			mesh.RecalculateBounds();
			mesh.RecalculateNormals();
			gameObject.AddComponent<MeshCollider>();
			return new Tile
			{
				gameObject = gameObject,
				tileX = x,
				tileZ = z
			};
		}

		private void Cull(int changeX, int changeZ)
		{
			Tile[] array = new Tile[planeCount];
			Tile[,] array2 = new Tile[planeCount, planeCount];
			if (changeX != 0)
			{
				for (int i = 0; i < planeCount; i++)
				{
					UnityEngine.Object.Destroy(terrainTiles[buffer - buffer * changeX, i].gameObject);
					terrainTiles[buffer - buffer * changeX, i] = null;
					array[i] = GenerateTile(tileX + buffer * changeX + changeX, tileZ - buffer + i);
				}
			}
			if (changeZ != 0)
			{
				for (int i = 0; i < planeCount; i++)
				{
					UnityEngine.Object.Destroy(terrainTiles[i, buffer - buffer * changeZ].gameObject);
					terrainTiles[i, buffer - buffer * changeZ] = null;
					array[i] = GenerateTile(tileX - buffer + i, tileZ + buffer * changeZ + changeZ);
				}
			}
			Array.Copy(terrainTiles, array2, planeCount * planeCount);
			for (int i = 0; i < planeCount; i++)
			{
				for (int j = 0; j < planeCount; j++)
				{
					Tile tile = terrainTiles[i, j];
					if (tile != null)
					{
						array2[-tileX - changeX + buffer + tile.tileX, -tileZ - changeZ + buffer + tile.tileZ] = tile;
					}
				}
			}
			foreach (Tile tile2 in array)
			{
				array2[-tileX - changeX + buffer + tile2.tileX, -tileZ - changeZ + buffer + tile2.tileZ] = tile2;
			}
			terrainTiles = array2;
		}
	}
}

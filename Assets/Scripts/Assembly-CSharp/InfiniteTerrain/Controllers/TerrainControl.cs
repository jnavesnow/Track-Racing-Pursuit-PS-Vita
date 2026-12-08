using InfiniteTerrain.Core;
using UnityEngine;

namespace InfiniteTerrain.Controllers
{
	public class TerrainControl : MonoBehaviour
	{
		public TerrainGenerator generator;

		public FlyCamera flyCamera;

		public float maxDetail;

		public float minDetail;

		public float minHeight;

		public float maxHeight;

		private float detailScale;

		private float heightScale;

		private void Start()
		{
			detailScale = generator.detailScale;
			heightScale = generator.heightScale;
		}

		private void OnGUI()
		{
			GUI.Label(new Rect(10f, 10f, 400f, 20f), "Infinite Terrain. Go on, fly around! it'll never run out :)");
			flyCamera.autoFly = GUI.Toggle(new Rect(10f, 30f, 100f, 20f), flyCamera.autoFly, "Auto Fly");
			flyCamera.followTerrain = GUI.Toggle(new Rect(10f, 50f, 100f, 20f), flyCamera.followTerrain, "Follow Terrain");
			GUI.Label(new Rect(10f, 70f, 90f, 20f), "Detail Scale");
			GUI.Label(new Rect(10f, 90f, 90f, 20f), "Height Scale");
			detailScale = GUI.HorizontalSlider(new Rect(90f, 75f, 200f, 10f), detailScale, minDetail, maxDetail);
			heightScale = GUI.HorizontalSlider(new Rect(90f, 95f, 200f, 10f), heightScale, minHeight, maxHeight);
			if (GUI.Button(new Rect(10f, 120f, 100f, 30f), "Generate"))
			{
				generator.Generate(detailScale, heightScale);
			}
		}
	}
}

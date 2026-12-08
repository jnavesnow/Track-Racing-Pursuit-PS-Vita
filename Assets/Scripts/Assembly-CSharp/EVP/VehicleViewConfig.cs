using UnityEngine;

namespace EVP
{
	public class VehicleViewConfig : MonoBehaviour
	{
		public Transform lookAtPoint;

		public Transform driverView;

		public float viewDistance = 10f;

		public float viewHeight = 3.5f;

		public float viewDamping = 3f;

		public float viewMinDistance = 3.8f;

		public float viewMinHeight;

		public float targetDiameter { get; private set; }

		private void Awake()
		{
			Bounds bounds = new Bounds(base.transform.position, Vector3.zero);
			Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer in componentsInChildren)
			{
				bounds.Encapsulate(renderer.bounds);
			}
			targetDiameter = (bounds.size.x + bounds.size.y + bounds.size.z) / 3f;
		}
	}
}

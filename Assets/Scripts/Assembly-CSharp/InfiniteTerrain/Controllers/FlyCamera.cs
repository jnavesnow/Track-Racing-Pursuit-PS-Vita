using UnityEngine;

namespace InfiniteTerrain.Controllers
{
	public class FlyCamera : MonoBehaviour
	{
		public float movementSpeed;

		public float height;

		public bool followTerrain;

		public bool autoFly;

		private float sensitivityX = 6f;

		private void Update()
		{
			float y = base.transform.localEulerAngles.y + VitaInput.GetAxis("Mouse X") * sensitivityX;
			base.transform.localEulerAngles = new Vector3(0f, y, 0f);
			Vector3 vector = VitaInput.GetAxis("Vertical") * base.transform.forward + VitaInput.GetAxis("Horizontal") * base.transform.right;
			if (autoFly)
			{
				if (vector.magnitude > 0f)
				{
					autoFly = false;
				}
				vector = base.transform.forward;
			}
			base.transform.Translate(vector * movementSpeed * Time.deltaTime, Space.World);
			Vector3 position = base.transform.position;
			position.y = height;
			if (followTerrain)
			{
				RaycastHit hitInfo;
				Physics.Raycast(new Vector3(base.transform.position.x, 100f, base.transform.position.z), -Vector3.up, out hitInfo, 100f);
				position.y = hitInfo.point.y + height;
			}
			base.transform.position = position;
		}
	}
}


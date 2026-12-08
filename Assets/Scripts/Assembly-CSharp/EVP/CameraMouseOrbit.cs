using System;
using UnityEngine;

namespace EVP
{
	[Serializable]
	public class CameraMouseOrbit : CameraMode
	{
		public float distance = 10f;

		[Space(5f)]
		public float minVerticalAngle = -20f;

		public float maxVerticalAngle = 80f;

		public float horizontalSpeed = 5f;

		public float verticalSpeed = 2.5f;

		public float orbitDamping = 4f;

		[Space(5f)]
		public float minDistance = 5f;

		public float maxDistance = 50f;

		public float distanceSpeed = 10f;

		public float distanceDamping = 4f;

		[Space(5f)]
		public string horizontalAxis = "Mouse X";

		public string verticalAxis = "Mouse Y";

		public string distanceAxis = "Mouse ScrollWheel";

		private VehicleController m_vehicle;

		private Camera m_camera;

		private float m_orbitX;

		private float m_orbitY;

		private float m_orbitDistance;

		public override void SetViewConfig(VehicleViewConfig viewConfig)
		{
			distance = viewConfig.viewDistance;
			minDistance = viewConfig.viewMinDistance;
			minVerticalAngle = viewConfig.viewMinHeight;
		}

		public override void Initialize(Transform self)
		{
			m_camera = self.GetComponentInChildren<Camera>();
			m_orbitDistance = distance;
			Vector3 eulerAngles = self.eulerAngles;
			m_orbitX = eulerAngles.y;
			m_orbitY = eulerAngles.x;
		}

		public override void Reset(Transform self, Transform target, Vector3 targetOffset)
		{
			if (!(target == null))
			{
				m_vehicle = target.GetComponent<VehicleController>();
			}
		}

		public override void Update(Transform self, Transform target, Vector3 targetOffset, float deltaTime)
		{
			if (target == null)
			{
				return;
			}
			m_orbitX += CameraMode.GetInputForAxis(horizontalAxis) * horizontalSpeed;
			m_orbitY -= CameraMode.GetInputForAxis(verticalAxis) * verticalSpeed;
			distance -= CameraMode.GetInputForAxis(distanceAxis) * distanceSpeed;
			m_orbitY = Mathf.Clamp(m_orbitY, minVerticalAngle, maxVerticalAngle);
			distance = Mathf.Clamp(distance, minDistance, maxDistance);
			m_orbitDistance = Mathf.Lerp(m_orbitDistance, distance, distanceDamping * deltaTime);
			self.rotation = Quaternion.Slerp(self.rotation, Quaternion.Euler(m_orbitY, m_orbitX, 0f), orbitDamping * deltaTime);
			if (m_vehicle != null && controller.cameraCollisions)
			{
				Vector3 vector = target.position + targetOffset;
				Vector3 vector2 = self.rotation * -Vector3.forward;
				if (m_camera != null)
				{
					float radius = m_camera.nearClipPlane * Mathf.Tan(m_camera.fieldOfView * (Mathf.PI / 180f) * 0.5f) + 0.05f;
					float num = m_orbitDistance - m_camera.nearClipPlane;
					self.position = vector + vector2 * m_vehicle.SphereRaycastOthers(vector, vector2, radius, num, controller.collisionMask);
				}
				else
				{
					self.position = m_vehicle.RaycastOthers(vector, vector + vector2 * m_orbitDistance, controller.collisionMask);
				}
			}
			else
			{
				self.position = target.position + targetOffset + self.rotation * new Vector3(0f, 0f, 0f - m_orbitDistance);
			}
		}
	}
}

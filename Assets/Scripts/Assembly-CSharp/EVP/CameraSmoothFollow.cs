using System;
using UnityEngine;

namespace EVP
{
	[Serializable]
	public class CameraSmoothFollow : CameraMode
	{
		public float distance = 10f;

		public float height = 5f;

		public float viewHeightRatio = 0.5f;

		public bool lookBehind;

		[Space(5f)]
		public float heightDamping = 2f;

		public float rotationDamping = 3f;

		[Space(5f)]
		public bool followVelocity = true;

		public float velocityDamping = 5f;

		private VehicleController m_vehicle;

		private Camera m_camera;

		private Vector3 m_smoothLastPos = Vector3.zero;

		private Vector3 m_smoothVelocity = Vector3.zero;

		private float m_smoothTargetAngle;

		private float m_selfRotationAngle;

		private float m_selfHeight;

		public override void SetViewConfig(VehicleViewConfig viewConfig)
		{
			distance = viewConfig.viewDistance;
			height = viewConfig.viewHeight;
			rotationDamping = viewConfig.viewDamping;
		}

		public override void Initialize(Transform self)
		{
			m_camera = self.GetComponentInChildren<Camera>();
		}

		public override void Reset(Transform self, Transform target, Vector3 targetOffset)
		{
			if (!(target == null))
			{
				m_vehicle = target.GetComponent<VehicleController>();
				m_smoothLastPos = target.position + targetOffset;
				m_smoothVelocity = target.forward * 2f;
				m_smoothTargetAngle = target.eulerAngles.y;
				m_selfRotationAngle = self.eulerAngles.y;
				m_selfHeight = self.position.y;
			}
		}

		public override void Update(Transform self, Transform target, Vector3 targetOffset, float deltaTime)
		{
			if (target == null)
			{
				return;
			}
			Vector3 vector = (target.position + targetOffset - m_smoothLastPos) / deltaTime;
			if (lookBehind)
			{
				vector = -vector;
			}
			m_smoothLastPos = target.position + targetOffset;
			vector.y = 0f;
			if (vector.magnitude > 1f)
			{
				m_smoothVelocity = Vector3.Lerp(m_smoothVelocity, vector, velocityDamping * deltaTime);
				m_smoothTargetAngle = Mathf.Atan2(m_smoothVelocity.x, m_smoothVelocity.z) * 57.29578f;
			}
			if (!followVelocity)
			{
				m_smoothTargetAngle = target.eulerAngles.y;
			}
			float b = target.position.y + targetOffset.y + height;
			m_selfRotationAngle = Mathf.LerpAngle(m_selfRotationAngle, m_smoothTargetAngle, rotationDamping * deltaTime);
			m_selfHeight = Mathf.Lerp(m_selfHeight, b, heightDamping * deltaTime);
			Quaternion quaternion = Quaternion.Euler(0f, m_selfRotationAngle, 0f);
			Vector3 vector2 = target.position + targetOffset;
			vector2 -= quaternion * Vector3.forward * distance;
			vector2.y = m_selfHeight;
			Vector3 vector3 = target.position + targetOffset + Vector3.up * height * viewHeightRatio;
			if (m_vehicle != null && controller.cameraCollisions)
			{
				if (m_camera != null)
				{
					Vector3 vector4 = vector3;
					Vector3 vector5 = vector2 - vector3;
					Vector3 normalized = vector5.normalized;
					float maxDistance = vector5.magnitude - m_camera.nearClipPlane;
					float radius = m_camera.nearClipPlane * Mathf.Tan(m_camera.fieldOfView * (Mathf.PI / 180f) * 0.5f) + 0.1f;
					vector2 = vector4 + normalized * m_vehicle.SphereRaycastOthers(vector4, normalized, radius, maxDistance, controller.collisionMask);
				}
				else
				{
					vector2 = m_vehicle.RaycastOthers(vector3, vector2, controller.collisionMask);
				}
			}
			self.position = vector2;
			self.LookAt(vector3);
		}
	}
}

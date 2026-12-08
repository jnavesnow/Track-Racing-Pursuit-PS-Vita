using System;
using UnityEngine;

namespace EVP
{
	[Serializable]
	public class CameraLookAt : CameraMode
	{
		public float damping = 6f;

		[Space(5f)]
		public float minFov = 10f;

		public float maxFov = 60f;

		public float fovSpeed = 20f;

		public float fovDamping = 4f;

		public string fovAxis = "Mouse ScrollWheel";

		[Space(5f)]
		public bool autoFov;

		public float targetRadius = 5f;

		public float targetRadiusSpeed = 5f;

		[Space(5f)]
		public bool adjustNearPlane;

		public float nearPlaneAtMinFov = 1.5f;

		[Space(5f)]
		public bool enableMovement;

		public float movementSpeed = 2f;

		public float movementDamping = 5f;

		public string forwardAxis = "";

		public string sidewaysAxis = "";

		public string verticalAxis = "";

		private Camera m_camera;

		private Vector3 m_position;

		private float m_fov;

		private float m_savedFov;

		private float m_savedNearPlane;

		public override void SetViewConfig(VehicleViewConfig viewConfig)
		{
			targetRadius = viewConfig.targetDiameter;
		}

		public override void Initialize(Transform self)
		{
			m_camera = self.GetComponentInChildren<Camera>();
		}

		public override void OnEnable(Transform self, Transform target, Vector3 targetOffset)
		{
			m_position = self.position;
			if (m_camera != null)
			{
				m_fov = m_camera.fieldOfView;
				m_savedFov = m_camera.fieldOfView;
				m_savedNearPlane = m_camera.nearClipPlane;
			}
		}

		public override void Update(Transform self, Transform target, Vector3 targetOffset, float deltaTime)
		{
			if (enableMovement)
			{
				float num = movementSpeed * deltaTime;
				m_position += CameraMode.GetInputForAxis(forwardAxis) * num * new Vector3(self.forward.x, 0f, self.forward.z).normalized;
				m_position += CameraMode.GetInputForAxis(sidewaysAxis) * num * self.right;
				m_position += CameraMode.GetInputForAxis(verticalAxis) * num * self.up;
			}
			self.position = Vector3.Lerp(self.position, m_position, movementDamping * deltaTime);
			if (target != null)
			{
				Quaternion quaternion = Quaternion.LookRotation(target.position + targetOffset - self.position);
				if (damping > 0f)
				{
					self.rotation = Quaternion.Slerp(self.rotation, quaternion, damping * deltaTime);
				}
				else
				{
					self.rotation = quaternion;
				}
			}
			if (!(m_camera != null))
			{
				return;
			}
			if (autoFov && target != null)
			{
				targetRadius -= CameraMode.GetInputForAxis(fovAxis) * targetRadiusSpeed;
				if (targetRadius < 0f)
				{
					targetRadius = 0f;
				}
				float x = Vector3.Distance(target.position, self.position);
				m_fov = Mathf.Atan2(targetRadius, x) * 57.29578f;
			}
			else
			{
				m_fov -= CameraMode.GetInputForAxis(fovAxis) * fovSpeed;
			}
			m_fov = Mathf.Clamp(m_fov, minFov, maxFov);
			m_camera.fieldOfView = Mathf.Lerp(m_camera.fieldOfView, m_fov, fovDamping * deltaTime);
			if (adjustNearPlane)
			{
				m_camera.nearClipPlane = Mathf.Lerp(m_savedNearPlane, nearPlaneAtMinFov, Mathf.InverseLerp(maxFov, minFov, m_camera.fieldOfView));
			}
		}

		public override void OnDisable(Transform self, Transform target, Vector3 targetOffset)
		{
			if (m_camera != null)
			{
				m_camera.fieldOfView = m_savedFov;
				m_camera.nearClipPlane = m_savedNearPlane;
			}
		}
	}
}

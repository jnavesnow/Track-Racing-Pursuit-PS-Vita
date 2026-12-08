using UnityEngine;
using UnityEngine.Serialization;

namespace EVP
{
	public class VehicleCameraController : MonoBehaviour
	{
		public enum Mode
		{
			AttachTo = 0,
			SmoothFollow = 1,
			MouseOrbit = 2,
			LookAt = 3,
			Free = 4
		}

		public Mode mode = Mode.SmoothFollow;

		public Transform target;

		public bool followCenterOfMass = true;

		public bool useUnscaledTime = true;

		[Space(5f)]
		public bool cameraCollisions = true;

		public LayerMask collisionMask = -5;

		[Space(5f)]
		public KeyCode changeCameraKey = KeyCode.C;

		[Space(5f)]
		public CameraAttachTo attachTo = new CameraAttachTo();

		[FormerlySerializedAs("smoothFollowSettings")]
		public CameraSmoothFollow smoothFollow = new CameraSmoothFollow();

		[FormerlySerializedAs("orbitSettings")]
		public CameraMouseOrbit mouseOrbit = new CameraMouseOrbit();

		public CameraLookAt lookAt = new CameraLookAt();

		public CameraFree free = new CameraFree();

		private Transform m_transform;

		private Mode m_prevMode;

		private CameraMode[] m_cameraModes = new CameraMode[0];

		private Transform m_prevTarget;

		private Rigidbody m_targetRigidbody;

		private Vector3 m_localTargetOffset;

		private Vector3 m_targetOffset;

		private void OnEnable()
		{
			m_transform = GetComponent<Transform>();
			m_cameraModes = new CameraMode[5] { attachTo, smoothFollow, mouseOrbit, lookAt, free };
			CameraMode[] cameraModes = m_cameraModes;
			foreach (CameraMode obj in cameraModes)
			{
				obj.controller = this;
				obj.Initialize(m_transform);
			}
			AdquireTarget();
			ComputeTargetOffset();
			m_prevTarget = target;
			m_cameraModes[(int)mode].OnEnable(m_transform, target, m_targetOffset);
			m_cameraModes[(int)mode].Reset(m_transform, target, m_targetOffset);
			m_prevMode = mode;
		}

		private void OnDisable()
		{
			m_cameraModes[(int)mode].OnDisable(m_transform, target, m_targetOffset);
		}

		private void LateUpdate()
		{
			if (target != m_prevTarget)
			{
				AdquireTarget();
				m_prevTarget = target;
			}
			ComputeTargetOffset();
			// C is aliased to Cross on PSP2, where Cross accelerates the car.
			// Camera mode is controlled by Game.Update on Triangle instead.
			if (Application.platform != RuntimePlatform.PSP2 && VitaInput.GetKeyDown(changeCameraKey))
			{
				NextCameraMode();
			}
			else
			{
				for (int i = 0; i < m_cameraModes.Length; i++)
				{
					if (VitaInput.GetKeyDown(m_cameraModes[i].hotKey))
					{
						mode = (Mode)i;
					}
				}
			}
			if (mode != m_prevMode)
			{
				m_cameraModes[(int)m_prevMode].OnDisable(m_transform, target, m_targetOffset);
				m_cameraModes[(int)mode].OnEnable(m_transform, target, m_targetOffset);
				m_cameraModes[(int)mode].Reset(m_transform, target, m_targetOffset);
				m_prevMode = mode;
			}
			float deltaTime = (useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
			m_cameraModes[(int)mode].Update(m_transform, target, m_targetOffset, deltaTime);
		}

		public void NextCameraMode()
		{
			if (base.enabled)
			{
				mode++;
				if ((int)mode >= m_cameraModes.Length)
				{
					mode = Mode.AttachTo;
				}
			}
		}

		public void ResetCamera()
		{
			if (base.enabled)
			{
				m_cameraModes[(int)mode].Reset(m_transform, target, m_targetOffset);
			}
		}

		public void SetViewConfig(VehicleViewConfig viewConfig)
		{
			CameraMode[] cameraModes = m_cameraModes;
			for (int i = 0; i < cameraModes.Length; i++)
			{
				cameraModes[i].SetViewConfig(viewConfig);
			}
		}

		private void AdquireTarget()
		{
			if (target != null)
			{
				VehicleViewConfig component = target.GetComponent<VehicleViewConfig>();
				if (component != null)
				{
					if (component.lookAtPoint != null)
					{
						target = component.lookAtPoint;
					}
					SetViewConfig(component);
				}
			}
			if (followCenterOfMass && target != null)
			{
				m_targetRigidbody = target.GetComponent<Rigidbody>();
				if ((bool)m_targetRigidbody)
				{
					m_localTargetOffset = m_targetRigidbody.centerOfMass;
				}
			}
			else
			{
				m_targetRigidbody = null;
			}
			ResetCamera();
		}

		private void ComputeTargetOffset()
		{
			if (followCenterOfMass && m_targetRigidbody != null)
			{
				m_targetOffset = target.TransformDirection(m_localTargetOffset);
			}
			else
			{
				m_targetOffset = Vector3.zero;
			}
		}
	}
}

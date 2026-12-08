using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace EVP
{
	[RequireComponent(typeof(Rigidbody))]
	public class VehicleController : bs
	{
		public enum CenterOfMassMode
		{
			Transform = 0,
			Parametric = 1
		}

		public enum BrakeMode
		{
			Slip = 0,
			Ratio = 1
		}

		public enum UpdateRate
		{
			OnUpdate = 0,
			OnFixedUpdate = 1,
			Disabled = 2
		}

		public enum PositionMode
		{
			Accurate = 0,
			Fast = 1
		}

		public delegate void OnImpact();

		private struct VehicleFrame
		{
			public float frontPosition;

			public float rearPosition;

			public float baseHeight;

			public float frontWidth;

			public float rearWidth;

			public float middlePoint;
		}

		public Wheel[] wheels = new Wheel[0];

		public CarWheel WheelFL;

		public CarWheel WheelFR;

		public CarWheel WheelRL;

		public CarWheel WheelRR;

		public Transform CenterOfMass;

		private float m_steerL;

		private float m_steerR;

		public float steerMax = 45f;

		public bool serviceMode;

		public CarVisuals m_CarVisuals;

		public CarDamage m_CarDamage;

		public float motorInput;

		public bool readUserInput;

		internal Player pl;

		public AudioSource[] audioSources;

		public Light[] lights;

		public int gearInput = 1;

		public float antiRollLevel = 1f;

		public bool autoBrakeMax = true;

		public bool autoMotorMax = true;

		public float autoSteerLevel = 1f;

		public float motorBalance = 0.5f;

		public float motorForceFactor = 1f;

		[Header("Center of Mass")]
		public CenterOfMassMode centerOfMassMode = CenterOfMassMode.Parametric;

		[Range(0.1f, 0.9f)]
		public float centerOfMassPosition = 0.5f;

		[Range(-1f, 1f)]
		public float centerOfMassHeightOffset;

		[FormerlySerializedAs("centerOfMass")]
		public Transform centerOfMassTransform;

		[Header("Vehicle Setup")]
		[FormerlySerializedAs("maxSpeed")]
		public float maxSpeedForward = 27.78f;

		public float maxSpeedReverse = 12f;

		[Range(0f, 3f)]
		public float tireFriction = 1f;

		[Range(0f, 1f)]
		public float rollingResistance = 0.05f;

		[Range(0f, 1f)]
		public float antiRoll = 0.2f;

		[Range(0f, 89f)]
		public float maxSteerAngle = 35f;

		[Range(0f, 4f)]
		public float aeroDrag;

		[Range(0f, 2f)]
		public float aeroDownforce = 1f;

		[Header("Vehicle Balance")]
		[Range(0f, 1f)]
		public float driveBalance = 0.5f;

		[Range(0f, 1f)]
		public float brakeBalance = 0.5f;

		[Range(0.3f, 0.7f)]
		public float tireFrictionBalance = 0.5f;

		[Range(0f, 1f)]
		public float aeroBalance = 0.5f;

		[Range(0f, 1f)]
		public float handlingBias = 0.5f;

		[Header("Motor")]
		public float maxDriveForce = 2000f;

		[Range(0.0001f, 0.9999f)]
		public float forceCurveShape = 0.5f;

		public float maxDriveSlip = 4f;

		public float driveForceToMaxSlip = 1000f;

		[Header("Brakes")]
		public float maxBrakeForce = 3000f;

		public float brakeForceToMaxSlip = 1000f;

		public BrakeMode brakeMode;

		public float maxBrakeSlip = 2f;

		[Range(0f, 1f)]
		public float maxBrakeRatio = 0.5f;

		public BrakeMode handbrakeMode;

		public float maxHandbrakeSlip = 10f;

		[Range(0f, 1f)]
		public float maxHandbrakeRatio = 1f;

		[Header("Driving Aids")]
		[FormerlySerializedAs("tcEnabled")]
		public bool tractionControl;

		[Range(0f, 1f)]
		[FormerlySerializedAs("tcRatio")]
		public float tractionControlRatio = 1f;

		[FormerlySerializedAs("absEnabled")]
		public bool brakeAssist;

		[Range(0f, 1f)]
		[FormerlySerializedAs("absRatio")]
		public float brakeAssistRatio = 1f;

		[FormerlySerializedAs("espEnabled")]
		public bool steeringLimit;

		[Range(0f, 1f)]
		[FormerlySerializedAs("espRatio")]
		public float steeringLimitRatio = 0.5f;

		public bool steeringAssist = true;

		[Range(0f, 1f)]
		public float steeringAssistRatio = 0.5f;

		[Range(-1f, 1f)]
		public float steerInput;

		[Range(-1f, 1f)]
		public float throttleInput;

		[Range(0f, 1f)]
		public float brakeInput;

		[Range(0f, 1f)]
		public float handbrakeInput;

		[Header("Visual Wheels")]
		[FormerlySerializedAs("wheelUpdateRate")]
		public UpdateRate wheelUpdateRate;

		public PositionMode wheelPositionMode;

		[Header("Wheel Contact")]
		[Range(0f, 0.5f)]
		public float sleepVelocity = 0.2f;

		public float defaultGroundGrip = 1f;

		public float defaultGroundDrag;

		[Header("Optimization & Debug")]
		public bool disallowRuntimeChanges;

		public bool disableSteerAngleCorrection;

		[FormerlySerializedAs("showContactGizmos")]
		public bool showCollisionGizmos;

		[NonSerialized]
		public bool processContacts;

		[NonSerialized]
		public float impactThreeshold = 0.6f;

		[NonSerialized]
		public float impactInterval = 0.2f;

		[NonSerialized]
		public float impactIntervalRandom = 0.4f;

		[NonSerialized]
		public float impactMinSpeed = 2f;

		[NonSerialized]
		public bool computeExtendedTireData;

		public OnImpact onImpact;

		public static VehicleController current = null;

		public static float RpmToW = Mathf.PI / 30f;

		public static float WToRpm = 30f / Mathf.PI;

		private Transform m_transform;

		private Rigidbody m_rigidbody;

		private GroundMaterialManager m_groundMaterialManager;

		private Rigidbody m_referenceBody;

		private Rigidbody m_referenceCandidate;

		private int m_referenceCandidateCount;

		[NonSerialized]
		public string debugText = "";

		private WheelData[] m_wheelData = new WheelData[0];

		private float m_speed;

		private float m_speedAngle;

		private float m_steerAngle;

		private bool m_usesHandbrake;

		private CommonTools.BiasLerpContext m_forceBiasCtx = new CommonTools.BiasLerpContext();

		private VehicleFrame m_vehicleFrame;

		private bool m_paused;

		private bool m_singleFixedStep;

		private bool m_singleUpdateStep;

		private Collider[] m_colliders = new Collider[0];

		private int[] m_colLayers = new int[0];

		private WheelFrictionCurve m_colliderFriction;

		private int m_sumImpactCount;

		private Vector3 m_sumImpactPosition = Vector3.zero;

		private Vector3 m_sumImpactVelocity = Vector3.zero;

		private int m_sumImpactHardness;

		private float m_lastImpactTime;

		private Vector3 m_localDragPosition = Vector3.zero;

		private Vector3 m_localDragVelocity = Vector3.zero;

		private int m_localDragHardness;

		private float m_lastStrongImpactTime;

		private PhysicMaterial m_lastImpactedMaterial;

		private GroundMaterial m_impactedGroundMaterial;

		public Vector3 localImpactPosition => m_sumImpactPosition;

		public Vector3 localImpactVelocity => m_sumImpactVelocity;

		public bool isHardImpact => m_sumImpactHardness >= 0;

		public Vector3 localDragPosition => m_localDragPosition;

		public Vector3 localDragVelocity => m_localDragVelocity;

		public bool isHardDrag => m_localDragHardness >= 0;

		public WheelData[] wheelData => m_wheelData;

		public float speed => m_speed;

		public float speedAngle => m_speedAngle;

		public float steerAngle => m_steerAngle;

		public bool invertVisualWheelSpinDirection { get; set; }

		public Transform cachedTransform => m_transform;

		public Rigidbody cachedRigidbody => m_rigidbody;

		public bool paused
		{
			get
			{
				return m_paused;
			}
			set
			{
				if (m_paused != value)
				{
					m_singleFixedStep = false;
					m_singleUpdateStep = false;
					m_paused = value;
				}
			}
		}

		public float getSteerL()
		{
			return m_steerL;
		}

		public float getSteerR()
		{
			return m_steerR;
		}

		private void Awake()
		{
			audioSources = GetComponentsInChildren<AudioSource>();
		}

		public float getMotor()
		{
			return motorInput;
		}

		public string getGear()
		{
			if (gearInput <= 0)
			{
				if (gearInput < 0)
				{
					return "R";
				}
				return "N";
			}
			return "D";
		}

		private void OnValidate()
		{
			maxDriveSlip = Mathf.Max(maxDriveSlip, 0f);
			maxBrakeSlip = Mathf.Max(maxBrakeSlip, 0f);
			maxHandbrakeSlip = Mathf.Max(maxHandbrakeSlip, 0f);
			maxDriveForce = Mathf.Max(maxDriveForce, 0f);
			maxBrakeForce = Mathf.Max(maxBrakeForce, 0f);
			driveForceToMaxSlip = Mathf.Max(driveForceToMaxSlip, 1f);
			brakeForceToMaxSlip = Mathf.Max(brakeForceToMaxSlip, 1f);
			maxSpeedForward = Mathf.Max(maxSpeedForward, 0f);
			maxSpeedReverse = Mathf.Max(maxSpeedReverse, 0f);
			aeroDrag = Mathf.Max(aeroDrag, 0f);
		}

		private void ApplyEnabled(CarWheel Wheel, bool enable)
		{
			if (Wheel != null)
			{
				Wheel.enabled = enable;
			}
		}

		private void OnEnable()
		{
			// A pooled car may come back with the last owner's classic handling: reset to stock;
			// Player.cs re-applies the classic setting for the local player.
			RestoreStockHandling();
			m_CarDamage = GetComponent<CarDamage>();
			m_transform = GetComponent<Transform>();
			m_rigidbody = GetComponent<Rigidbody>();
			m_CarVisuals = GetComponent<CarVisuals>();
			ApplyEnabled(WheelFL, enable: true);
			ApplyEnabled(WheelFR, enable: true);
			ApplyEnabled(WheelRL, enable: true);
			ApplyEnabled(WheelRR, enable: true);
			m_groundMaterialManager = UnityEngine.Object.FindObjectOfType<GroundMaterialManager>();
			FindColliders();
			m_rigidbody.maxAngularVelocity = 14f;
			m_rigidbody.maxDepenetrationVelocity = 8f;
			if (wheels.Length == 0)
			{
				Debug.LogWarning("The wheels property is empty. You must configure wheels and WheelColliders first. Component is disabled.");
				base.enabled = false;
				return;
			}
			m_vehicleFrame = ComputeVehicleFrame();
			ConfigureCenterOfMass();
			m_usesHandbrake = false;
			m_wheelData = new WheelData[wheels.Length];
			for (int i = 0; i < m_wheelData.Length; i++)
			{
				Wheel wheel = wheels[i];
				WheelData wheelData = new WheelData();
				if (wheel.wheelCollider == null)
				{
					Debug.LogError("A WheelCollider is missing in the list of wheels for this vehicle: " + base.gameObject.name);
					base.enabled = false;
					return;
				}
				if (wheel.caliperTransform != null && wheel.wheelTransform != null && wheel.caliperTransform.IsChildOf(wheel.wheelTransform))
				{
					Debug.LogWarning(ToString() + ": caliper (" + wheel.caliperTransform.name + ") should not be child of wheel (" + wheel.wheelTransform.name + ").\nVisual issues will surely appear. Either make wheel child of caliper, or put both at the same level (siblings).");
				}
				wheelData.isWheelChildOfCaliper = wheel.caliperTransform != null && wheel.wheelTransform != null && wheel.wheelTransform.IsChildOf(wheel.caliperTransform);
				wheelData.collider = wheel.wheelCollider;
				wheelData.transform = wheel.wheelCollider.transform;
				if (wheel.handbrake)
				{
					m_usesHandbrake = true;
				}
				UpdateWheelCollider(wheelData.collider);
				wheelData.forceDistance = GetWheelForceDistance(wheelData.collider);
				float z = m_transform.InverseTransformPoint(wheelData.transform.TransformPoint(wheelData.collider.center)).z;
				wheelData.positionRatio = ((z >= m_vehicleFrame.middlePoint) ? 1f : 0f);
				wheelData.wheel = wheel;
				m_wheelData[i] = wheelData;
			}
			Wheel[] array = wheels;
			foreach (Wheel wheel2 in array)
			{
				SetupWheelCollider(wheel2.wheelCollider);
				UpdateWheelCollider(wheel2.wheelCollider);
				wheel2.wheelCollider.ConfigureVehicleSubsteps(1000f, 1, 1);
			}
			m_lastImpactedMaterial = new PhysicMaterial();
		}

		// ---- Classic handling ------------------------------------------------------------
		// The original game used Edy's Vehicle Physics 4 (CarControl/CarWheel) on Unity 4.
		// Those components are still on the cars but cannot drive under this Unity version's
		// PhysX 3 wheel model (tested on the Vita 2026-12-08: the old WheelColliders never
		// reported ground contact and the car became unstable), which is presumably why this
		// version moved to this controller. "Classic" is therefore a handling preset on this
		// controller that recreates the old feel: low sideways grip once sliding (old
		// sideways drift friction 0.35-0.5), a looser rear, less counter-steer assist and
		// easier handbrake drifts. Applied to the local player's car only; physics runs
		// per-owner in multiplayer, so players with different settings can race together.

		public static bool ClassicSetting
		{
			get { return PlayerPrefs.GetInt("ClassicPhysics", 0) == 1; }
			set { PlayerPrefs.SetInt("ClassicPhysics", value ? 1 : 0); PlayerPrefs.Save(); }
		}

		// Grip / traction multiplier from Settings, on top of either physics mode
		// (tire friction = stock x classic factor x grip). 1 = the car's normal grip.
		public const float GripMin = 0.5f;

		public const float GripMax = 1.5f;

		public static float GripSetting
		{
			get { return Mathf.Clamp(PlayerPrefs.GetFloat("GripScale", 1f), GripMin, GripMax); }
			set { PlayerPrefs.SetFloat("GripScale", Mathf.Clamp(value, GripMin, GripMax)); PlayerPrefs.Save(); }
		}

		// Player handling presets, applied over the prefab's stock values (the stock
		// snapshot is restored for pooled cars). Grip from Settings multiplies tireFriction.
		//   New:     stock car, but easier to break the rear loose (handbrake slip, less
		//            traction control and steering assist) and quicker turn-in at speed.
		//   Classic: looser, old-version style drift, but still straight in a line:
		//            moderate rear-grip shift and steering assist kept at 60%.
		// Tester feedback 2026-12-08: New "too hard to initiate a drift and too slow
		// feeling"; Classic (rear grip 72%, assist 30%) "wants to drift in a straight line".
		private const float ClassicGripFactor = 0.92f;

		[NonSerialized]
		public bool classicPhysics;

		// tireFriction, tireFrictionBalance, handlingBias, steeringAssistRatio, maxHandbrakeSlip,
		// maxHandbrakeRatio, antiRoll, tractionControlRatio, steeringLimitRatio, aeroDrag
		private float[] m_stock;

		private bool m_tuned;

		private float m_grip = 1f;

		private void CaptureStock()
		{
			if (m_stock == null)
			{
				m_stock = new float[10] { tireFriction, tireFrictionBalance, handlingBias, steeringAssistRatio, maxHandbrakeSlip, maxHandbrakeRatio, antiRoll, tractionControlRatio, steeringLimitRatio, aeroDrag };
			}
		}

		public void SetGrip(float grip)
		{
			m_grip = Mathf.Clamp(grip, GripMin, GripMax);
			ApplyHandling();
		}

		public void SetClassicPhysics(bool on)
		{
			classicPhysics = on;
			ApplyHandling();
			VitaNetLog.Write("physics: " + (on ? "classic" : "new") + " handling for " + base.name + ", grip x" + m_grip.ToString("0.0") + ", tireFriction=" + tireFriction.ToString("0.00") + " balance=" + tireFrictionBalance.ToString("0.00") + " assist=" + steeringAssistRatio.ToString("0.00") + " handbrakeSlip=" + maxHandbrakeSlip.ToString("0.0") + " tc=" + tractionControlRatio.ToString("0.00"));
		}

		private void ApplyHandling()
		{
			CaptureStock();
			m_tuned = true;
			float[] s = m_stock;
			if (classicPhysics)
			{
				tireFriction = s[0] * ClassicGripFactor * m_grip;
				tireFrictionBalance = Mathf.Clamp(s[1] + 0.05f, 0.3f, 0.7f);
				handlingBias = Mathf.Clamp01(s[2] + 0.08f);
				steeringAssistRatio = s[3] * 0.6f;
				maxHandbrakeSlip = Mathf.Max(s[4], 10f) * 1.3f;
				maxHandbrakeRatio = Mathf.Max(s[5], 1f);
				antiRoll = s[6] * 0.85f;
				tractionControlRatio = s[7];
				steeringLimitRatio = s[8] * 0.75f;
				aeroDrag = s[9] * 0.8f;
			}
			else
			{
				tireFriction = s[0] * m_grip;
				tireFrictionBalance = Mathf.Clamp(s[1] + 0.02f, 0.3f, 0.7f);
				handlingBias = s[2];
				steeringAssistRatio = s[3] * 0.7f;
				maxHandbrakeSlip = Mathf.Max(s[4], 8f);
				maxHandbrakeRatio = Mathf.Max(s[5], 1f);
				antiRoll = s[6];
				tractionControlRatio = s[7] * 0.7f;
				steeringLimitRatio = s[8] * 0.8f;
				aeroDrag = s[9] * 0.8f;
			}
		}

		// Pooled cars: back to the prefab's own handling (no preset, normal grip).
		private void RestoreStockHandling()
		{
			if (m_tuned && m_stock != null)
			{
				float[] s = m_stock;
				tireFriction = s[0];
				tireFrictionBalance = s[1];
				handlingBias = s[2];
				steeringAssistRatio = s[3];
				maxHandbrakeSlip = s[4];
				maxHandbrakeRatio = s[5];
				antiRoll = s[6];
				tractionControlRatio = s[7];
				steeringLimitRatio = s[8];
				aeroDrag = s[9];
			}
			m_tuned = false;
			classicPhysics = false;
			m_grip = 1f;
		}
		private void Update()
		{
			if (paused)
			{
				if (m_singleFixedStep || !m_singleUpdateStep)
				{
					return;
				}
				m_singleUpdateStep = false;
			}
			if (wheelUpdateRate == UpdateRate.Disabled)
			{
				ComputeSteerAngle();
				WheelData[] array = m_wheelData;
				foreach (WheelData wd in array)
				{
					UpdateSteering(wd);
				}
			}
			else if (wheelUpdateRate == UpdateRate.OnUpdate || wheelPositionMode == PositionMode.Accurate)
			{
				bool flag = m_rigidbody.interpolation != RigidbodyInterpolation.None && wheelPositionMode == PositionMode.Accurate;
				if (flag)
				{
					DisableCollidersRaycast();
				}
				ComputeSteerAngle();
				WheelData[] array = m_wheelData;
				foreach (WheelData wd2 in array)
				{
					UpdateSteering(wd2);
					UpdateTransform(wd2, paused ? Time.fixedDeltaTime : Time.deltaTime);
				}
				if (flag)
				{
					EnableCollidersRaycast();
				}
			}
			if (processContacts)
			{
				UpdateDragState(Vector3.zero, Vector3.zero, m_localDragHardness);
			}
		}

		private void FixedUpdate()
		{
			if (paused)
			{
				if (!m_singleFixedStep)
				{
					return;
				}
				m_singleFixedStep = false;
			}
			if (!disallowRuntimeChanges)
			{
				ConfigureCenterOfMass();
			}
			throttleInput = Mathf.Clamp(throttleInput, -1f, 1f);
			brakeInput = Mathf.Clamp01(brakeInput);
			handbrakeInput = Mathf.Clamp01(handbrakeInput);
			if (m_referenceCandidateCount > m_wheelData.Length / 2)
			{
				m_referenceBody = m_referenceCandidate;
			}
			Vector3 velocity = m_rigidbody.velocity;
			if (m_referenceBody != null)
			{
				velocity -= m_referenceBody.velocity;
			}
			m_speed = Vector3.Dot(velocity, m_transform.forward);
			m_speedAngle = Vector3.Angle(velocity, m_transform.forward) * Mathf.Sign(Vector3.Dot(velocity, m_transform.right));
			float referenceDownforce = (computeExtendedTireData ? (m_rigidbody.mass * Physics.gravity.magnitude / (float)m_wheelData.Length) : 1f);
			bool flag = wheelUpdateRate == UpdateRate.OnFixedUpdate && wheelPositionMode == PositionMode.Fast;
			int num = 0;
			m_referenceCandidateCount = 0;
			if (flag)
			{
				ComputeSteerAngle();
			}
			WheelData[] array = m_wheelData;
			foreach (WheelData wheelData in array)
			{
				if (!disallowRuntimeChanges)
				{
					UpdateWheelCollider(wheelData.collider);
				}
				if (flag)
				{
					UpdateSteering(wheelData);
				}
				UpdateSuspension(wheelData);
				UpdateLocalFrame(wheelData);
				UpdateGroundMaterial(wheelData);
				ComputeTireForces(wheelData);
				ApplyTireForces(wheelData);
				UpdateWheelSleep(wheelData);
				if (flag)
				{
					UpdateTransform(wheelData, Time.deltaTime);
				}
				if (wheelData.grounded)
				{
					num++;
				}
				if (computeExtendedTireData)
				{
					ComputeExtendedTireData(wheelData, referenceDownforce);
				}
			}
			float sqrMagnitude = m_rigidbody.velocity.sqrMagnitude;
			Vector3 normalized = m_rigidbody.velocity.normalized;
			float num2 = Vector3.Dot(m_transform.forward, normalized);
			Vector3 force = (0f - aeroDrag) * sqrMagnitude * normalized;
			Vector3 force2 = (0f - aeroDownforce) * sqrMagnitude * num2 * m_transform.up;
			Vector3 position = m_transform.TransformPoint(new Vector3(0f, m_rigidbody.centerOfMass.y, Mathf.Lerp(m_vehicleFrame.rearPosition, m_vehicleFrame.frontPosition, aeroBalance)));
			m_rigidbody.AddForceAtPosition(force, position);
			if (num > 0)
			{
				m_rigidbody.AddForceAtPosition(force2, position);
			}
			if (processContacts)
			{
				HandleImpacts();
			}
		}

		public void SingleStep()
		{
			if (paused && !m_singleFixedStep && !m_singleUpdateStep)
			{
				m_singleFixedStep = true;
				m_singleUpdateStep = true;
			}
		}

		private void ComputeSteerAngle()
		{
			float num = maxSteerAngle * steerInput;
			float num2 = Mathf.InverseLerp(0.1f, 3f, m_speed);
			if (steeringLimit)
			{
				float num3 = m_speed * steeringLimitRatio * num2;
				float a = Mathf.Asin(Mathf.Clamp01(3f / num3)) * 57.29578f;
				float num4 = Mathf.Min(maxSteerAngle, Mathf.Max(a, Mathf.Abs(m_speedAngle)));
				num = Mathf.Clamp(num, 0f - num4, num4);
			}
			float num5 = 0f;
			if (steeringAssist)
			{
				num5 = m_speedAngle * steeringAssistRatio * num2 * Mathf.InverseLerp(2f, 3f, Mathf.Abs(m_speedAngle));
			}
			m_steerAngle = Mathf.Clamp(num + num5, 0f - maxSteerAngle, maxSteerAngle);
		}

		private void UpdateSteering(WheelData wd)
		{
			if (wd.wheel.steer)
			{
				wd.steerAngle = m_steerAngle;
				if (wd.positionRatio < 0.5f)
				{
					wd.steerAngle = 0f - wd.steerAngle;
				}
			}
			else
			{
				wd.steerAngle = 0f;
			}
			wd.collider.steerAngle = (disableSteerAngleCorrection ? wd.steerAngle : FixSteerAngle(wd, wd.steerAngle));
		}

		private float FixSteerAngle(WheelData wd, float inputSteerAngle)
		{
			Vector3 vector = Quaternion.AngleAxis(inputSteerAngle, wd.transform.up) * wd.transform.forward;
			Vector3 vector2 = vector - Vector3.Project(vector, m_transform.up);
			return Vector3.Angle(m_transform.forward, vector2) * Mathf.Sign(Vector3.Dot(m_transform.right, vector2));
		}

		private void UpdateSuspension(WheelData wd)
		{
			wd.grounded = wd.collider.GetGroundHit(out wd.hit);
			wd.origin = wd.transform.TransformPoint(wd.collider.center);
			wd.hit.point += m_rigidbody.velocity * Time.deltaTime;
			if (wd.grounded)
			{
				wd.suspensionCompression = 1f - (0f - wd.transform.InverseTransformPoint(wd.hit.point).y - wd.collider.radius) / wd.collider.suspensionDistance;
				if (wd.hit.force < 0f)
				{
					wd.hit.force = 0f;
				}
				wd.downforce = wd.hit.force;
			}
			else
			{
				wd.suspensionCompression = 0f;
				wd.downforce = 0f;
			}
		}

		private void UpdateLocalFrame(WheelData wd)
		{
			if (!wd.grounded)
			{
				wd.hit.point = wd.origin - wd.transform.up * (wd.collider.suspensionDistance + wd.collider.radius);
				wd.hit.normal = wd.transform.up;
				wd.hit.collider = null;
			}
			Vector3 pointVelocity = m_rigidbody.GetPointVelocity(wd.hit.point);
			if (wd.hit.collider != null)
			{
				Rigidbody attachedRigidbody = wd.hit.collider.attachedRigidbody;
				if (attachedRigidbody != null)
				{
					pointVelocity -= attachedRigidbody.GetPointVelocity(wd.hit.point);
				}
				if (attachedRigidbody != m_referenceBody)
				{
					m_referenceCandidate = attachedRigidbody;
					m_referenceCandidateCount++;
				}
			}
			wd.velocity = pointVelocity - Vector3.Project(pointVelocity, wd.hit.normal);
			wd.localVelocity.y = Vector3.Dot(wd.hit.forwardDir, wd.velocity);
			wd.localVelocity.x = Vector3.Dot(wd.hit.sidewaysDir, wd.velocity);
			if (!wd.grounded)
			{
				wd.localRigForce = Vector2.zero;
				return;
			}
			float num = Mathf.InverseLerp(1f, 0.25f, wd.velocity.sqrMagnitude);
			Vector2 zero = default(Vector2);
			if (num > 0f)
			{
				float num2 = Vector3.Dot(Vector3.up, wd.hit.normal);
				Vector3 rhs;
				if (num2 > 1E-06f)
				{
					Vector3 vector = Vector3.up * wd.hit.force / num2;
					rhs = vector - Vector3.Project(vector, wd.hit.normal);
				}
				else
				{
					rhs = Vector3.up * 100000f;
				}
				zero.y = Vector3.Dot(wd.hit.forwardDir, rhs);
				zero.x = Vector3.Dot(wd.hit.sidewaysDir, rhs);
				zero *= num;
			}
			else
			{
				zero = Vector2.zero;
			}
			Vector2 vector2 = (0f - Mathf.Clamp(wd.hit.force / (0f - Physics.gravity.y), 0f, wd.collider.sprungMass) * 0.5f) * wd.localVelocity / Time.deltaTime;
			wd.localRigForce = vector2 + zero;
		}

		private void UpdateGroundMaterial(WheelData wd)
		{
			if (wd.grounded)
			{
				UpdateGroundMaterialCached(wd.hit.collider.sharedMaterial, ref wd.lastPhysicMaterial, ref wd.groundMaterial);
			}
		}

		private void ComputeTireForces(WheelData wd)
		{
			float f = (wd.wheel.drive ? throttleInput : 0f);
			float num = maxDriveSlip;
			if (Mathf.Sign(f) != Mathf.Sign(wd.localVelocity.y))
			{
				num -= wd.localVelocity.y * Mathf.Sign(f);
			}
			float num2 = 0f;
			float brakeRatio = 0f;
			float brakeSlip = 0f;
			if (wd.wheel.brake && wd.wheel.handbrake)
			{
				num2 = Mathf.Max(brakeInput, handbrakeInput);
				if (handbrakeInput >= brakeInput)
				{
					ComputeBrakeValues(wd, handbrakeMode, maxHandbrakeSlip, maxHandbrakeRatio, out brakeSlip, out brakeRatio);
				}
				else
				{
					ComputeBrakeValues(wd, brakeMode, maxBrakeSlip, maxBrakeRatio, out brakeSlip, out brakeRatio);
				}
			}
			else if (wd.wheel.brake)
			{
				num2 = brakeInput;
				ComputeBrakeValues(wd, brakeMode, maxBrakeSlip, maxBrakeRatio, out brakeSlip, out brakeRatio);
			}
			else if (wd.wheel.handbrake)
			{
				num2 = handbrakeInput;
				ComputeBrakeValues(wd, handbrakeMode, maxHandbrakeSlip, maxHandbrakeRatio, out brakeSlip, out brakeRatio);
			}
			float num3 = Mathf.Abs(f);
			float num4 = 0f - rollingResistance + num3 * (1f + rollingResistance) - num2 * (1f - rollingResistance);
			if (num4 >= 0f)
			{
				wd.finalInput = num4 * Mathf.Sign(f);
				wd.isBraking = false;
			}
			else
			{
				wd.finalInput = 0f - num4;
				wd.isBraking = true;
			}
			float num5;
			if (wd.isBraking)
			{
				num5 = wd.finalInput * GetRampBalancedValue(maxBrakeForce, brakeBalance, wd.positionRatio);
			}
			else
			{
				float rampBalancedValue = GetRampBalancedValue(maxDriveForce, driveBalance, wd.positionRatio);
				num5 = ComputeDriveForce(wd.finalInput * rampBalancedValue, rampBalancedValue, wd.grounded);
			}
			if (wd.grounded)
			{
				if (tractionControl)
				{
					num = Mathf.Lerp(num, 0.1f, tractionControlRatio);
				}
				if (brakeAssist && brakeInput > handbrakeInput)
				{
					brakeSlip = Mathf.Lerp(brakeSlip, 0.1f, brakeAssistRatio);
					brakeRatio = Mathf.Lerp(brakeRatio, brakeRatio * 0.1f, brakeAssistRatio);
				}
			}
			if (wd.grounded)
			{
				wd.tireSlip.x = wd.localVelocity.x;
				wd.tireSlip.y = wd.localVelocity.y - wd.angularVelocity * wd.collider.radius;
				float grip;
				float drag;
				if (wd.groundMaterial != null)
				{
					grip = wd.groundMaterial.grip;
					drag = wd.groundMaterial.drag;
				}
				else
				{
					grip = defaultGroundGrip;
					drag = defaultGroundDrag;
				}
				float num6 = GetBalancedValue(tireFriction, tireFrictionBalance, wd.positionRatio) * wd.downforce * grip;
				float num7;
				if (wd.isBraking)
				{
					float max = Mathf.Max(Mathf.Abs(wd.localVelocity.y * brakeRatio), brakeSlip);
					num7 = Mathf.Clamp(Mathf.Abs(num5 * wd.tireSlip.x) / num6, 0f, max);
				}
				else
				{
					num7 = Mathf.Min(Mathf.Abs(num5 * wd.tireSlip.x) / num6, num);
					if (num5 != 0f && num7 < 0.1f)
					{
						num7 = 0.1f;
					}
				}
				if (Mathf.Abs(wd.tireSlip.y) < num7)
				{
					wd.tireSlip.y = num7 * Mathf.Sign(wd.tireSlip.y);
				}
				wd.rawTireForce = (0f - num6) * wd.tireSlip.normalized;
				wd.rawTireForce.x = Mathf.Abs(wd.rawTireForce.x);
				wd.rawTireForce.y = Mathf.Abs(wd.rawTireForce.y);
				wd.tireForce.x = Mathf.Clamp(wd.localRigForce.x, 0f - wd.rawTireForce.x, wd.rawTireForce.x);
				if (wd.isBraking)
				{
					float num8 = Mathf.Min(wd.rawTireForce.y, num5);
					wd.tireForce.y = Mathf.Clamp(wd.localRigForce.y, 0f - num8, num8);
				}
				else
				{
					wd.tireForce.y = Mathf.Clamp(num5, 0f - wd.rawTireForce.y, wd.rawTireForce.y);
				}
				wd.dragForce = (0f - num6 * wd.localVelocity.magnitude * drag * 0.001f) * wd.localVelocity;
			}
			else
			{
				wd.tireSlip = Vector2.zero;
				wd.tireForce = Vector2.zero;
				wd.dragForce = Vector2.zero;
			}
			float num9 = (wd.isBraking ? brakeForceToMaxSlip : driveForceToMaxSlip);
			float num10 = Mathf.Clamp01((Mathf.Abs(num5) - Mathf.Abs(wd.tireForce.y)) / num9);
			float num11 = ((!wd.isBraking) ? (num10 * num * Mathf.Sign(num5)) : Mathf.Clamp((0f - num10) * wd.localVelocity.y * brakeRatio, 0f - brakeSlip, brakeSlip));
			wd.angularVelocity = (wd.localVelocity.y + num11) / wd.collider.radius;
		}

		private void ApplyTireForces(WheelData wd)
		{
			if (wd.grounded)
			{
				if (!disallowRuntimeChanges)
				{
					wd.forceDistance = GetWheelForceDistance(wd.collider);
				}
				Vector3 vector = wd.hit.forwardDir * (wd.tireForce.y + wd.dragForce.y);
				Vector3 vector2 = wd.hit.sidewaysDir * (wd.tireForce.x + wd.dragForce.x);
				Vector3 sidewaysForceAppPoint = GetSidewaysForceAppPoint(wd, wd.hit.point);
				m_rigidbody.AddForceAtPosition(vector, wd.hit.point);
				m_rigidbody.AddForceAtPosition(vector2, sidewaysForceAppPoint);
				Rigidbody attachedRigidbody = wd.hit.collider.attachedRigidbody;
				if (attachedRigidbody != null && !attachedRigidbody.isKinematic)
				{
					attachedRigidbody.AddForceAtPosition(-vector, wd.hit.point);
					attachedRigidbody.AddForceAtPosition(-vector2, sidewaysForceAppPoint);
				}
			}
		}

		public Vector3 GetSidewaysForceAppPoint(WheelData wd, Vector3 contactPoint)
		{
			Vector3 result = contactPoint + wd.transform.up * antiRoll * wd.forceDistance;
			if (wd.wheel.steer && wd.steerAngle != 0f && Mathf.Sign(wd.steerAngle) != Mathf.Sign(wd.tireSlip.x))
			{
				result += wd.transform.forward * (m_vehicleFrame.frontPosition - m_vehicleFrame.rearPosition) * (handlingBias - 0.5f);
			}
			return result;
		}

		private static float ComputeSlipAngle(Vector2 localVelocity)
		{
			if (!(localVelocity.magnitude > 0.01f))
			{
				return 0f;
			}
			return Mathf.Atan2(localVelocity.x, Mathf.Abs(localVelocity.y));
		}

		private static float ComputeCombinedSlip(Vector2 localVelocity, Vector2 tireSlip)
		{
			float magnitude = localVelocity.magnitude;
			if (magnitude > 0.01f)
			{
				float num = tireSlip.x * localVelocity.x / magnitude;
				float y = tireSlip.y;
				return Mathf.Sqrt(num * num + y * y);
			}
			return tireSlip.magnitude;
		}

		private void ComputeExtendedTireData(WheelData wd, float referenceDownforce)
		{
			wd.combinedTireSlip = ComputeCombinedSlip(wd.localVelocity, wd.tireSlip);
			wd.downforceRatio = wd.hit.force / referenceDownforce;
		}

		private float ComputeDriveForce(float demandedForce, float maxForce, bool grounded)
		{
			float num = Mathf.Abs(m_speed);
			float num2 = ((m_speed >= 0f) ? maxSpeedForward : maxSpeedReverse);
			if (num < num2)
			{
				if ((!(m_speed < 0f) || !(demandedForce > 0f)) && (!(m_speed > 0f) || !(demandedForce < 0f)))
				{
					maxForce *= CommonTools.BiasedLerp(1f - num / num2, forceCurveShape, m_forceBiasCtx);
				}
				return Mathf.Clamp(demandedForce, 0f - maxForce, maxForce);
			}
			float num3 = maxForce * Mathf.Max(1f - num / num2, -1f) * Mathf.Sign(m_speed);
			if ((m_speed < 0f && demandedForce > 0f) || (m_speed > 0f && demandedForce < 0f))
			{
				num3 = Mathf.Clamp(num3 + demandedForce, 0f - maxForce, maxForce);
			}
			return num3;
		}

		private void ComputeBrakeValues(WheelData wd, BrakeMode mode, float maxSlip, float maxRatio, out float brakeSlip, out float brakeRatio)
		{
			if (mode == BrakeMode.Slip)
			{
				brakeSlip = maxSlip;
				brakeRatio = 1f;
			}
			else
			{
				brakeSlip = Mathf.Abs(wd.localVelocity.y);
				brakeRatio = maxRatio;
			}
		}

		private void UpdateTransform(WheelData wd, float deltaTime)
		{
			if (wd.wheel.wheelTransform != null || wd.wheel.caliperTransform != null)
			{
				if (!wd.collider.enabled || !wd.collider.gameObject.activeInHierarchy)
				{
					if ((bool)wd.wheel.wheelTransform)
					{
						wd.wheel.wheelTransform.gameObject.SetActive(value: false);
					}
					if ((bool)wd.wheel.caliperTransform)
					{
						wd.wheel.caliperTransform.gameObject.SetActive(value: false);
					}
					return;
				}
				float num = wd.angularVelocity * deltaTime;
				if (invertVisualWheelSpinDirection)
				{
					num = 0f - num;
				}
				wd.angularPosition = (wd.angularPosition + num) % (Mathf.PI * 2f);
				float num2;
				if (wheelPositionMode == PositionMode.Fast)
				{
					num2 = wd.collider.suspensionDistance * (1f - wd.suspensionCompression) + wd.collider.radius * 0.05f;
					wd.rayHit.point = wd.hit.point;
					wd.rayHit.normal = wd.hit.normal;
				}
				else if (Physics.Raycast(wd.origin, -wd.transform.up, out wd.rayHit, wd.collider.suspensionDistance + wd.collider.radius, -5, QueryTriggerInteraction.Ignore))
				{
					if (Physics.GetIgnoreLayerCollision(wd.collider.gameObject.layer, wd.rayHit.collider.gameObject.layer))
					{
						num2 = wd.collider.suspensionDistance * (1f - wd.suspensionCompression) + wd.collider.radius * 0.05f;
						wd.rayHit.point = wd.hit.point;
						wd.rayHit.normal = wd.hit.normal;
					}
					else
					{
						num2 = wd.rayHit.distance - wd.collider.radius * 0.95f;
					}
				}
				else
				{
					num2 = wd.collider.suspensionDistance + wd.collider.radius * 0.05f;
				}
				Vector3 position = wd.transform.position - wd.transform.up * num2;
				if (wd.wheel.caliperTransform != null)
				{
					wd.wheel.caliperTransform.gameObject.SetActive(value: true);
					wd.wheel.caliperTransform.position = position;
					wd.wheel.caliperTransform.rotation = wd.transform.rotation * Quaternion.Euler(0f, wd.steerAngle, 0f);
				}
				if (wd.wheel.wheelTransform != null)
				{
					wd.wheel.wheelTransform.gameObject.SetActive(value: true);
					if (wd.isWheelChildOfCaliper)
					{
						wd.wheel.wheelTransform.localRotation = Quaternion.Euler(wd.angularPosition * 57.29578f, 0f, 0f);
						return;
					}
					wd.wheel.wheelTransform.position = position;
					wd.wheel.wheelTransform.rotation = wd.transform.rotation * Quaternion.Euler(wd.angularPosition * 57.29578f, wd.steerAngle, 0f);
				}
			}
			else
			{
				wd.rayHit.point = wd.hit.point;
				wd.rayHit.normal = wd.hit.normal;
			}
		}

		private void UpdateGroundMaterialCached(PhysicMaterial colliderMaterial, ref PhysicMaterial cachedMaterial, ref GroundMaterial groundMaterial)
		{
			if (m_groundMaterialManager != null && colliderMaterial != cachedMaterial)
			{
				cachedMaterial = colliderMaterial;
				groundMaterial = m_groundMaterialManager.GetGroundMaterial(colliderMaterial);
			}
		}

		public void ResetVehicle()
		{
			Vector3 localEulerAngles = base.transform.localEulerAngles;
			m_rigidbody.MoveRotation(Quaternion.Euler(0f, localEulerAngles.y, 0f));
			m_rigidbody.MovePosition(m_rigidbody.position + Vector3.up * 1.6f);
			m_rigidbody.velocity = Vector3.zero;
			m_rigidbody.angularVelocity = Vector3.zero;
		}

		private void FindColliders()
		{
			Collider[] componentsInChildren = GetComponentsInChildren<Collider>(includeInactive: true);
			List<Collider> list = new List<Collider>();
			Collider[] array = componentsInChildren;
			foreach (Collider collider in array)
			{
				if (!collider.isTrigger && !(collider is WheelCollider))
				{
					list.Add(collider);
				}
			}
			m_colliders = list.ToArray();
			m_colLayers = new int[m_colliders.Length];
		}

		private void DisableCollidersRaycast()
		{
			int i = 0;
			for (int num = m_colliders.Length; i < num; i++)
			{
				GameObject gameObject = m_colliders[i].gameObject;
				m_colLayers[i] = gameObject.layer;
				gameObject.layer = 2;
			}
		}

		private void EnableCollidersRaycast()
		{
			int i = 0;
			for (int num = m_colliders.Length; i < num; i++)
			{
				m_colliders[i].gameObject.layer = m_colLayers[i];
			}
		}

		public Vector3 RaycastOthers(Vector3 from, Vector3 to, int layerMask = -5)
		{
			Vector3 direction = to - from;
			DisableCollidersRaycast();
			RaycastHit hitInfo;
			bool num = Physics.Raycast(from, direction, out hitInfo, direction.magnitude, layerMask, QueryTriggerInteraction.Ignore);
			EnableCollidersRaycast();
			if (!num)
			{
				return to;
			}
			return hitInfo.point;
		}

		public float SphereRaycastOthers(Vector3 origin, Vector3 direction, float radius, float maxDistance, int layerMask = -5)
		{
			DisableCollidersRaycast();
			RaycastHit hitInfo;
			bool num = Physics.SphereCast(origin, radius, direction, out hitInfo, maxDistance, layerMask, QueryTriggerInteraction.Ignore);
			EnableCollidersRaycast();
			if (!num)
			{
				return maxDistance;
			}
			return hitInfo.distance;
		}

		private float GetWheelForceDistance(WheelCollider col)
		{
			return m_rigidbody.centerOfMass.y - m_transform.InverseTransformPoint(col.transform.position).y + col.radius + (1f - col.suspensionSpring.targetPosition) * col.suspensionDistance;
		}

		private void UpdateWheelCollider(WheelCollider col)
		{
			if (col.enabled)
			{
				JointSpring suspensionSpring = col.suspensionSpring;
				float num = (0f - col.sprungMass) * Physics.gravity.y;
				float num2 = num / suspensionSpring.spring;
				suspensionSpring.targetPosition = Mathf.Clamp01(num2 / col.suspensionDistance);
				float num3 = num / col.suspensionDistance;
				if (suspensionSpring.spring < num3)
				{
					suspensionSpring.spring = num3;
				}
				col.suspensionSpring = suspensionSpring;
			}
		}

		private void SetupWheelCollider(WheelCollider col)
		{
			m_colliderFriction.stiffness = 0f;
			col.sidewaysFriction = m_colliderFriction;
			col.forwardFriction = m_colliderFriction;
			col.motorTorque = 1E-05f;
		}

		private void UpdateWheelSleep(WheelData wd)
		{
			if (wd.localVelocity.magnitude < sleepVelocity && Time.time - m_lastStrongImpactTime > 0.2f && ((wd.isBraking && wd.rawTireForce.y >= Mathf.Abs(wd.localRigForce.y) && wd.rawTireForce.x >= Mathf.Abs(wd.localRigForce.x)) || (m_usesHandbrake && handbrakeInput > 0.1f)))
			{
				wd.collider.motorTorque = 0f;
			}
			else
			{
				wd.collider.motorTorque = 1E-05f;
			}
		}

		private VehicleFrame ComputeVehicleFrame()
		{
			float num = 0f;
			int num2 = 0;
			Wheel[] array = wheels;
			foreach (Wheel wheel in array)
			{
				if (wheel.wheelCollider != null)
				{
					num += base.transform.InverseTransformPoint(wheel.wheelCollider.transform.TransformPoint(wheel.wheelCollider.center)).z;
					num2++;
				}
			}
			if (num2 > 0)
			{
				num /= (float)num2;
			}
			float num3 = 0f;
			float num4 = 0f;
			int num5 = 0;
			float num6 = 0f;
			float num7 = 0f;
			int num8 = 0;
			float num9 = 0f;
			int num10 = 0;
			array = wheels;
			foreach (Wheel wheel2 in array)
			{
				if (wheel2.wheelCollider != null)
				{
					Vector3 vector = base.transform.InverseTransformPoint(wheel2.wheelCollider.transform.TransformPoint(wheel2.wheelCollider.center));
					float z = vector.z;
					float num11 = Mathf.Abs(vector.x);
					if (z >= num)
					{
						num3 += z;
						num4 += num11;
						num5++;
					}
					else
					{
						num6 += z;
						num7 += num11;
						num8++;
					}
					num9 += vector.y;
					num10++;
				}
			}
			if (num5 > 0)
			{
				num3 /= (float)num5;
				num4 /= (float)num5;
			}
			if (num8 > 0)
			{
				num6 /= (float)num8;
				num7 /= (float)num8;
			}
			else
			{
				num6 = num3;
				num7 = num4;
			}
			if (num10 > 0)
			{
				num9 /= (float)num10;
			}
			return new VehicleFrame
			{
				frontPosition = num3,
				rearPosition = num6,
				baseHeight = num9,
				frontWidth = num4,
				rearWidth = num7,
				middlePoint = num
			};
		}

		private void ConfigureCenterOfMass()
		{
			if (centerOfMassMode == CenterOfMassMode.Parametric)
			{
				Vector3 vector = new Vector3(0f, m_vehicleFrame.baseHeight + centerOfMassHeightOffset, Mathf.Lerp(m_vehicleFrame.rearPosition, m_vehicleFrame.frontPosition, centerOfMassPosition));
				if (m_rigidbody.centerOfMass != vector)
				{
					m_rigidbody.centerOfMass = vector;
				}
			}
			else if (centerOfMassTransform != null)
			{
				Vector3 vector2 = m_transform.InverseTransformPoint(centerOfMassTransform.position);
				if (m_rigidbody.centerOfMass != vector2)
				{
					m_rigidbody.centerOfMass = vector2;
				}
			}
		}

		public static float GetBalancedValue(float value, float bias, float positionRatio)
		{
			float num = 1f - bias;
			return value * (positionRatio * bias + (1f - positionRatio) * num) * 2f;
		}

		public static float GetRampBalancedValue(float value, float bias, float positionRatio)
		{
			float num = Mathf.Clamp01(2f * bias);
			float num2 = Mathf.Clamp01(2f * (1f - bias));
			return value * (positionRatio * num + (1f - positionRatio) * num2);
		}

		private void OnCollisionEnter(Collision collision)
		{
			if (collision.relativeVelocity.magnitude > 4f)
			{
				m_lastStrongImpactTime = Time.time;
			}
			if (processContacts)
			{
				ProcessContacts(collision, forceImpact: true);
			}
		}

		private void OnCollisionStay(Collision collision)
		{
			if (processContacts)
			{
				ProcessContacts(collision, forceImpact: false);
			}
		}

		private void ProcessContacts(Collision col, bool forceImpact)
		{
			int num = 0;
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			int num2 = 0;
			int num3 = 0;
			Vector3 zero3 = Vector3.zero;
			Vector3 zero4 = Vector3.zero;
			int num4 = 0;
			float num5 = impactMinSpeed * impactMinSpeed;
			ContactPoint[] contacts = col.contacts;
			for (int i = 0; i < contacts.Length; i++)
			{
				ContactPoint contactPoint = contacts[i];
				Collider otherCollider = contactPoint.otherCollider;
				int num6 = 0;
				UpdateGroundMaterialCached(otherCollider.sharedMaterial, ref m_lastImpactedMaterial, ref m_impactedGroundMaterial);
				if (m_impactedGroundMaterial != null)
				{
					num6 = ((m_impactedGroundMaterial.surfaceType == GroundMaterial.SurfaceType.Hard) ? 1 : (-1));
				}
				Vector3 pointVelocity = m_rigidbody.GetPointVelocity(contactPoint.point);
				if (otherCollider.attachedRigidbody != null)
				{
					pointVelocity -= otherCollider.attachedRigidbody.GetPointVelocity(contactPoint.point);
				}
				float num7 = Vector3.Dot(pointVelocity, contactPoint.normal);
				if (num7 < 0f - impactThreeshold || (forceImpact && col.relativeVelocity.sqrMagnitude > num5))
				{
					num++;
					zero += contactPoint.point;
					zero2 += col.relativeVelocity;
					num2 += num6;
					if (showCollisionGizmos)
					{
						Debug.DrawLine(contactPoint.point, contactPoint.point + CommonTools.Lin2Log(pointVelocity), Color.red);
					}
				}
				else if (num7 < impactThreeshold)
				{
					num3++;
					zero3 += contactPoint.point;
					zero4 += pointVelocity;
					num4 += num6;
					if (showCollisionGizmos)
					{
						Debug.DrawLine(contactPoint.point, contactPoint.point + CommonTools.Lin2Log(pointVelocity), Color.cyan);
					}
				}
				if (showCollisionGizmos)
				{
					Debug.DrawLine(contactPoint.point, contactPoint.point + contactPoint.normal * 0.25f, Color.yellow);
				}
			}
			if (num > 0)
			{
				float num8 = 1f / (float)num;
				zero *= num8;
				zero2 *= num8;
				m_sumImpactCount++;
				m_sumImpactPosition += m_transform.InverseTransformPoint(zero);
				m_sumImpactVelocity += m_transform.InverseTransformDirection(zero2);
				m_sumImpactHardness += num2;
			}
			if (num3 > 0)
			{
				float num9 = 1f / (float)num3;
				zero3 *= num9;
				zero4 *= num9;
				UpdateDragState(m_transform.InverseTransformPoint(zero3), m_transform.InverseTransformDirection(zero4), num4);
			}
		}

		private void HandleImpacts()
		{
			if (Time.time - m_lastImpactTime >= impactInterval && m_sumImpactCount > 0)
			{
				float num = 1f / (float)m_sumImpactCount;
				m_sumImpactPosition *= num;
				m_sumImpactVelocity *= num;
				if (onImpact != null)
				{
					current = this;
					onImpact();
					current = null;
				}
				if (showCollisionGizmos && localImpactVelocity.sqrMagnitude > 0.001f)
				{
					Debug.DrawLine(base.transform.TransformPoint(localImpactPosition), base.transform.TransformPoint(localImpactPosition) + CommonTools.Lin2Log(base.transform.TransformDirection(localImpactVelocity)), Color.red, 0.2f, depthTest: false);
				}
				m_sumImpactCount = 0;
				m_sumImpactPosition = Vector3.zero;
				m_sumImpactVelocity = Vector3.zero;
				m_sumImpactHardness = 0;
				m_lastImpactTime = Time.time + impactInterval * UnityEngine.Random.Range(0f - impactIntervalRandom, impactIntervalRandom);
			}
		}

		private void UpdateDragState(Vector3 dragPosition, Vector3 dragVelocity, int dragHardness)
		{
			if (dragVelocity.sqrMagnitude > 0.001f)
			{
				m_localDragPosition = Vector3.Lerp(m_localDragPosition, dragPosition, 10f * Time.deltaTime);
				m_localDragVelocity = Vector3.Lerp(m_localDragVelocity, dragVelocity, 20f * Time.deltaTime);
				m_localDragHardness = dragHardness;
			}
			else
			{
				m_localDragVelocity = Vector3.Lerp(m_localDragVelocity, Vector3.zero, 10f * Time.deltaTime);
			}
			if (showCollisionGizmos && localDragVelocity.sqrMagnitude > 0.001f)
			{
				Debug.DrawLine(base.transform.TransformPoint(localDragPosition), base.transform.TransformPoint(localDragPosition) + CommonTools.Lin2Log(base.transform.TransformDirection(localDragVelocity)), Color.cyan, 0.05f, depthTest: false);
			}
		}

		[ContextMenu("Adjust WheelColliders to their meshes")]
		private void AdjustWheelColliders()
		{
			Wheel[] array = wheels;
			foreach (Wheel wheel in array)
			{
				if (wheel.wheelCollider != null)
				{
					AdjustColliderToWheelMesh(wheel.wheelCollider, wheel.wheelTransform);
				}
			}
		}

		private static void AdjustColliderToWheelMesh(WheelCollider wheelCollider, Transform wheelTransform)
		{
			if (wheelTransform == null)
			{
				Debug.LogError(wheelCollider.gameObject.name + ": A Wheel transform is required");
				return;
			}
			wheelCollider.transform.position = wheelTransform.position + wheelTransform.up * wheelCollider.suspensionDistance * 0.5f;
			wheelCollider.transform.rotation = wheelTransform.rotation;
			MeshFilter[] componentsInChildren = wheelTransform.GetComponentsInChildren<MeshFilter>();
			if (componentsInChildren == null || componentsInChildren.Length == 0)
			{
				Debug.LogWarning(wheelTransform.gameObject.name + ": Couldn't calculate radius. There are no meshes in the Wheel transform or its children");
				return;
			}
			Bounds scaledBounds = GetScaledBounds(componentsInChildren[0]);
			int i = 1;
			for (int num = componentsInChildren.Length; i < num; i++)
			{
				Bounds scaledBounds2 = GetScaledBounds(componentsInChildren[i]);
				scaledBounds.Encapsulate(scaledBounds2.min);
				scaledBounds.Encapsulate(scaledBounds2.max);
			}
			if (Mathf.Abs(scaledBounds.extents.y - scaledBounds.extents.z) > 0.01f)
			{
				Debug.LogWarning(wheelTransform.gameObject.name + ": The Wheel mesh might not be a correct wheel. The calculated radius is different along forward and vertical axis.");
			}
			wheelCollider.radius = scaledBounds.extents.y;
		}

		private static Bounds GetScaledBounds(MeshFilter meshFilter)
		{
			Bounds bounds = meshFilter.sharedMesh.bounds;
			Vector3 lossyScale = meshFilter.transform.lossyScale;
			bounds.max = Vector3.Scale(bounds.max, lossyScale);
			bounds.min = Vector3.Scale(bounds.min, lossyScale);
			return bounds;
		}

		[ContextMenu("Convert Center of Mass from Transform to Parametric")]
		private void FromTransformToParametricCoM()
		{
			if (centerOfMassTransform != null)
			{
				VehicleFrame vehicleFrame = ComputeVehicleFrame();
				Vector3 vector = base.transform.InverseTransformPoint(centerOfMassTransform.position);
				centerOfMassPosition = Mathf.InverseLerp(vehicleFrame.rearPosition, vehicleFrame.frontPosition, vector.z);
				centerOfMassHeightOffset = vector.y - vehicleFrame.baseHeight;
				centerOfMassMode = CenterOfMassMode.Parametric;
			}
		}
	}
}

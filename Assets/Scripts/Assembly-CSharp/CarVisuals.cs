using System;
using System.Linq;
using EVP;
using UnityEngine;

public class CarVisuals : bs
{
	public Transform PivotFL;

	public Transform PivotFR;

	public Transform PivotRL;

	public Transform PivotRR;

	public Transform MeshFL;

	public Transform MeshFR;

	public Transform MeshRL;

	public Transform MeshRR;

	public Transform SteeringWheel;

	public Collider[] ignoredColliders;

	public float forwardSkidmarksBegin = 1.5f;

	public float forwardSkidmarksRange = 1f;

	public float sidewaysSkidmarksBegin = 1.5f;

	public float sidewaysSkidmarksRange = 1f;

	public float skidmarksWidth = 0.275f;

	public float skidmarksOffset;

	public bool alwaysDrawSkidmarks;

	public float forwardSmokeBegin = 5f;

	public float forwardSmokeRange = 3f;

	public float sidewaysSmokeBegin = 4f;

	public float sidewaysSmokeRange = 3f;

	public float smokeStartTime = 2f;

	public float smokePeakTime = 8f;

	public float smokeMaxTime = 10f;

	public float wheelGroundedBias = 0.02f;

	public int steeringWheelMax = 520;

	public float impactThreeshold = 0.6f;

	public float impactInterval = 0.2f;

	public float impactIntervalRandom = 0.4f;

	public float impactMinSpeed = 2f;

	public bool disableRaycast;

	public bool disableWheelVisuals;

	[HideInInspector]
	public float spinRateFL;

	[HideInInspector]
	public float spinRateFR;

	[HideInInspector]
	public float spinRateRL;

	[HideInInspector]
	public float spinRateRR;

	[HideInInspector]
	public float skidValueFL;

	[HideInInspector]
	public float skidValueFR;

	[HideInInspector]
	public float skidValueRL;

	[HideInInspector]
	public float skidValueRR;

	[HideInInspector]
	public float suspensionStressFL;

	[HideInInspector]
	public float suspensionStressFR;

	[HideInInspector]
	public float suspensionStressRL;

	[HideInInspector]
	public float suspensionStressRR;

	[HideInInspector]
	public Vector3 localImpactPosition = Vector3.zero;

	[HideInInspector]
	public Vector3 localImpactVelocity = Vector3.zero;

	[HideInInspector]
	public bool localImpactSoftSurface;

	[HideInInspector]
	public Vector3 localDragPosition = Vector3.zero;

	[HideInInspector]
	public Vector3 localDragVelocity = Vector3.zero;

	[HideInInspector]
	public bool localDragSoftSurface;

	[HideInInspector]
	public Vector3 localDragPositionDiscrete = Vector3.zero;

	[HideInInspector]
	public Vector3 localDragVelocityDiscrete = Vector3.zero;

	private VehicleController m_vehicle;

	private Skidmarks m_skidmarks;

	public WheelVisualData[] m_wheelData;

	private int m_sumImpactCount;

	private int m_sumImpactCountSoft;

	private Vector3 m_sumImpactPosition = Vector3.zero;

	private Vector3 m_sumImpactVelocity = Vector3.zero;

	private float m_lastImpactTime;

	public AccessTime<Player> colidesWith = new AccessTime<Player>
	{
		frameCount = 10
	};

	private bool isEnabled
	{
		get
		{
			if (m_vehicle.pl == bs._Player || bs.highQuality)
			{
				return bs._AutoQuality.skidmarks;
			}
			return false;
		}
	}

	private void Awake()
	{
		Transform[] componentsInChildren = base.transform.GetComponentsInChildren<Transform>();
		m_vehicle = GetComponent<VehicleController>();
		if (!MeshFL)
		{
			m_vehicle.CenterOfMass = componentsInChildren.FirstOrDefault((Transform a) => a.name == "CoM");
			m_vehicle.WheelFL = componentsInChildren.FirstOrDefault((Transform a) => a.name == "WheelFL").GetComponent<CarWheel>();
			m_vehicle.WheelFR = componentsInChildren.FirstOrDefault((Transform a) => a.name == "WheelFR").GetComponent<CarWheel>();
			m_vehicle.WheelRL = componentsInChildren.FirstOrDefault((Transform a) => a.name == "WheelRL").GetComponent<CarWheel>();
			m_vehicle.WheelRR = componentsInChildren.FirstOrDefault((Transform a) => a.name == "WheelRR").GetComponent<CarWheel>();
			MeshFL = componentsInChildren.FirstOrDefault((Transform a) => a.name == "fl");
			MeshFR = componentsInChildren.FirstOrDefault((Transform a) => a.name == "fr");
			MeshRL = componentsInChildren.FirstOrDefault((Transform a) => a.name == "rl");
			MeshRR = componentsInChildren.FirstOrDefault((Transform a) => a.name == "rr");
		}
		if (!PivotFL)
		{
			PivotFL = InitWheel(MeshFL, m_vehicle.WheelFL.transform.position);
			PivotFR = InitWheel(MeshFR, m_vehicle.WheelFR.transform.position);
			PivotRL = InitWheel(MeshRL, m_vehicle.WheelRL.transform.position);
			PivotRR = InitWheel(MeshRR, m_vehicle.WheelRR.transform.position);
		}
	}

	private Transform InitWheel(Transform b, Vector3 pos)
	{
		Transform transform = new GameObject(b.name + " pivot").transform;
		transform.position = b.position;
		transform.rotation = base.transform.rotation;
		transform.parent = b.transform.parent;
		b.transform.parent = transform;
		return transform;
	}

	private void Start()
	{
		m_skidmarks = bs._Game.skidmarks;
		m_wheelData = new WheelVisualData[4];
		for (int i = 0; i < 4; i++)
		{
			m_wheelData[i] = new WheelVisualData();
		}
		m_wheelData[0].colliderOffset = base.transform.InverseTransformDirection(PivotFL.position - m_vehicle.WheelFL.transform.position).x;
		m_wheelData[1].colliderOffset = base.transform.InverseTransformDirection(PivotFR.position - m_vehicle.WheelFR.transform.position).x;
		m_wheelData[2].colliderOffset = base.transform.InverseTransformDirection(PivotRL.position - m_vehicle.WheelRL.transform.position).x;
		m_wheelData[3].colliderOffset = base.transform.InverseTransformDirection(PivotRR.position - m_vehicle.WheelRR.transform.position).x;
		m_wheelData[0].skidmarkOffset = m_wheelData[0].colliderOffset - skidmarksOffset;
		m_wheelData[1].skidmarkOffset = m_wheelData[1].colliderOffset + skidmarksOffset;
		m_wheelData[2].skidmarkOffset = m_wheelData[2].colliderOffset - skidmarksOffset;
		m_wheelData[3].skidmarkOffset = m_wheelData[3].colliderOffset + skidmarksOffset;
		MeshFL.localPosition += base.transform.InverseTransformDirection(PivotFL.position - m_vehicle.WheelFL.transform.position).z * Vector3.forward;
		MeshFR.localPosition += base.transform.InverseTransformDirection(PivotFR.position - m_vehicle.WheelFR.transform.position).z * Vector3.forward;
		MeshRL.localPosition += base.transform.InverseTransformDirection(PivotRL.position - m_vehicle.WheelRL.transform.position).z * Vector3.forward;
		MeshRR.localPosition += base.transform.InverseTransformDirection(PivotRR.position - m_vehicle.WheelRR.transform.position).z * Vector3.forward;
	}

	private void Update()
	{
		DoWheelVisuals(m_vehicle.WheelFL, MeshFL, PivotFL, m_wheelData[0]);
		DoWheelVisuals(m_vehicle.WheelFR, MeshFR, PivotFR, m_wheelData[1]);
		DoWheelVisuals(m_vehicle.WheelRL, MeshRL, PivotRL, m_wheelData[2]);
		DoWheelVisuals(m_vehicle.WheelRR, MeshRR, PivotRR, m_wheelData[3]);
		spinRateFL = m_wheelData[0].angularVelocity;
		spinRateFR = m_wheelData[1].angularVelocity;
		spinRateRL = m_wheelData[2].angularVelocity;
		spinRateRR = m_wheelData[3].angularVelocity;
		skidValueFL = m_wheelData[0].skidValue;
		skidValueFR = m_wheelData[1].skidValue;
		skidValueRL = m_wheelData[2].skidValue;
		skidValueRR = m_wheelData[3].skidValue;
		suspensionStressFL = m_wheelData[0].suspensionStress;
		suspensionStressFR = m_wheelData[1].suspensionStress;
		suspensionStressRL = m_wheelData[2].suspensionStress;
		suspensionStressRR = m_wheelData[3].suspensionStress;
		ProcessImpacts();
		ProcessDrags(Vector3.zero, Vector3.zero, dragSoftSurface: false);
		float steerL = m_vehicle.getSteerL();
		float steerR = m_vehicle.getSteerR();
		Collider[] array = ignoredColliders;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.layer = 2;
		}
		DoWheelPosition(m_vehicle.WheelFL, PivotFL, steerL, m_wheelData[0]);
		DoWheelPosition(m_vehicle.WheelFR, PivotFR, steerR, m_wheelData[1]);
		DoWheelPosition(m_vehicle.WheelRL, PivotRL, 0f, m_wheelData[2]);
		DoWheelPosition(m_vehicle.WheelRR, PivotRR, 0f, m_wheelData[3]);
		array = ignoredColliders;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.layer = Layer.car;
		}
		if ((bool)SteeringWheel)
		{
			float num = ((!((double)m_vehicle.steerInput >= 0.0)) ? steerL : steerR);
			Vector3 localEulerAngles = SteeringWheel.localEulerAngles;
			localEulerAngles.z = (float)(-steeringWheelMax) * num / m_vehicle.steerMax;
			SteeringWheel.localEulerAngles = localEulerAngles;
		}
	}

	private static bool IsHardSurface(Collider col)
	{
		if ((bool)col.sharedMaterial)
		{
			return col.attachedRigidbody != null;
		}
		return true;
	}

	private static bool IsStaticSurface(Collider col)
	{
		return !col.attachedRigidbody;
	}

	private void DoWheelVisuals(CarWheel Wheel, Transform Graphic, Transform Pivot, WheelVisualData wheelData)
	{
		WheelHit hit = default(WheelHit);
		WheelCollider wheelCollider = Wheel.getWheelCollider();
		if (!disableWheelVisuals && wheelCollider.GetGroundHit(out hit))
		{
			wheelData.suspensionStress = hit.force - wheelData.lastSuspensionForce;
			wheelData.lastSuspensionForce = hit.force;
			wheelData.wheelVelocity = base.rigidbody.GetPointVelocity(hit.point);
			if ((bool)hit.collider.attachedRigidbody)
			{
				wheelData.wheelVelocity -= hit.collider.attachedRigidbody.GetPointVelocity(hit.point);
			}
			wheelData.groundSpeed = Pivot.transform.InverseTransformDirection(wheelData.wheelVelocity);
			wheelData.groundSpeed.y = 0f;
			float forwardPeakSlip = Wheel.getForwardPeakSlip();
			float forwardMaxSlip = Wheel.getForwardMaxSlip();
			float motorInput = Wheel.motorInput;
			float brakeInput = Wheel.brakeInput;
			float num = Mathf.Abs(motorInput) - Mathf.Max(brakeInput);
			float num3;
			if (num >= 0f)
			{
				float num2 = num - forwardPeakSlip;
				if (num2 > 0f)
				{
					num3 = Mathf.Abs(wheelData.groundSpeed.z) + num2;
					if (motorInput < 0f)
					{
						num3 = 0f - num3;
					}
				}
				else
				{
					num3 = wheelData.groundSpeed.z;
				}
			}
			else
			{
				float num4 = Mathf.InverseLerp(forwardMaxSlip, forwardPeakSlip, 0f - num);
				num3 = wheelData.groundSpeed.z * num4;
			}
			if (m_vehicle.serviceMode)
			{
				num3 = RpmToMs(wheelCollider.rpm, wheelCollider.radius * Wheel.transform.lossyScale.y);
			}
			wheelData.angularVelocity = num3 / (wheelCollider.radius * Wheel.transform.lossyScale.y);
			if (wheelData.lastSkidmark != -1 && wheelData.skidmarkTime < Time.fixedDeltaTime)
			{
				wheelData.skidmarkTime += Time.deltaTime;
			}
			else
			{
				bool num5 = IsHardSurface(hit.collider);
				bool flag = IsStaticSurface(hit.collider);
				float num6 = wheelData.skidmarkTime;
				if (num6 == 0f)
				{
					num6 = Time.deltaTime;
				}
				wheelData.skidmarkTime = 0f;
				float a = Mathf.InverseLerp(forwardSkidmarksBegin, forwardSkidmarksBegin + forwardSkidmarksRange, Mathf.Abs(Wheel.getForwardSlipRatio()));
				float b = Mathf.InverseLerp(sidewaysSkidmarksBegin, sidewaysSkidmarksBegin + sidewaysSkidmarksRange, Mathf.Abs(Wheel.getSidewaysSlipRatio()));
				wheelData.skidValue = Mathf.Max(a, b);
				float num7 = Mathf.Min(forwardSkidmarksBegin, 2f);
				if (num < 0f && Mathf.Abs(Wheel.getForwardSlipRatio()) >= num7)
				{
					a = Mathf.InverseLerp(forwardSkidmarksBegin, forwardSkidmarksBegin + forwardSkidmarksRange, Mathf.Abs(wheelData.groundSpeed.z + num7));
					wheelData.skidValue = Mathf.Max(a, b);
				}
				if (num5)
				{
					float num8 = Mathf.Clamp01(hit.force / wheelCollider.suspensionSpring.spring);
					wheelData.skidValue *= num8;
					float num9 = wheelData.skidValue;
					if (alwaysDrawSkidmarks && wheelData.groundSpeed.magnitude > 0.01f)
					{
						num9 = num8;
					}
					if (num9 > 0f)
					{
						if (flag && (bool)m_skidmarks && isEnabled)
						{
							wheelData.lastSkidmark = m_skidmarks.AddSkidMark(hit.point + wheelData.wheelVelocity * num6 + base.transform.right * wheelData.skidmarkOffset, hit.normal, num9, skidmarksWidth, wheelData.lastSkidmark);
						}
						else
						{
							wheelData.lastSkidmark = -1;
						}
					}
					else
					{
						wheelData.lastSkidmark = -1;
					}
				}
				else
				{
					wheelData.skidValue = 0f - Mathf.Max(Mathf.Abs(wheelData.angularVelocity) * wheelCollider.radius * Wheel.transform.lossyScale.y, wheelData.groundSpeed.magnitude);
					wheelData.lastSkidmark = -1;
				}
				if (num5)
				{
					a = Mathf.InverseLerp(forwardSmokeBegin, forwardSmokeBegin + forwardSmokeRange, Mathf.Abs(Wheel.getForwardSlipRatio()));
					b = Mathf.InverseLerp(sidewaysSmokeBegin, sidewaysSmokeBegin + sidewaysSmokeRange, Mathf.Abs(Wheel.getSidewaysSlipRatio())) * Wheel.getDriftFactor();
				}
				else
				{
					a = 0f;
					b = 0f;
				}
				float num10 = Mathf.Max(a, b);
				float num11 = wheelData.skidSmokeIntensity;
				if (b > 0f && num11 < b * smokePeakTime)
				{
					num11 = b * smokePeakTime;
				}
				float num12 = Mathf.Min(forwardSmokeBegin, 2f);
				if (num5 && num < 0f && Mathf.Abs(Wheel.getForwardSlipRatio()) >= num12)
				{
					a = Mathf.InverseLerp(forwardSmokeBegin, forwardSmokeBegin + forwardSmokeRange, Mathf.Abs(wheelData.groundSpeed.z + num12));
					num10 = Mathf.Max(a, b);
					if (num11 < smokeStartTime)
					{
						num11 = smokeStartTime;
					}
				}
				num11 = ((!(num10 > 0f)) ? (num11 - num6) : (num11 + num6));
				if (num11 >= smokeMaxTime)
				{
					num11 = smokeMaxTime;
				}
				else if (num11 < 0f)
				{
					num11 = 0f;
				}
				num10 *= Mathf.InverseLerp(smokeStartTime, smokePeakTime, num11);
				Vector3 skidSmokePos = hit.point + base.transform.up * wheelCollider.radius * Wheel.transform.lossyScale.y * 0.5f + base.transform.right * wheelData.skidmarkOffset;
				if (num10 > 0f)
				{
				}
				wheelData.skidSmokeTime = Time.time;
				wheelData.skidSmokePos = skidSmokePos;
				wheelData.skidSmokeIntensity = num11;
			}
		}
		else
		{
			wheelData.angularVelocity = wheelCollider.rpm * 6f * (Mathf.PI / 180f);
			wheelData.suspensionStress = 0f - wheelData.lastSuspensionForce;
			wheelData.lastSuspensionForce = 0f;
			wheelData.skidValue = 0f;
			wheelData.lastSkidmark = -1;
			wheelData.skidSmokeTime = Time.time;
			wheelData.skidSmokePos = Wheel.transform.position - Wheel.transform.up * ((wheelCollider.suspensionDistance + wheelCollider.radius * 0.5f) * Wheel.transform.lossyScale.y) + base.transform.right * wheelData.skidmarkOffset;
			wheelData.skidSmokeIntensity -= Time.deltaTime;
		}
		Graphic.Rotate(wheelData.angularVelocity * 57.29578f * Time.deltaTime, 0f, 0f);
	}

	private void DoWheelPosition(CarWheel Wheel, Transform WheelMesh, float steerAngle, WheelVisualData wheelData)
	{
		Vector3 position = Vector3.zero;
		bool flag = false;
		WheelCollider wheelCollider = Wheel.getWheelCollider();
		if (!disableRaycast)
		{
			RaycastHit hitInfo = default(RaycastHit);
			if (Physics.Raycast(Wheel.transform.position, -Wheel.transform.up, out hitInfo, (wheelCollider.suspensionDistance + wheelCollider.radius) * Wheel.transform.lossyScale.y, Layer.levelMask))
			{
				position = hitInfo.point + Wheel.transform.up * (wheelCollider.radius * Wheel.transform.lossyScale.y - wheelGroundedBias) + base.transform.right * wheelData.colliderOffset;
				flag = true;
			}
		}
		else
		{
			WheelHit hit = default(WheelHit);
			if (wheelCollider.GetGroundHit(out hit))
			{
				position = hit.point + Wheel.transform.up * (wheelCollider.radius * Wheel.transform.lossyScale.y - wheelGroundedBias) + base.transform.right * wheelData.colliderOffset;
				flag = true;
			}
		}
		if (flag)
		{
			WheelMesh.position = position;
		}
		else
		{
			WheelMesh.position = Wheel.transform.position - Wheel.transform.up * (wheelCollider.suspensionDistance * Wheel.transform.lossyScale.y + wheelGroundedBias) + base.transform.right * wheelData.colliderOffset;
		}
		Vector3 localEulerAngles = WheelMesh.localEulerAngles;
		localEulerAngles.y = Wheel.transform.localEulerAngles.y + steerAngle;
		localEulerAngles.z = Wheel.transform.localEulerAngles.z;
		WheelMesh.localEulerAngles = localEulerAngles;
	}

	private float RpmToMs(float Rpm, float Radius)
	{
		return Mathf.PI * Radius * Rpm / 30f;
	}

	private float MsToRpm(float Ms, float Radius)
	{
		return 30f * Ms / (Mathf.PI * Radius);
	}

	private void ProcessImpacts()
	{
		if (Time.time - m_lastImpactTime >= impactInterval && m_sumImpactCount > 0)
		{
			localImpactPosition = m_sumImpactPosition / m_sumImpactCount;
			localImpactVelocity = m_sumImpactVelocity;
			localImpactSoftSurface = m_sumImpactCountSoft > m_sumImpactCount / 2;
			localDragPositionDiscrete = localDragPosition;
			localDragVelocityDiscrete = localDragVelocity;
			m_sumImpactCount = 0;
			m_sumImpactCountSoft = 0;
			m_sumImpactPosition = Vector3.zero;
			m_sumImpactVelocity = Vector3.zero;
			m_lastImpactTime = Time.time + impactInterval * UnityEngine.Random.Range(0f - impactIntervalRandom, impactIntervalRandom);
		}
		else
		{
			localImpactPosition = Vector3.zero;
			localImpactVelocity = Vector3.zero;
			localDragVelocityDiscrete = Vector3.zero;
		}
	}

	private void ProcessDrags(Vector3 dragPosition, Vector3 dragVelocity, bool dragSoftSurface)
	{
		if (dragVelocity.sqrMagnitude > 0.001f)
		{
			localDragPosition = Vector3.Lerp(localDragPosition, dragPosition, 10f * Time.deltaTime);
			localDragVelocity = Vector3.Lerp(localDragVelocity, dragVelocity, 20f * Time.deltaTime);
			localDragSoftSurface = dragSoftSurface;
		}
		else
		{
			localDragVelocity = Vector3.Lerp(localDragVelocity, Vector3.zero, 10f * Time.deltaTime);
		}
	}

	private void ProcessContacts(Collision col, bool forceImpact)
	{
		int num = 0;
		int num2 = 0;
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		int num3 = 0;
		int num4 = 0;
		Vector3 zero3 = Vector3.zero;
		Vector3 zero4 = Vector3.zero;
		float num5 = impactMinSpeed * impactMinSpeed;
		ContactPoint[] contacts = col.contacts;
		for (int i = 0; i < contacts.Length; i++)
		{
			ContactPoint contactPoint = contacts[i];
			Collider collider = contactPoint.thisCollider;
			Collider collider2 = contactPoint.otherCollider;
			if (collider == null || collider.attachedRigidbody != base.rigidbody)
			{
				collider = contactPoint.otherCollider;
				collider2 = contactPoint.thisCollider;
			}
			if (collider.GetType() == typeof(WheelCollider) || collider2.GetType() == typeof(WheelCollider))
			{
				continue;
			}
			Vector3 pointVelocity = base.rigidbody.GetPointVelocity(contactPoint.point);
			if ((bool)collider2 && (bool)collider2.attachedRigidbody)
			{
				pointVelocity -= collider2.attachedRigidbody.GetPointVelocity(contactPoint.point);
			}
			float num6 = Vector3.Dot(pointVelocity, contactPoint.normal);
			if (num6 < 0f - impactThreeshold || (forceImpact && col.relativeVelocity.sqrMagnitude > num5))
			{
				num++;
				zero += contactPoint.point;
				zero2 += col.relativeVelocity;
				if ((bool)collider2 && !IsHardSurface(collider2))
				{
					num2++;
				}
			}
			else if (num6 < impactThreeshold)
			{
				num3++;
				zero3 += contactPoint.point;
				zero4 += pointVelocity;
				if ((bool)collider2 && !IsHardSurface(collider2))
				{
					num4++;
				}
			}
		}
		if (num > 0)
		{
			zero /= (float)num;
			zero2 /= (float)num;
			m_sumImpactCount++;
			m_sumImpactPosition += base.transform.InverseTransformPoint(zero);
			m_sumImpactVelocity += base.transform.InverseTransformDirection(zero2);
			if (num2 > num / 2)
			{
				m_sumImpactCountSoft++;
			}
		}
		if (num3 > 0)
		{
			zero3 /= (float)num3;
			zero4 /= (float)num3;
			ProcessDrags(base.transform.InverseTransformPoint(zero3), base.transform.InverseTransformDirection(zero4), num4 > num3 / 2);
		}
	}

	private static float Lin2Log(float value)
	{
		return Mathf.Log(Mathf.Abs(value) + 1f) * Mathf.Sign(value);
	}

	private static Vector3 Lin2Log(Vector3 value)
	{
		return Vector3.ClampMagnitude(value, Lin2Log(value.magnitude));
	}

	private void ZeroY()
	{
		base.rigidbody.velocity = new Vector3(base.rigidbody.velocity.x, Mathf.Clamp(base.rigidbody.velocity.y, 0f, -1f), base.rigidbody.velocity.z);
	}
}

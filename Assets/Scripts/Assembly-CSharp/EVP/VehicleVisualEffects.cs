using UnityEngine;

namespace EVP
{
	[RequireComponent(typeof(VehicleController))]
	public class VehicleVisualEffects : bs
	{
		[Header("Steering wheel")]
		public Transform steeringWheel;

		public float degreesOfRotation = 420f;

		[Header("Brake lights")]
		public Renderer brakesRenderer;

		public int brakesMaterialIndex;

		public Material brakesOnMaterial;

		public Material brakesOffMaterial;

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

		public float impactMinSpeed = 2f;

		public float impactThreeshold = 0.6f;

		private int m_sumImpactCountSoft;

		private Vector3 m_sumImpactPosition = Vector3.zero;

		private VehicleController cc;

		private int m_sumImpactCount;

		private Vector3 m_sumImpactVelocity = Vector3.zero;

		public float impactInterval = 0.2f;

		public float impactIntervalRandom = 0.4f;

		[HideInInspector]
		public Vector3 localImpactPosition = Vector3.zero;

		[HideInInspector]
		public Vector3 localImpactVelocity = Vector3.zero;

		[HideInInspector]
		public Vector3 localDragVelocityDiscrete = Vector3.zero;

		private float m_lastImpactTime;

		public AccessTime<Player> colidesWith = new AccessTime<Player>
		{
			frameCount = 10
		};

		private VehicleController m_vehicle;

		private bool m_prevBrakes;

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

		private static bool IsHardSurface(Collider col)
		{
			if ((bool)col.sharedMaterial)
			{
				return col.attachedRigidbody != null;
			}
			return true;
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

		private void OnEnable()
		{
			m_vehicle = GetComponent<VehicleController>();
		}

		private void Update()
		{
			ProcessImpacts();
			ProcessDrags(Vector3.zero, Vector3.zero, dragSoftSurface: false);
			if (steeringWheel != null)
			{
				Vector3 localEulerAngles = steeringWheel.localEulerAngles;
				if (m_vehicle.maxSteerAngle > 0f)
				{
					localEulerAngles.z = -0.5f * degreesOfRotation * m_vehicle.steerAngle / m_vehicle.maxSteerAngle;
				}
				else
				{
					localEulerAngles.z = 0f;
				}
				steeringWheel.localEulerAngles = localEulerAngles;
			}
			bool flag = m_vehicle.brakeInput > 0.1f;
			if (flag != m_prevBrakes)
			{
				if (brakesRenderer != null && brakesMaterialIndex >= 0 && brakesMaterialIndex < brakesRenderer.sharedMaterials.Length)
				{
					Material[] materials = brakesRenderer.materials;
					Object.Destroy(materials[brakesMaterialIndex]);
					materials[brakesMaterialIndex] = (flag ? brakesOnMaterial : brakesOffMaterial);
					brakesRenderer.materials = materials;
				}
				m_prevBrakes = flag;
			}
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
				m_lastImpactTime = Time.time + impactInterval * Random.Range(0f - impactIntervalRandom, impactIntervalRandom);
			}
			else
			{
				localImpactPosition = Vector3.zero;
				localImpactVelocity = Vector3.zero;
				localDragVelocityDiscrete = Vector3.zero;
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

		public void OnCollisionEnter(Collision collision)
		{
			ProcessContacts(collision, forceImpact: true);
			PostProcess(collision, enter: true);
		}

		public void OnCollisionStay(Collision collision)
		{
			ProcessContacts(collision, forceImpact: false);
			PostProcess(collision, enter: false);
		}

		public void PostProcess(Collision collision, bool enter)
		{
			Rigidbody rigidbody = collision.rigidbody;
			if (enter && (bool)rigidbody)
			{
				cc = rigidbody.GetComponent<VehicleController>();
			}
			if ((bool)rigidbody && (bool)cc)
			{
				float num = Mathf.Clamp((rigidbody.velocity.magnitude - base.rigidbody.velocity.magnitude) * Mathf.Max(1f, rigidbody.mass / base.rigidbody.mass), 0.5f, 2f);
				m_sumImpactVelocity *= num;
				if (!bs.android && bs._Loader.room.collFix)
				{
					base.rigidbody.angularVelocity = new Vector3(0f, base.rigidbody.angularVelocity.y, 0f);
				}
				colidesWith.value = cc.pl;
				if (enter && (colidesWith.value == bs._Player || m_vehicle.pl == bs._Player))
				{
					colidesWith.value.collisionTime = (m_vehicle.pl.collisionTime = Time.time);
				}
			}
		}
	}
}

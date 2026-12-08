using UnityEngine;

namespace EVP
{
	public class VehicleFollowInput2 : MonoBehaviour
	{
		public float steerChangeRate = 1f;

		public float throttleChangeRate = 3f;

		public float throttleForwardRandom = 0.8f;

		public float reverseThreshold = 0.1f;

		public float stuckSpeedThreshold = 0.1f;

		[Header("Target Names")]
		public string[] targetNames = new string[2] { "racer", "revo" };

		private float m_targetSteer;

		private float m_targetThrottle;

		private float m_targetBrake;

		private float m_nextThrottleTime;

		private VehicleController m_vehicle;

		private GameObject target;

		private void OnEnable()
		{
			m_vehicle = GetComponent<VehicleController>();
			SearchForTarget();
		}

		private void SearchForTarget()
		{
			GameObject gameObject = null;
			float num = float.PositiveInfinity;
			string[] array = targetNames;
			for (int i = 0; i < array.Length; i++)
			{
				GameObject gameObject2 = GameObject.Find(array[i]);
				if (!(gameObject2 == null))
				{
					float sqrMagnitude = (gameObject2.transform.position - base.transform.position).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						gameObject = gameObject2;
					}
				}
			}
			target = gameObject;
			if (target == null)
			{
				Debug.LogWarning("No target found! Expected one of: " + string.Join(", ", targetNames));
			}
		}

		private void Update()
		{
			if (target == null)
			{
				SearchForTarget();
				return;
			}
			Vector3 normalized = (target.transform.position - base.transform.position).normalized;
			float num = Vector3.SignedAngle(base.transform.forward, normalized, Vector3.up);
			m_targetSteer = Mathf.Clamp(num / 45f, -1f, 1f);
			float magnitude = m_vehicle.cachedRigidbody.velocity.magnitude;
			if (Time.time > m_nextThrottleTime)
			{
				if (magnitude < stuckSpeedThreshold && m_targetBrake < 0.001f)
				{
					if (Random.value < throttleForwardRandom)
					{
						m_targetThrottle = Random.Range(0.5f, 1f);
					}
					else
					{
						m_targetThrottle = 0f - Random.Range(0.5f, 1f);
					}
				}
				else
				{
					m_targetThrottle = 1f;
				}
				m_targetBrake = 0f;
				m_nextThrottleTime = Time.time + 1.5f;
			}
			m_vehicle.steerInput = Mathf.MoveTowards(m_vehicle.steerInput, m_targetSteer, steerChangeRate * Time.deltaTime);
			m_vehicle.throttleInput = Mathf.MoveTowards(m_vehicle.throttleInput, m_targetThrottle, throttleChangeRate * Time.deltaTime);
			m_vehicle.brakeInput = m_targetBrake;
			m_vehicle.handbrakeInput = 0f;
		}

		private void OnCollisionEnter(Collision collision)
		{
			if (base.enabled && collision.contacts.Length != 0)
			{
				float num = Vector3.Dot(base.transform.forward, collision.contacts[0].normal);
				if (num > 0.8f || num < -0.8f)
				{
					m_nextThrottleTime -= 1f;
				}
			}
		}
	}
}

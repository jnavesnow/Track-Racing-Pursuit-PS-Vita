using EVP;
using UnityEngine;

[RequireComponent(typeof(VehicleController))]
public class SimpleVehicleFollower : MonoBehaviour
{
	public string targetName = "racer";

	public float steerSensitivity = 1.5f;

	public float throttlePower = 1f;

	public float maxSteerAngle = 45f;

	public float reverseChance = 0.2f;

	public float stuckSpeedThreshold = 0.2f;

	public float throttleChangeDelay = 2f;

	private GameObject target;

	private VehicleController m_vehicle;

	private float nextThrottleTime;

	private float targetThrottle = 1f;

	private void Start()
	{
		m_vehicle = GetComponent<VehicleController>();
		target = GameObject.Find(targetName);
		if (!target)
		{
			Debug.LogWarning("SimpleVehicleFollower: Target '" + targetName + "' not found.");
		}
	}

	private void Update()
	{
		if (!target || m_vehicle == null)
		{
			return;
		}
		Vector3 normalized = (target.transform.position - base.transform.position).normalized;
		float num = Mathf.Clamp(Vector3.SignedAngle(base.transform.forward, normalized, Vector3.up) / maxSteerAngle, -1f, 1f);
		m_vehicle.steerInput = Mathf.MoveTowards(m_vehicle.steerInput, num, Time.deltaTime * steerSensitivity);
		float magnitude = m_vehicle.cachedRigidbody.velocity.magnitude;
		if (Time.time > nextThrottleTime)
		{
			if (magnitude < stuckSpeedThreshold && Random.value > reverseChance)
			{
				targetThrottle = -1f;
			}
			else
			{
				targetThrottle = 1f;
			}
			nextThrottleTime = Time.time + throttleChangeDelay;
		}
		m_vehicle.motorInput = Mathf.MoveTowards(m_vehicle.motorInput, targetThrottle, Time.deltaTime * 2f);
		m_vehicle.brakeInput = 0f;
		m_vehicle.handbrakeInput = 0f;
	}

	private void OnCollisionEnter(Collision collision)
	{
		nextThrottleTime -= 1f;
	}
}

using EVP;
using UnityEngine;

public class FollowHeading : MonoBehaviour
{
	[Range(-180f, 180f)]
	public float heading;

	private VehicleController m_vehicle;

	private void OnEnable()
	{
		m_vehicle = GetComponent<VehicleController>();
	}

	private void FixedUpdate()
	{
		float num = Mathf.Clamp(Mathf.DeltaAngle(base.transform.eulerAngles.y, heading) / m_vehicle.maxSteerAngle, -1f, 1f);
		m_vehicle.steerInput += num;
	}
}

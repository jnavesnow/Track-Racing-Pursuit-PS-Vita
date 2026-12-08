using EVP;
using UnityEngine;

public class CarDamage : bs
{
	public MeshTest meshTest;

	private VehicleVisualEffects m_CarVisuals;

	public float minForce = 1f;

	public float multiplier = 0.1f;

	private void Start()
	{
		meshTest = GetComponentInChildren<MeshTest>();
		m_CarVisuals = GetComponent<VehicleVisualEffects>();
	}

	private void Update()
	{
		Vector3 vector = Vector3.zero;
		if (m_CarVisuals.localImpactVelocity.sqrMagnitude > minForce * minForce)
		{
			vector = base.transform.TransformDirection(m_CarVisuals.localImpactVelocity) * multiplier * 0.2f;
		}
		else if (m_CarVisuals.localDragVelocityDiscrete.sqrMagnitude > minForce * minForce)
		{
			vector = base.transform.TransformDirection(m_CarVisuals.localDragVelocityDiscrete) * multiplier * 0.01f;
		}
		if (!(vector.sqrMagnitude > 0f))
		{
			return;
		}
		Vector3 point = base.transform.TransformPoint(m_CarVisuals.localImpactPosition);
		VehicleController component = base.transform.root.GetComponent<VehicleController>();
		if ((bool)component && (bool)component.pl)
		{
			vector = vector * 10f / Mathf.Max(3f, base.rigidbody.velocity.magnitude);
			Player value = m_CarVisuals.colidesWith.value;
			component.pl.OnCollision(vector, point, value);
			if (value == null || value == bs._Player || component.pl == bs._Player || bs._AutoQuality.destrQuality >= 2)
			{
				component.pl.Hit(point, vector.magnitude * (float)((!(value == bs._Player)) ? 1 : 3));
			}
		}
	}
}

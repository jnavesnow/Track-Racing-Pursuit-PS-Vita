using EVP;
using UnityEngine;

public class ForwardEvents : MonoBehaviour
{
	public WeaponMachineGun weapon;

	private ParticleCollisionEvent[] collisionEvents = new ParticleCollisionEvent[16];

	public void OnParticleCollision(GameObject other)
	{
		int safeCollisionEventSize = GetComponent<ParticleSystem>().GetSafeCollisionEventSize();
		if (collisionEvents.Length < safeCollisionEventSize)
		{
			collisionEvents = new ParticleCollisionEvent[safeCollisionEventSize];
		}
		int num = GetComponent<ParticleSystem>().GetCollisionEvents(other, collisionEvents);
		VehicleController component = other.transform.root.GetComponent<VehicleController>();
		for (int i = 0; i < num; i++)
		{
			weapon.OnCollision(collisionEvents[i], component);
		}
	}
}

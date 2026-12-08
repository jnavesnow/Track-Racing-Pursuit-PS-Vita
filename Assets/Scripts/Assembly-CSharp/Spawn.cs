using UnityEngine;

public class Spawn : bs
{
	public bool race;

	public void Start()
	{
		if (!race)
		{
			base.rot = Quaternion.LookRotation(bs.ZeroY(Random.onUnitSphere));
		}
	}

	public void OnDrawGizmos()
	{
		Gizmos.DrawIcon(base.transform.position, "spawn.psd", allowScaling: true);
		Gizmos.DrawSphere(base.transform.position, 1f);
	}
}

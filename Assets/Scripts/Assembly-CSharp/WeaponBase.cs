using UnityEngine;

public class WeaponBase : bsInput
{
	public bool slide;

	public Player pl;

	internal float bullets;

	public AudioClip draw;

	public Transform[] barrels;

	public Texture2D cursor;

	public Transform turretCannon;

	internal bool shooting;

	public AudioClip[] bulletHitSound;

	internal float shootTm = 99999f;

	public float shootInterval = 0.100111f;

	public Vector3 plPos => pl.pos;

	public virtual void SetShoot(bool b)
	{
	}

	public virtual void Shoot(int plId, Vector3 dist, Vector3 pos, Quaternion rot)
	{
	}

	public virtual void Update()
	{
		if (pl.IsMine)
		{
			bool flag = bsInput.Input2.GetKey(KeyCode.Mouse1) && bs._Game.started && (bullets > 0f || bs.isDebug);
			if (flag != shooting && shootTm > shootInterval)
			{
				pl.CallRPC(SetShoot, flag);
			}
		}
	}
}

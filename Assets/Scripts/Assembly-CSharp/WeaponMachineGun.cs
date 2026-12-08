using EVP;
using UnityEngine;

public class WeaponMachineGun : WeaponBase
{
	internal int maxBullets = 100;

	internal int bulletDecline = 35;

	public ParticleSystem[] particles;

	public Animation[] anims;

	internal new AudioSource audio;

	public float shootTime;

	public float lastTimeHit;

	public bool isMine => bs._Player == pl;

	public void Start()
	{
		audio = GetComponent<AudioSource>();
		if (audio == null)
		{
			audio = base.gameObject.AddComponent<AudioSource>();
		}
		audio.loop = true;
	}

	public override void Update()
	{
		if (!pl.IsMine)
		{
			if (pl.turretDirection != Vector3.zero)
			{
				turretCannon.forward = pl.turretDirection;
			}
		}
		else
		{
			turretCannon.rotation = base.transform.rotation;
		}
		if ((bool)bs._Game.players.TryGet(pl.TargetPlayerId))
		{
			Quaternion rotation = turretCannon.rotation;
			Player player = bs._Game.players[pl.TargetPlayerId];
			Quaternion quaternion = Quaternion.LookRotation(player.posUp - turretCannon.position);
			turretCannon.rotation = Quaternion.RotateTowards(rotation, quaternion, 5f);
			if (pl.IsMine && bs.android && Quaternion.Angle(rotation, quaternion) < (float)((!(player.distToPl < 10f)) ? 10 : 60))
			{
				Player.pressedKey.Add(KeyCode.Mouse0);
			}
		}
		if ((bullets <= 0f || pl.dead) && pl.IsMine)
		{
			Player.unpressKey.Add(KeyCode.Mouse0);
		}
		bool flag = pl.InputGetKey(KeyCode.Mouse0);
		Animation[] array = anims;
		foreach (Animation animation in array)
		{
			if (flag && !animation.isPlaying)
			{
				animation.Play();
			}
			if (!flag && animation.isPlaying)
			{
				animation.Rewind();
				animation.Sample();
				animation.Stop();
			}
		}
		ParticleSystem[] array2 = particles;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].enableEmission = flag;
		}
		if (flag)
		{
			shootTime = Time.time;
			if (isMine && bullets > 0f && bullets - Time.deltaTime * (float)bulletDecline < 0f)
			{
				bs.PlayOneShotGui(bs.res.reload, 0.4f);
			}
			bullets -= Time.deltaTime * (float)bulletDecline;
		}
		audio.enabled = flag;
		float num = Mathf.Max(bullets, maxBullets);
		if (Time.time - shootTime > 3f && bullets != num)
		{
			bullets = num;
		}
	}

	public void OnCollision(ParticleCollisionEvent h, VehicleController cc)
	{
		if (cc == pl.cc)
		{
			return;
		}
		if (!bs._AutoQuality.particles)
		{
		}
		if ((bool)cc)
		{
			cc.pl.PlayOneShot(bs.res.damageSound.Random(), 1f, true, Random.Range(0.5f, 1f));
		}
		else if (Random.Range(1, 20) == 1)
		{
			bs.PlayClipAtPoint(bs.res.ric.Random(), h.intersection);
		}
		if (Time.time - lastTimeHit > 0.12f && (bool)cc)
		{
			lastTimeHit = Time.time;
			if (cc.pl.IsMine && cc.pl.IsEnemy(pl))
			{
				cc.pl.AddLife(0f - ((!pl.pcVsAndroid) ? 10f : 7f), pl.viewId);
			}
			if (bs._AutoQuality.destrQuality >= 2 || ((pl.IsMine || cc.pl.IsMine) && bs._AutoQuality.destrQuality >= 1 && Random.Range(1, 3) == 1))
			{
				cc.pl.Hit(h.intersection, 3f, 10, skip: true);
			}
		}
	}
}


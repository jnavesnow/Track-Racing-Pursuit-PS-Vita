using UnityEngine;

public class Weapon : WeaponBase
{
	public Bullet bullet;

	public float accuracy = 0.04f;

	public float damage = 11f;

	public Light muzzleFlashLight;

	public Renderer muzzleFlash;

	public AudioClip[] shootSound;

	internal Renderer[] renderers;

	private float lastShoot;

	private int shootCount;

	private AudioSource audioSource;

	public void Start()
	{
		renderers = GetComponentsInChildren<Renderer>();
		audioSource = GetComponent<AudioSource>();
		if (audioSource == null)
		{
			audioSource = base.gameObject.AddComponent<AudioSource>();
		}
	}

	public override void Update()
	{
		if (pl.dead)
		{
			return;
		}
		base.Update();
		if (muzzleFlash != null)
		{
			muzzleFlash.enabled = Time.time - lastShoot < 0.03f;
			muzzleFlashLight.enabled = Time.time - lastShoot < 0.05f;
		}
		if (shooting && shootTm >= shootInterval)
		{
			shootTm %= shootInterval;
			lastShoot = Time.time;
			if (shootSound.Length != 0)
			{
				pl.audio.PlayOneShot(shootSound[Random.Range(0, shootSound.Length)], 1f);
			}
			if (pl.IsMine)
			{
				pl.CallRPC(Shoot, pl.TargetPlayerId, pl.distanceToCursor2, turretCannon.position, turretCannon.rotation);
			}
		}
		shootTm += Time.deltaTime;
		Renderer[] array = renderers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = bullets > 0f;
		}
	}

	public override void Shoot(int plId, Vector3 dist, Vector3 pos, Quaternion rot)
	{
		if ((plId == -1 || (bool)bs._Game.players.TryGet(plId)) && bullet != null)
		{
			shootCount++;
			bullets -= 1f;
			Bullet obj = Object.Instantiate(bullet, pos, rot);
			obj.targetPlayer = pl.TargetPlayerId;
			obj.pl = pl;
			obj.wep = this;
		}
	}

	public override void SetShoot(bool b)
	{
		shootTm = shootInterval;
		shooting = b;
	}
}

using System.Linq;
using UnityEngine;

public class Bullet : bs
{
	public float speedUp;

	private int maxSpeed2 = 150;

	public float bulletSpeed = 1500f;

	private float bulletSpeed2;

	public int maxSpeed;

	public GameObject explosion;

	public Weapon wep;

	public float randomMax;

	public Player pl;

	private Vector3 vel;

	internal float extraTime;

	internal float velm;

	public float explosionForce = 10000f;

	public float explosionRadius = 25f;

	public bool remote2;

	public int targetPlayer;

	public void Start()
	{
		pl.rocket = this;
		bulletSpeed2 = bulletSpeed + pl.velm;
		maxSpeed2 = maxSpeed + (int)pl.velm;
		float num = Random.Range(0f, randomMax);
		foreach (Transform item in base.transform)
		{
			item.position += base.transform.forward * num;
		}
		if (bs._Game.players.TryGet(targetPlayer) == bs._Player)
		{
			bs.PlayOneShotGui(bs.res.missileDetected, 2f);
		}
	}

	public void OnEnable()
	{
		vel = Vector3.zero;
		extraTime = 0f;
		velm = 0f;
	}

	public void Destroy2(GameObject obj)
	{
		Object.Destroy(obj);
	}

	public void Update()
	{
		float num = Mathf.Min(extraTime, Time.deltaTime * 3f);
		extraTime -= num;
		float num2 = Time.deltaTime + num;
		if (num2 == 0f)
		{
			return;
		}
		Player player = bs._Game.players.TryGet(targetPlayer);
		if ((bool)player)
		{
			base.rot = Quaternion.RotateTowards(base.rot, Quaternion.LookRotation(player.pos - base.pos), Time.deltaTime * 20f);
		}
		vel = base.transform.forward * bulletSpeed2 * num2;
		if (velm > 1000f)
		{
			Destroy2(base.gameObject);
		}
		velm += vel.magnitude;
		if (speedUp != 0f)
		{
			bulletSpeed2 += speedUp * num2;
			bulletSpeed2 = Mathf.Min(bulletSpeed2, maxSpeed2);
		}
		foreach (RaycastHit item in Physics.RaycastAll(base.transform.position, base.transform.forward, vel.magnitude, Layer.allmask).OrderBy(delegate(RaycastHit a)
		{
			RaycastHit raycastHit = a;
			return raycastHit.distance;
		}))
		{
			CarControl carControl = item.transform.root.GetComponent<MonoBehaviour>() as CarControl;
			Player player2 = ((!(carControl != null)) ? null : carControl.pl);
			bool flag = wep.pl == bs._Player;
			if (player2 != null && !explosion)
			{
				bool flag2;
				if (remote2)
				{
					if (flag)
					{
						goto IL_0276;
					}
					flag2 = player2.IsMine;
				}
				else
				{
					flag2 = flag;
				}
				if (flag2 && player2 != wep.pl && !player2.dead && wep.pl != null && wep.pl.IsEnemy(player2))
				{
					player2.CallRPC(player2.SetLife, player2.life - wep.damage, wep.pl.viewId);
				}
				goto IL_0276;
			}
			goto IL_02ae;
			IL_0276:
			if (player2.IsEnemy(wep.pl) && bs.checkVisible(item.point))
			{
				player2.Hit(item.point, 20f);
			}
			goto IL_02ae;
			IL_02ae:
			if (player2 != wep.pl || player2 == null)
			{
				if (explosion != null && flag)
				{
					pl.CallRPC(Explode, item.point);
				}
				if (wep.bulletHitSound.Length != 0 && bs.checkVisible(base.pos) && Vector3.Distance(bs._Player.pos, base.pos) < 100f)
				{
					AudioClip audioClip = wep.bulletHitSound[Random.Range(0, wep.bulletHitSound.Length)];
					PlayAtPosition(item.point, audioClip, (!player2 || !player2.IsMine) ? 200 : 0);
				}
			}
		}
		RaycastHit _;
		if (wep.slide && Physics.Raycast(base.pos, -base.transform.up, out _, 2f, Layer.levelMask))
		{
			base.pos += Vector3.up * Time.deltaTime * 2f;
		}
		base.transform.position += vel;
	}

	public void Explode(Vector3 hpoint)
	{
		bs._Player.rigidbody.AddExplosionForce(explosionForce * bs._Player.rigidbody.mass, hpoint + Vector3.down * 1f, explosionRadius);
		bs._Player.StartCoroutine(bs.AddMethod(new WaitForFixedUpdate(), delegate
		{
			bs._Player.ZeroY();
		}));
		float num = (explosionRadius - (hpoint - bs._Player.pos).magnitude) / explosionRadius * wep.damage;
		if (num > 0f)
		{
			bs._Player.AddLife(0f - num, wep.pl.viewId);
		}
		Destroy2(base.gameObject);
		Object.Destroy(Object.Instantiate(explosion, hpoint, Quaternion.identity), 2f);
	}

	private static void PlayAtPosition(Vector3 position, AudioClip audioClip, int priority = 200)
	{
		GameObject obj = new GameObject
		{
			hideFlags = HideFlags.HideInHierarchy
		};
		AudioSource audioSource = obj.AddComponent<AudioSource>();
		audioSource.transform.position = position;
		audioSource.clip = audioClip;
		audioSource.priority = priority;
		audioSource.volume = bs.res.volumeFactor;
		audioSource.Play();
		Object.Destroy(obj, audioClip.length * Time.timeScale);
	}
}


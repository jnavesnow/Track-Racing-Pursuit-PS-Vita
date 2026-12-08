using UnityEngine;

public class Oskolok2 : bs
{
	public AudioSource au;

	private Vector3 old;

	public Vector3 vel;

	private bool played;

	public void Start()
	{
		old = base.pos;
		int num = 5;
		Object.Destroy(GetComponent<ConstantForce>(), num);
		Object.Destroy(base.rigidbody, num);
		Object.Destroy(this, num);
		Object.Destroy(base.gameObject, 15f);
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (Application.platform == RuntimePlatform.PSP2)
		{
			return;
		}
		if (Random.Range(1, 3) == 1 && !played)
		{
			played = true;
			bs.PlayClipAtPoint(bs.res.oskolok.Random(), base.pos);
		}
	}

	public void Update()
	{
		if (Physics.Linecast(old, base.pos, Layer.levelMask))
		{
			base.pos -= (base.pos - old) * 2f;
			base.rigidbody.velocity *= 0f;
		}
		old = base.pos;
	}
}

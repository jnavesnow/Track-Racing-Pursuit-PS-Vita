using UnityEngine;

public class ExplosionObject : MonoBehaviour
{
	public Vector3 Force;

	public GameObject Prefab;

	public int Num;

	public int Scale = 20;

	public AudioClip[] Sounds;

	public float LifeTimeObject = 2f;

	public bool RandomScale;

	private void Awake()
	{
		GetComponent<AudioSource>().volume = bs.res.volumeFactor;
	}

	private void Start()
	{
		if (Sounds.Length != 0)
		{
			AudioSource.PlayClipAtPoint(Sounds[Random.Range(0, Sounds.Length)], base.transform.position);
		}
		if (!Prefab)
		{
			return;
		}
		for (int i = 0; i < Num; i++)
		{
			Vector3 vector = new Vector3(Random.Range(-10, 10), Random.Range(-10, 20), Random.Range(-10, 10)) / 10f;
			GameObject gameObject = Object.Instantiate(Prefab, base.transform.position + vector, base.transform.rotation);
			Object.Destroy(gameObject, LifeTimeObject);
			float num = Scale;
			if (RandomScale)
			{
				num = Random.Range(1, Scale);
			}
			if (num > 0f)
			{
				gameObject.transform.localScale = new Vector3(num, num, num);
			}
		}
	}
}

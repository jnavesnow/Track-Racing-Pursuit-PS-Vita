using UnityEngine;

public class AudioDistanceController : MonoBehaviour
{
	private AudioSource audioSource;

	public Transform racer;

	public float maxDistance = 50f;

	public float minDistance = 5f;

	private void Start()
	{
		audioSource = GetComponent<AudioSource>();
		audioSource.spatialBlend = 1f;
		if (racer == null)
		{
			GameObject gameObject = GameObject.Find("racer");
			if (gameObject != null)
			{
				racer = gameObject.transform;
			}
			else
			{
				Debug.LogError("Racer prefab not found in the scene!");
			}
		}
	}

	private void Update()
	{
		if (!(racer == null) && !(audioSource == null))
		{
			float num = Vector3.Distance(racer.position, base.transform.position);
			if (num <= minDistance)
			{
				audioSource.volume = 1f;
				audioSource.spatialBlend = 1f;
			}
			else if (num >= maxDistance)
			{
				audioSource.volume = 0f;
				audioSource.spatialBlend = 1f;
			}
			else
			{
				float volume = Mathf.Lerp(1f, 0f, (num - minDistance) / (maxDistance - minDistance));
				audioSource.volume = volume;
				audioSource.spatialBlend = 1f;
			}
		}
	}
}

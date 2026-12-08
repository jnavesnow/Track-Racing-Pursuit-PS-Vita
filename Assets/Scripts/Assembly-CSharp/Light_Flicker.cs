using UnityEngine;

public class Light_Flicker : bs
{
	public float time = 0.2f;

	public float min = 0.5f;

	public float max = 5f;

	public bool useSmooth;

	public float smoothTime = 10f;

	private void Awake()
	{
		OnQualityChanged();
	}

	private void Start()
	{
		if (!useSmooth && (bool)base.light)
		{
			InvokeRepeating("OneLightChange", time, time);
		}
	}

	public override void OnQualityChanged()
	{
		base.enabled = !bs.lowestQuality;
	}

	private void OneLightChange()
	{
		base.light.intensity = Random.Range(min, max);
	}

	private void Update()
	{
		if (useSmooth && (bool)base.light)
		{
			base.light.intensity = Mathf.Lerp(base.light.intensity, Random.Range(min, max), Time.deltaTime * smoothTime);
		}
		if (!base.light && Application.isEditor)
		{
			MonoBehaviour.print("Please add a light component for light flicker");
		}
	}
}

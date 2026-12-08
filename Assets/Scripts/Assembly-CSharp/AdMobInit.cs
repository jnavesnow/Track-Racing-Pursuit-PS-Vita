using UnityEngine;

// PS Vita has no AdMob support. Keep the component so existing scenes keep
// their script references, but make initialization a no-op.
public class AdMobInit : MonoBehaviour
{
	private static bool initialized;

	private void Awake()
	{
		if (!initialized)
		{
			initialized = true;
			Object.DontDestroyOnLoad(base.gameObject);
			Debug.Log("Ads disabled on PS Vita");
		}
	}
}

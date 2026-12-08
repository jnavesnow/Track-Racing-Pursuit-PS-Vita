using UnityEngine;

// PS Vita has no AdMob support. Keep the component so existing scenes keep
// their script references, but do not create any banner.
public class AdMobBanner : MonoBehaviour
{
	public string adUnitIdAndroid = "ca-app-pub-2232985671226605/2470209372";

	private void Start()
	{
		Debug.Log("Banner ads disabled on PS Vita");
	}
}

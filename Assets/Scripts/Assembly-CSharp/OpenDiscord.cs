using UnityEngine;

public class OpenDiscord : MonoBehaviour
{
	public void OpenLink()
	{
		// Opening web links is not useful on PS Vita and Vita3K shows a popup for it.
		if (Application.platform == RuntimePlatform.PSP2)
		{
			return;
		}
		Application.OpenURL("https://discord.gg/tjEPRZ3");
	}
}

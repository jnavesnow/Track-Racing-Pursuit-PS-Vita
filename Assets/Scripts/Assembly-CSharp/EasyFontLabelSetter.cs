using UnityEngine;

public class EasyFontLabelSetter : MonoBehaviour
{
	public EasyFontTextMesh target;

	public string labelText = "Leaderboard";

	private void Start()
	{
		Apply();
	}

	[ContextMenu("Apply Text")]
	public void Apply()
	{
		if (target == null)
		{
			target = GetComponent<EasyFontTextMesh>();
		}
		if (target == null)
		{
			Debug.LogWarning("EasyFontLabelSetter: No EasyFontTextMesh found.");
		}
		else
		{
			target.Text = labelText;
		}
	}
}

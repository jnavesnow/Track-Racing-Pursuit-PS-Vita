using UnityEngine;

public class LeaderboardButtonBridge : MonoBehaviour
{
	public Button oldButton;

	public MoneyLeaderboardGUI leaderboard;

	public EasyFontTextMesh label;

	public string buttonText = "Leaderboard";

	private void Start()
	{
		Debug.Log("LeaderboardButtonBridge Start on: " + base.gameObject.name);
		if (oldButton == null)
		{
			oldButton = GetComponent<Button>();
		}
		if (leaderboard == null)
		{
			leaderboard = Object.FindObjectOfType<MoneyLeaderboardGUI>();
		}
		if (label == null)
		{
			label = GetComponentInChildren<EasyFontTextMesh>(includeInactive: true);
		}
		if (label != null)
		{
			label.Text = buttonText;
			Debug.Log("Leaderboard label set to: " + buttonText);
		}
		else
		{
			Debug.LogWarning("LeaderboardButtonBridge: label not found");
		}
		if (oldButton != null)
		{
			oldButton.click += OnOldButtonClick;
			Debug.Log("LeaderboardButtonBridge: connected to old Button.click");
		}
		else
		{
			Debug.LogWarning("LeaderboardButtonBridge: old Button not found");
		}
		if (leaderboard != null)
		{
			Debug.Log("LeaderboardButtonBridge: found MoneyLeaderboardGUI on " + leaderboard.gameObject.name);
		}
		else
		{
			Debug.LogWarning("LeaderboardButtonBridge: MoneyLeaderboardGUI not found in scene");
		}
	}

	private void OnDestroy()
	{
		if (oldButton != null)
		{
			oldButton.click -= OnOldButtonClick;
		}
	}

	private void OnOldButtonClick()
	{
		Debug.Log("Leaderboard button clicked!");
		if (leaderboard == null)
		{
			leaderboard = Object.FindObjectOfType<MoneyLeaderboardGUI>();
			if (leaderboard == null)
			{
				Debug.LogWarning("LeaderboardButtonBridge: still no MoneyLeaderboardGUI found");
				return;
			}
		}
		leaderboard.ToggleWindow();
	}
}

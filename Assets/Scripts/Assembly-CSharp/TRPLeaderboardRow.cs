using UnityEngine;
using UnityEngine.UI;

public class TRPLeaderboardRow : MonoBehaviour
{
	public Text rankText;

	public Text nameText;

	public Text moneyText;

	public Image flagImage;

	private void Awake()
	{
		Debug.Log("TRPLeaderboardRow Awake on " + base.gameObject.name + " | flagImage assigned = " + (flagImage != null));
		if (rankText != null)
		{
			rankText.transform.SetAsLastSibling();
		}
		if (nameText != null)
		{
			nameText.transform.SetAsLastSibling();
		}
		if (moneyText != null)
		{
			moneyText.transform.SetAsLastSibling();
		}
	}

	public void SetData(int rank, string playerName, int money, string countryCode)
	{
		Debug.Log("SetData row=" + base.gameObject.name + " player=" + playerName + " countryCode=" + countryCode);
		if (rankText != null)
		{
			rankText.text = rank.ToString();
		}
		if (nameText != null)
		{
			nameText.text = playerName;
		}
		if (moneyText != null)
		{
			moneyText.text = "$" + money.ToString("N0");
		}
		if (flagImage == null)
		{
			Debug.LogWarning("flagImage is NULL on row " + base.gameObject.name);
			return;
		}
		Sprite sprite = TRPFlagUtility.LoadFlagSprite(countryCode);
		Debug.Log("Loaded flag sprite for " + playerName + " = " + ((sprite != null) ? sprite.name : "NULL"));
		flagImage.enabled = true;
		flagImage.gameObject.SetActive(value: true);
		flagImage.color = Color.white;
		flagImage.sprite = sprite;
		RectTransform component = flagImage.GetComponent<RectTransform>();
		if (component != null)
		{
			Debug.Log("Flag rect for " + playerName + " size=" + component.rect.width + "x" + component.rect.height);
		}
	}
}

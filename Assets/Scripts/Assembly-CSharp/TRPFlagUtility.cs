using UnityEngine;

public static class TRPFlagUtility
{
	public static Sprite LoadFlagSprite(string countryCode)
	{
		string text = NormalizeCode(countryCode).ToLower();
		Sprite sprite = Resources.Load<Sprite>("Flags/" + text);
		if (sprite == null)
		{
			Debug.LogWarning("Missing flag sprite: Flags/" + text + ", trying fallback XX");
			sprite = Resources.Load<Sprite>("Flags/xx");
		}
		return sprite;
	}

	public static string NormalizeCode(string code)
	{
		if (string.IsNullOrEmpty(code))
		{
			return "XX";
		}
		code = code.Trim().ToUpper();
		if (code.Length != 2)
		{
			return "XX";
		}
		return code;
	}
}

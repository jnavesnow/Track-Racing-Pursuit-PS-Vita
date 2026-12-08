using UnityEngine;

public class UIAnimation
{
	private int TileX;

	private int TileY;

	public float FPS = 30f;

	private Texture2D texture;

	private Vector2 TexOffset = Vector2.zero;

	private Vector2 TexSize = Vector2.zero;

	public float Percentage;

	private float PUT = 0.1f;

	private float NPUT;

	public float PercentageUpdatePeriod
	{
		get
		{
			return PUT;
		}
		set
		{
			PUT = value;
		}
	}

	public UIAnimation(Texture2D tex, int TilesX, int TilesY)
	{
		texture = tex;
		TileX = TilesX;
		TileY = TilesY;
	}

	public void Update()
	{
		int num = Mathf.RoundToInt(Time.time * FPS);
		num %= TileX * TileY;
		TexSize = new Vector2(1f / (float)TileX, 1f / (float)TileY);
		int num2 = num % TileX;
		int num3 = num / TileX;
		TexOffset = new Vector2((float)num2 * TexSize.x, 1f - TexSize.y - (float)num3 * TexSize.y);
		int num4 = TileX * TileY;
		float num5 = 1f * (float)num / (1f * (float)num4);
		num5 *= 100f;
		if (Time.time >= NPUT)
		{
			Percentage = Mathf.Round(num5);
			NPUT += PUT;
		}
	}

	public Rect Draw()
	{
		if (!texture)
		{
			return new Rect(0f, 0f, 0f, 0f);
		}
		Rect texCoords = new Rect(TexOffset.x, TexOffset.y, TexSize.x, TexSize.y);
		bool alphaBlend = true;
		GUIStyle gUIStyle = new GUIStyle();
		gUIStyle.stretchWidth = false;
		gUIStyle.stretchHeight = false;
		Rect rect = GUILayoutUtility.GetRect(texture.width / TileX, texture.height / TileY, gUIStyle);
		GUI.DrawTextureWithTexCoords(rect, texture, texCoords, alphaBlend);
		return rect;
	}

	public void Draw(Rect rect)
	{
		if ((bool)texture)
		{
			Rect texCoords = new Rect(TexOffset.x, TexOffset.y, TexSize.x, TexSize.y);
			bool alphaBlend = true;
			GUI.DrawTextureWithTexCoords(rect, texture, texCoords, alphaBlend);
		}
	}
}

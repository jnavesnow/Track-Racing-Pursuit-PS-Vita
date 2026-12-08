using UnityEngine;

public class KeyHudBool
{
	public Touch? hitTest;

	public bool hold;

	public Archor archor;

	public KeyCode key;

	public bool down;

	public bool up;

	public bool secondPlayer;

	public float dist;

	public float? m_scale;

	public float? m_posx;

	public float? m_posy;

	public Color hudColor
	{
		get
		{
			return archor.color;
		}
		set
		{
			archor.color = value;
		}
	}

	public string prefix => bs._Loader.playerName + archor.name + secondPlayer;

	public float scale
	{
		get
		{
			float? num = m_scale;
			if (num.HasValue)
			{
				return num.Value;
			}
			float? num2 = (m_scale = PlayerPrefs.GetFloat(prefix + "scale2", (key != KeyCode.W) ? 1f : 1.5f));
			return num2.Value;
		}
		set
		{
			string text = prefix + "scale2";
			float? num = (m_scale = value);
			PlayerPrefs.SetFloat(text, num.Value);
		}
	}

	public float posx
	{
		get
		{
			float? num = m_posx;
			if (num.HasValue)
			{
				return num.Value;
			}
			float? num2 = (m_posx = PlayerPrefs.GetFloat(prefix + "posx2", 0f));
			return num2.Value;
		}
		set
		{
			string text = prefix + "posx2";
			float? num = (m_posx = value);
			PlayerPrefs.SetFloat(text, num.Value);
		}
	}

	public float posy
	{
		get
		{
			float? num = m_posy;
			if (num.HasValue)
			{
				return num.Value;
			}
			float? num2 = (m_posy = PlayerPrefs.GetFloat(prefix + "posy2", 0f));
			return num2.Value;
		}
		set
		{
			string text = prefix + "posy2";
			float? num = (m_posy = value);
			PlayerPrefs.SetFloat(text, num.Value);
		}
	}

	public KeyHudBool LoadPos()
	{
		if (posx != 0f && posy != 0f)
		{
			archor.pos = new Vector3(posx, posy, 0f);
		}
		if (scale != 1f)
		{
			UpdateScale();
		}
		return this;
	}

	public void UpdateScale()
	{
		archor.scale = scale;
	}
}

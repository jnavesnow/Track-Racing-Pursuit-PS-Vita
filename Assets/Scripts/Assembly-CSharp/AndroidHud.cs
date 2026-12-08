using System.Collections.Generic;
using UnityEngine;

public class AndroidHud : bs
{
	public Archor pad;

	public Archor minigun;

	public Archor rocketLauncher;

	public Archor brake;

	public Archor forward;

	public Archor padTouch;

	public Archor left;

	public Archor right;

	public Archor nitro;

	public Archor drift;

	public Archor chat;

	public Archor q;

	private Dictionary<int, KeyHudBool> m_dict;

	internal Vector2 mouse;

	private KeyHudBool last;

	public Camera camera;

	public Player pl => bs._Player;

	public Dictionary<int, KeyHudBool> dict
	{
		get
		{
			if (m_dict == null)
			{
				InitDict();
			}
			return m_dict;
		}
	}

	public static Touch[] touches => VitaInput.touches;

	public void Start()
	{
		if (!bs.android)
		{
			base.gameObject.SetActive(value: false);
			return;
		}
		InitDict();
		bsInput.Input2.dict = dict;
	}

	private void keyhudAdd(KeyHudBool keyHudBool)
	{
		if (keyHudBool.archor.gameObject.activeSelf)
		{
			keyHudBool.LoadPos();
			dict.Add((int)keyHudBool.key, keyHudBool);
		}
	}

	public void InitDict()
	{
		m_dict = new Dictionary<int, KeyHudBool>();
		keyhudAdd(new KeyHudBool
		{
			key = KeyCode.W,
			archor = forward
		});
		keyhudAdd(new KeyHudBool
		{
			key = KeyCode.S,
			archor = brake
		});
		keyhudAdd(new KeyHudBool
		{
			key = KeyCode.A,
			archor = left
		});
		keyhudAdd(new KeyHudBool
		{
			key = KeyCode.D,
			archor = right
		});
		keyhudAdd(new KeyHudBool
		{
			key = KeyCode.Tab,
			archor = minigun
		});
		keyhudAdd(new KeyHudBool
		{
			archor = pad
		});
		keyhudAdd(new KeyHudBool
		{
			key = KeyCode.LeftShift,
			archor = nitro
		});
		keyhudAdd(new KeyHudBool
		{
			key = KeyCode.Mouse1,
			archor = rocketLauncher
		});
		keyhudAdd(new KeyHudBool
		{
			key = KeyCode.Space,
			archor = drift
		});
		keyhudAdd(new KeyHudBool
		{
			key = KeyCode.Q,
			archor = q
		});
		keyhudAdd(new KeyHudBool
		{
			key = KeyCode.Return,
			archor = chat
		});
	}

	public void Update()
	{
		if (!pl)
		{
			return;
		}
		Archor archor = padTouch;
		bool flag = false;
		pad.enabled = flag;
		archor.enabled = flag;
		rocketLauncher.enabled = bs._Player.curWeapon.bullets > 0f;
		bool flag2 = true;
		Archor archor2 = left;
		flag = flag2;
		right.enabled = flag;
		archor2.enabled = flag;
		mouse = Vector3.Lerp(mouse, Vector3.zero, Time.deltaTime * 10f);
		bool flag3 = false;
		if (bs._Game.editControls)
		{
			if (VitaInput.touchCount == 1)
			{
				foreach (KeyHudBool value2 in dict.Values)
				{
					Touch? touch = HitTest(value2);
					if (touch.HasValue)
					{
						last = value2;
						Vector2 position = touch.Value.position;
						position = camera.ScreenToViewportPoint(position);
						value2.archor.inversePos = position;
						value2.posx = position.x;
						value2.posy = position.y;
					}
				}
			}
			else if (last != null)
			{
				last.scale += GetDoubleTouch() * 0.01f;
				last.scale = Mathf.Max(0.7f, last.scale);
				last.UpdateScale();
			}
		}
		if (bs._Game.editControls)
		{
			return;
		}
		if (flag2)
		{
			foreach (KeyHudBool value3 in dict.Values)
			{
				value3.hitTest = null;
			}
			Touch[] array = touches;
			for (int i = 0; i < array.Length; i++)
			{
				Touch value = array[i];
				Vector2 position2 = value.position;
				position2.x /= Screen.width;
				position2.y /= Screen.height;
				KeyHudBool keyHudBool = FirstOrDefault(position2);
				if (keyHudBool != null)
				{
					keyHudBool.hitTest = value;
				}
			}
		}
		else
		{
			foreach (KeyHudBool value4 in dict.Values)
			{
				value4.hitTest = HitTest(value4);
			}
		}
		foreach (KeyHudBool value5 in dict.Values)
		{
			TouchPhase touchPhase = ((!value5.hitTest.HasValue) ? ((TouchPhase)221) : value5.hitTest.Value.phase);
			value5.hold = touchPhase == TouchPhase.Stationary || touchPhase == TouchPhase.Moved;
			value5.up = touchPhase == TouchPhase.Canceled || touchPhase == TouchPhase.Ended;
			value5.down = touchPhase == TouchPhase.Began;
			value5.hudColor = (((!flag3 || !(value5.archor == pad)) && !value5.hold) ? (Color.white / 2f) : Color.white);
		}
	}

	private KeyHudBool FirstOrDefault(Vector2 pos)
	{
		KeyHudBool keyHudBool = null;
		foreach (KeyHudBool value in dict.Values)
		{
			if (value.archor.enabled)
			{
				value.dist = Vector2.Distance(pos, value.archor.pos);
				if (value.dist < 0.1f * value.scale && (keyHudBool == null || value.dist < keyHudBool.dist))
				{
					keyHudBool = value;
				}
			}
		}
		return keyHudBool;
	}

	private Touch? HitTest(KeyHudBool hud)
	{
		Touch[] array = VitaInput.touches;
		for (int i = 0; i < array.Length; i++)
		{
			Touch value = array[i];
			Vector2 position = value.position;
			if (hud.archor.HitTest(position))
			{
				return value;
			}
		}
		return null;
	}

	public static float GetDoubleTouch()
	{
		if (touches.Length > 1)
		{
			Vector2 vector = touches[0].position - touches[1].position;
			Vector2 vector2 = touches[0].position - touches[0].deltaPosition - (touches[1].position - touches[1].deltaPosition);
			return vector.magnitude - vector2.magnitude;
		}
		return 0f;
	}
}

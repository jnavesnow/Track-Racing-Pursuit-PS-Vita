using System;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : bs
{
	public enum KeyAction
	{
		KeyDown = 0,
		KeyUp = 1,
		Key = 2
	}

	public struct DR
	{
		public KeyCode key;

		public Func<KeyCode, bool> func;

		public DR(KeyCode a, Func<KeyCode, bool> b)
		{
			key = a;
			func = b;
		}
	}

	public class Axis
	{
		public string s;

		public float min;
	}

	public const bool splitScreen = false;

	public const bool secondPlayer = false;

	internal List<KeyValue> keys = new List<KeyValue>();

	private static KeyValue[] m_alternatives;

	public Dictionary<int, KeyHudBool> dict;

	public static bool enableKeys = true;

	private static Axis[] m_buttons;

	internal KeyValue[] alternatives
	{
		get
		{
			if (m_alternatives == null)
			{
				return InitDict();
			}
			return m_alternatives;
		}
	}

	public static Axis[] Buttons
	{
		get
		{
			if (m_buttons == null)
			{
				m_buttons = new Axis[459];
			}
			return m_buttons;
		}
	}

	public bool anyKeyDown => VitaInput.anyKeyDown;

	public void Start()
	{
		if (m_alternatives == null)
		{
			InitDict();
		}
	}

	public KeyValue[] InitDict()
	{
		m_alternatives = new KeyValue[400];
		Add(KeyCode.Escape, "Menu", KeyCode.M);
		Add(KeyCode.R, "Reverse car");
		Add(KeyCode.LeftShift, "Nitro", KeyCode.RightControl);
		Add(KeyCode.S, "Down", KeyCode.DownArrow);
		Add(KeyCode.Space, "Brake", KeyCode.End);
		Add(KeyCode.W, "Up", KeyCode.UpArrow);
		Add(KeyCode.A, "Left", KeyCode.LeftArrow);
		Add(KeyCode.D, "Right", KeyCode.RightArrow);
		Add(KeyCode.Q, "Look Back");
		Add(KeyCode.Return, "Chat");
		Add(KeyCode.Tab, "Score Board");
		Add(KeyCode.F11, "FullScreen");
		Add(KeyCode.Mouse0, "Shoot", KeyCode.Alpha1);
		Add(KeyCode.Mouse1, "Rocket", KeyCode.Alpha2);
		if (Application.platform == RuntimePlatform.PSP2)
		{
			// In-race Vita layout, one action per button (menus are unaffected):
			// Cross accel, Square brake/reverse (virtual W/S), Triangle handbrake,
			// L nitro, R machine gun, Circle rocket, Start menu.
			// Select (Game.UpdateVitaSelect): tap = camera, hold = reset/flip.
			// D-pad: menu navigation only. Scoreboard: Start menu.
			// Chat has no button on Vita (it used to open on every Cross release).
			SetPsp2(KeyCode.Mouse0, KeyCode.JoystickButton5);
			SetPsp2(KeyCode.Mouse1, KeyCode.JoystickButton1);
			SetPsp2(KeyCode.R, KeyCode.None);
			SetPsp2(KeyCode.Space, KeyCode.JoystickButton3);
			SetPsp2(KeyCode.LeftShift, KeyCode.JoystickButton4);
			SetPsp2(KeyCode.Escape, KeyCode.JoystickButton7);
			SetPsp2(KeyCode.Return, KeyCode.None);
			SetPsp2(KeyCode.Tab, KeyCode.None);
		}
		return m_alternatives;
	}

	private void SetPsp2(KeyCode action, KeyCode button)
	{
		KeyValue keyValue = m_alternatives[(int)action];
		if (keyValue != null)
		{
			keyValue.keyCodeAlt = new KeyCode[1] { button };
		}
	}

	public void Add(KeyCode key, string descr, KeyCode alt = KeyCode.None)
	{
		KeyValue keyValue = new KeyValue();
		keyValue.descr = descr;
		keyValue.keyCodeAlt = new KeyCode[2] { key, alt };
		keyValue.main = key;
		KeyValue keyValue2 = keyValue;
		keyValue2.Load();
		keys.Add(keyValue2);
		m_alternatives[(int)key] = keyValue2;
	}

	public bool GetKey(KeyCode key)
	{
		return GetKey(key, KeyAction.Key);
	}

	public bool GetKeyDown(KeyCode key)
	{
		return GetKey(key, KeyAction.KeyDown);
	}

	public bool GetKeyUp(KeyCode key)
	{
		return GetKey(key, KeyAction.KeyUp);
	}

	public bool GetKey(KeyCode key, KeyAction GetKey)
	{
		KeyValue keyValue = alternatives[(int)key];
		if (keyValue == null)
		{
			return ParseAction(GetKey, key);
		}
		KeyCode[] keyCodeAlt = keyValue.keyCodeAlt;
		for (int i = 0; i < keyCodeAlt.Length; i++)
		{
			if (ParseAction(GetKey, keyCodeAlt[i]))
			{
				return true;
			}
		}
		return false;
	}

	private bool ParseAction(KeyAction a, KeyCode key)
	{
		if (bs.android)
		{
			KeyHudBool value;
			if (dict != null && dict.TryGetValue((int)key, out value))
			{
				KeyHudBool keyHudBool = value;
				if (keyHudBool.down && a == KeyAction.KeyDown)
				{
					return true;
				}
				if (keyHudBool.up && a == KeyAction.KeyUp)
				{
					return true;
				}
				if (keyHudBool.hold && a == KeyAction.Key)
				{
					return true;
				}
			}
			if (key >= KeyCode.Mouse0 && key < KeyCode.Mouse6)
			{
				return false;
			}
		}
		switch (a)
		{
			case KeyAction.Key:
				return VitaInput.GetKey(key);
			case KeyAction.KeyDown:
				return VitaInput.GetKeyDown(key);
			default:
				return VitaInput.GetKeyUp(key);
		}
	}

	public bool GetMouseButtonUp(int I)
	{
		if (!bs.android)
		{
			return VitaInput.GetKey(KeyCode.Mouse0);
		}
		return false;
	}
}



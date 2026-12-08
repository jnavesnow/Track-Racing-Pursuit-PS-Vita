using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuiClasses : bsNetwork
{
	protected Vector2 scroll;

	public GUISkin skin => GUI.skin;

	private static int vitaClickFrame = -1;
	private static bool vitaClickConsumed;

	protected static Vector2 VitaGuiPoint()
	{
		Vector3 screen = VitaInput.mousePosition;
		Vector2 point = new Vector2(screen.x, Screen.height - screen.y);
		return GUI.matrix.inverse.MultiplyPoint3x4(point);
	}

	public static bool VitaClickRect(Rect rect)
	{
		if (Application.platform != RuntimePlatform.PSP2 || !GUI.enabled || Event.current == null || Event.current.type != EventType.Repaint)
		{
			return false;
		}
		if (vitaClickFrame != Time.frameCount)
		{
			vitaClickFrame = Time.frameCount;
			vitaClickConsumed = false;
		}
		if (vitaClickConsumed || !VitaInput.HasMenuClick())
		{
			return false;
		}
		if (Window.IsFocusedControl(rect) || rect.Contains(VitaGuiPoint()))
		{
			VitaInput.ConsumeMenuClick();
			vitaClickConsumed = true;
			return true;
		}
		return false;
	}

	public static bool VitaClickLastControl()
	{
		return VitaClickRect(GUILayoutUtility.GetLastRect());
	}

	// Registers the most recently drawn IMGUI control for Vita D-pad focus.
	public static void RegisterFocusControl()
	{
		if (GUI.enabled && Event.current != null && Event.current.type == EventType.Repaint)
		{
			Window.RegisterControl(GUILayoutUtility.GetLastRect());
		}
	}

	public void BeginScrollView(GUIStyle style = null, bool showHorizontal = false, bool showVertical = true)
	{
		if (style == null)
		{
			style = skin.scrollView;
		}
		skin.scrollView.fixedWidth = 0f;
		Vector2 vector = GUILayout.BeginScrollView(scroll, false, false, (!showHorizontal) ? GUIStyle.none : skin.horizontalScrollbar, (!showVertical) ? GUIStyle.none : skin.verticalScrollbar, style);
		if (vector == scroll)
		{
			Vector2 mouseDelta = bs._Loader.getMouseDelta(returnMouse: false);
			vector += new Vector2(0f - mouseDelta.x, mouseDelta.y) * 3f;
		}
		scroll = vector;
	}

	public void EndScrollView()
	{
		GUILayout.EndScrollView();
	}

	public void Label(string s)
	{
		GUILayout.Label(bs.Tr(s));
	}

	public void Label(string s, string s2)
	{
		GUILayout.Label(bs.Tr(s), s2);
	}

	public string TextField(string Name, string input)
	{
		GUILayout.BeginHorizontal();
		Label(Name);
		string result = VitaTextField("tf_" + Name, input, 0);
		GUILayout.EndHorizontal();
		return result;
	}

	// IMGUI text fields cannot be typed into on the Vita. These draw the normal
	// field; on the Vita, tapping it (or Cross while it has D-pad focus) opens the
	// system keyboard (VitaNativeKeyboard) and the result is written back the next
	// time the field is drawn. "key" must be unique per field.
	private static readonly Dictionary<string, string> vitaTyped = new Dictionary<string, string>();

	private static readonly HashSet<string> vitaSubmitted = new HashSet<string>();

	private static bool vitaKeyboardOpen;

	public static string VitaTextField(string key, string value, int maxLength, params GUILayoutOption[] options)
	{
		return VitaField(key, value, maxLength, false, options);
	}

	public static string VitaPasswordField(string key, string value, int maxLength, params GUILayoutOption[] options)
	{
		return VitaField(key, value, maxLength, true, options);
	}

	// True once after the keyboard for this field was closed with Done.
	public static bool VitaTextSubmitted(string key)
	{
		return vitaSubmitted.Remove(key);
	}

	public static bool VitaKeyboardOpen
	{
		get { return vitaKeyboardOpen; }
	}

	public static bool OpenVitaKeyboard(string key, string value, int maxLength)
	{
		if (vitaKeyboardOpen)
		{
			return false;
		}
		vitaKeyboardOpen = VitaNativeKeyboard.Open(value ?? string.Empty, delegate(string result, bool done)
		{
			vitaKeyboardOpen = false;
			if (!done)
			{
				return;
			}
			result = result ?? string.Empty;
			if (maxLength > 0 && result.Length > maxLength)
			{
				result = result.Substring(0, maxLength);
			}
			vitaTyped[key] = result;
			vitaSubmitted.Add(key);
		});
		return vitaKeyboardOpen;
	}

	private static string VitaField(string key, string value, int maxLength, bool password, GUILayoutOption[] options)
	{
		string typed;
		if (vitaTyped.TryGetValue(key, out typed))
		{
			vitaTyped.Remove(key);
			value = typed;
			GUI.changed = true;
		}
		value = value ?? string.Empty;
		GUI.SetNextControlName(key);
		if (password)
		{
			value = (maxLength > 0) ? GUILayout.PasswordField(value, '*', maxLength, options) : GUILayout.PasswordField(value, '*', options);
		}
		else
		{
			value = (maxLength > 0) ? GUILayout.TextField(value, maxLength, options) : GUILayout.TextField(value, options);
		}
		RegisterFocusControl();
		if (Application.platform == RuntimePlatform.PSP2 && !vitaKeyboardOpen && VitaClickLastControl())
		{
			GUI.FocusControl(null);
			OpenVitaKeyboard(key, value, maxLength);
		}
		return value;
	}

	public float HorizontalSlider(string label, float value, float leftValue, float rightValue, bool clamp = false, bool time = false)
	{
		GUILayout.BeginVertical();
		float s = (float)Math.Round(Mathf.Clamp(value, leftValue, rightValue), 2);
		GUILayout.Label(bs.Tr(label) + ":" + ((!time) ? s.ToString() : bs.TimeToStr(s, miliseconds: false)));
		float num = GUILayout.HorizontalSlider(value, leftValue, rightValue);
		RegisterFocusControl();
		GUILayout.EndVertical();
		if (clamp)
		{
			return Mathf.Clamp(num, leftValue, rightValue);
		}
		return num;
	}

	public int Toolbar(int id, IList<string> getNames, ref bool changed, string name2 = null)
	{
		int num = Toolbar(id, getNames, true, false, 99, -1, true, name2);
		if (id != num)
		{
			changed = true;
		}
		return num;
	}

	public bool Toggle(bool b, string s)
	{
		bool result = GUILayout.Toggle(b, bs.Tr(s));
		RegisterFocusControl();
		if (VitaClickLastControl())
		{
			result = !result;
		}
		return result;
	}

	public bool Toggle(bool b, string s, ref bool changed)
	{
		bool num = GUILayout.Toggle(b, bs.Tr(s));
		RegisterFocusControl();
		if (VitaClickLastControl())
		{
			num = !num;
		}
		if (num != b)
		{
			changed = true;
		}
		return num;
	}

	public void SetupWindow(float x = 400f, float y = 300f)
	{
		bs.win.SetupWindow(x, y);
	}

	public void CloseWindow()
	{
		bs.win.CloseWindow();
	}

	public void ShowWindow(Action draw)
	{
		bs.win.ShowWindow(draw);
	}

	public IEnumerator ShowWindow2(Action func)
	{
		bs.win.ShowWindow(func);
		while (bs.win.act != null && bs.win.act == func)
		{
			yield return null;
		}
	}

	public void Back()
	{
		bs.win.Back();
	}

	public int Toolbar(int id, IList<string> getNames, bool expand = true, bool center = false, int limit = 99, int hor = -1, bool useSkin = true, string title = null)
	{
		if (getNames[bs.Mod(id, getNames.Count)] == null)
		{
			for (int i = 0; i < getNames.Count && i < limit && getNames[i] == null; i++)
			{
				id = i;
			}
		}
		if (useSkin)
		{
			GUILayout.BeginVertical(skin.box);
		}
		if (title != null)
		{
			Label(title, "Label");
		}
		GUILayout.BeginHorizontal();
		if (center)
		{
			GUILayout.FlexibleSpace();
		}
		int j = 0;
		int num = 0;
		for (; j < getNames.Count && j < limit; j++)
		{
			if (hor != -1 && num % hor == 0 && num != 0)
			{
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
			}
			if (getNames[j] != null)
			{
				num++;
				Texture2D background = skin.button.normal.background;
				skin.button.normal.background = ((id != j) ? skin.button.normal.background : skin.button.active.background);
				bool pressed = GUILayout.Button(bs.Tr(getNames[j]), GUILayout.ExpandWidth(expand), GUILayout.MinWidth(50f));
				RegisterFocusControl();
				if (VitaClickLastControl())
				{
					pressed = true;
				}
				if (SoundButton(pressed))
				{
					id = j;
				}
				skin.button.normal.background = background;
			}
		}
		if (center)
		{
			GUILayout.FlexibleSpace();
		}
		GUILayout.EndHorizontal();
		if (useSkin)
		{
			GUILayout.EndVertical();
		}
		return id;
	}

	public static bool SoundButton(bool button)
	{
		if (bsInput.Input2.GetMouseButtonUp(0) && button)
		{
			bs.PlayOneShotGui(bs.res.pushButton);
		}
		return button;
	}

	public bool GlowButton(string s, bool glow)
	{
		Texture2D background = skin.button.normal.background;
		skin.button.normal.background = ((!glow) ? skin.button.normal.background : skin.button.active.background);
		bool pressed = GUILayout.Button(bs.Tr(s), GUILayout.MinWidth(50f));
		RegisterFocusControl();
		if (VitaClickLastControl())
		{
			pressed = true;
		}
		bool result = SoundButton(pressed);
		skin.button.normal.background = background;
		return result;
	}

	public bool BackButton(string s = "Back")
	{
		return Button(s);
	}

	public bool Button(string s)
	{
		bool pressed = GUILayout.Button(bs.Tr(s));
		RegisterFocusControl();
		return pressed || VitaClickLastControl();
	}

	public bool ButtonLeft(string s)
	{
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		bool result = Button(s);
		GUILayout.EndHorizontal();
		return result;
	}

	public bool BackButtonLeft()
	{
		return ButtonLeft("Back");
	}

	public void ToggleWindow(Action playersWindow)
	{
		if (bs.win.act == playersWindow)
		{
			bs.win.Back();
		}
		else
		{
			bs.win.ShowWindow(playersWindow);
		}
	}
}


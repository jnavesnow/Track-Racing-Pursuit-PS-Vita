using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class Window : GuiClasses
{
	public Vector2 size;

	public Action act;

	private Dictionary<Action, Action> backs = new Dictionary<Action, Action>();

	public bool showBackButton = true;

	public bool addflexibleSpace = true;

	internal GUIStyle style;

	internal Vector2 scale;

	public static float WindowScale = 1.5f;

	internal string actStr;

	private static float originalWidth = 950f;

	private static float originalHeight = 450f;

	public static Vector3 guiscale;

	private static readonly List<Rect> focusRects = new List<Rect>();

	// Same controls as focusRects, converted from the local space they were
	// drawn in (inside the window area and scroll view) to top-level GUI space.
	// focusRects stays local because IsFocusedControl compares against the rect
	// a control is drawn with; cursor snapping and the highlight need these.
	private static readonly List<Rect> focusTopRects = new List<Rect>();

	private static Vector2 topOrigin;

	private static int focusIndex;

	private static int focusSnapPending;

	private const int FocusSnapRepaints = 4;

	private static float prevDpadX;

	private static float prevDpadY;

	private static float prevRightX;

	private static float prevRightY;

	public void Awake()
	{
		bs.win = this;
	}

	public void OnLevelWasLoaded(int level)
	{
		CloseWindow();
	}

	public new void SetupWindow(float x = 400f, float y = 300f)
	{
		SetupWindow(new Vector2(x, y));
	}

	public void SetupWindow(Vector2 s)
	{
		style = ((bs.res != null && bs.res.necroSkin != null) ? bs.res.necroSkin.window : GUI.skin.window);
		addflexibleSpace = (showBackButton = true);
		size = s;
	}

	public void OnGUI()
	{
		if (actStr == null)
		{
			return;
		}
		if (bs._Loader != null && !bs._Loader.defSkin)
		{
			bs._Loader.defSkin = GUI.skin;
		}
		if (bs.res != null && bs.res.necroSkin != null)
		{
			GUI.skin = bs.res.necroSkin;
		}
		scale = GUIMatrix(WindowScale);
		Vector2 vector = new Vector2((float)Screen.width / scale.x, (float)Screen.height / scale.y);
		Vector2 vector2 = Vector2.Min(size, vector);
		Vector2 vector3 = vector / 2f - vector2 / 2f;
		bool repaint = Event.current != null && Event.current.type == EventType.Repaint;
		if (repaint)
		{
			focusRects.Clear();
			focusTopRects.Clear();
			topOrigin = GUIUtility.GUIToScreenPoint(Vector2.zero);
		}
		GUILayout.BeginArea(new Rect(vector3.x, vector3.y, vector2.x, vector2.y), style ?? base.skin.window);
		GUILayout.Space(50f);
		BeginScrollView();

		if (act != null)
		{
			act();
		}
		else
		{
			SendMessage(actStr);
		}
		EndScrollView();
		if (showBackButton)
		{
			if (addflexibleSpace)
			{
				GUILayout.FlexibleSpace();
			}
			if (BackButtonLeft())
			{
				Back();
			}
		}
		GUILayout.EndArea();

		// Top-level GUI space from here on, matching focusTopRects.
		if (repaint && focusTopRects.Count > 0)
		{
			if (focusSnapPending > 0)
			{
				// A new window's first repaints can still use the previous
				// window's layout size, so keep snapping until it settles.
				SnapToFocus();
				focusSnapPending--;
			}
			else
			{
				UpdateFocusFromMouse();
			}
			DrawFocusHighlight();
		}
	}

	internal static void RegisterControl(Rect rect)
	{
		if (GUI.enabled && Event.current != null && Event.current.type == EventType.Repaint && rect.width > 2f && rect.height > 2f)
		{
			focusRects.Add(rect);
			Vector2 delta = GUIUtility.GUIToScreenPoint(rect.position) - topOrigin;
			Vector3 s = guiscale == Vector3.zero ? Vector3.one : guiscale;
			focusTopRects.Add(new Rect(delta.x / s.x, delta.y / s.y, rect.width, rect.height));
		}
	}

	// Called from VitaMenuCursor.Update. D-pad steps between registered IMGUI
	// controls and snaps the virtual cursor to the selected one so Cross always
	// activates exactly what is highlighted.
	public static void HandleFocusNavigation()
	{
		bool active = Application.platform == RuntimePlatform.PSP2 && focusRects.Count > 0 && bs.win != null && bs.win.enabled && bs.win.act != null;
		VitaInput.SetCursorMovementSuppressed(active);
		if (!active)
		{
			return;
		}

		if (VitaInput.GetKeyDown(KeyCode.JoystickButton1) || VitaInput.GetKeyDown(KeyCode.JoystickButton7))
		{
			bs.win.Back();
			return;
		}

		int delta = 0;
		float dpadY = VitaInput.GetAxisRaw("VitaDpadY");
		if (prevDpadY <= 0.5f && dpadY > 0.5f)
		{
			delta = -1;
		}
		else if (prevDpadY >= -0.5f && dpadY < -0.5f)
		{
			delta = 1;
		}
		prevDpadY = dpadY;

		float dpadX = VitaInput.GetAxisRaw("VitaDpadX");
		if (delta == 0)
		{
			if (prevDpadX <= 0.5f && dpadX > 0.5f)
			{
				delta = 1;
			}
			else if (prevDpadX >= -0.5f && dpadX < -0.5f)
			{
				delta = -1;
			}
		}
		prevDpadX = dpadX;

		float rightY = VitaInput.GetAxisRaw("VitaRightY");
		if (delta == 0)
		{
			if (prevRightY <= 0.5f && rightY > 0.5f)
			{
				delta = -1;
			}
			else if (prevRightY >= -0.5f && rightY < -0.5f)
			{
				delta = 1;
			}
		}
		prevRightY = rightY;

		float rightX = VitaInput.GetAxisRaw("VitaRightX");
		if (delta == 0)
		{
			if (prevRightX <= 0.5f && rightX > 0.5f)
			{
				delta = 1;
			}
			else if (prevRightX >= -0.5f && rightX < -0.5f)
			{
				delta = -1;
			}
		}
		prevRightX = rightX;

		if (delta == 0)
		{
			if (VitaInput.GetKeyDown(KeyCode.JoystickButton4))
			{
				delta = -1;
			}
			else if (VitaInput.GetKeyDown(KeyCode.JoystickButton5))
			{
				delta = 1;
			}
		}

		if (delta != 0)
		{
			focusIndex = Wrap(focusIndex + delta, focusRects.Count);
			SnapToFocus();
		}
	}

	internal static bool IsFocusedControl(Rect rect)
	{
		if (Application.platform != RuntimePlatform.PSP2 || focusIndex < 0 || focusIndex >= focusRects.Count || bs.win == null || !bs.win.enabled || bs.win.act == null)
		{
			return false;
		}
		// Do not Wrap here: focusRects is cleared and rebuilt during Repaint, and
		// wrapping an out-of-range index would focus the first control drawn
		// before the selected control has been registered again.
		Rect focused = focusRects[focusIndex];
		return Mathf.Abs(rect.x - focused.x) < 1f && Mathf.Abs(rect.y - focused.y) < 1f && Mathf.Abs(rect.width - focused.width) < 1f && Mathf.Abs(rect.height - focused.height) < 1f;
	}

	private static void UpdateFocusFromMouse()
	{
		Vector3 mouse = VitaInput.mousePosition;
		Vector3 scaleVector = guiscale == Vector3.zero ? Vector3.one : guiscale;
		Vector2 point = new Vector2(mouse.x / scaleVector.x, (Screen.height - mouse.y) / scaleVector.y);
		for (int i = 0; i < focusTopRects.Count; i++)
		{
			if (focusTopRects[i].Contains(point))
			{
				focusIndex = i;
				return;
			}
		}
	}

	private static void SnapToFocus()
	{
		if (focusTopRects.Count == 0)
		{
			return;
		}
		focusIndex = Wrap(focusIndex, focusTopRects.Count);
		Rect rect = focusTopRects[focusIndex];
		Vector3 scaleVector = guiscale == Vector3.zero ? Vector3.one : guiscale;
		Vector2 point = new Vector2(rect.center.x * scaleVector.x, rect.center.y * scaleVector.y);
		VitaInput.SetVirtualMousePosition(new Vector2(point.x, Screen.height - point.y));
	}

	private static void DrawFocusHighlight()
	{
		Texture2D texture = VitaGuiStyle.FocusTexture;
		if (texture == null)
		{
			return;
		}
		Rect rect = focusTopRects[Wrap(focusIndex, focusTopRects.Count)];
		const float thickness = 3f;
		Color previous = GUI.color;
		GUI.color = new Color(1f, 0.86f, 0.2f, 0.95f);
		GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, thickness), texture);
		GUI.DrawTexture(new Rect(rect.x, rect.yMax - thickness, rect.width, thickness), texture);
		GUI.DrawTexture(new Rect(rect.x, rect.y, thickness, rect.height), texture);
		GUI.DrawTexture(new Rect(rect.xMax - thickness, rect.y, thickness, rect.height), texture);
		GUI.color = previous;
	}

	private static int Wrap(int index, int count)
	{
		return ((index % count) + count) % count;
	}

	public new void CloseWindow()
	{
		MonoBehaviour.print("Close Window");
		act = null;
		actStr = null;
		base.enabled = false;
		focusRects.Clear();
		focusTopRects.Clear();
		focusIndex = 0;
		focusSnapPending = 0;
		prevDpadX = 0f;
		prevDpadY = 0f;
		prevRightX = 0f;
		prevRightY = 0f;
		VitaInput.SetCursorMovementSuppressed(false);
		VitaInput.ClearMenuClick();
	}

	public new void ShowWindow(Action draw)
	{
		MonoBehaviour.print("Show Window " + draw.Method.Name);
		actStr = draw.Method.Name;
		base.enabled = true;
		SetupWindow();
		scroll = Vector2.zero;
		focusIndex = 0;
		focusSnapPending = FocusSnapRepaints;
		prevDpadX = 0f;
		prevDpadY = 0f;
		prevRightX = 0f;
		prevRightY = 0f;
		VitaInput.ClearMenuClick();
		if (act != null)
		{
			backs[draw] = act;
		}
		act = draw;
	}

	public new IEnumerator ShowWindow2(Action func)
	{
		ShowWindow(func);
		while (act != null && act == func)
		{
			yield return null;
		}
	}

	public new void Back()
	{
		Action action = act;
		bs.win.CloseWindow();
		if (action != null && backs.ContainsKey(action))
		{
			bs.win.ShowWindow(backs[action]);
			backs.Remove(action);
		}
	}

	public static Vector3 GUIMatrix(float sc = 1f)
	{
		float num = (float)Screen.height / (float)Screen.width / (originalHeight / originalWidth);
		guiscale = ((!bs.android || Screen.orientation == ScreenOrientation.AutoRotation) ? Vector3.one : (new Vector3((float)Screen.width / originalWidth * num, (float)Screen.height / originalHeight, 1f) * sc));
		GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, guiscale);
		return guiscale;
	}
}

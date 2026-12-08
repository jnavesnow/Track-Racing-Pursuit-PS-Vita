using System.Collections.Generic;
using UnityEngine;

public class RectInteraction
{
	private static List<int> mDragged = new List<int>();

	private static List<int> mHotControls = new List<int>();

	public bool IsPressed;

	public bool IsHovered;

	public bool Click;

	public bool Drag;

	public static RectInteraction Get(Rect bounds)
	{
		return Get(bounds, useEvents: true, releaseOnDrag: false);
	}

	public static RectInteraction Get(Rect bounds, bool useEvents)
	{
		return Get(bounds, useEvents, releaseOnDrag: false);
	}

	public static RectInteraction Get(Rect bounds, bool useEvents, bool releaseOnDrag)
	{
		int controlID = GUIUtility.GetControlID(bounds.GetHashCode(), FocusType.Passive);
		RectInteraction rectInteraction = new RectInteraction();
		if (UIWindow.Current != null && !UIWindow.Current.IsMouseOver())
		{
			return rectInteraction;
		}
		rectInteraction.IsHovered = bounds.Contains(Event.current.mousePosition);
		rectInteraction.IsPressed = mHotControls.Contains(controlID);
		if (rectInteraction.IsHovered)
		{
			if (Event.current.type == EventType.MouseDown)
			{
				if (!mHotControls.Contains(controlID))
				{
					mHotControls.Add(controlID);
				}
				if (useEvents)
				{
					Event.current.Use();
				}
			}
			else if (Event.current.type == EventType.MouseUp)
			{
				if ((mHotControls.Contains(controlID) && !releaseOnDrag) || (mHotControls.Contains(controlID) && releaseOnDrag && !mDragged.Contains(controlID)))
				{
					rectInteraction.Click = true;
					if (useEvents)
					{
						Event.current.Use();
					}
				}
				if (mHotControls.Contains(controlID))
				{
					mHotControls.Remove(controlID);
				}
			}
			if (VitaInput.GetMouseButtonDown(0) && Event.current.type == EventType.MouseDrag && mHotControls.Contains(controlID))
			{
				rectInteraction.Drag = true;
				if (!mDragged.Contains(controlID))
				{
					mDragged.Add(controlID);
				}
				if (mHotControls.Contains(controlID) && releaseOnDrag)
				{
					mHotControls.Remove(controlID);
				}
				if (useEvents)
				{
					Event.current.Use();
				}
			}
		}
		else if (mHotControls.Contains(controlID))
		{
			mHotControls.Remove(controlID);
		}
		if (VitaInput.GetMouseButtonUp(0) && mDragged.Contains(controlID))
		{
			mDragged.Remove(controlID);
		}
		return rectInteraction;
	}
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIWindow
{
	public enum Anchor
	{
		TopLeft = 0,
		TopMiddle = 1,
		TopRight = 2,
		Left = 3,
		Middle = 4,
		Right = 5,
		BottomLeft = 6,
		BottomMiddle = 7,
		BottomRight = 8
	}

	private enum FadeMethods
	{
		None = 0,
		In = 1,
		Out = 2
	}

	public delegate void OnWindowToggle(bool toggle);

	public delegate void OnWindowOpen();

	public delegate void OnWindowClose();

	private static Dictionary<int, UIWindow> mWindows = new Dictionary<int, UIWindow>();

	private static UIWindow mCurrent;

	private static int MouseOverWindowId = -1;

	private static GameObject mCoroutines;

	private bool mShowWindow;

	private bool mShowWindowInternal;

	private OnWindowOpen mOpenCallback;

	private OnWindowClose mCloseCallback;

	private float WindowAlpha;

	private bool mAutoDraw = true;

	private Rect mCurrentRect;

	private Rect mWindowRect;

	private bool mAnchored;

	private Anchor mAnchor;

	private int WindowId;

	private GUI.WindowFunction callback;

	private string mTitle = string.Empty;

	private bool mWithHeader;

	private bool mWithBackground = true;

	private bool mDraggable;

	public bool mIsMouseOver;

	private float mOriginalAlpha = 1f;

	private bool mUseFadeAnimation = true;

	private FadeMethods animationCurrentMethod;

	private UICoroutine mFadeCoroutine;

	private float FadeDuration = 0.5f;

	public static UIWindow Current
	{
		get
		{
			return mCurrent;
		}
		set
		{
		}
	}

	public OnWindowOpen OnOpen
	{
		get
		{
			return mOpenCallback;
		}
		set
		{
			mOpenCallback = value;
		}
	}

	public OnWindowClose OnClose
	{
		get
		{
			return mCloseCallback;
		}
		set
		{
			mCloseCallback = value;
		}
	}

	public bool ShowWindow
	{
		get
		{
			return mShowWindow;
		}
		set
		{
			if (UseFadeAnimation)
			{
				FadeMethods fadeMethods = (value ? FadeMethods.In : FadeMethods.Out);
				if (animationCurrentMethod != fadeMethods && mFadeCoroutine != null)
				{
					mFadeCoroutine.Stop();
				}
				if (animationCurrentMethod != fadeMethods)
				{
					mFadeCoroutine = new UICoroutine(GetCoroutinesObject(), FadeAnimation(fadeMethods));
				}
			}
			mShowWindow = value;
		}
	}

	public bool AutoDraw
	{
		get
		{
			return mAutoDraw;
		}
		set
		{
			mAutoDraw = value;
		}
	}

	public Rect WindowRect
	{
		get
		{
			return mWindowRect;
		}
		set
		{
			mWindowRect = value;
		}
	}

	public string Title
	{
		get
		{
			return mTitle;
		}
		set
		{
			mTitle = value;
			mWithHeader = !string.IsNullOrEmpty(value);
		}
	}

	public bool Background
	{
		get
		{
			return mWithBackground;
		}
		set
		{
			mWithBackground = value;
		}
	}

	public bool Draggable
	{
		get
		{
			return mDraggable;
		}
		set
		{
			mDraggable = value;
		}
	}

	public bool UseFadeAnimation
	{
		get
		{
			return mUseFadeAnimation;
		}
		set
		{
			if (!value)
			{
				WindowAlpha = 1f;
			}
			else if (mShowWindow)
			{
				WindowAlpha = 1f;
			}
			else
			{
				WindowAlpha = 0f;
			}
			mUseFadeAnimation = value;
		}
	}

	public UIWindow(Rect rect, int WindowId, GUI.WindowFunction callback)
	{
		mWindowRect = rect;
		this.WindowId = WindowId;
		this.callback = callback;
		mWindows.Add(WindowId, this);
	}

	public static UIWindow Create(Rect rect, int WindowId, GUI.WindowFunction callback)
	{
		return new UIWindow(rect, WindowId, callback);
	}

	public static UIWindow Get(int WindowId)
	{
		if (mWindows.ContainsKey(WindowId))
		{
			return mWindows[WindowId];
		}
		return null;
	}

	public static void OnGUI()
	{
		foreach (KeyValuePair<int, UIWindow> mWindow in mWindows)
		{
			if (mWindow.Value.AutoDraw)
			{
				mWindow.Value.Draw();
			}
		}
		foreach (KeyValuePair<int, UIWindow> mWindow2 in mWindows)
		{
			mWindow2.Value.mIsMouseOver = mWindow2.Value.WindowId == MouseOverWindowId;
		}
	}

	private static void OnShowWindow(int WindowId)
	{
		UIWindow uIWindow = mWindows[WindowId];
		if (uIWindow.OnOpen != null)
		{
			uIWindow.OnOpen();
		}
	}

	private static void OnHideWindow(int WindowId)
	{
		UIWindow uIWindow = mWindows[WindowId];
		if (uIWindow.OnClose != null)
		{
			uIWindow.OnClose();
		}
	}

	public static Vector2 GetAnchorPosition(Anchor anch)
	{
		Vector2 result = Vector2.zero;
		switch (anch)
		{
		case Anchor.TopLeft:
			result = Vector2.zero;
			break;
		case Anchor.TopMiddle:
			result = new Vector2((float)Screen.width / 2f, 0f);
			break;
		case Anchor.TopRight:
			result = new Vector2(Screen.width, 0f);
			break;
		case Anchor.Left:
			result = new Vector2(0f, (float)Screen.height / 2f);
			break;
		case Anchor.Middle:
			result = new Vector2((float)Screen.width / 2f, (float)Screen.height / 2f);
			break;
		case Anchor.Right:
			result = new Vector2(Screen.width, (float)Screen.height / 2f);
			break;
		case Anchor.BottomLeft:
			result = new Vector2(0f, Screen.height);
			break;
		case Anchor.BottomMiddle:
			result = new Vector2((float)Screen.width / 2f, Screen.height);
			break;
		case Anchor.BottomRight:
			result = new Vector2(Screen.width, Screen.height);
			break;
		}
		return result;
	}

	public static UIWindowCoroutines GetCoroutinesObject()
	{
		if (mCoroutines == null)
		{
			mCoroutines = new GameObject("_UIWindowCoroutines");
			mCoroutines.AddComponent<UIWindowCoroutines>();
		}
		return mCoroutines.GetComponent("UIWindowCoroutines") as UIWindowCoroutines;
	}

	public static void DrawTitle(Rect rect, string text)
	{
		text = text.ToUpper();
		Vector2 vector = GUI.skin.GetStyle("WindowTitle").CalcSize(new GUIContent(text));
		GUI.DrawTexture(new Rect(rect.x + (rect.width - (vector.x + 26f)) / 2f, 58f, vector.x + 26f, 38f), GUI.skin.GetStyle("WindowTitleBackground").normal.background);
		UIElements.TextWithShadow(new Rect(rect.x + (rect.width - vector.x) / 2f, 66f, vector.x, vector.y), text, GUI.skin.GetStyle("WindowTitle"), GUI.skin.GetStyle("WindowTitle").normal.textColor, new Color(0f, 0f, 0f, 0.5f), new Vector2(0f, 2f));
		GUI.DrawTexture(new Rect(rect.x + (rect.width - (vector.x + 14f)) / 2f, 65f, vector.x + 14f, 21f), GUI.skin.GetStyle("WindowTitleOverlay").normal.background);
	}

	public static void DrawBackground(Rect rect, bool withHeader)
	{
		string text = ((!withHeader) ? "WindowBackground2" : "WindowBackground");
		Texture2D background = GUI.skin.GetStyle(text + "BodyTopLeft").normal.background;
		Texture2D background2 = GUI.skin.GetStyle(text + "BodyTopRight").normal.background;
		Texture2D background3 = GUI.skin.GetStyle(text + "BodyBottomLeft").normal.background;
		Texture2D background4 = GUI.skin.GetStyle(text + "BodyBottomRight").normal.background;
		Texture2D background5 = GUI.skin.GetStyle(text + "HorizontalRepeat").normal.background;
		Texture2D background6 = GUI.skin.GetStyle(text + "VerticalRepeat").normal.background;
		Texture2D background7 = GUI.skin.GetStyle("WindowBackgroundMiddleRepeat").normal.background;
		Texture2D background8 = GUI.skin.GetStyle("WindowBackgroundHeaderLeft").normal.background;
		Texture2D background9 = GUI.skin.GetStyle("WindowBackgroundHeaderRight").normal.background;
		Texture2D background10 = GUI.skin.GetStyle("WindowBackgroundHeaderRepeat").normal.background;
		float num = background.height;
		float num2 = background3.height;
		GUI.BeginGroup(rect);
		GUI.DrawTexture(new Rect(0f, 0f, background.width, num), background);
		GUI.DrawTexture(new Rect(rect.width - (float)background2.width, 0f, background2.width, num), background2);
		GUI.DrawTexture(new Rect(0f, rect.height - num2, background3.width, num2), background3);
		GUI.DrawTexture(new Rect(rect.width - (float)background4.width, rect.height - num2, background4.width, num2), background4);
		RepeatHorizontal(new Rect(background.width, (!withHeader) ? 6f : 16f, rect.width - (float)background.width - (float)background2.width, num - ((!withHeader) ? 6f : 16f)), background5, Vector2.zero);
		RepeatHorizontal(new Rect(background3.width, rect.height - num2, rect.width - (float)background3.width - (float)background4.width, num2), background5, new Vector2(0f, 0f - ((float)background5.height - (num2 - 6f))));
		RepeatVertical(new Rect(21f, num, (float)background.width - 21f, rect.height - num - num2), background6, Vector2.zero);
		RepeatVertical(new Rect(rect.width - (float)background2.width, num, (float)background2.width - 21f, rect.height - num - num2), background6, new Vector2(0f - ((float)background6.width - ((float)background2.width - 21f)), 0f));
		GUI.DrawTexture(new Rect(background.width, num, rect.width - (float)background.width - (float)background2.width, rect.height - (float)background.height - (float)background3.height), background7);
		if (withHeader)
		{
			GUI.DrawTexture(new Rect(24f, 24f, background8.width, background8.height), background8);
			GUI.DrawTexture(new Rect(rect.width - (float)background9.width - 23f, 24f, background9.width, background9.height), background9);
			RepeatHorizontal(new Rect(23f + (float)background8.width, 41f, rect.width - (23f + (float)background8.width) - ((float)background9.width + 22f), background10.height), background10, Vector2.zero);
		}
		GUI.EndGroup();
	}

	private static void RepeatHorizontal(Rect r, Texture2D tex, Vector2 texOffset)
	{
		GUI.BeginGroup(r);
		int num = (int)Mathf.Floor(r.width / (float)tex.width) + 1;
		for (int i = 0; i < num; i++)
		{
			GUI.DrawTexture(new Rect(i * tex.width, texOffset.y, tex.width, tex.height), tex);
		}
		GUI.EndGroup();
	}

	private static void RepeatVertical(Rect r, Texture2D tex, Vector2 texOffset)
	{
		GUI.BeginGroup(r);
		int num = (int)Mathf.Floor(r.height / (float)tex.height) + 1;
		for (int i = 0; i < num; i++)
		{
			GUI.DrawTexture(new Rect(texOffset.x, i * tex.height, tex.width, tex.height), tex);
		}
		GUI.EndGroup();
	}

	public bool IsShown()
	{
		return mShowWindow;
	}

	public void Show()
	{
		Toggle(value: true);
	}

	public void Hide()
	{
		Toggle(value: false);
	}

	private void Toggle(bool value)
	{
		ShowWindow = value;
	}

	public void SetPosition(Vector2 pos)
	{
		mWindowRect.x = pos.x;
		mWindowRect.y = pos.y;
	}

	public void SetSize(Vector2 size)
	{
		mWindowRect.width = size.x;
		mWindowRect.height = size.y;
	}

	public void SetAnchor(Anchor anch)
	{
		mAnchor = anch;
		mAnchored = true;
	}

	public bool IsMouseOver()
	{
		return mIsMouseOver;
	}

	private void PreDrawCalculations()
	{
		mCurrentRect = mWindowRect;
		if (mAnchored)
		{
			mCurrentRect.x += GetAnchorPosition(mAnchor).x;
			mCurrentRect.y += GetAnchorPosition(mAnchor).y;
		}
	}

	private void ExtractPositionChanges()
	{
		if (mAnchored)
		{
			mCurrentRect.x -= GetAnchorPosition(mAnchor).x;
			mCurrentRect.y -= GetAnchorPosition(mAnchor).y;
		}
		mWindowRect.x = mCurrentRect.x;
		mWindowRect.y = mCurrentRect.y;
	}

	private void ApplyAlpha(float newAlpha)
	{
		if (GUI.color.a != newAlpha)
		{
			mOriginalAlpha = GUI.color.a;
			GUI.color = new Color(GUI.color.r, GUI.color.g, GUI.color.b, newAlpha);
		}
	}

	private void RestoreAlpha()
	{
		if (GUI.color.a != mOriginalAlpha)
		{
			GUI.color = new Color(GUI.color.r, GUI.color.g, GUI.color.b, mOriginalAlpha);
		}
	}

	public void Draw()
	{
		PreDrawCalculations();
		ApplyAlpha(WindowAlpha);
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.GetStyle("window"));
		if (!mWithBackground)
		{
			gUIStyle.padding = new RectOffset(0, 0, 0, 0);
			gUIStyle.normal.background = null;
		}
		else if (!mWithHeader)
		{
			gUIStyle.padding.top = 74;
		}
		if ((animationCurrentMethod == FadeMethods.None) ? mShowWindow : mShowWindowInternal)
		{
			mCurrentRect = GUI.Window(WindowId, mCurrentRect, OnCallback, string.Empty, gUIStyle);
		}
		RestoreAlpha();
		ExtractPositionChanges();
	}

	private Rect GetBackgroundRect()
	{
		return new Rect(0f, 0f, mCurrentRect.width, mCurrentRect.height);
	}

	public void OnCallback(int WindowId)
	{
		mCurrent = this;
		if (GUI.color.a != WindowAlpha)
		{
			GUI.color = new Color(GUI.color.r, GUI.color.g, GUI.color.b, WindowAlpha);
		}
		if (mWithBackground)
		{
			DrawBackground(GetBackgroundRect(), mWithHeader);
		}
		if (mWithHeader)
		{
			DrawTitle(GetBackgroundRect(), mTitle);
		}
		callback(this.WindowId);
		if (mDraggable)
		{
			if (mWithHeader)
			{
				GUI.DragWindow(new Rect(42f, 32f, GetBackgroundRect().width - 84f, 81f));
			}
			else
			{
				GUI.DragWindow(new Rect(0f, 0f, GetBackgroundRect().width, GetBackgroundRect().height));
			}
		}
		DetectMouseOverWindow();
		mCurrent = null;
	}

	private void DetectMouseOverWindow()
	{
		GUI.Box(new Rect(0f, 0f, mCurrentRect.width, mCurrentRect.height), new GUIContent(string.Empty, "mouseOverWindow:" + WindowId), new GUIStyle());
		if (Event.current.type == EventType.Repaint && GUI.tooltip == "mouseOverWindow:" + WindowId)
		{
			MouseOverWindowId = WindowId;
		}
	}

	public void SetFadeDuration(float v)
	{
		FadeDuration = v;
	}

	private IEnumerator FadeAnimation(FadeMethods method)
	{
		if ((method == FadeMethods.In && IsShown()) || (method == FadeMethods.Out && !IsShown()))
		{
			yield break;
		}
		animationCurrentMethod = method;
		float startTime3 = Time.time;
		switch (method)
		{
		case FadeMethods.In:
		{
			mShowWindowInternal = true;
			OnShowWindow(WindowId);
			float internalDuration2 = FadeDuration - FadeDuration * WindowAlpha;
			startTime3 -= FadeDuration - internalDuration2;
			while (Time.time < startTime3 + internalDuration2)
			{
				float num2 = startTime3 + FadeDuration - Time.time;
				float num3 = FadeDuration - num2;
				WindowAlpha = num3 / FadeDuration;
				yield return 0;
			}
			WindowAlpha = 1f;
			break;
		}
		case FadeMethods.Out:
		{
			float internalDuration2 = FadeDuration * WindowAlpha;
			startTime3 -= FadeDuration - internalDuration2;
			while (Time.time < startTime3 + internalDuration2)
			{
				float num = startTime3 + FadeDuration - Time.time;
				WindowAlpha = num / FadeDuration;
				yield return 0;
			}
			WindowAlpha = 0f;
			mShowWindowInternal = false;
			OnHideWindow(WindowId);
			break;
		}
		}
		animationCurrentMethod = FadeMethods.None;
	}
}

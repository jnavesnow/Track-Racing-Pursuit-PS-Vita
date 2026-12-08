using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class UIElements
{
	public enum Align
	{
		Left = 0,
		Right = 1,
		Center = 2
	}

	public enum TextStyle
	{
		One = 0,
		Two = 1
	}

	public enum TinyButtons
	{
		Accept = 0,
		Decline = 1,
		Social = 2,
		Mail = 3
	}

	public enum IconButtons
	{
		Heart = 0,
		Plus = 1,
		Decline = 2,
		Star = 3
	}

	public enum ArrowButtons
	{
		Left = 0,
		Middle = 1,
		Right = 2
	}

	private class TableData
	{
		public bool IsHeader;

		public int CurrentRowIndex;

		public int CurrentColumnIndex;

		public Dictionary<int, Rect> SavedRowRects = new Dictionary<int, Rect>();

		public Dictionary<int, float> SavedColumnWidth = new Dictionary<int, float>();

		public float BodyHeight;

		public Vector2 ScrollPosition = Vector2.zero;

		public float ScrollViewContentHeight;

		public float CurrentColumnWidth()
		{
			if (SavedColumnWidth.ContainsKey(CurrentColumnIndex))
			{
				return SavedColumnWidth[CurrentColumnIndex];
			}
			return 0f;
		}

		public void SaveColumnWidth(float width)
		{
			SavedColumnWidth[CurrentColumnIndex] = width;
		}

		public void SaveRowRect(Rect r)
		{
			if (r.x != 0f || r.y != 0f || r.width != 1f || r.height != 1f)
			{
				if (SavedRowRects.ContainsKey(CurrentRowIndex))
				{
					SavedRowRects[CurrentRowIndex] = r;
				}
				else
				{
					SavedRowRects.Add(CurrentRowIndex, r);
				}
			}
		}

		public Rect GetCurrentRowRect()
		{
			if (SavedRowRects.ContainsKey(CurrentRowIndex))
			{
				return SavedRowRects[CurrentRowIndex];
			}
			return new Rect(0f, 0f, 0f, 0f);
		}
	}

	private static float defaultTooltipMaxWidth = 410f;

	private static int TableCurrentControlID = 0;

	private static Dictionary<int, TableData> TablesData = new Dictionary<int, TableData>();

	public static void Text(Rect rect, string text)
	{
		Text(rect, text, TextStyle.One);
	}

	public static void Text(Rect rect, string text, TextStyle textStyle)
	{
		GUILayout.BeginArea(rect);
		Text(text, textStyle);
		GUILayout.EndArea();
	}

	public static void Text(string text)
	{
		Text(text, TextStyle.One);
	}

	public static void Text(string text, TextStyle textStyle)
	{
		string styleName = "TextStyle1";
		switch (textStyle)
		{
		case TextStyle.One:
			styleName = "TextStyle1";
			break;
		case TextStyle.Two:
			styleName = "TextStyle2";
			break;
		}
		GUIStyle style = GUI.skin.GetStyle(styleName);
		GUIStyle gUIStyle = new GUIStyle(style);
		gUIStyle.contentOffset = new Vector2(1f, 2f);
		gUIStyle.normal.textColor = new Color(0f, 0f, 0f, 0.35f);
		GUILayout.Label(text, gUIStyle);
		GUI.Label(GUILayoutUtility.GetLastRect(), text, style);
	}

	public static void ImageBox(string textureResource)
	{
		Texture2D texture2D = Resources.Load(textureResource) as Texture2D;
		if ((bool)texture2D)
		{
			ImageBox(texture2D);
		}
	}

	public static void ImageBox(Texture2D imageTexture)
	{
		GUIStyle style = GUI.skin.GetStyle("ImageBoxBackground");
		GUIStyle style2 = GUI.skin.GetStyle("ImageBoxOverlay");
		GUILayout.Box(imageTexture, style);
		Rect lastRect = GUILayoutUtility.GetLastRect();
		GUI.Box(new Rect(lastRect.x + (float)style.padding.left, lastRect.y + (float)style.padding.top, lastRect.width - (float)(style.padding.left + style.padding.right), lastRect.height - (float)(style.padding.top + style.padding.bottom)), new GUIContent(string.Empty), style2);
	}

	private static string StripColorTag(string source)
	{
		return Regex.Replace(source, "<(color=#(.*?)|/color)>", string.Empty);
	}

	public static void TextWithShadow(Rect rect, string text, GUIStyle style, Color txtColor, Color shadowColor)
	{
		TextWithShadow(rect, new GUIContent(text), style, txtColor, shadowColor, new Vector2(1f, 1f));
	}

	public static void TextWithShadow(Rect rect, string text, GUIStyle style, Color txtColor, Color shadowColor, Vector2 direction)
	{
		TextWithShadow(rect, new GUIContent(text), style, txtColor, shadowColor, direction);
	}

	public static void TextWithShadow(Rect rect, GUIContent content, GUIStyle style, Color txtColor, Color shadowColor, Vector2 direction)
	{
		GUIStyle gUIStyle = new GUIStyle(style);
		gUIStyle.normal.textColor = shadowColor;
		rect.x += direction.x;
		rect.y += direction.y;
		GUI.Label(rect, new GUIContent(StripColorTag(content.text)), gUIStyle);
		gUIStyle.normal.textColor = txtColor;
		rect.x -= direction.x;
		rect.y -= direction.y;
		GUI.Label(rect, content, gUIStyle);
	}

	public static void TextWithShadow(string content, GUIStyle style, Color txtColor, Color shadowColor, Vector2 direction)
	{
		TextWithShadow(new GUIContent(content), style, txtColor, shadowColor, direction);
	}

	public static void TextWithShadow(GUIContent content, GUIStyle style, Color txtColor, Color shadowColor, Vector2 direction)
	{
		GUIStyle gUIStyle = new GUIStyle(style);
		Rect rect = GUILayoutUtility.GetRect(content, style);
		gUIStyle.normal.textColor = shadowColor;
		GUI.Label(new Rect(direction.x + rect.x, direction.y + rect.y, rect.width, rect.height), new GUIContent(StripColorTag(content.text)), gUIStyle);
		gUIStyle.normal.textColor = txtColor;
		GUI.Label(rect, content, gUIStyle);
	}

	public static void Separator(Vector2 position)
	{
		GUILayout.BeginArea(new Rect(position.x, position.y, GUI.skin.GetStyle("Separator").fixedWidth, GUI.skin.GetStyle("Separator").fixedHeight));
		Separator();
		GUILayout.EndArea();
	}

	public static void Separator(Align align)
	{
		if (align != Align.Left)
		{
			GUILayout.BeginHorizontal();
		}
		if (align != Align.Left)
		{
			GUILayout.FlexibleSpace();
		}
		Separator();
		if (align == Align.Center)
		{
			GUILayout.FlexibleSpace();
		}
		if (align != Align.Left)
		{
			GUILayout.EndHorizontal();
		}
	}

	public static void Separator()
	{
		GUILayout.Box(string.Empty, GUI.skin.GetStyle("Separator"));
	}

	public static bool Button(Rect rect, string text)
	{
		GUILayout.BeginArea(rect);
		bool result = Button(text, Align.Left);
		GUILayout.EndArea();
		return result;
	}

	public static bool Button(string text)
	{
		return Button(text, Align.Left);
	}

	public static bool Button(string text, Align align)
	{
		GUIStyle style = GUI.skin.GetStyle("button");
		GUIStyle style2 = GUI.skin.GetStyle("buttonText");
		Texture2D background = GUI.skin.GetStyle("buttonTextOverlay").normal.background;
		text = text.ToUpper();
		if (align != Align.Left)
		{
			GUILayout.BeginHorizontal();
		}
		if (align != Align.Left)
		{
			GUILayout.FlexibleSpace();
		}
		Rect rect = GUILayoutUtility.GetRect(new GUIContent(text), style);
		RectInteraction rectInteraction = RectInteraction.Get(new Rect(rect.x + 16f, rect.y + 15f, rect.width - 32f, rect.height - 15f - 18f));
		if (Event.current.type == EventType.Repaint)
		{
			style.Draw(rect, text, rectInteraction.IsHovered, rectInteraction.IsPressed, on: false, hasKeyboardFocus: false);
		}
		if (!string.IsNullOrEmpty(text))
		{
			TextWithShadow(rect, text, style2, rectInteraction.IsPressed ? style2.active.textColor : ((!rectInteraction.IsHovered) ? style2.normal.textColor : style2.hover.textColor), rectInteraction.IsPressed ? style2.onActive.textColor : ((!rectInteraction.IsHovered) ? style2.onNormal.textColor : style2.onHover.textColor), new Vector2(1f, 2f));
		}
		GUI.DrawTexture(new Rect(rect.x + 45f, rect.y + 31f, rect.width - 90f, rect.height - 62f), background);
		if (align == Align.Center)
		{
			GUILayout.FlexibleSpace();
		}
		if (align != Align.Left)
		{
			GUILayout.EndHorizontal();
		}
		return rectInteraction.Click;
	}

	public static bool TinyButton(TinyButtons btn)
	{
		return TinyButton(btn, Align.Left);
	}

	public static bool TinyButton(TinyButtons btn, Align align)
	{
		GUIStyle style = GUI.skin.GetStyle("tinyButton");
		GUIStyle gUIStyle = new GUIStyle();
		switch (btn)
		{
		case TinyButtons.Accept:
			gUIStyle = GUI.skin.GetStyle("tinyButtonAccept");
			break;
		case TinyButtons.Decline:
			gUIStyle = GUI.skin.GetStyle("tinyButtonDecline");
			break;
		case TinyButtons.Social:
			gUIStyle = GUI.skin.GetStyle("tinyButtonSocial");
			break;
		case TinyButtons.Mail:
			gUIStyle = GUI.skin.GetStyle("tinyButtonMail");
			break;
		}
		Texture2D background = gUIStyle.normal.background;
		if (align != Align.Left)
		{
			GUILayout.BeginHorizontal();
		}
		if (align != Align.Left)
		{
			GUILayout.FlexibleSpace();
		}
		Rect rect = GUILayoutUtility.GetRect(new GUIContent(background), style);
		RectInteraction rectInteraction = RectInteraction.Get(new Rect(rect.x + 4f, rect.y + 4f, rect.width - 8f, rect.height - 8f));
		if (Event.current.type == EventType.Repaint)
		{
			style.Draw(rect, new GUIContent(string.Empty), rectInteraction.IsHovered, rectInteraction.IsPressed, on: false, hasKeyboardFocus: false);
		}
		GUI.DrawTexture(new Rect(gUIStyle.contentOffset.x + (rect.x + (rect.width - (float)background.width) / 2f), gUIStyle.contentOffset.y + (rect.y + (rect.height - (float)background.height) / 2f), background.width, background.height), background);
		if (align == Align.Center)
		{
			GUILayout.FlexibleSpace();
		}
		if (align != Align.Left)
		{
			GUILayout.EndHorizontal();
		}
		return rectInteraction.Click;
	}

	public static bool IconButton(IconButtons btn)
	{
		return IconButton(btn, Align.Left);
	}

	public static bool IconButton(IconButtons btn, Align align)
	{
		string styleName = string.Empty;
		switch (btn)
		{
		case IconButtons.Star:
			styleName = "StarButton";
			break;
		case IconButtons.Plus:
			styleName = "PlusButton";
			break;
		case IconButtons.Decline:
			styleName = "DeclineButton";
			break;
		case IconButtons.Heart:
			styleName = "HeartButton";
			break;
		}
		GUIStyle style = GUI.skin.GetStyle(styleName);
		if (align != Align.Left)
		{
			GUILayout.BeginHorizontal();
		}
		if (align != Align.Left)
		{
			GUILayout.FlexibleSpace();
		}
		bool result = GUILayout.Button(string.Empty, style);
		if (align == Align.Center)
		{
			GUILayout.FlexibleSpace();
		}
		if (align != Align.Left)
		{
			GUILayout.EndHorizontal();
		}
		return result;
	}

	public static bool ArrowButton(ArrowButtons type)
	{
		return ArrowButton(type, Align.Left);
	}

	public static bool ArrowButton(ArrowButtons type, Align align)
	{
		string text = string.Empty;
		switch (type)
		{
		case ArrowButtons.Left:
			text = "arrowButtonLeft";
			break;
		case ArrowButtons.Middle:
			text = "arrowButtonMiddle";
			break;
		case ArrowButtons.Right:
			text = "arrowButtonRight";
			break;
		}
		if (align != Align.Left)
		{
			GUILayout.BeginHorizontal();
		}
		if (align != Align.Left)
		{
			GUILayout.FlexibleSpace();
		}
		bool result = GUILayout.Button(string.Empty, text);
		if (align == Align.Center)
		{
			GUILayout.FlexibleSpace();
		}
		if (align != Align.Left)
		{
			GUILayout.EndHorizontal();
		}
		return result;
	}

	public static bool SmallButton(string text)
	{
		return SmallButton(text, Align.Left);
	}

	public static bool SmallButton(string text, Align align)
	{
		GUIStyle style = GUI.skin.GetStyle("smallButton");
		GUIStyle style2 = GUI.skin.GetStyle("smallButtonText");
		Texture2D background = GUI.skin.GetStyle("smallButtonTextOverlay").normal.background;
		text = text.ToUpper();
		if (align != Align.Left)
		{
			GUILayout.BeginHorizontal();
		}
		if (align != Align.Left)
		{
			GUILayout.FlexibleSpace();
		}
		Rect rect = GUILayoutUtility.GetRect(new GUIContent(text), style);
		RectInteraction rectInteraction = RectInteraction.Get(new Rect(rect.x + 4f, rect.y + 4f, rect.width - 8f, rect.height - 8f));
		if (Event.current.type == EventType.Repaint)
		{
			style.Draw(rect, text, rectInteraction.IsHovered, rectInteraction.IsPressed, on: false, hasKeyboardFocus: false);
		}
		if (!string.IsNullOrEmpty(text))
		{
			TextWithShadow(rect, text, style2, rectInteraction.IsPressed ? style2.active.textColor : ((!rectInteraction.IsHovered) ? style2.normal.textColor : style2.hover.textColor), rectInteraction.IsPressed ? style2.onActive.textColor : ((!rectInteraction.IsHovered) ? style2.onNormal.textColor : style2.onHover.textColor), new Vector2(1f, 2f));
		}
		GUI.DrawTexture(new Rect(rect.x + 11f, rect.y + 12f, rect.width - 22f, rect.height - 24f), background);
		if (align == Align.Center)
		{
			GUILayout.FlexibleSpace();
		}
		if (align != Align.Left)
		{
			GUILayout.EndHorizontal();
		}
		return rectInteraction.Click;
	}

	public static void BeginBox(params GUILayoutOption[] options)
	{
		GUILayout.BeginHorizontal("textArea", options);
		GUILayout.BeginVertical();
	}

	public static void EndBox()
	{
		GUILayout.EndVertical();
		GUILayout.EndHorizontal();
	}

	public static void BoxTitle(string text)
	{
		GUIStyle style = GUI.skin.GetStyle("textContainerTitle");
		TextWithShadow(text, style, style.normal.textColor, style.hover.textColor, new Vector2(0f, 2f));
	}

	public static void BoxText(string text)
	{
		GUIStyle style = GUI.skin.GetStyle("textContainerText");
		TextWithShadow(text, style, style.normal.textColor, style.hover.textColor, new Vector2(0f, 2f));
	}

	public static bool Toggle(bool toggle, string text)
	{
		return Toggle(toggle, text, Align.Left);
	}

	public static bool Toggle(bool toggle, string text, Align align)
	{
		GUIStyle style = GUI.skin.GetStyle("toggleText");
		GUILayout.BeginHorizontal();
		if (align == Align.Left)
		{
			GUILayout.Space(9f);
		}
		if (align != Align.Left)
		{
			GUILayout.FlexibleSpace();
		}
		Rect rect = GUILayoutUtility.GetRect(new GUIContent(string.Empty), "Toggle");
		Rect rect2 = GUILayoutUtility.GetRect(new GUIContent(text), style);
		RectInteraction rectInteraction = RectInteraction.Get(new Rect(rect.x, rect.y, rect.width + rect2.width, rect.height));
		if (Event.current.type == EventType.Repaint)
		{
			GUI.skin.GetStyle("Toggle").Draw(rect, rectInteraction.IsHovered, rectInteraction.IsPressed, toggle, hasKeyboardFocus: false);
		}
		TextWithShadow(new Rect(rect.x + rect.width, rect.y, rect2.width, rect2.height), text, style, style.normal.textColor, new Color(0f, 0f, 0f, 0.35f), new Vector2(1f, 2f));
		if (rectInteraction.Click)
		{
			toggle = !toggle;
		}
		if (align == Align.Center)
		{
			GUILayout.FlexibleSpace();
		}
		if (align == Align.Right)
		{
			GUILayout.Space(9f);
		}
		GUILayout.EndHorizontal();
		return toggle;
	}

	public static int ToggleList(int selected, string[] items)
	{
		return ToggleList(selected, items, 10f);
	}

	public static int ToggleList(int selected, string[] items, float spacing)
	{
		selected = ((selected >= 0) ? ((selected < items.Length) ? selected : (items.Length - 1)) : 0);
		GUIStyle style = GUI.skin.GetStyle("radioToggle");
		GUIStyle style2 = GUI.skin.GetStyle("toggleText");
		for (int i = 0; i < items.Length; i++)
		{
			if (i > 0)
			{
				GUILayout.Space(spacing);
			}
			GUILayout.BeginHorizontal();
			GUILayout.Space(14f);
			Rect rect = GUILayoutUtility.GetRect(new GUIContent(string.Empty), style);
			Rect rect2 = GUILayoutUtility.GetRect(new GUIContent(items[i]), style2);
			RectInteraction rectInteraction = RectInteraction.Get(new Rect(rect.x, rect.y, rect.width + rect2.width, rect.height));
			if (Event.current.type == EventType.Repaint)
			{
				style.Draw(rect, rectInteraction.IsHovered, rectInteraction.IsPressed, selected == i, hasKeyboardFocus: false);
			}
			TextWithShadow(new Rect(rect.x + rect.width, rect2.y - 8f, rect2.width, rect2.height), items[i], style2, style2.normal.textColor, new Color(0f, 0f, 0f, 0.35f), new Vector2(1f, 2f));
			if (rectInteraction.Click)
			{
				selected = i;
			}
			GUILayout.EndHorizontal();
		}
		return selected;
	}

	public static Vector2 BeginScrollView(Vector2 scrollPosition, params GUILayoutOption[] options)
	{
		GUILayout.BeginHorizontal();
		GUILayout.Space(GUI.skin.GetStyle("scrollview").overflow.left);
		GUILayout.BeginVertical();
		GUILayout.Space(GUI.skin.GetStyle("scrollview").overflow.top);
		return GUILayout.BeginScrollView(scrollPosition, options);
	}

	public static void EndScrollView()
	{
		GUILayout.EndScrollView();
		GUILayout.Space(GUI.skin.GetStyle("scrollview").overflow.bottom);
		GUILayout.EndVertical();
		GUILayout.Space(GUI.skin.GetStyle("scrollview").overflow.right);
		GUILayout.EndHorizontal();
	}

	public static void TooltipBox(Vector2 position, string text)
	{
		TooltipBox(position, text, 0f);
	}

	public static void TooltipBox(Vector2 position, string text, float maxWidth)
	{
		GUIStyle style = GUI.skin.GetStyle("tooltipBox");
		float num = ((!(maxWidth > 0f)) ? defaultTooltipMaxWidth : maxWidth);
		float num2 = style.CalcHeight(new GUIContent(text), num);
		GUILayout.BeginArea(new Rect(position.x - (float)style.overflow.left, position.y - (float)style.overflow.top, num + (float)style.overflow.left + (float)style.overflow.right, num2 + (float)style.overflow.top + (float)style.overflow.bottom));
		GUILayout.BeginHorizontal();
		GUILayout.Space(style.overflow.left);
		TooltipBox(text, maxWidth);
		GUILayout.Space(style.overflow.right);
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
	}

	public static void TooltipBox(string text)
	{
		TooltipBox(text, 0f);
	}

	public static void TooltipBox(string text, float maxWidth)
	{
		GUIStyle style = GUI.skin.GetStyle("tooltipBox");
		GUIStyle style2 = GUI.skin.GetStyle("tooltipBoxText");
		if (maxWidth > 0f)
		{
			GUILayout.Box(text, style, GUILayout.MaxWidth(maxWidth));
		}
		else
		{
			GUILayout.Box(text, style);
		}
		Rect lastRect = GUILayoutUtility.GetLastRect();
		GUI.DrawTexture(new Rect(lastRect.x - 7f, lastRect.y + 16f, 22f, 14f), GUI.skin.GetStyle("tooltipAnchor").normal.background);
		TextWithShadow(new Rect(lastRect.x + (float)style.padding.left, lastRect.y + (float)style.padding.top, lastRect.width - (float)style.padding.left - (float)style.padding.right, lastRect.height - (float)style.padding.top - (float)style.padding.bottom), text, style2, style2.normal.textColor, style2.onNormal.textColor, new Vector2(0f, 2f));
	}

	public static void Label(string text)
	{
		GUIStyle style = GUI.skin.GetStyle("label");
		TextWithShadow(text, style, style.normal.textColor, style.onNormal.textColor, new Vector2(0f, 2f));
	}

	public static string LabeledTextField(string value, string label, params GUILayoutOption[] options)
	{
		GUILayout.BeginHorizontal();
		GUILayout.BeginVertical();
		GUILayout.Space(23f);
		value = GUILayout.TextField(value, options);
		Rect lastRect = GUILayoutUtility.GetLastRect();
		GUI.BeginGroup(new Rect(lastRect.x, lastRect.y - 23f, lastRect.width, 34f));
		GUIStyle gUIStyle = new GUIStyle("label");
		gUIStyle.alignment = TextAnchor.UpperCenter;
		TextWithShadow(new Rect(0f, 0f, lastRect.width, 20f), label, gUIStyle, gUIStyle.normal.textColor, gUIStyle.onNormal.textColor, new Vector2(0f, 2f));
		GUI.Box(new Rect((lastRect.width - 333f) / 2f, 25f, 333f, 8f), string.Empty, "InputLabelBackground");
		GUI.EndGroup();
		GUILayout.EndVertical();
		GUILayout.EndHorizontal();
		return value;
	}

	public static void LoadingBar(Vector2 position, float percent)
	{
		Texture2D background = GUI.skin.GetStyle("LoadingBarBackground").normal.background;
		Texture2D background2 = GUI.skin.GetStyle("LoadingBarFill").normal.background;
		GUIStyle style = GUI.skin.GetStyle("LoadingBarText");
		GUI.BeginGroup(new Rect(position.x, position.y, 756f, 88f));
		GUI.DrawTexture(new Rect(0f, 0f, 756f, 88f), background);
		GUI.BeginGroup(new Rect(26f, 27f, percent * (float)background2.width, background2.height));
		GUI.DrawTexture(new Rect(0f, 0f, background2.width, background2.height), background2);
		GUI.EndGroup();
		TextWithShadow(new Rect(0f, 0f, 756f, 88f), "Loading", style, style.normal.textColor, style.onNormal.textColor, new Vector2(0f, 2f));
		GUI.EndGroup();
	}

	private static TableData GetCurrentTableData()
	{
		if (TablesData.ContainsKey(TableCurrentControlID))
		{
			return TablesData[TableCurrentControlID];
		}
		TablesData.Add(TableCurrentControlID, new TableData());
		return TablesData[TableCurrentControlID];
	}

	public static void BeginTable(int ControlID)
	{
		TableCurrentControlID = ControlID;
		GUILayout.BeginVertical("table");
		GetCurrentTableData().CurrentRowIndex = 0;
	}

	public static void EndTable()
	{
		GUILayout.EndVertical();
	}

	public static void BeginTableHeader()
	{
		GUILayout.BeginHorizontal("tableHeader");
		GetCurrentTableData().IsHeader = true;
		GetCurrentTableData().CurrentColumnIndex = 0;
	}

	public static void EndTableHeader()
	{
		GUILayout.EndHorizontal();
		GetCurrentTableData().IsHeader = false;
	}

	public static void BeginTableBody(float height)
	{
		GetCurrentTableData().BodyHeight = height;
		GUILayout.BeginHorizontal();
		GetCurrentTableData().ScrollPosition = GUILayout.BeginScrollView(GetCurrentTableData().ScrollPosition, "tableScrollView", GUILayout.Height(height));
		GUILayout.BeginVertical();
	}

	public static void EndTableBody()
	{
		GUILayout.EndVertical();
		if (Event.current.type == EventType.Repaint)
		{
			GetCurrentTableData().ScrollViewContentHeight = GUILayoutUtility.GetLastRect().height;
		}
		GUILayout.EndScrollView();
		if (Event.current.type != EventType.Repaint && GetCurrentTableData().ScrollViewContentHeight > GetCurrentTableData().BodyHeight)
		{
			GUILayout.Space(6f);
		}
		GUILayout.EndHorizontal();
	}

	public static RectInteraction BeginTableRow()
	{
		GUIStyle gUIStyle = new GUIStyle("tableRow");
		RectInteraction rectInteraction = RectInteraction.Get(GetCurrentTableData().GetCurrentRowRect(), useEvents: false);
		if (rectInteraction.IsHovered)
		{
			gUIStyle.normal.background = gUIStyle.hover.background;
		}
		gUIStyle.hover.background = null;
		GUILayout.BeginHorizontal(gUIStyle);
		GetCurrentTableData().CurrentColumnIndex = 0;
		return rectInteraction;
	}

	public static void EndTableRow()
	{
		GUILayout.EndHorizontal();
		if (Event.current.type == EventType.Repaint)
		{
			GetCurrentTableData().SaveRowRect(GUILayoutUtility.GetLastRect());
		}
		GetCurrentTableData().CurrentRowIndex++;
	}

	public static void TableColumn(string text)
	{
		TableColumn(new GUIContent(text), 0f);
	}

	public static void TableColumn(GUIContent text)
	{
		TableColumn(text, 0f);
	}

	public static void TableColumn(string text, float width)
	{
		TableColumn(new GUIContent(text), width);
	}

	public static void TableColumn(GUIContent text, float width)
	{
		string text2 = ((!GetCurrentTableData().IsHeader) ? "tableText" : "tableHeaderText");
		GUIStyle gUIStyle = GUI.skin.GetStyle(text2);
		GUIStyle style = GUI.skin.GetStyle((!GetCurrentTableData().IsHeader) ? "tableSeparator" : "tableHeaderSeparator");
		if (width > 0f)
		{
			gUIStyle = new GUIStyle(text2);
			gUIStyle.fixedWidth = width;
		}
		else if (!GetCurrentTableData().IsHeader && GetCurrentTableData().CurrentColumnWidth() > 0f)
		{
			gUIStyle = new GUIStyle(text2);
			gUIStyle.fixedWidth = GetCurrentTableData().CurrentColumnWidth();
		}
		if (GetCurrentTableData().CurrentColumnIndex > 0)
		{
			GUILayout.Box(string.Empty, style);
		}
		TextWithShadow(text, gUIStyle, gUIStyle.normal.textColor, gUIStyle.onNormal.textColor, new Vector2(0f, 2f));
		if (GetCurrentTableData().IsHeader)
		{
			if (width > 0f)
			{
				GetCurrentTableData().SaveColumnWidth(width);
			}
			else if (Event.current.type == EventType.Repaint)
			{
				GetCurrentTableData().SaveColumnWidth(GUILayoutUtility.GetLastRect().width);
			}
		}
		GetCurrentTableData().CurrentColumnIndex++;
	}

	public static void BeginTableColumn()
	{
		BeginTableColumn(0f);
	}

	public static void BeginTableColumn(float width)
	{
		GUIStyle style = GUI.skin.GetStyle((!GetCurrentTableData().IsHeader) ? "tableSeparator" : "tableHeaderSeparator");
		if (GetCurrentTableData().IsHeader && width > 0f)
		{
			GetCurrentTableData().SaveColumnWidth(width);
		}
		if (!GetCurrentTableData().IsHeader && width == 0f && GetCurrentTableData().CurrentColumnWidth() > 0f)
		{
			width = GetCurrentTableData().CurrentColumnWidth();
		}
		if (GetCurrentTableData().CurrentColumnIndex > 0)
		{
			GUILayout.Box(string.Empty, style);
		}
		if (width > 0f)
		{
			GUILayout.BeginVertical(GUILayout.Width(width));
		}
		else
		{
			GUILayout.BeginVertical();
		}
		GUILayout.BeginHorizontal("tableColumn");
	}

	public static void EndTableColumn()
	{
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
		if (GetCurrentTableData().IsHeader && Event.current.type == EventType.Repaint && GetCurrentTableData().CurrentColumnWidth() == 0f)
		{
			GetCurrentTableData().SaveColumnWidth(GUILayoutUtility.GetLastRect().width);
		}
		GetCurrentTableData().CurrentColumnIndex++;
	}
}

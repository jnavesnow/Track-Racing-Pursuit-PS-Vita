using System;
using UnityEngine;

public class InputField : bs
{
	private EasyFontTextMesh chatInput;

	private bool keyboardOpen;

	public Action a;

	public string Text
	{
		get
		{
			if (chatInput == null)
			{
				chatInput = GetComponent<EasyFontTextMesh>();
			}
			return (chatInput != null) ? chatInput.Text : string.Empty;
		}
		set
		{
			if (chatInput == null)
			{
				chatInput = GetComponent<EasyFontTextMesh>();
			}
			if (chatInput != null)
			{
				chatInput.Text = value;
			}
		}
	}

	public bool IsKeyboardOpen
	{
		get
		{
			return keyboardOpen;
		}
	}

	public void Start()
	{
		chatInput = GetComponent<EasyFontTextMesh>();
	}

	private void Update()
	{
		if (keyboardOpen)
		{
			return;
		}
		if (bs.win.enabled)
		{
			return;
		}
		bool pointerDown = VitaInput.touchCount > 0 || VitaInput.GetKeyDown(KeyCode.Mouse0);
		if (pointerDown && PointerIntersects())
		{
			MonoBehaviour.print("Show Input");
			ShowTouchKeyboard();
			return;
		}
		string inputString = VitaInput.inputString;
		for (int i = 0; i < inputString.Length; i++)
		{
			char c = inputString[i];
			switch (c)
			{
			case '\b':
				if (Text.Length > 0)
				{
					Text = Text.Substring(0, Text.Length - 1);
				}
				break;
			case '\n':
			case '\r':
				if (!bs.android && a != null)
				{
					a();
				}
				break;
			default:
				Text += c;
				break;
			}
			Check();
		}
		Text = Loader.Filter(Text);
	}

	private bool PointerIntersects()
	{
		if (Button.Intersects(base.renderer))
		{
			return true;
		}
		for (int i = 0; i < VitaInput.touchCount; i++)
		{
			Touch touch = VitaInput.GetTouch(i);
			if (base.renderer.bounds.IntersectRay(bs.CameraMain.ScreenPointToRay(touch.position)))
			{
				return true;
			}
		}
		return false;
	}

	public void ShowTouchKeyboard()
	{
		if (keyboardOpen)
		{
			return;
		}
		MonoBehaviour.print("ShowKeyboard");
		string current = Text;
		if (current == null)
		{
			current = string.Empty;
			Text = current;
		}
		keyboardOpen = VitaNativeKeyboard.Open(current, delegate(string result, bool done)
		{
			keyboardOpen = false;
			Text = result ?? string.Empty;
			Text = Loader.Filter(Text);
			if (done && Check() && !bs.android && a != null)
			{
				a();
			}
		});
	}

	public bool Check()
	{
		if (Text.Length > 14)
		{
			Text = Text.Substring(0, 14);
		}
		return Text.Length > 3;
	}
}

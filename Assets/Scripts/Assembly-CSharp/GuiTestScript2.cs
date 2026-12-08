using UnityEngine;

public class GuiTestScript2 : bs
{
	public bool doWindow0 = true;

	public bool doWindow1 = true;

	public bool doWindow2 = true;

	public bool doWindow3 = true;

	public bool doWindow4 = true;

	private float frameOffset;

	private float FrameOffsetX;

	private float FrameOffsetY;

	private float HroizSliderValue = 0.5f;

	private float leafOffset;

	public GUISkin mySkin;

	private string NecroText = "This started as a question... How flexible is the built in GUI in unity? The answer... pretty damn flexible! At first I wasn\ufffdt so sure; it seemed no one ever used it to make a non OS style GUI at least not a publicly available one. So I decided I couldn\ufffdt be sure until I tried to develop a full GUI, Long story short Necromancer was the result and is now available to the general public, free for comercial and non-comercial use. I only ask that if you add something Share it.   Credits to Kevin King for the fonts.";

	private float RibbonOffsetX;

	private float RibbonOffsetY;

	private Vector2 scrollPosition;

	private float skullOffset;

	private float SkullOffsetX;

	private float SkullOffsetY;

	private float spikeCount;

	private bool ToggleBTN;

	private float VertSliderValue = 0.5f;

	private Rect windowRect0 = new Rect(500f, 140f, 350f, 510f);

	private Rect windowRect1 = new Rect(380f, 40f, 262f, 420f);

	private Rect windowRect2 = new Rect(700f, 40f, 306f, 480f);

	private Rect windowRect3 = new Rect(0f, 40f, 350f, 500f);

	private float WSribbonOffsetX;

	private float WSribbonOffsetY;

	private float WSwaxOffsetX;

	private float WSwaxOffsetY;

	public void Awake()
	{
		mySkin = Object.Instantiate(mySkin);
	}

	private void AddSpikes(float winX)
	{
		spikeCount = Mathf.Floor(winX - 152f) / 22f;
		GUILayout.BeginHorizontal();
		GUILayout.Label(string.Empty, "SpikeLeft");
		for (int i = 0; (float)i < spikeCount; i++)
		{
			GUILayout.Label(string.Empty, "SpikeMid");
		}
		GUILayout.Label(string.Empty, "SpikeRight");
		GUILayout.EndHorizontal();
	}

	private void FancyTop(float topX)
	{
		leafOffset = topX / 2f - 64f;
		frameOffset = topX / 2f - 27f;
		skullOffset = topX / 2f - 20f;
		GUI.Label(new Rect(leafOffset, 18f, 0f, 0f), string.Empty, "GoldLeaf");
		GUI.Label(new Rect(frameOffset, 3f, 0f, 0f), string.Empty, "IconFrame");
		GUI.Label(new Rect(skullOffset, 12f, 0f, 0f), string.Empty, "Skull");
	}

	private void WaxSeal(float x, float y)
	{
		WSwaxOffsetX = x - 120f;
		WSwaxOffsetY = y - 115f;
		WSribbonOffsetX = x - 114f;
		WSribbonOffsetY = y - 83f;
		GUI.Label(new Rect(WSribbonOffsetX, WSribbonOffsetY, 0f, 0f), string.Empty, "RibbonBlue");
		GUI.Label(new Rect(WSwaxOffsetX, WSwaxOffsetY, 0f, 0f), string.Empty, "WaxSeal");
	}

	private void DeathBadge(float x, float y)
	{
		RibbonOffsetX = x;
		FrameOffsetX = x + 3f;
		SkullOffsetX = x + 10f;
		RibbonOffsetY = y + 22f;
		FrameOffsetY = y;
		SkullOffsetY = y + 9f;
		GUI.Label(new Rect(RibbonOffsetX, RibbonOffsetY, 0f, 0f), string.Empty, "RibbonRed");
		GUI.Label(new Rect(FrameOffsetX, FrameOffsetY, 0f, 0f), string.Empty, "IconFrame");
		GUI.Label(new Rect(SkullOffsetX, SkullOffsetY, 0f, 0f), string.Empty, "Skull");
	}

	private void DoMyWindow0(int windowID)
	{
		AddSpikes(windowRect0.width);
		GUILayout.BeginVertical();
		GUILayout.Space(8f);
		GUILayout.Label(string.Empty, "Divider");
		GUILayout.Label("Standard Label");
		GUILayout.Label("Short Label", "ShortLabel");
		GUILayout.Label(string.Empty, "Divider");
		GUILayout.Button("Standard Button");
		GUILayout.Button("Short Button", "ShortButton");
		GUILayout.Label(string.Empty, "Divider");
		ToggleBTN = GUILayout.Toggle(ToggleBTN, "This is a Toggle Button");
		GUILayout.Label(string.Empty, "Divider");
		GUILayout.Box("This is a textbox\n this can be expanded by using \\n");
		GUILayout.TextField("This is a textfield\n You cant see this text!!");
		GUILayout.TextArea("This is a textArea\n this can be expanded by using \\n");
		GUILayout.EndVertical();
		GUI.DragWindow(new Rect(0f, 0f, 10000f, 10000f));
	}

	private void DoMyWindow1(int windowID)
	{
		AddSpikes(windowRect1.width);
		GUILayout.BeginVertical();
		GUILayout.Label(string.Empty, "Divider");
		GUILayout.Label("Plain Text", "PlainText");
		GUILayout.Label("Italic Text", "ItalicText");
		GUILayout.Label("Light Text", "LightText");
		GUILayout.Label("Bold Text", "BoldText");
		GUILayout.Label("Disabled Text", "DisabledText");
		GUILayout.Label("Cursed Text", "CursedText");
		GUILayout.Label("Legendary Text", "LegendaryText");
		GUILayout.Label("Outlined Text", "OutlineText");
		GUILayout.Label("Italic Outline Text", "ItalicOutlineText");
		GUILayout.Label("Light Outline Text", "LightOutlineText");
		GUILayout.Label("Bold Outline Text", "BoldOutlineText");
		GUILayout.EndVertical();
		GUI.DragWindow(new Rect(0f, 0f, 10000f, 10000f));
	}

	private void DoMyWindow2(int windowID)
	{
		AddSpikes(windowRect2.width);
		GUILayout.Space(8f);
		GUILayout.BeginVertical();
		GUILayout.BeginHorizontal();
		scrollPosition = GUILayout.BeginScrollView(scrollPosition, true, true);
		GUILayout.Label(NecroText, "PlainText");
		GUILayout.EndScrollView();
		GUILayout.EndHorizontal();
		GUILayout.Space(8f);
		HroizSliderValue = GUILayout.HorizontalSlider(HroizSliderValue, 0f, 1.1f);
		VertSliderValue = GUILayout.VerticalSlider(VertSliderValue, 0f, 1.1f, GUILayout.Height(70f));
		DeathBadge(200f, 350f);
		GUILayout.EndVertical();
		GUI.DragWindow(new Rect(0f, 0f, 10000f, 10000f));
	}

	private void DoMyWindow3(int windowID)
	{
		AddSpikes(windowRect3.width);
		FancyTop(windowRect0.width);
		GUILayout.Space(8f);
		GUILayout.BeginVertical();
		GUILayout.Label("Necromancer\nasdasd");
		GUILayout.Label(string.Empty, "Divider");
		GUILayout.Label("Necromancer is a free to use GUI for the unity community. this skin can be used in commercial and non-commercial products.", "LightText");
		GUILayout.Label(string.Empty, "Divider");
		GUILayout.Space(8f);
		doWindow0 = GUILayout.Toggle(doWindow0, "Standard Components");
		doWindow1 = GUILayout.Toggle(doWindow1, "Text Examples");
		doWindow2 = GUILayout.Toggle(doWindow2, "Sliders");
		GUILayout.Space(8f);
		GUILayout.Label(string.Empty, "Divider");
		GUILayout.Label("Please read through the source of this script to see", "PlainText");
		GUILayout.BeginHorizontal();
		GUILayout.Label("how to use special ", "PlainText");
		GUILayout.Label("Components ", "LegendaryText");
		GUILayout.Label("and ", "PlainText");
		GUILayout.Label("Functions ", "CursedText");
		GUILayout.Label("!", "PlainText");
		GUILayout.EndHorizontal();
		GUILayout.Label(string.Empty, "Divider");
		GUILayout.Space(26f);
		GUILayout.Label("Created By Jason Wentzel 2011", "SingleQuotes");
		GUILayout.EndVertical();
		WaxSeal(windowRect3.width, windowRect3.height);
		GUI.DragWindow(new Rect(0f, 0f, 10000f, 10000f));
	}

	private void OnGUI()
	{
		GUI.skin = mySkin;
		if (doWindow0)
		{
			windowRect0 = GUI.Window(0, windowRect0, DoMyWindow0, string.Empty);
		}
		GUI.BeginGroup(new Rect(0f, 0f, 100f, 100f));
		GUI.EndGroup();
		if (doWindow1)
		{
			windowRect1 = GUI.Window(1, windowRect1, DoMyWindow1, string.Empty);
		}
		GUI.BeginGroup(new Rect(0f, 0f, 100f, 100f));
		GUI.EndGroup();
		if (doWindow2)
		{
			windowRect2 = GUI.Window(2, windowRect2, DoMyWindow2, string.Empty);
		}
		GUI.BeginGroup(new Rect(0f, 0f, 100f, 100f));
		GUI.EndGroup();
		if (doWindow3)
		{
			windowRect3 = GUI.Window(3, windowRect3, DoMyWindow3, string.Empty);
		}
		GUI.BeginGroup(new Rect(0f, 0f, 100f, 100f));
		GUI.EndGroup();
	}
}

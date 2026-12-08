using System.Collections;
using UnityEngine;

public class Demo : MonoBehaviour
{
	public GUISkin Skin;

	public Texture2D Background;

	private static float GUIScale = 1f;

	private static Matrix4x4 oMatrix;

	private static int CurrentDesk = 0;

	private static float LoadingBarPercent = 0f;

	private static UIWindow Window1;

	private static UIWindow Window2;

	private static UIWindow Window3;

	private static UIWindow Window4;

	private static UIWindow Window5;

	private static UIWindow Window6;

	private static UIWindow Window7;

	private static UIAnimation Animation1;

	public Texture2D AnimationSprite;

	private static string textAreaStr = "Suspendisse potenti. Cras eleifend nisi sit amet molestie pellentesque. Fusce vehicula eros neque, a suscipit tortor tristique id. Nam ullamcorper luctus tempus. Sed posuere volutpat dolor. Nunc nibh lacus, congue eu scelerisque non, euismod non libero.";

	private static string textFieldStr = "Suspendisse potenti";

	private static int radioSelected = 0;

	private static Texture2D CursorNormal;

	private static Texture2D CursorActive;

	private static bool toggle1 = false;

	private static Vector2 scrollPosition = Vector2.zero;

	private static string username = "Suspendisse potenti";

	private static string password = "Suspendisse potenti";

	private static bool rememberme = false;

	public void Start()
	{
		Window1 = UIWindow.Create(new Rect(0f, 0f, 504f, 723f), 1, DrawWindow1);
		Window1.Title = "Window Title";
		Window1.Draggable = true;
		Window2 = UIWindow.Create(new Rect(504f, 0f, 504f, 723f), 2, DrawWindow2);
		Window2.Title = "Second Window";
		Window2.Draggable = true;
		Window3 = UIWindow.Create(new Rect(1008f, 0f, 504f, 723f), 3, DrawWindow3);
		Window3.Title = "Third Window";
		Window3.Draggable = true;
		Window4 = UIWindow.Create(new Rect(0f, 0f, 503f, 527f), 4, DrawLoginWindow);
		Window4.Draggable = true;
		Window5 = UIWindow.Create(new Rect(30f, -90f, Screen.width - 60, 60f), 5, DrawDemoControls);
		Window5.SetAnchor(UIWindow.Anchor.BottomLeft);
		Window5.AutoDraw = false;
		Window5.Background = false;
		Window5.Show();
		Window6 = UIWindow.Create(new Rect(0f, 0f, 944f, 681f), 6, DrawTableWindow);
		Window6.Title = "Table Window";
		Window6.Draggable = true;
		Window7 = UIWindow.Create(new Rect((float)(Screen.width / 2) - 378f, (float)(Screen.height / 2) - 44f, 756f, 88f), 7, DrawLoadingBar);
		Window7.Background = false;
		SwitchToDesk(CurrentDesk);
		Animation1 = new UIAnimation(AnimationSprite, 21, 1);
		StartCoroutine(LoadingProgress());
		CursorNormal = Resources.Load("Cursor/normal") as Texture2D;
		CursorActive = Resources.Load("Cursor/active") as Texture2D;
	}

	public void Update()
	{
		Animation1.Update();
		if (VitaInput.GetMouseButton(0))
		{
			if ((bool)CursorActive)
			{
				Cursor.SetCursor(CursorActive, Vector2.zero, CursorMode.Auto);
			}
		}
		else if ((bool)CursorNormal)
		{
			Cursor.SetCursor(CursorNormal, Vector2.zero, CursorMode.Auto);
		}
	}

	private static void ApplyScaling()
	{
		oMatrix = GUI.matrix;
		GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(GUIScale, GUIScale, 1f));
	}

	public void OnGUI()
	{
		GUI.skin = Skin;
		GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Background, ScaleMode.ScaleAndCrop);
		Window5.Draw();
		ApplyScaling();
		UIWindow.OnGUI();
		GUI.matrix = oMatrix;
	}

	private static void DrawDemoControls(int WindowId)
	{
		GUILayout.BeginHorizontal();
		UIElements.BeginBox(GUILayout.Width(300f));
		GUILayout.BeginHorizontal();
		UIElements.Label("GUI Scale:");
		GUILayout.Space(10f);
		GUILayout.BeginVertical();
		GUILayout.Space(2f);
		GUIScale = GUILayout.HorizontalSlider(GUIScale, 0.75f, 1f);
		GUILayout.EndVertical();
		GUILayout.EndHorizontal();
		UIElements.EndBox();
		UIElements.BeginBox(GUILayout.Width(640f));
		GUILayout.BeginHorizontal();
		UIElements.Label("Show:");
		GUILayout.BeginVertical();
		GUILayout.Space(-8f);
		GUILayout.BeginHorizontal();
		int num = UIElements.ToggleList(CurrentDesk, new string[4] { "Standard windows", "Login window", "Table window", "Loading bar" }, 5f);
		if (num != CurrentDesk)
		{
			SwitchToDesk(num);
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(-8f);
		GUILayout.EndVertical();
		GUILayout.EndHorizontal();
		UIElements.EndBox();
		GUILayout.EndHorizontal();
	}

	private static void SwitchToDesk(int desk)
	{
		switch (CurrentDesk)
		{
		case 0:
			Window1.Hide();
			Window2.Hide();
			Window3.Hide();
			break;
		case 1:
			Window4.Hide();
			break;
		case 2:
			Window6.Hide();
			break;
		case 3:
			Window7.Hide();
			break;
		}
		switch (desk)
		{
		case 0:
			Window1.Show();
			Window2.Show();
			Window3.Show();
			break;
		case 1:
			Window4.Show();
			break;
		case 2:
			Window6.Show();
			break;
		case 3:
			Window7.Show();
			break;
		}
		CurrentDesk = desk;
	}

	private static void DrawWindow1(int WindowId)
	{
		GUILayout.BeginVertical();
		GUILayout.Space(10f);
		UIElements.Text("Donec commodo est ligula, eget pulvinar dui feugiat a. Aenean semper et mauris eu euismod. Nunc interdum velit eu enim venenatis, vitae sollicitudin magna sagittis. Aenean nec pharetra turpis.");
		GUILayout.Space(18f);
		UIElements.ImageBox("image");
		GUILayout.Space(12f);
		UIElements.Separator();
		GUILayout.Space(20f);
		toggle1 = UIElements.Toggle(toggle1, "Donec commodo est ligula?");
		GUILayout.Space(10f);
		Window2.ShowWindow = UIElements.Toggle(Window2.ShowWindow, "Display the second window?");
		GUILayout.Space(10f);
		Window3.ShowWindow = UIElements.Toggle(Window3.ShowWindow, "Display the thrid window?");
		GUILayout.Space(24f);
		UIElements.Separator();
		GUILayout.Space(30f);
		UIElements.Text("Donec commodo est ligula, eget pulvinar dui feugiat a. Aenean semper et mauris eu euismod. Nunc interdum velit eu enim venenatis, vitae sollicitudin magna sagittis. Aenean nec pharetra turpis.", UIElements.TextStyle.Two);
		GUILayout.EndVertical();
	}

	private static void DrawWindow2(int WindowId)
	{
		GUILayout.BeginVertical();
		GUILayout.Space(10f);
		UIElements.Button("Button", UIElements.Align.Center);
		GUILayout.Space(20f);
		UIElements.BeginBox();
		UIElements.BoxTitle("Text Container");
		UIElements.BoxText(textAreaStr);
		UIElements.EndBox();
		GUILayout.Space(14f);
		textFieldStr = GUILayout.TextField(textFieldStr);
		GUILayout.Space(26f);
		radioSelected = UIElements.ToggleList(radioSelected, new string[3] { "Semper facilisis tellus ?", "Phasellus eu sodales leo!", "Aliquam semper facilisis tellus..." });
		GUILayout.EndVertical();
	}

	private static void DrawWindow3(int WindowId)
	{
		GUILayout.BeginVertical();
		scrollPosition = UIElements.BeginScrollView(scrollPosition, GUILayout.Height(151f));
		UIElements.BoxText("Suspendisse potenti. Cras eleifend nisi sit amet molestie pellentesque. Fusce vehicula eros neque, a suscipit tortor tristique id. Nam ullamcorper luctus tempus. Sed posuere volutpat dolor. Nunc nibh lacus, congue eu scelerisque non, euismod non libero. Sed posuere volutpat dolor. Sed posuere volutpat dolor. Nunc nibh lacus, congue eu scelerisque non, euismod non libero. Sed posuere volutpat dolor. Sed posuere volutpat...");
		GUILayout.Space(20f);
		UIElements.BoxText("Nunc nibh lacus, congue eu scelerisque non, euismod non libero. Nunc nibh lacus, congue eu scelerisque non, euismod non libero. Nunc nibh lacus, congue eu scelerisque non, euismod non libero.");
		UIElements.EndScrollView();
		GUILayout.Space(14f);
		Animation1.FPS = GUILayout.HorizontalSlider(Animation1.FPS, 20f, 40f);
		GUILayout.Space(19f);
		GUILayout.BeginHorizontal();
		GUILayout.Space(4f);
		Animation1.PercentageUpdatePeriod = GUILayout.VerticalSlider(Animation1.PercentageUpdatePeriod, 0f, 0.2f, GUILayout.Height(173f));
		GUILayout.Space(106f);
		DrawAnimation();
		GUILayout.EndHorizontal();
		GUILayout.Space(11f);
		GUILayout.BeginHorizontal();
		GUILayout.Space(1f);
		UIElements.TinyButton(UIElements.TinyButtons.Accept);
		UIElements.TinyButton(UIElements.TinyButtons.Decline);
		UIElements.TinyButton(UIElements.TinyButtons.Social);
		UIElements.TinyButton(UIElements.TinyButtons.Mail);
		GUILayout.Space(26f);
		GUILayout.BeginVertical();
		GUILayout.Space(9f);
		GUILayout.BeginHorizontal();
		UIElements.ArrowButton(UIElements.ArrowButtons.Left);
		UIElements.ArrowButton(UIElements.ArrowButtons.Middle);
		UIElements.ArrowButton(UIElements.ArrowButtons.Right);
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
		GUILayout.EndHorizontal();
		GUILayout.Space(14f);
		GUILayout.BeginHorizontal();
		GUILayout.Space(3f);
		UIElements.SmallButton("Button");
		GUILayout.EndHorizontal();
		UIElements.TooltipBox(new Vector2(227f, 609f), "Aliquam varius, nisi eu porttitor.");
		GUILayout.EndVertical();
	}

	private static void DrawAnimation()
	{
		GUILayout.BeginVertical();
		GUILayout.Space(36f);
		GUI.BeginGroup(Animation1.Draw());
		UIElements.TextWithShadow(new Rect(30f, 37f, 50f, 20f), Animation1.Percentage + "%", GUI.skin.GetStyle("animationPctText"), GUI.skin.GetStyle("animationPctText").normal.textColor, GUI.skin.GetStyle("animationPctText").hover.textColor, new Vector2(0f, 2f));
		UIElements.TextWithShadow(new Rect(30f, 58f, 50f, 20f), "loading", GUI.skin.GetStyle("animationSubText"), GUI.skin.GetStyle("animationSubText").normal.textColor, GUI.skin.GetStyle("animationSubText").hover.textColor, new Vector2(0f, 2f));
		GUI.EndGroup();
		GUILayout.EndVertical();
	}

	private static void DrawTableWindow(int WindowId)
	{
		GUILayout.BeginHorizontal();
		GUILayout.Space(2f);
		UIElements.BeginTable(1);
		UIElements.BeginTableHeader();
		UIElements.TableColumn("Etiam eu", 150f);
		UIElements.TableColumn("Ipsum diam", 140f);
		UIElements.TableColumn("Nunc", 88f);
		UIElements.TableColumn("Convallis", 120f);
		UIElements.TableColumn("Blandit", 104f);
		UIElements.TableColumn(string.Empty);
		UIElements.EndTableHeader();
		UIElements.BeginTableBody(432f);
		for (int i = 0; i < 20; i++)
		{
			UIElements.TableColumn(((!UIElements.BeginTableRow().IsHovered) ? "<color=#9a9a9aff>" : "<color=#d4d4d4ff>") + "<b>An title goes here</b></color>");
			UIElements.TableColumn("255 / 255   <color=#aa3330ff><b>FULL</b></color>");
			UIElements.TableColumn("12 ms");
			UIElements.TableColumn("<size=11><i>None</i></size>");
			UIElements.TableColumn("<size=11><i>None</i></size>");
			UIElements.BeginTableColumn(104f);
			GUILayout.BeginVertical();
			GUILayout.Space(6f);
			GUILayout.BeginHorizontal();
			GUILayout.Space(14f);
			UIElements.IconButton(UIElements.IconButtons.Heart);
			GUILayout.Space(22f);
			UIElements.IconButton(UIElements.IconButtons.Plus);
			GUILayout.Space(22f);
			UIElements.IconButton(UIElements.IconButtons.Decline);
			GUILayout.Space(22f);
			UIElements.IconButton(UIElements.IconButtons.Star);
			GUILayout.EndHorizontal();
			GUILayout.EndVertical();
			UIElements.EndTableColumn();
			UIElements.EndTableRow();
		}
		UIElements.EndTableBody();
		UIElements.EndTable();
		GUILayout.Space(2f);
		GUILayout.EndHorizontal();
	}

	private static void DrawLoginWindow(int WindowId)
	{
		GUILayout.BeginVertical();
		GUILayout.Space(19f);
		username = UIElements.LabeledTextField(username, "Username / Email");
		GUILayout.Space(25f);
		password = UIElements.LabeledTextField(password, "Password");
		GUILayout.Space(25f);
		GUILayout.BeginHorizontal();
		GUILayout.Space(-5f);
		rememberme = UIElements.Toggle(rememberme, "Remember me", UIElements.Align.Center);
		GUILayout.EndHorizontal();
		GUILayout.Space(20f);
		UIElements.Button("Button", UIElements.Align.Center);
		GUILayout.EndVertical();
	}

	private static void DrawLoadingBar(int WindowId)
	{
		Window7.SetPosition(new Vector2((float)(Screen.width / 2) - 378f, (float)(Screen.height / 2) - 44f));
		UIElements.LoadingBar(new Vector2(0f, 0f), LoadingBarPercent);
	}

	private IEnumerator LoadingProgress()
	{
		float Duration = 4f;
		float ResetDelay = 1f;
		LoadingBarPercent = 0f;
		float startTime2 = Time.time;
		while (Time.time < startTime2 + Duration)
		{
			float num = startTime2 + Duration - Time.time;
			LoadingBarPercent = (Duration - num) / Duration;
			yield return 0;
		}
		LoadingBarPercent = 1f;
		yield return new WaitForSeconds(ResetDelay);
		startTime2 = Time.time;
		while (Time.time < startTime2 + Duration)
		{
			LoadingBarPercent = (startTime2 + Duration - Time.time) / Duration;
			yield return 0;
		}
		LoadingBarPercent = 0f;
		yield return new WaitForSeconds(ResetDelay);
		StartCoroutine(LoadingProgress());
	}
}

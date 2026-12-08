using UnityEngine;

// Draws and updates the virtual cursor used by the classic 3D menu and the
// IMGUI windows on PS Vita. The cursor is moved by the right stick, D-pad or
// left stick; crossing/touching acts as the left mouse button.
public class VitaMenuCursor : MonoBehaviour
{
	private static Texture2D cursorTexture;

	private void Awake()
	{
		if (Application.platform != RuntimePlatform.PSP2)
		{
			enabled = false;
			return;
		}
		VitaInput.SetVirtualMousePosition(new Vector2(Screen.width * 0.5f, Screen.height * 0.5f));
	}

	private void Update()
	{
		VitaInput.UpdateVirtualMouse();
		Window.HandleFocusNavigation();
	}

	private bool ShouldDraw()
	{
		if (bs._Game == null)
		{
			return true;
		}
		return bs.win != null && bs.win.enabled;
	}

	private void OnGUI()
	{
		if (Application.platform != RuntimePlatform.PSP2 || !ShouldDraw())
		{
			return;
		}

		Matrix4x4 previousMatrix = GUI.matrix;
		Color previousColor = GUI.color;
		GUI.matrix = Matrix4x4.identity;

		if (cursorTexture == null)
		{
			cursorTexture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
			cursorTexture.name = "VitaMenuCursor";
			cursorTexture.hideFlags = HideFlags.HideAndDontSave;
			cursorTexture.filterMode = FilterMode.Point;
			cursorTexture.SetPixel(0, 0, Color.white);
			cursorTexture.Apply();
		}

		Vector3 screen = VitaInput.mousePosition;
		float x = screen.x;
		float y = Screen.height - screen.y;
		GUI.color = new Color(1f, 0.92f, 0.2f, 0.95f);
		GUI.DrawTexture(new Rect(x - 2f, y - 10f, 4f, 20f), cursorTexture);
		GUI.DrawTexture(new Rect(x - 10f, y - 2f, 20f, 4f), cursorTexture);
		GUI.color = new Color(0f, 0f, 0f, 0.8f);
		GUI.DrawTexture(new Rect(x - 1f, y - 9f, 2f, 18f), cursorTexture);
		GUI.DrawTexture(new Rect(x - 9f, y - 1f, 18f, 2f), cursorTexture);

		GUI.color = previousColor;
		GUI.matrix = previousMatrix;
	}
}

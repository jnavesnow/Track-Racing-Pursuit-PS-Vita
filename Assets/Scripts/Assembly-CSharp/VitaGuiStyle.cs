using UnityEngine;

// Small focus highlight texture used by the Vita menu navigation overlay.
// The menu itself uses the project's real GUISkin; no runtime skin is created,
// which avoids invalid native skin references during level loads.
public static class VitaGuiStyle
{
    private static Texture2D focusTexture;

    public static Texture2D FocusTexture
    {
        get
        {
            if (focusTexture == null)
            {
                focusTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                focusTexture.name = "VitaFocus";
                focusTexture.hideFlags = HideFlags.HideAndDontSave;
                focusTexture.filterMode = FilterMode.Point;
                Color[] pixels = new Color[4];
                for (int i = 0; i < pixels.Length; i++)
                {
                    pixels[i] = Color.white;
                }
                focusTexture.SetPixels(pixels);
                focusTexture.Apply(false, true);
            }
            return focusTexture;
        }
    }
}

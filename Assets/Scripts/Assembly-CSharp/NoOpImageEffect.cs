using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Image Effects/DEBUG/NoOp Image Effect")]
public class NoOpImageEffect : MonoBehaviour
{
	private void OnRenderImage(RenderTexture src, RenderTexture dst)
	{
		Graphics.Blit(src, dst);
	}
}

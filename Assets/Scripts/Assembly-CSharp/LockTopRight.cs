using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class LockTopRight : MonoBehaviour
{
	public Vector2 padding = new Vector2(-10f, -10f);

	private RectTransform rt;

	private void Awake()
	{
		rt = GetComponent<RectTransform>();
	}

	private void Start()
	{
		RectTransform rectTransform = rt;
		Vector2 anchorMin = (rt.anchorMax = new Vector2(1f, 1f));
		rectTransform.anchorMin = anchorMin;
		rt.pivot = new Vector2(1f, 1f);
	}

	private void LateUpdate()
	{
		rt.anchoredPosition = padding;
	}
}

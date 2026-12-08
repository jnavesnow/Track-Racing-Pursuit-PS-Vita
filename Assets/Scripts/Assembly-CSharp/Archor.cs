using UnityEngine;

[ExecuteInEditMode]
public class Archor : bs
{
	public Camera camera;

	private Vector3 oldPos;

	public float x;

	public float y;

	private float height;

	private float width;

	private Vector3 Scale;

	private ScreenOrientation oldor;

	private Vector3? m_size;

	private SpriteRenderer spriteRenderer;

	internal Color m_color;

	public float scale
	{
		set
		{
			base.transform.localScale = Scale * value;
			m_size = null;
		}
	}

	public new bool enabled
	{
		get
		{
			return base.renderer.enabled;
		}
		set
		{
			base.renderer.enabled = value;
		}
	}

	public Vector3 size
	{
		get
		{
			Vector3? vector = m_size;
			if (vector.HasValue)
			{
				return vector.Value;
			}
			Vector3? vector2 = (m_size = Abs(camera.WorldToScreenPoint(base.renderer.bounds.min) - camera.WorldToScreenPoint(base.renderer.bounds.max)));
			return vector2.Value;
		}
	}

	public Color color
	{
		get
		{
			return m_color;
		}
		set
		{
			if (m_color != value)
			{
				spriteRenderer.color = (m_color = value);
			}
		}
	}

	private static bool skip
	{
		get
		{
			if (!(bs.settings == null))
			{
				if (!bs.settings.enableGuiEdit)
				{
					return !Application.isPlaying;
				}
				return false;
			}
			return true;
		}
	}

	public Vector3 screenPos
	{
		set
		{
			inversePos = new Vector3(value.x / (float)Screen.width, value.y / (float)Screen.height, value.z);
		}
	}

	private bool reverse => false;

	public Vector3 inversePos
	{
		get
		{
			return new Vector3((!reverse) ? x : (1f - x), (!reverse) ? y : (1f - y), 1f);
		}
		set
		{
			x = ((!reverse) ? value.x : (1f - value.x));
			y = ((!reverse) ? value.y : (1f - value.y));
		}
	}

	public new Vector3 pos
	{
		get
		{
			return new Vector3(x, y, 1f);
		}
		set
		{
			x = value.x;
			y = value.y;
		}
	}

	public void Awake()
	{
		if (camera == null)
		{
			camera = base.transform.GetComponentInParent<Camera>();
		}
		spriteRenderer = GetComponent<SpriteRenderer>();
		Init2();
	}

	private void Init2()
	{
		width = Screen.width;
		height = Screen.height;
		oldPos = pos;
		Scale = base.transform.localScale;
		oldor = Screen.orientation;
	}

	public void Start()
	{
		Init2();
		if (!skip && Application.isPlaying)
		{
			Invoke("ResolutionChanged", 0.5f);
		}
	}

	public void Update()
	{
		if (!skip && width != 0f && height != 0f && ((float)Screen.width != width || (float)Screen.height != height || pos != oldPos || oldor != Screen.orientation))
		{
			ResolutionChanged();
		}
	}

	private void ResolutionChanged()
	{
		m_size = null;
		if (!skip)
		{
			oldPos = pos;
			width = Screen.width;
			height = Screen.height;
			oldor = Screen.orientation;
			if (x == 0f && y == 0f)
			{
				Vector3 vector = camera.WorldToViewportPoint(base.transform.position);
				x = vector.x;
				y = vector.y;
			}
			else
			{
				base.transform.position = camera.ViewportToWorldPoint(inversePos);
			}
		}
	}

	public bool HitTest(Vector2 vector2)
	{
		if (enabled)
		{
			return base.renderer.bounds.IntersectRay(camera.ScreenPointToRay(new Vector3(vector2.x, vector2.y, 1f)));
		}
		return false;
	}

	public Vector3 Abs(Vector3 v)
	{
		return new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
	}
}

using System;
using UnityEngine;

public class Button : bs
{
	public Vector3 defScale;

	public static Button clicked;

	public static int interFrame;

	public new bool enabled
	{
		get
		{
			return base.enabled;
		}
		set
		{
			bool flag = value;
			base.renderer.enabled = flag;
			base.enabled = flag;
		}
	}

	public string text
	{
		get
		{
			return GetComponent<EasyFontTextMesh>().Text;
		}
		set
		{
			GetComponent<EasyFontTextMesh>().Text = value;
		}
	}

	public static bool down => interFrame == Time.frameCount;

	public event Action click;

	public void Start()
	{
		defScale = base.transform.localScale;
	}

	public void Update()
	{
		if (bs.win.enabled)
		{
			return;
		}
		bool flag = Intersects(base.renderer);
		base.transform.localScale = Vector3.Lerp(base.transform.localScale, (!flag || VitaInput.GetMouseButton(0)) ? defScale : (defScale * 1.2f), Time.deltaTime * 5f);
		if (flag && VitaInput.HasMenuClick())
		{
			VitaInput.ConsumeMenuClick();
			clicked = this;
			if (this.click != null)
			{
				MonoBehaviour.print(this.click.Method.Name);
				this.click();
			}
		}
	}

	public static bool Intersects(Renderer Renderer)
	{
		int num;
		if (interFrame != Time.frameCount)
		{
			num = (Renderer.bounds.IntersectRay(bs.CameraMain.ScreenPointToRay(VitaInput.mousePosition)) ? 1 : 0);
			if (num != 0)
			{
				interFrame = Time.frameCount;
			}
		}
		else
		{
			num = 0;
		}
		return (byte)num != 0;
	}
}

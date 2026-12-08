using System;
using UnityEngine;

[Serializable]
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class PostEffectsBase : MonoBehaviour
{
	protected bool supportHDRTextures;

	protected bool supportDX11;

	protected bool isSupported;

	public PostEffectsBase()
	{
		supportHDRTextures = true;
		isSupported = true;
	}

	public virtual Material CheckShaderAndCreateMaterial(Shader s, Material m2Create)
	{
		object obj;
		if (!s)
		{
			Debug.Log("Missing shader in " + ToString());
			base.enabled = false;
			obj = null;
		}
		else if (s.isSupported && (bool)m2Create && m2Create.shader == s)
		{
			obj = m2Create;
		}
		else if (!s.isSupported)
		{
			NotSupported();
			Debug.Log("The shader " + s.ToString() + " on effect " + ToString() + " is not supported on this platform!");
			obj = null;
		}
		else
		{
			m2Create = new Material(s);
			m2Create.hideFlags = HideFlags.DontSave;
			obj = ((!m2Create) ? null : m2Create);
		}
		return (Material)obj;
	}

	public virtual Material CreateMaterial(Shader s, Material m2Create)
	{
		object obj;
		if (!s)
		{
			Debug.Log("Missing shader in " + ToString());
			obj = null;
		}
		else if ((bool)m2Create && m2Create.shader == s && s.isSupported)
		{
			obj = m2Create;
		}
		else if (!s.isSupported)
		{
			obj = null;
		}
		else
		{
			m2Create = new Material(s);
			m2Create.hideFlags = HideFlags.DontSave;
			obj = ((!m2Create) ? null : m2Create);
		}
		return (Material)obj;
	}

	public virtual void OnEnable()
	{
		isSupported = true;
	}

	public virtual bool CheckSupport()
	{
		return CheckSupport(needDepth: false);
	}

	public virtual bool CheckResources()
	{
		Debug.LogWarning("CheckResources () for " + ToString() + " should be overwritten.");
		return isSupported;
	}

	public virtual void Start()
	{
		CheckResources();
	}

	public virtual bool CheckSupport(bool needDepth)
	{
		isSupported = true;
		supportHDRTextures = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf);
		bool flag = SystemInfo.graphicsShaderLevel >= 50;
		if (flag)
		{
			flag = SystemInfo.supportsComputeShaders;
		}
		supportDX11 = flag;
		int num;
		if (!SystemInfo.supportsImageEffects || !SystemInfo.supportsRenderTextures)
		{
			NotSupported();
			num = 0;
		}
		else if (needDepth && !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.Depth))
		{
			NotSupported();
			num = 0;
		}
		else
		{
			if (needDepth)
			{
				GetComponent<Camera>().depthTextureMode |= DepthTextureMode.Depth;
			}
			num = 1;
		}
		return (byte)num != 0;
	}

	public virtual bool CheckSupport(bool needDepth, bool needHdr)
	{
		int num;
		if (!CheckSupport(needDepth))
		{
			num = 0;
		}
		else if (needHdr && !supportHDRTextures)
		{
			NotSupported();
			num = 0;
		}
		else
		{
			num = 1;
		}
		return (byte)num != 0;
	}

	public virtual bool Dx11Support()
	{
		return supportDX11;
	}

	public virtual void ReportAutoDisable()
	{
		Debug.LogWarning("The image effect " + ToString() + " has been disabled as it's not supported on the current platform.");
	}

	public virtual bool CheckShader(Shader s)
	{
		Debug.Log("The shader " + s.ToString() + " on effect " + ToString() + " is not part of the Unity 3.2+ effects suite anymore. For best performance and quality, please ensure you are using the latest Standard Assets Image Effects (Pro only) package.");
		int num;
		if (!s.isSupported)
		{
			NotSupported();
			num = 0;
		}
		else
		{
			num = 0;
		}
		return (byte)num != 0;
	}

	public virtual void NotSupported()
	{
		base.enabled = false;
		isSupported = false;
	}

	public virtual void DrawBorder(RenderTexture dest, Material material)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		RenderTexture.active = dest;
		bool flag = true;
		GL.PushMatrix();
		GL.LoadOrtho();
		for (int i = 0; i < material.passCount; i++)
		{
			material.SetPass(i);
			float num4 = 0f;
			float num5 = 0f;
			if (flag)
			{
				num4 = 1f;
				num5 = 0f;
			}
			else
			{
				num4 = 0f;
				num5 = 1f;
			}
			num = 0f + 1f / ((float)dest.width * 1f);
			num2 = 0f;
			num3 = 1f;
			GL.Begin(7);
			GL.TexCoord2(0f, num4);
			GL.Vertex3(0f, num2, 0.1f);
			GL.TexCoord2(1f, num4);
			GL.Vertex3(num, num2, 0.1f);
			GL.TexCoord2(1f, num5);
			GL.Vertex3(num, num3, 0.1f);
			GL.TexCoord2(0f, num5);
			GL.Vertex3(0f, num3, 0.1f);
			float x = 1f - 1f / ((float)dest.width * 1f);
			num = 1f;
			num2 = 0f;
			num3 = 1f;
			GL.TexCoord2(0f, num4);
			GL.Vertex3(x, num2, 0.1f);
			GL.TexCoord2(1f, num4);
			GL.Vertex3(num, num2, 0.1f);
			GL.TexCoord2(1f, num5);
			GL.Vertex3(num, num3, 0.1f);
			GL.TexCoord2(0f, num5);
			GL.Vertex3(x, num3, 0.1f);
			num = 1f;
			num2 = 0f;
			num3 = 0f + 1f / ((float)dest.height * 1f);
			GL.TexCoord2(0f, num4);
			GL.Vertex3(0f, num2, 0.1f);
			GL.TexCoord2(1f, num4);
			GL.Vertex3(num, num2, 0.1f);
			GL.TexCoord2(1f, num5);
			GL.Vertex3(num, num3, 0.1f);
			GL.TexCoord2(0f, num5);
			GL.Vertex3(0f, num3, 0.1f);
			num = 1f;
			num2 = 1f - 1f / ((float)dest.height * 1f);
			num3 = 1f;
			GL.TexCoord2(0f, num4);
			GL.Vertex3(0f, num2, 0.1f);
			GL.TexCoord2(1f, num4);
			GL.Vertex3(num, num2, 0.1f);
			GL.TexCoord2(1f, num5);
			GL.Vertex3(num, num3, 0.1f);
			GL.TexCoord2(0f, num5);
			GL.Vertex3(0f, num3, 0.1f);
			GL.End();
		}
		GL.PopMatrix();
	}

	public virtual void Main()
	{
	}
}

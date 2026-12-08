using UnityEngine;

[AddComponentMenu("Image Effects/CandelaSSRR")]
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class CandelaSSRR : MonoBehaviour
{
	[Range(0.1f, 40f)]
	public float GlobalScale = 10f;

	[Range(1f, 100f)]
	public int maxGlobalStep = 16;

	[Range(1f, 40f)]
	public int maxFineStep = 12;

	[Range(0f, 0.001f)]
	public float bias = 0.0001f;

	[Range(0.02f, 12f)]
	public float fadePower = 1f;

	[Range(0f, 1f)]
	public float maxDepthCull = 0.5f;

	[Range(0f, 1f)]
	public float reflectionMultiply = 1f;

	[Range(0f, 10f)]
	public float GlobalBlurRadius = 2f;

	[Range(0f, 8f)]
	public float DistanceBlurRadius;

	[Range(0f, 10f)]
	public float DistanceBlurStart = 3f;

	[Range(0f, 1f)]
	public float GrazeBlurPower;

	public bool BlurQualityHigh;

	[Range(1f, 5f)]
	public int HQ_BlurIterations = 2;

	public float HQ_DepthSensetivity = 0.42f;

	public float HQ_NormalsSensetivity = 1f;

	public bool ResolutionOptimized;

	public float DebugScreenFade;

	[Range(0f, 10f)]
	public float ScreenFadePower = 1f;

	[Range(0f, 3f)]
	public float ScreenFadeSpread = 0.7f;

	[Range(0f, 4f)]
	public float ScreenFadeEdge = 2.2f;

	public float UseEdgeTexture;

	public Texture2D EdgeFadeTexture;

	public float SSRRcomposeMode = 1f;

	public bool HDRreflections;

	public bool UseCustomDepth = true;

	public bool InvertRoughness;

	private Shader CustomDepth_SHADER;

	private Shader CustomNormal_SHADER;

	private Camera RTcustom_CAMERA;

	private Material SSRR_MATERIAL;

	private Material POST_COMPOSE_MATERIAL;

	private Material BLUR_MATERIALX;

	private Material BLUR_MATERIALY;

	private Material BLUR_MATERIALX_EA;

	private Material BLUR_MATERIALY_EA;

	private static void DestroyMaterial(Material mat)
	{
		if ((bool)mat)
		{
			Object.DestroyImmediate(mat);
			mat = null;
		}
	}

	private void Awake()
	{
		CustomDepth_SHADER = Shader.Find("Hidden/CustomDepthSSRR");
		CustomNormal_SHADER = Shader.Find("Hidden/CandelaWorldNormal");
	}

	private void OnEnable()
	{
		GetComponent<Camera>().depthTextureMode |= DepthTextureMode.DepthNormals;
		if (!RTcustom_CAMERA)
		{
			GameObject gameObject = new GameObject("RenderCamPos", typeof(Camera));
			gameObject.hideFlags = HideFlags.HideAndDontSave;
			RTcustom_CAMERA = gameObject.GetComponent<Camera>();
			RTcustom_CAMERA.CopyFrom(GetComponent<Camera>());
			RTcustom_CAMERA.clearFlags = CameraClearFlags.Color;
			RTcustom_CAMERA.renderingPath = RenderingPath.Forward;
			RTcustom_CAMERA.backgroundColor = new Color(0f, 0f, 0f, 0f);
			RTcustom_CAMERA.enabled = false;
		}
		SSRR_MATERIAL = new Material(Shader.Find("Hidden/CandelaSSRRv1"));
		SSRR_MATERIAL.hideFlags = HideFlags.HideAndDontSave;
		POST_COMPOSE_MATERIAL = new Material(Shader.Find("Hidden/CandelaCompose"));
		POST_COMPOSE_MATERIAL.hideFlags = HideFlags.HideAndDontSave;
		BLUR_MATERIALX = new Material(Shader.Find("Hidden/CanBlurX"));
		BLUR_MATERIALX.hideFlags = HideFlags.HideAndDontSave;
		BLUR_MATERIALY = new Material(Shader.Find("Hidden/CanBlurY"));
		BLUR_MATERIALY.hideFlags = HideFlags.HideAndDontSave;
		BLUR_MATERIALX_EA = new Material(Shader.Find("Hidden/dephNormBlurX"));
		BLUR_MATERIALX_EA.hideFlags = HideFlags.HideAndDontSave;
		BLUR_MATERIALY_EA = new Material(Shader.Find("Hidden/dephNormBlurY"));
		BLUR_MATERIALY_EA.hideFlags = HideFlags.HideAndDontSave;
	}

	private void OnPreRender()
	{
		if ((bool)RTcustom_CAMERA)
		{
			RTcustom_CAMERA.CopyFrom(GetComponent<Camera>());
			RTcustom_CAMERA.renderingPath = RenderingPath.Forward;
			RTcustom_CAMERA.clearFlags = CameraClearFlags.Color;
			if (UseCustomDepth || GetComponent<Camera>().renderingPath == RenderingPath.Forward)
			{
				RTcustom_CAMERA.backgroundColor = new Color(1f, 1f, 1f, 1f);
				RenderTexture temporary = RenderTexture.GetTemporary(Screen.width, Screen.height, 24, RenderTextureFormat.RFloat);
				temporary.filterMode = FilterMode.Point;
				RTcustom_CAMERA.targetTexture = temporary;
				RTcustom_CAMERA.RenderWithShader(CustomDepth_SHADER, string.Empty);
				temporary.SetGlobalShaderProperty("_depthTexCustom");
				RenderTexture.ReleaseTemporary(temporary);
			}
			if (GetComponent<Camera>().renderingPath == RenderingPath.Forward)
			{
				RTcustom_CAMERA.backgroundColor = new Color(0f, 0f, 0f, 0f);
				RenderTexture temporary2 = RenderTexture.GetTemporary(Screen.width, Screen.height, 24, RenderTextureFormat.ARGBFloat);
				RTcustom_CAMERA.targetTexture = temporary2;
				RTcustom_CAMERA.RenderWithShader(CustomNormal_SHADER, string.Empty);
				temporary2.SetGlobalShaderProperty("_CameraNormalsTexture");
				RenderTexture.ReleaseTemporary(temporary2);
			}
			RTcustom_CAMERA.targetTexture = null;
		}
	}

	private void OnDisable()
	{
		Object.DestroyImmediate(RTcustom_CAMERA);
		DestroyMaterial(SSRR_MATERIAL);
		DestroyMaterial(POST_COMPOSE_MATERIAL);
		DestroyMaterial(BLUR_MATERIALX);
		DestroyMaterial(BLUR_MATERIALY);
		DestroyMaterial(BLUR_MATERIALX_EA);
		DestroyMaterial(BLUR_MATERIALY_EA);
	}

	[ImageEffectOpaque]
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		SSRR_MATERIAL.SetFloat("_stepGlobalScale", GlobalScale);
		SSRR_MATERIAL.SetFloat("_bias", bias);
		SSRR_MATERIAL.SetFloat("_maxStep", maxGlobalStep);
		SSRR_MATERIAL.SetFloat("_maxFineStep", maxFineStep);
		SSRR_MATERIAL.SetFloat("_maxDepthCull", maxDepthCull);
		SSRR_MATERIAL.SetFloat("_fadePower", fadePower);
		Matrix4x4 projectionMatrix = GetComponent<Camera>().projectionMatrix;
		if (SystemInfo.graphicsDeviceVersion.IndexOf("Direct3D") > -1)
		{
			for (int i = 0; i < 4; i++)
			{
				projectionMatrix[2, i] = projectionMatrix[2, i] * 0.5f + projectionMatrix[3, i] * 0.5f;
			}
		}
		Matrix4x4 inverse = (projectionMatrix * GetComponent<Camera>().worldToCameraMatrix).inverse;
		Shader.SetGlobalMatrix("_ViewProjectInverse", inverse);
		Shader.SetGlobalFloat("_DistanceBlurRadius", DistanceBlurRadius);
		Shader.SetGlobalFloat("_GrazeBlurPower", GrazeBlurPower);
		Shader.SetGlobalFloat("_DistanceBlurStart", DistanceBlurStart);
		Shader.SetGlobalFloat("_SSRRcomposeMode", SSRRcomposeMode);
		SSRR_MATERIAL.SetMatrix("_ProjMatrix", projectionMatrix);
		SSRR_MATERIAL.SetMatrix("_ProjectionInv", projectionMatrix.inverse);
		SSRR_MATERIAL.SetMatrix("_ViewMatrix", GetComponent<Camera>().worldToCameraMatrix.inverse.transpose);
		BLUR_MATERIALX.SetFloat("_BlurRadius", GlobalBlurRadius);
		BLUR_MATERIALY.SetFloat("_BlurRadius", GlobalBlurRadius);
		Vector2 vector = new Vector2(HQ_DepthSensetivity, HQ_NormalsSensetivity);
		BLUR_MATERIALX_EA.SetVector("_Sensitivity", new Vector4(vector.x, vector.y, 1f, vector.y));
		BLUR_MATERIALX_EA.SetFloat("_blurSampleRadius", GlobalBlurRadius);
		BLUR_MATERIALY_EA.SetVector("_Sensitivity", new Vector4(vector.x, vector.y, 1f, vector.y));
		BLUR_MATERIALY_EA.SetFloat("_blurSampleRadius", GlobalBlurRadius);
		POST_COMPOSE_MATERIAL.SetVector("_ScreenFadeControls", new Vector4(DebugScreenFade, ScreenFadePower, ScreenFadeSpread, ScreenFadeEdge));
		POST_COMPOSE_MATERIAL.SetFloat("_UseEdgeTexture", UseEdgeTexture);
		POST_COMPOSE_MATERIAL.SetTexture("_EdgeFadeTexture", EdgeFadeTexture);
		POST_COMPOSE_MATERIAL.SetFloat("_reflectionMultiply", reflectionMultiply);
		float value = 0f;
		if (GetComponent<Camera>().renderingPath == RenderingPath.Forward)
		{
			value = 1f;
		}
		POST_COMPOSE_MATERIAL.SetFloat("_IsInForwardRender", value);
		int num = source.width;
		int num2 = source.height;
		if (ResolutionOptimized)
		{
			num /= 2;
			num2 /= 2;
		}
		RenderTextureFormat format = RenderTextureFormat.ARGB32;
		if (HDRreflections)
		{
			format = RenderTextureFormat.DefaultHDR;
		}
		RenderTexture temporary = RenderTexture.GetTemporary(num, num2, 0, format);
		RenderTexture temporary2 = RenderTexture.GetTemporary(num, num2, 0, format);
		if (UseCustomDepth || GetComponent<Camera>().renderingPath == RenderingPath.Forward)
		{
			Graphics.Blit(source, temporary, SSRR_MATERIAL, 0);
		}
		else
		{
			Graphics.Blit(source, temporary, SSRR_MATERIAL, 1);
		}
		int pass = 0;
		if (InvertRoughness)
		{
			pass = 1;
		}
		if (!BlurQualityHigh && GlobalBlurRadius > 0f)
		{
			for (int j = 0; j < HQ_BlurIterations; j++)
			{
				Graphics.Blit(temporary, temporary2, BLUR_MATERIALX, pass);
				Graphics.Blit(temporary2, temporary, BLUR_MATERIALY, pass);
			}
		}
		else if (BlurQualityHigh && GlobalBlurRadius > 0f)
		{
			for (int k = 0; k < HQ_BlurIterations; k++)
			{
				Graphics.Blit(temporary, temporary2, BLUR_MATERIALX_EA, pass);
				Graphics.Blit(temporary2, temporary, BLUR_MATERIALY_EA, pass);
			}
		}
		temporary.SetGlobalShaderProperty("_SSRtexture");
		Graphics.Blit(source, destination, POST_COMPOSE_MATERIAL);
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
	}
}
